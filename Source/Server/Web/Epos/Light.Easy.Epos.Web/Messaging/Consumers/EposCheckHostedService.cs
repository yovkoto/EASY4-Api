namespace Light.Easy.Epos.Web.Messaging.Consumers
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Net.Http;
    using System.Text;
    using System.Threading;
    using System.Threading.Tasks;
    using System.Xml.Linq;
    using Light.Easy.Epos.BusinessLogic;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Essentials.Epos.BusinessLogic.Extensions;
    using Light.Easy.Essentials.Epos.Domain.Web;
    using MassTransit;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;

    public class EposCheckHostedService : IHostedService
    {
        private const int MaxRetryCounter = 2;
        private const int RetryTimeoutSecs = 2;

        private readonly ILogger logger;
        private readonly IServiceProvider services;
        private readonly IBus bus;
        private EposContext context;

        public EposCheckHostedService(
            ILogger<EposCheckHostedService> logger,
            IServiceProvider services,
            IBus bus)
        {
            this.logger = logger;
            this.services = services;
            this.bus = bus;
        }

        /// <summary>
        /// Context created on demand. Not possible to dependencyinject since Service activated in StartupBase.
        /// </summary>
        private EposContext EposContext
        {
            get
            {
                if (this.context == null)
                {
                    using (var scope = this.services.CreateScope())
                    {
                        this.context = scope.ServiceProvider.GetRequiredService<EposContext>();
                    }
                }

                return this.context;
            }
        }

        public Task StartAsync(CancellationToken stoppingToken)
        {
            return Task.Run(this.DoWork, stoppingToken);
        }

        public Task StopAsync(CancellationToken stoppingToken)
        {
            this.logger.LogInformation($"{nameof(EposCheckHostedService)} is stopping.");

            return Task.CompletedTask;
        }

        private async void DoWork()
        {
            this.logger.LogInformation($"DoWork called with: {this.EposContext.Settings.EposDelayCheckResponseSecs} interval; IP: {this.EposContext.Settings.ClientIp} MAC: {this.EposContext.Settings.ClientMacAddress}");

            var watch = new System.Diagnostics.Stopwatch();

            int currentRetry = 0;

            while (!this.EposContext.Client.IsDead)
            {
                watch.Restart();

                this.logger.LogDebug("Make check to epos");

                using (var scope = this.services.CreateScope())
                {
                    IEposClientService eposClientService = scope.ServiceProvider.GetRequiredService<IEposClientService>();

                    EposResponse<Stream> res = null;

                    try
                    {
                        res = await eposClientService.CheckForResponse();

                        currentRetry = 0;
                    }
                    catch (TaskCanceledException ex) // vpn down
                    {
                        currentRetry++;

                        Thread.Sleep(RetryTimeoutSecs * 1000); // wait some timeout -> maybe vpn is re-connecting at this time

                        if (currentRetry > MaxRetryCounter)
                        {
                            this.logger.LogWarning("Failed to check for epos response: {Exception}", ex);

                            await Task.Delay(Constants.EposDelay);

                            // 2024-04-01 sm: disabled since local no vpn at all.
                            // await this.EposContext.AppendStatusAsync(Easy.Domain.Common.Enums.EServiceStatus.Blocked, true);
                        }
                    }
                    catch (Exception ex)
                    {
                        this.logger.LogWarning("Failed to check for epos response: {Exception}", ex);

                        await Task.Delay(Light.Easy.Epos.Domain.Constants.EposDelay);
                    }

                    if (res != null && res.Xml != null && res.Xml.Length > 300)
                    {
                        List<string> respIds = new List<string>();

                        var doc = XDocument.Load(res.Xml);

                        var responses = doc.ChunkDocument();

                        for (int i = 0, j = 0; i < responses.Count; i++)
                        {
                            var xmlItem = responses[i];

                            string orderId = xmlItem.GetOrderIdFromDocument();

                            if (orderId != null)
                            {
                                bool hasError = res.EposServerStatus != 0;

                                if (res.IsPdf)
                                {
                                    var pdfBytes = xmlItem.ExtractPdfFromXmlResponse();

                                    await this.DeliverResponse(hasError, true, $"{orderId}{Easy.Domain.Common.Constants.FileExtension.DotPdf}", pdfBytes);
                                }

                                MemoryStream ms = new MemoryStream();

                                xmlItem.Save(ms);

                                ms.Seek(0, SeekOrigin.Begin);

                                string filename = this.GetFilename(hasError, orderId, i + j++);

                                this.logger.LogDebug($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, InputFileName: 'None', {{OrderId}} {{FileName}} {{Xml}}", orderId, filename, doc.ToString().Length);

                                var bytes = ms.ToArray();

                                await this.DeliverResponse(hasError, false, orderId, bytes);
                            }

                            string respId = xmlItem.GetResponseIdFromDocument();

                            if (respId != null)
                            {
                                respIds.Add(respId);
                            }
                        }

                        if (respIds.Count > 0)
                        {
                            await eposClientService.AckResponses(respIds);
                        }
                    }
                }

                watch.Stop();

                int elapsedMs = (int)watch.ElapsedMilliseconds;

                int eposDelayMs = this.context.Settings.EposDelayCheckResponseSecs * 1000;

                if (elapsedMs < eposDelayMs)
                {
                    Thread.Sleep(eposDelayMs - elapsedMs);
                }
            }

            this.logger.LogWarning("Exit DoWork");
        }

        private string GetFilename(bool hasError, string orderId, int index)
        {
            var name = hasError ? $"{DateTime.Now.ToString(Constants.EposFileDate)}-{orderId}{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}" :
                index > 0 ? $"{DateTime.Now.ToString(Constants.EposFileDate)}-ResponseRequest.{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}.combined.{index}" :
                    $"{DateTime.Now.ToString(Constants.EposFileDate)}-ResponseRequest.{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}";

            // append epos cleint id to response.
            name = name.Replace(Easy.Domain.Common.Constants.FileExtension.DotXml, $".{this.EposContext.Client.Id}.{Light.Easy.Domain.Common.Constants.FileExtension.DotXml}");

            return name;
        }

        private async Task DeliverResponse(bool hasError, bool isPdf, string fileName, byte[] binary)
        {
            string base64String = Convert.ToBase64String(binary);

            EposBridgeResponse model = new EposBridgeResponse
            {
                Filename = fileName,
                Xml = isPdf ? base64String : Encoding.UTF8.GetString(binary),
                HasError = hasError,
                IsPdf = isPdf
            };

            try
            {
                var file = await this.context.FilterFileAsync(fileName);

                if (file != null)
                {
                    await this.context.ModifyFileAsync(model.Filename, (f) => { f.Status = (int)EEposFileStatus.Done; });
                }

                string url = file != null && file.Model.Callback != null ? file.Model.Callback.Url : this.context.Settings.CallbackUrl;

                using var client = new HttpClient();

                var contentRaw = new StringContent(JsonConvert.SerializeObject(model), Encoding.UTF8, "application/json");

                var response = await client.PostAsync(url, contentRaw);

                if (!response.IsSuccessStatusCode)
                {
                    this.logger.LogInformation($"Callback error on {url}: {response.StatusCode}");
                }
                else
                {
                    Console.WriteLine("Response received successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
        }
    }

    public class EposBridgeResponse
    {
        public string Xml { get; set; }

        public string Filename { get; set; }

        public bool IsPdf { get; set; }

        public bool HasError { get; set; }
    }
}