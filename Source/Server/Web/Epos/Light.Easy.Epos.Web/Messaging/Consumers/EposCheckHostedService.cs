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
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Abstractions;
    using Light.Easy.Epos.BusinessLogic.Xml.Extensions;
    using Light.Easy.Epos.Domain;
    using Light.Easy.Epos.Domain.Configuration;
    using Light.Easy.Epos.Domain.Messaging;
    using Light.Easy.Essentials.Epos.Domain.Shared;
    using MassTransit;
    using Medallion.Threading.Redis;
    using Microsoft.Extensions.DependencyInjection;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using StackExchange.Redis.Extensions.Core.Abstractions;
    using static Light.Easy.Epos.Web.Messaging.Consumers.EposOutputConsumer;

    public class EposCheckHostedService : IHostedService
    {
        private const int MaxRetryCounter = 2;
        private const int RetryTimeoutSecs = 2;

        private readonly ILogger logger;
        private readonly IServiceProvider services;
        private readonly IOptionsMonitor<EposSettings> options;
        private readonly IBus bus;
        private readonly EposSettings settings;

        private bool lastIsMaster = false;

        public EposCheckHostedService(
            ILogger<EposCheckHostedService> logger,
            IServiceProvider services,
            IOptionsMonitor<EposSettings> options,
            IBus bus,
            IOptionsMonitor<EposSettings> settings)
        {
            this.logger = logger;
            this.services = services;
            this.options = options;
            this.bus = bus;
            this.lastIsMaster = this.options.CurrentValue.IsMasterNode;
            this.settings = settings.CurrentValue; 

            options.OnChange((vals) =>
            {
                this.logger.LogWarning("Settings changed");
                bool temp = this.lastIsMaster;
                this.lastIsMaster = vals.IsMasterNode;
                if (!temp && vals.IsMasterNode)
                {
                    this.DoWork();
                }
            });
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
            this.logger.LogInformation($"DoWork called with: {this.options.CurrentValue.EposDelayCheckResponseSecs} interval; IP: {this.options.CurrentValue.ClientIp} MAC: {this.options.CurrentValue.ClientMacAddress}");
            var watch = new System.Diagnostics.Stopwatch();
            int currentRetry = 0;
            while (this.options.CurrentValue.IsMasterNode)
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

                            await Task.Delay(Light.Easy.Epos.Domain.Constants.EposDelay);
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

                                    // inject the pdf into the saga.
                                    //await this.bus.Publish(new EposResponseItem
                                    //{
                                    //    TaskId = orderId,
                                    //    Content = new EposCacheItem.EposContent()
                                    //    {
                                    //        IsPdf = res.IsPdf,
                                    //        HasError = hasError,
                                    //        Model = pdfBytes,
                                    //        Filename = $"{orderId}.pdf"
                                    //    }
                                    //});

                                    await MakeRequestToParser(hasError, res.IsPdf, $"{orderId}.pdf", pdfBytes);
                                }

                                MemoryStream ms = new MemoryStream();

                                xmlItem.Save(ms);

                                ms.Seek(0, SeekOrigin.Begin);

                                string filename = this.GetFilename(hasError, orderId, i + j++);

                                this.logger.LogDebug($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, InputFileName: 'None', {{OrderId}} {{FileName}} {{Xml}}", orderId, filename, doc.ToString().Length);

                                var bytes = ms.ToArray();

                                //await this.bus.Publish(new EposResponseItem
                                //{
                                //    TaskId = orderId,
                                //    Content = new EposCacheItem.EposContent()
                                //    {
                                //        IsPdf = res.IsPdf,
                                //        HasError = hasError,
                                //        Model = bytes,
                                //        Filename = filename
                                //    }
                                //});

                                await MakeRequestToParser(hasError, res.IsPdf, $"{orderId}.pdf", bytes);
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

                int eposDelayMs = this.options.CurrentValue.EposDelayCheckResponseSecs * 1000;

                if (elapsedMs < eposDelayMs)
                {
                    Thread.Sleep(eposDelayMs - elapsedMs);
                }
            }

            this.logger.LogWarning("Exit DoWork");
        }

        private string GetFilename(bool hasError, string orderId, int index)
        {
            return hasError ? $"{DateTime.Now}:{Constants.EposFileDate}-{orderId}.xml" : $"{DateTime.Now}:{Constants.EposFileDate}-ResponseRequest.xml.combined.{index}";
        }

        private async Task DoWorkKyci()
        {
            this.logger.LogInformation($"DoWork called with: {this.options.CurrentValue.EposDelayCheckResponseSecs} interval; IP: {this.options.CurrentValue.ClientIp} MAC: {this.options.CurrentValue.ClientMacAddress}");
            var watch = new System.Diagnostics.Stopwatch();
            int currentRetry = 0;
            while (this.options.CurrentValue.IsMasterNode)
            {
                watch.Restart();
                this.logger.LogDebug($"Make check to epos");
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
                            await Task.Delay(2_000); // to complete the logging
                        }
                    }
                    catch (Exception ex)
                    {
                        this.logger.LogWarning("Failed to check for epos response: {Exception}", ex);
                        await Task.Delay(2_000); // to complete the logging
                    }

                    if (res != null && res.Xml != null && res.Xml.Length > 300)
                    {
                        List<string> respIds = new List<string>();

                        var doc = XDocument.Load(res.Xml);
                        var responses = doc.ChunkDocument();

                        int j = 0;
                        for (int i = 0; i < responses.Count; i++)
                        {
                            var resp = responses[i];
                            string orderId = resp.GetOrderIdFromDocument();

                            if (orderId != null)
                            {
                                ICache cache = scope.ServiceProvider.GetRequiredService<ICache>();

                                // try extract creation date of input file
                                DateTime? inputCreatedDate = await cache.GetAndRemoveObjectAsync<DateTime?>($"{orderId}_Created");
                                string requestor = await cache.GetAndRemoveObjectAsync<string>($"{orderId}_Requestor");
                                bool hasError = res.EposServerStatus != 0;
                                if (res.IsPdf)
                                {
                                    var pdfBytes = resp.ExtractPdfFromXmlResponse();
                                    await this.bus.Publish<IBlobFileUploadRequest>(new
                                    {
                                        ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposDones,
                                        BlobName = $"docs/{orderId}.pdf",
                                        ContentType = "application/pdf",
                                        Data = pdfBytes,
                                    });
                                }

                                MemoryStream ms = new MemoryStream();
                                resp.Save(ms);
                                ms.Seek(0, SeekOrigin.Begin);

                                IRedisDatabase cacheInternalDb = scope.ServiceProvider.GetRequiredService<IRedisDatabase>();

                                RedisDistributedLockHandle distributedLockHandle = null;
                                string fileName;

                                do
                                {
                                    DateTime now = DateTime.Now;

                                    if (hasError)
                                    {
                                        fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-{orderId}.xml";
                                    }
                                    else
                                    {
                                        fileName = $"{now:yyyy-MM-dd-hh-mm-ss}-ResponseRequest.xml.combined.{i + j++}";
                                    }

                                    var myDistributedLock = new RedisDistributedLock(fileName, cacheInternalDb.Database);
                                    distributedLockHandle = await myDistributedLock.TryAcquireAsync();
                                }
                                while (distributedLockHandle == null);

                                this.logger.LogDebug($"Response from epos: IsPdf: {res.IsPdf}, HasError: {hasError}, InputFileName: 'None', {{OrderId}} {{FileName}} {{Xml}}", orderId, fileName, doc.ToString());

                                var bytes = ms.ToArray();

                                await this.bus.Publish<IEposOutputMessage>(new
                                {
                                    res.IsPdf,
                                    Requestor = requestor,
                                    HasError = hasError,
                                    OrderId = orderId,
                                    FileName = fileName,
                                    Xml = bytes,
                                    OutputRecieved = DateTime.Now,
                                    InputCreated = inputCreatedDate,
                                });

                                //// save to blob based on if is pdf or if it has error or just its output file etc
                                // await this.bus.Publish<IBlobFileUploadRequest>(new
                                // {
                                //    ContainerName = hasError ? Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposError : Core.Storage.Azure.Domain.Constants.BlobContainerNames.EposOutput,
                                //    BlobName = fileName,
                                //    ContentType = "application/xml",
                                //    Data = bytes
                                // });
                            }

                            string respId = resp.GetResponseIdFromDocument();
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
                int eposDelayMs = this.options.CurrentValue.EposDelayCheckResponseSecs * 1000;

                if (elapsedMs < eposDelayMs)
                {
                    Thread.Sleep(eposDelayMs - elapsedMs);
                }
            }

            this.logger.LogWarning("Exit DoWork");
        }

        private async Task MakeRequestToParser(bool hasError, bool isPdf, string fileName, byte[] xml,string rawPDF = null)
        {
            string xmlString = Encoding.UTF8.GetString(xml);
            bool isPDF = xmlString.Contains("%PDF");
            string base64String = Convert.ToBase64String(xml);

            EposBridgeResponse eposBridgeResponse = new EposBridgeResponse
            {
                fileName = isPDF ? fileName : fileName.Replace(".pdf", ".xml"),
                xml = isPDF ? base64String : xmlString,
                hasError = hasError,
                isPdf = isPDF,
            };

            try
            {
                using var client = new HttpClient();
                var contentRaw = new StringContent(JsonConvert.SerializeObject(eposBridgeResponse), Encoding.UTF8, "application/json");
                var response = await client.PostAsync(this.settings.ParserPath, contentRaw);

                if (!response.IsSuccessStatusCode)
                {
                    Console.WriteLine($"Error: {response.StatusCode}");
                }
                else
                {
                    //string responseBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine("Response received successfully!");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Exception caught: {ex.Message}");
            }
        }
    }
}