namespace Light.Easy.Brand.BusinessLogic
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Utils;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Newtonsoft.Json;
    using Newtonsoft.Json.Linq;
    using System;
    using System.Collections.Concurrent;
    using System.Collections.Generic;
    using System.IO;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Runtime.CompilerServices;
    using System.Text;
    using System.Threading.Tasks;
    using static Light.Easy.Domain.Common.Constants;

    /// <summary>
    /// Author: sm
    /// Will provide an unambiguously way to create request and responses which are bieng automatically logged.
    /// </summary>
    public class BrandApiService : IBrandApiService
    {
        private readonly IBus bus;
        private readonly ILogger<BrandApiService> logger;

        public BrandApiService(IBus bus, ILogger<BrandApiService> logger)
        {
            if (bus == null)
            {
                bus = Bus.Factory.CreateUsingRabbitMq(rmq =>
                {
                    rmq.Host("localhost", host =>
                    {
                        host.Username("guest");
                        host.Password("guest");
                    });
                });
            }

            this.logger = logger;

            this.bus = bus;
        }

        public async Task<ConcurrentBag<IApiResponse<D>>> RunParallelAsync<T, D>(List<IApiRequest> request)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            ConcurrentBag<IApiResponse<D>> resultCollection = new ConcurrentBag<IApiResponse<D>>();
            var options = new ParallelOptions { MaxDegreeOfParallelism = 5 };
            var t = await Task.Run(() =>
            {
                ParallelLoopResult result = Parallel.ForEach(request, options, item =>
                {
                    resultCollection.Add(this.Run<T, D>(item));
                });
                return resultCollection;
            });
            return t;
        }

        public async Task<IApiResponse<D>> RunAsync<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            var t = await Task.Run(() =>
            {
                return this.Run<T, D>(request);
            });

            return t;
        }

        public IApiResponse<D> Run<T, D>(IApiRequest request, Guid? kid = null)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            this.logger?.LogDebug($"Will call {request.Url}\r\n RequestId: {request.RequestId}");

            // 2023-10-01 sm add the model, since it may be changed during PrepareRequest
            var log = new LogWebRequest()
            {
                Request = request.Model == null ? null : JsonHelper.Serialize(request.Model, JsonHelper.LogReduced)
            };

            var netRequest = this.PrepareRequest(request);

            NetResult nr = null;

            if (ContainerContext.Current.Configuration.Mode == EMode.dev)
            {
                nr = this.Mock<T, D>(request);

                if (nr != null)
                {
                    nr.Request = netRequest;
                }
            }

            nr ??= NetHelper.Run(netRequest);

            this.logger?.LogInformation("net: " + netRequest.Url);

            var response = this.Process<T, D>(nr, request);

            // create dummy
            request.Operation ??= new OperationContext();

            log.KId = request.Operation.KId;
            log.Url = nr.Request.Url;
            log.OperationId = request.Operation.Id;
            log.ParentId = request.Operation.ParentId;
            log.Container = ContainerContext.Current.Configuration.AppKey;
            log.Username = request.Operation.Principal?.Identity.Name;
            log.ResponseHeaders = response.GetHeaders();
            log.RequestHeaders = request.GetHeaders();
            log.Response = nr.Raw; // we log here the raw response from the api
            log.Ended = DateTime.Now;
            log.HttpCode = (int)nr.StatusCode;
            log.Method = request.Method.ToString();

            if (response.Error != null && response.Error.Detail != null)
            {
                log.DetailCode = response.Error.Detail.Code;
            }

            if (netRequest.ContentType == HttpContentType.ApplicationXML)
            {
                // v.g. 20230920 kibana/ELS is not very happy when we have an xml string in json
                log.Request = XmlSerializerExtensions.RemoveXmlDeclaration(request.Model as string);
            }
            else if (request.Model is IArchiveLog)
            {
                log.Request = JsonConvert.SerializeObject(request.ModelReduced);
            }

            log.LogContext = new Easy.Domain.Common.Log.LogContextBase(Constants.LogEvents.BrandApi, ContainerContext.Current.Configuration.AppKey);

            this.bus.Publish(log.MeasureAndTruncateObject(), x =>
            {
                if (request.Operation.Principal != null)
                {
                    x.Headers.Set(Security.Token, EasyPrincipal.GetToken(request.Operation.Principal));
                }
            }).Wait();

            response.Result = nr;

            return response;
        }

        public async Task<HttpWebResponseWithBody> RunAsync(HttpWebRequest request, string serializedRequestBody, EasyPrincipal principal)
        {
            var sw = new StreamWriter(request.GetRequestStream());
            await sw.WriteAsync(serializedRequestBody);
            sw.Close();

            var res = (HttpWebResponse)await request.GetResponseAsync();
            using var sr = new StreamReader(res.GetResponseStream());
            var raw = await sr.ReadToEndAsync();
            sr.Close();

            var log = new LogWebRequest
            {
                Url = request.RequestUri.ToString(),
                Container = ContainerContext.Current.Configuration.AppKey,
                Username = principal.Username,
                ResponseHeaders = res.Headers.GetHeadersString(),
                RequestHeaders = request.Headers.GetHeadersString(),
                Request = serializedRequestBody,
                Response = raw, // we log here the raw response from the api
                Ended = DateTime.Now,
                HttpCode = (int)res.StatusCode,
                Method = request.Method.ToString()
            };

            this.bus.Publish(log.MeasureAndTruncateObject(), x =>
            {
                if (principal != null)
                {
                    x.Headers.Set(Security.Token, EasyPrincipal.GetToken(principal));
                }
            }).Wait();

            return new HttpWebResponseWithBody
            {
                Response = res,
                RawBody = raw,
            };
        }

        /// <summary>
        /// Will execute the <see cref="NetRequest"/> on the <see cref="HttpClient"/> and will publish a <see cref="LogWebRequest"/> to the consumer.
        /// </summary>
        /// <param name="request">Request <see cref="NetRequest"/>.</param>
        /// <param name="operation">Context if possible <see cref="OperationContext"/>.</param>
        /// <returns>Object of type <see cref="NetResult"/>.</returns>
        public async Task<NetResult> RunLogAsync(
            NetRequest request,
            OperationContext operation = null)
        {
            // 2023-10-01 sm add the model, since it may be changed during PrepareRequest
            var log = new LogWebRequest()
            {
                Request = request.Data == null ? null : JsonHelper.Serialize(request.Data, JsonHelper.LogReduced)
            };

            NetResult result = new NetResult()
            {
                Request = request
            };

            HttpResponseMessage response = null;

            try
            {
                operation ??= new OperationContext()
                {
                    Id = Guid.Empty
                };

                log.KId = operation.KId;
                log.Url = request.Url;
                log.OperationId = operation.Id;
                log.ParentId = operation.ParentId;
                log.Container = ContainerContext.Current.Configuration.AppKey;
                log.Username = operation.Principal?.Identity.Name;
                log.Method = request.Method.ToString();
                log.RequestHeaders = request.GetHeaders();

                var httpClient = new HttpClient();

                if (operation.Principal != null)
                {
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Security.Authorization, operation.Principal?.GetToken());
                }

                // append other headers aswell.
                if (request.Headers != null)
                {
                    foreach (var h in request.Headers)
                    {
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(h.Key, h.Value);
                    }
                }

                var content = request.HasContent ? new StringContent(JsonConvert.SerializeObject(request.Data, JsonHelper.RawIndented), Encoding.UTF8, request.ContentType) : null;

                if (request.Method == HttpMethod.Post)
                {
                    response = await httpClient.PostAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Put)
                {
                    response = await httpClient.PutAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Patch)
                {
                    response = await httpClient.PatchAsync(request.Url, content);
                }
                else if (request.Method == HttpMethod.Get)
                {
                    response = await httpClient.GetAsync(request.Url);
                }
                else
                {
                    throw new EasyException(ErrorCodes.App.NotImplemented);
                }

                response.EnsureSuccessStatusCode();

                log.Response = await response.Content.ReadAsStringAsync();

                result.StatusCode = response.StatusCode;

                log.HttpCode = (int)response.StatusCode;

                log.ResponseHeaders = this.GetResponseHeaders(response);

                result.Raw = log.Response;

                if (log.LogContext != null)
                {
                    this.logger.Information(JsonConvert.SerializeObject(result), log.LogContext);
                }
                else
                {
                    this.logger.LogInformation(JsonConvert.SerializeObject(result));
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, $"{this.GetCurrentMethod()} failed");

                string errorString = string.Empty; // $"{ex.ToDetailedString()}{Environment.NewLine}";

                if (response != null)
                {
                    errorString += $"{(int)response.StatusCode} {response.ReasonPhrase}{Environment.NewLine}";
                    string respContent = await response.Content?.ReadAsStringAsync();
                    errorString += $"{respContent}{Environment.NewLine}";

                    result.StatusCode = response.StatusCode;
                    result.Raw = respContent;
                }

                log.Response = errorString;
            }

            log.Ended = DateTime.Now;

            var s = JsonConvert.SerializeObject(log);
            this.logger.LogDebug(s);

            if (s.Length < Defaults.MaxMessageBusSize)
            {
                await this.bus.Publish<LogWebRequest>(log);
            }

            return result;
        }

        public NetResult RunLog(
        NetRequest request,
        OperationContext operation = null)
        {
            // 2023-10-01 sm add the model, since it may be changed during PrepareRequest
            var log = new LogWebRequest()
            {
                Request = request.Data == null ? null : JsonHelper.Serialize(request.Data, JsonHelper.LogReduced)
            };

            NetResult result = new NetResult()
            {
                Request = request
            };

            HttpResponseMessage response = null;

            try
            {
                operation ??= new OperationContext()
                {
                    Id = Guid.Empty
                };

                log.KId = operation.KId;
                log.Url = request.Url;
                log.OperationId = operation.Id;
                log.ParentId = operation.ParentId;
                log.Container = ContainerContext.Current.Configuration.AppKey;
                log.Username = operation.Principal?.Identity.Name;
                log.Method = request.Method.ToString();
                log.RequestHeaders = request.GetHeaders();

                var httpClient = new HttpClient();

                if (operation.Principal != null)
                {
                    httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Security.Authorization, operation.Principal?.GetToken());
                }

                // append other headers aswell.
                if (request.Headers != null)
                {
                    foreach (var h in request.Headers)
                    {
                        httpClient.DefaultRequestHeaders.TryAddWithoutValidation(h.Key, h.Value);
                    }
                }

                var content = request.HasContent ? new StringContent(JsonConvert.SerializeObject(request.Data, JsonHelper.RawIndented), Encoding.UTF8, request.ContentType) : null;

                if (request.Method == HttpMethod.Post)
                {
                    response = httpClient.PostAsync(request.Url, content).Result;
                }
                else if (request.Method == HttpMethod.Put)
                {
                    response = httpClient.PutAsync(request.Url, content).Result;
                }
                else if (request.Method == HttpMethod.Patch)
                {
                    response = httpClient.PatchAsync(request.Url, content).Result;
                }
                else if (request.Method == HttpMethod.Get)
                {
                    response = httpClient.GetAsync(request.Url).Result;
                }
                else
                {
                    throw new EasyException(ErrorCodes.App.NotImplemented);
                }

                response.EnsureSuccessStatusCode();

                log.Response = response.Content.ToString();

                result.StatusCode = response.StatusCode;

                log.HttpCode = (int)response.StatusCode;

                log.ResponseHeaders = this.GetResponseHeaders(response);

                result.Raw = log.Response;

                this.logger.LogDebug(JsonConvert.SerializeObject(result));
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, $"{this.GetCurrentMethod()} failed");

                string errorString = string.Empty; // $"{ex.ToDetailedString()}{Environment.NewLine}";

                if (response != null)
                {
                    errorString += $"{(int)response.StatusCode} {response.ReasonPhrase}{Environment.NewLine}";
                    string respContent = response.Content?.ToString();
                    errorString += $"{respContent}{Environment.NewLine}";

                    result.StatusCode = response.StatusCode;
                    result.Raw = respContent;
                }

                log.Response = errorString;
            }

            log.Ended = DateTime.Now;

            var s = JsonConvert.SerializeObject(log);

            this.logger.LogDebug(s);

            if (s.Length < Defaults.MaxMessageBusSize)
            {
                this.bus.Publish<LogWebRequest>(log);
            }

            return result;
        }

        private NetRequest PrepareRequest(IApiRequest request)
        {
            var brandApi = new EasyConnection();
            string url = string.Empty;

            if (!request.NoBrandRelatedRequest)
            {
                brandApi = ContainerContext.Current.Configuration
                   .Local.Interfaces.Where(x => x.Id == InterfaceKeys.ApiBrand).FirstOrDefault();

                if (brandApi == null)
                {
                    throw new EasyException(ErrorCodes.Internal.ContainerApiNotConfigured);
                }

                url = brandApi.Url;
            }

            if (request.IsLegacy)
            {
                url = url.Replace("api/brands/otelo", "magma/integration/api/mw-api/otelo-easy");
            }

            var nr = new NetRequest()
            {
                Url = NetPath.Combine(url, request.Url),
                Data = request is ILegacyRequest ? (request as ILegacyRequest).Data : request.Model,
                Method = request.Method,
                Headers = request.Headers,
                Credentials = string.IsNullOrEmpty(brandApi.Username) ? null : new NetCredentials()
                {
                    Username = brandApi.Username,
                    Password = brandApi.Password
                }
            };

            // 2023-10-01 sm some special serialization is specified so do it here with the proper settings
            if (request.SerializerSettings != null)
            {
                nr.Data = JsonHelper.Serialize(nr.Data, request.SerializerSettings);
            }

            if (request.NoBrandRelatedRequest)
            {
                nr.Url = request.Url;
            }

            if (request.Headers.ContainsKey(HttpHeaders.ContentType))
            {
                var value = request.Headers[HttpHeaders.ContentType];
                if (value == HttpContentType.ApplicationXML)
                {
                    nr.ContentType = value;
                }
            }

            this.logger.LogInformation("Request prepared successfuly.\n RequestId: {RequestId}", request.RequestId);
            return nr;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private T DeserializeFromJson<T>(string result)
        {
            if (string.IsNullOrWhiteSpace(result))
            {
                this.logger?.LogError("DeserializeFromJson<{Type}> failed: empty or null content.", typeof(T).Name);
                throw new InvalidOperationException("Empty or null JSON content cannot be deserialized.");
            }

            if (result.TrimStart().StartsWith("<"))
            {
                this.logger?.LogError("DeserializeFromJson<{Type}> failed: received HTML instead of JSON.\nContent:\n{Content}", typeof(T).Name, result);
                throw new InvalidOperationException("Expected JSON, but received HTML (possibly a 404 or error page).");
            }

            try
            {
                var deserialized = JsonConvert.DeserializeObject<T>(result);

                if (deserialized == null)
                {
                    this.logger?.LogWarning("DeserializeFromJson<{Type}> resulted in null object.\nRaw content:\n{Content}", typeof(T).Name, result);
                }

                return deserialized!;
            }
            catch (JsonException jsonEx)
            {
                this.logger?.LogError(jsonEx, "JsonException in DeserializeFromJson<{Type}>.\nRaw content:\n{Content}", typeof(T).Name, result);
                throw;
            }
            catch (Exception ex)
            {
                this.logger?.LogError(ex, "Unexpected error in DeserializeFromJson<{Type}>.\nRaw content:\n{Content}", typeof(T).Name, result);
                throw;
            }
        }

        private void LogApiError(ApiError apiError)
        {
            if (this.logger == null)
            {
                return;
            }

            string serialized;

            try
            {
                serialized = apiError.SerializeForLogging();
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex, "Failed to properly serialize an API error, will dump the raw error instead.");

                serialized = JsonConvert.SerializeObject(apiError, Formatting.Indented);
            }

            this.logger.LogError($"Request yielded an ApiError: {serialized}");
        }

        private ApiError DeserializeApiError(NetResult result)
            => this.DeserializeFromJson<ApiError>(result.Raw);

        private void ProcessApiError<T, D>(NetResult result, T response, ApiError deserializedApiError)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            try
            {
                try
                {
                    response.Error = deserializedApiError ?? this.DeserializeApiError(result);

                    response.Error.Inner = result.Request;
                }
                catch
                {
                    response.Error = new ApiError()
                    {
                        Detail = new ApiErrorDetail
                        {
                            Text = result.Raw,
                        },
                        Inner = result.Request,
                        Status = Convert.ToInt32(result.StatusCode),
                    };
                }

                if (response.Data == null)
                {
                    response.Data = new D();

                    Easy.Domain.Shared.Error.EasyException errorData = null;

                    if (response.Error.Detail == null && !string.IsNullOrEmpty(result.Raw))
                    {
                        errorData = new EasyException(ErrorCodes.Internal.ApiError, result.Raw);
                    }
                    else
                    {
                        errorData = new EasyException(ErrorCodes.Internal.ApiError, response.Error);
                    }

                    if (response.Data is IContainsError)
                    {
                        ((IContainsError)response.Data).AppendError(errorData);
                    }
                    else
                    {
                        var dyn = response.Data.ToDynamic();

                        dyn.Error = errorData;
                    }
                }
            }
            catch
            {
                // no need to further processing is being stored.
            }
        }

        private IApiResponse<D> Process<T, D>(NetResult result, IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            var response = new T();

            var isOkResponse = request.SuccessCodes.ToList().Contains((int)result.StatusCode);
            var isApiError = !isOkResponse;
            ApiError deserializedApiError = null;

            try
            {
                if (isOkResponse)
                {
                    var httpStatusCode = result.StatusCode;

                    // v.g. check if the second pdf check will not kill otelo
                    if (httpStatusCode != HttpStatusCode.NoContent && !(response is IApiSkipDirectTypeSer))
                    {
                        if (result.Response == null || (result.Response != null && result.Response.ContentType != HttpContentType.ApplicationPdfUTF))
                        {
                            response = this.DeserializeFromJson<T>(result.Raw);
                        }
                    }

                    response.Ok = true;
                    response.Result = result;

                    if (request is ILegacy && response is ILegacyResponse)
                    {
                        response.Data = new D();
                        (response as ILegacyResponse).Set(result.Raw);
                    }
                    else
                    {
                        if (response.Data == null)
                        {
                            // in some cases the response for a api is not the same and is being worked in ApplyAfter
                            try
                            {
                                if (typeof(IDynamicFieldResponse).IsAssignableFrom(typeof(T)))
                                {
                                    var jsonParsed = JObject.Parse(result.Raw);
                                    var actualData = jsonParsed.Properties().First().Value.ToString();
                                    response.Data = this.DeserializeFromJson<D>(actualData);
                                }
                                else
                                {
                                    // MS:06.06.2025 - See ValidateAddressResponse (Otelo) for reference (422).
                                    if (response is IHasCustomResponseProcessing ihcrp && ihcrp.CustomProcessors.ContainsKey(httpStatusCode))
                                    {
                                        ihcrp.CustomProcessors[httpStatusCode](request);
                                    }
                                    else
                                    {
                                        response.Data = this.DeserializeFromJson<D>(result.Raw);
                                    }
                                }
                            }

                            // MS: LDEV-2244: Sometimes, a code 422 for Otelo is an API Error, and sometimes it's an OK response
                            // A dirty fix for now, if we can't deserialize a supposed OK response, we'll try to deserialize an error instead.
                            catch (JsonSerializationException)
                            {
                                deserializedApiError = this.DeserializeApiError(result);
                                this.logger.LogInformation($"Not an OK response, it has the structure of an APIError: {result.StatusCode}");
                                isApiError = true;
                            }
                            catch (Exception ex)
                            {
                                System.Diagnostics.Trace.WriteLine(ex);
                                this.logger.LogError(ex, ex.Message);
                            }
                        }

                        if (response is IApiAfterApply)
                        {
                            ((IApiAfterApply)response).ApplyAfter(request);
                        }

                        if (response.Data != null && response.Data is IEasyCompatible)
                        {
                            ((IEasyCompatible)response.Data).Compatibility = request.Operation.Compatibility;
                        }
                    }
                }

                if (isApiError)
                {
                    response.Ok = false;
                    response.Result = null;
                    response.Data = null;

                    this.ProcessApiError<T, D>(result, response, deserializedApiError);
                }

                // Log the response error
                try
                {
                    var responseError = response.Error;

                    if (responseError != null)
                    {
                        this.LogApiError(responseError);
                    }
                }
                catch
                {
                    // No-op (If serialization/logging failed, there's nothing to do.)
                }
            }
            catch (Exception ex)
            {
                var requestStr = request != null
                                ? JsonHelper.Serialize(request.Model, JsonHelper.LogReduced)
                                : "NULL";

                this.logger.LogError(
                                        ex,
                                        $"Exception occured when trying to process response\r\nRequest:{requestStr}\r\nResult:\r\n {result?.Raw}");
            }

            response.Headers = result.Headers;

            return response;
        }

        private NetResult Mock<T, D>(IApiRequest request)
            where T : IApiResponse<D>, new()
            where D : class, new()
        {
            try
            {
                string name = $"./data/{Constants.Strings.Mock}.{ContainerContext.Current.Configuration.AppKey}.{request.GetType().Name}.json";

                string s = System.IO.File.ReadAllText(name);

                var mo = this.DeserializeFromJson<MockObject>(s);

                var nr = new NetResult()
                {
                    StatusCode = (System.Net.HttpStatusCode)mo.Status,
                    Raw = JsonConvert.SerializeObject(mo.Data)
                };

                return nr;
            }
            catch
            {
            }

            return null;
        }

        private string GetResponseHeaders(HttpResponseMessage response)
        {
            List<string> res = new List<string>();

            if (response.Headers != null)
            {
                foreach (var h in response.Headers)
                {
                    if (h.Value != null)
                    {
                        res.Add($"{h.Key}={string.Join(Defaults.DefaultValueSeparator, h.Value)}");
                    }
                }
            }

            return string.Join(Defaults.DefaultListSeparator, res);
        }
    }
}