using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Ds.Api")]

namespace Light.Easy.Ds.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Text;
    using System.Threading.Tasks;
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Brand.BusinessLogic;
    using Light.Easy.Cache.BusinessLogic;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Attributes;
    using Light.Easy.Domain.Common.Configuration;
    using Light.Easy.Domain.Common.Context;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Ds.Domain.Settings;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    internal class SignerService : ISignerService, IDisposable
    {
        private readonly DsSettings options;
        private readonly HttpClient httpClient;
        private readonly IBus bus;
        private readonly IBrandApiService apiService;
        private readonly IEasyHelperService easyService;
        private readonly ICache cache;
        private readonly EasyContainer gate;
        private readonly GlobalEpmCache epmCache;
        private readonly ILogger<SignerService> logger;

        public SignerService(
            IOptions<DsSettings> options,
            IBus bus,
            ICache cache,
            ILogger<SignerService> logger,
            IEasyHelperService easyService,
            IBrandApiService apiService)
        {
            this.logger = logger;

            this.options = options.Value;

            this.bus = bus;

            this.easyService = easyService;

            this.apiService = apiService;

            this.cache = cache;

            this.httpClient = new HttpClient();

            this.epmCache = new GlobalEpmCache(this.cache);

            this.gate = ContainerContext.Current.GetContainer(Light.Easy.Domain.Common.Constants.Containers.Gateway);

            this.logger.LogInformation("Options: " + JsonConvert.SerializeObject(this.options));

            if (this.gate == null)
            {
                throw new EasyException(ErrorCodes.Internal.ContainerApiNotConfigured);
            }

            this.apiService = apiService;
        }

        public async Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest)
        {
            var pdfs = JsonConvert.DeserializeObject<List<DocumentDTO>>(await signStartRequest.FileCollection.Value);

            var modelToSend = new
            {
                Ref = signStartRequest.OrderId,
                Product = 19, // was 0
                Add = 132, // if 4194304 -> not working
                Email = signStartRequest.Email,
                getDeepLink = true,

                // Mobile = "+491711234567",
                // RedirectURL = new
                // {
                //     Success = "https://enajrpzow231.x.pipedream.net/redirect/Success?&orderId=[OrderId]&ref=[Ref]",
                //     Abort = "https://enajrpzow231.x.pipedream.net/redirect/Abort?&orderId=[OrderId]&ref=[Ref]"
                // },
                WebhookURL = new
                {
                    // AfterVideo = "https://enajrpzow231.x.pipedream.net/callback/AfterVideo?orderId=[OrderId]&ref=[Ref]",
                    OnFinal = this.options.OnFinalUrl, // "https://enajrpzow231.x.pipedream.net/callback/OnFinal?orderId=[OrderId]&ref=[Ref]"

                    // OnError = "https://enajrpzow231.x.pipedream.net/callback/OnError?orderId=[OrderId]&ref=[Ref]",
                    // OnVideoError = "https://enajrpzow231.x.pipedream.net/callback/OnVideoError?orderId=[OrderId]&ref=[Ref]",
                    // OnStatusChange = "https://enajrpzow231.x.pipedream.net/callback/OnStatusChange?orderId=[OrderId]&ref=[Ref]"
                },
                IdentData = new
                {
                    Gender = signStartRequest.Gender,
                    Firstname = signStartRequest.Firstname,
                    Surname = signStartRequest.Surname,
                    CollectedBy = $"{signStartRequest.Username}{signStartRequest.Firstname}{signStartRequest.Surname}" // Collected by is the name of the dealer (VOID (Username) First Name Lastname).
                },
                eSignPDF = this.ApplyStamping(signStartRequest, pdfs)
            };

            foreach (var f in modelToSend.eSignPDF)
            {
                this.logger.LogDebug($"Stamping {f.Filename}:" + JsonConvert.SerializeObject(f.Stamping, Easy.Domain.Common.Extensions.JsonHelper.RawIndented));
            }

            NetResult response = null;

            try
            {
                response = await this.apiService.RunLogAsync(new NetRequest()
                {
                    Url = $"{this.options.ExternalSignerUrl}/putOrder",
                    Data = modelToSend,
                    ContentType = Constants.HttpContentType.ApplicationJson,
                    Method = HttpMethod.Put,
                    Headers = new Dictionary<string, string>()
                    {
                        { Constants.Security.Authorization, this.options.AuthAttribute }
                    }
                });

                if (response.EnsureSuccessStatusThrowable())
                {
                    var responseJson = JsonConvert.DeserializeObject<Domain.Dtos.IdNow.SignStartResponse>(response.Raw);

                    // add an entry for the logging.
                    await this.easyService.PublishOrderHistory(new OrderHistoryDTO()
                    {
                        Type = EOrderHistoryType.DigitalSignInitiated,
                        OrderId = Guid.Parse(signStartRequest.OrderId),
                        Text = Messages.Main.Initiated,
                        Details = JsonObject.ToString(responseJson)
                    });

                    return new SignStartResponse() { ExternalOrderId = responseJson.OrderID };
                }
                else
                {
                    this.logger.LogError(JsonConvert.SerializeObject(response));

                    throw new Exception(response.Raw);
                }
            }
            catch (Exception ex)
            {
                throw new EasyException(Constants.ErrorCodes.PdfSigner.InitialCallToRegisterPdfForSigningFailed, ex.ToDetailedString());
            }
        }

        /// <summary>
        /// Prepares the pdf + stmaping for all files included in the request.
        /// </summary>
        /// <param name="signStartRequest">Initiator of the process <see cref="SignStartRequestMessage"/>.</param>
        /// <param name="pdfs">Delivered base64 files with type <see cref="DocumentDTO"/>.</param>
        /// <returns>An enumareable with the data needed.</returns>
        private SignPdf[] ApplyStamping(
            SignStartRequestMessage signStartRequest,
            List<DocumentDTO> pdfs)
        {
            var res = new List<SignPdf>();

            foreach (var f in pdfs)
            {
                var pdf = new SignPdf()
                {
                    Filename = f.Name,
                    Data = f.Content
                };

                if (signStartRequest.Brand == BrandKeys.Dsl)
                {
                    pdf.Stamping = ((IEnumerable<string>)signStartRequest.GetTags(f)).Select(x => new { Tag = x }).ToArray();
                }
                else
                {
                    pdf.Stamping = signStartRequest.GetTags(f);
                }

                res.Add(pdf);
            }

            return res.ToArray();
        }

        /// <summary>
        /// Will downolad all necesserry files, assign them to the order and deliver them.
        /// </summary>
        /// <param name="idnowOrderId">Unique idnow orderid.</param>
        /// <param name="externalOrderId">The Id of the order being signed.</param>
        /// <returns> On success IEnumerable of <see cref="Document"/> otherwise exception.</returns>
        public async Task<IEnumerable<Document>> Process(string idnowOrderId, string externalOrderId)
        {
            this.logger.LogInformation($"Start processing {idnowOrderId} {externalOrderId}");

            var res = await this.Download(idnowOrderId, externalOrderId);

            foreach (var file in res)
            {
                this.logger.LogDebug($"Upload {idnowOrderId} {file.Name}");

                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name,
                    ContentType = file.ContentType,
                    Data = Convert.FromBase64String(file.Content),
                    Tags = new Dictionary<string, string>()
                    {
                        { Core.Storage.Azure.Domain.Constants.BlobTags.Name, externalOrderId },
                        { Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                    }
                });

                Response<IBlobFileUploadResponse<string>> response = await request.GetResponse<IBlobFileUploadResponse<string>>();
            }

            var docs = res.Select(x => new DocumentDTO()
            {
                Name = x.Name,
                Type = x.Type,
                Content = x.Content,
                ContentType = x.ContentType,
            }).ToList();

            var orderRes = this.easyService.AddDocumentsToOrderSysAsync(Guid.Parse(externalOrderId), docs);

            return res;
        }

        public async Task<Archive> GetArchive(string externalOrderId)
        {
            var order = await this.easyService.GetOrder(Guid.Parse(externalOrderId));

            if (!order.Ok)
            {
                if (order.Error != null)
                {
                    throw new EasyException(ErrorCodes.Container.Ds.LoadOrderFailed, order.Error);
                }
            }

            if (string.IsNullOrEmpty(order.Data.Creator))
            {
                throw new EasyException(ErrorCodes.Container.Ds.MissingCreator);
            }

            var docs = order.Data.GetActual()
                .Where(x => x.Type == EDocumentType.IdCardFront || x.Type == EDocumentType.IdCardBack || x.Type == Easy.Domain.Common.Enums.EDocumentType.IdCardResidence || x.Type == EDocumentType.IdSignedContract)
                .ToList();

            await this.Load(docs);

            Archive result = new Archive(order.Data);

            result.AddFile(new ArchiveFile()
            {
                IsHeader = true.ToString().ToLower(),
                FileName = "HeaderFile.xml",
                BinaryData = this.GetHeader(result, order.Data, docs).ToString()
            });

            foreach (var d in docs)
            {
                if (!this.CanAddFile(d))
                {
                    continue;
                }

                result.AddFile(new ArchiveFile()
                {
                    IsHeader = false.ToString().ToLower(),
                    FileName = d.Name,
                    BinaryData = d.Content
                });
            }

            return result;
        }

        public void Dispose() => this.httpClient.Dispose();

        public async Task<object> Archive(string externalOrderId)
        {
            var model = await this.GetArchive(externalOrderId);

            var archive = this.apiService.Run<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
            {
                Url = this.options.ArchiveUrl,
                Method = HttpMethod.Post,
                NoBrandRelatedRequest = true,
                SerializerSettings = JsonHelper.DefaultPreserveJsonProps,
                Model = model,
                Headers = new Dictionary<string, string>()
                {
                    { Constants.HttpHeaders.UserAgent, Constants.General.EasyPortal },
                    { Constants.HttpHeaders.ContentType, Constants.HttpContentType.ApplicationJson }
                }
            });

            if (archive.Ok)
            {
                //await this.easyService.PublishOrderHistory(new OrderHistoryDTO()
                //{
                //    Type = EOrderHistoryType.DigitalSignConfirmed,
                //    OrderId = Guid.Parse(externalOrderId),
                //    Text = Messages.Main.Confirmed,
                //    Details = JsonObject.ToString(archive)
                //});

                this.apiService.Run<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
                {
                    Url = NetPath.Combine(this.gate.Url, "booking/order/history/"),
                    Method = HttpMethod.Put,
                    NoBrandRelatedRequest = true,
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
                    Model = new OperationContext()
                    {
                        Id = Guid.NewGuid(),
                        Model = new OrderHistoryDTO()
                        {
                            OrderId = Guid.Parse(externalOrderId),
                            Type = EOrderHistoryType.DigitalSignConfirmed,
                            Changed = DateTime.Now,
                            Text = JsonObject.ToString(model.GetProperties())
                        }
                    }
                });

                this.apiService.Run<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest()
                {
                    Url = NetPath.Combine(this.gate.Url, "booking/order/history/"),
                    Method = HttpMethod.Put,
                    NoBrandRelatedRequest = true,
                    Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
                    Model = new OperationContext()
                    {
                        Id = Guid.NewGuid(),
                        Model = new OrderHistoryDTO()
                        {
                            OrderId = Guid.Parse(externalOrderId),
                            Type = EOrderHistoryType.DigitalSignConfirmed,
                            Changed = DateTime.Now,
                            Text = JsonObject.ToString(model.GetProperties())
                        }
                    }
                });
            }

            return archive;
        }

        private ConfirmHeader GetHeader(
            Archive archive,
            OrderDTO order,
            List<DocumentDTO> documents)
        {
            var ch = new ConfirmHeader();

            ch.Session = new ConfirmSession()
            {
                SessionId = archive.SessionId,
                SessionDate = archive.Timestamp.ToString(Defaults.ParesSessionDate),
                Params = new List<ConfirmSessionParam>()
                {
                    new ConfirmSessionParam()
                    {
                        Key = EConfirmParamKey.ORDER_ID.ToString(),
                        Value = this.GetOrderId(order.Created, order.Creator)
                    },
                },
                Documents = new List<ConfirmSessionDocument>()
            };

            // EPS-1019.
            if (order.BrandId == BrandKeys.Vodafone
                || order.BrandId == BrandKeys.Dsl
                || order.BrandId == BrandKeys.Cable
                || order.BrandId == BrandKeys.Cable2
                || order.BrandId == BrandKeys.Unity)
            {
                if (!string.IsNullOrEmpty(order.ContractSummaryId))
                {
                    ch.Session.Params.Add(new ConfirmSessionParam()
                    {
                        Key = EConfirmParamKey.CONTRACT_SUMMARY_ID.ToString(),
                        Value = order.ContractSummaryId
                    });
                }
            }

            if (order.BrandId == BrandKeys.Vodafone)
            {
                // 2023-10-20 sm check with remotecustomerid
                if (order.Contract == null || string.IsNullOrEmpty(order.Contract.RemoteCustomerId))
                {
                    throw new EasyException(ErrorCodes.Container.Ds.MissingCustomer);
                }

                ch.Session.Params.Add(new ConfirmSessionParam() { Key = EConfirmParamKey.BAN.ToString(), Value = order.Contract.RemoteCustomerId});

                foreach (var c in order.Config)
                {
                    if (string.IsNullOrEmpty(c.Msisdn))
                    {
                        continue;
                    }

                    var mo = MobileNumber.Parse(c.Msisdn);

                    ch.Session.Params.Add(new ConfirmSessionParam() { Key = EConfirmParamKey.NDC_MSISDN.ToString(), Value = $"{mo.NDC}_{mo.MSISDN}" });
                }
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                if (order.Contract == null || string.IsNullOrEmpty(order.Contract.ContractId))
                {
                    throw new EasyException(ErrorCodes.Container.Ds.MissingContract);
                }

                ch.Session.Params.Add(new ConfirmSessionParam() { Key = EConfirmParamKey.ARCNUMBER.ToString(), Value = order.Contract.ContractId });
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Ds.BrandNotImplemented);
            }

            foreach (var d in documents)
            {
                var dd = new ConfirmSessionDocument()
                {
                    PageNames = new List<string>()
                    {
                        d.Name
                    }
                };

                if (d.Type == Easy.Domain.Common.Enums.EDocumentType.IdCardFront || d.Type == Easy.Domain.Common.Enums.EDocumentType.IdCardBack || d.Type == Easy.Domain.Common.Enums.EDocumentType.IdCardResidence)
                {
                    dd.Identifier = EConfirmDocumentIdentifier.LEGI_SCAN.ToString();
                    dd.Status = EConfirmDocumentStatus.NO_SIGNATURES.ToString();
                }
                else
                {
                    dd.Status = EConfirmDocumentStatus.EASYPORTAL_PAD_SIGNED.ToString();

                    this.SetHeaderIdentifier(dd, order).Wait();
                }

                ch.Session.Documents.Add(dd);
            }

            return ch;
        }

        private string GetOrderId(DateTime date, string username) => $"{date.ToString(Defaults.EposOrderDate)}{username.Replace("-", string.Empty)}";

        /// <summary>
        /// Fallback function to handle direct uploads and not a bus push.
        /// </summary>
        /// <param name="file"><see cref="Document"/>.</param>
        /// <exception cref="EasyException"><see cref="EasyException"/>.</exception>
        private void UploadFile(string externalOrderId, Document file)
        {
            var response = NetHelper.Run(new NetRequest()
            {
                Url = NetPath.Combine(ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Constants.Containers.Storage).First().Url, "document/upload"),
                Method = HttpMethod.Post,
                Data = new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name,
                    ContentType = file.ContentType,
                    Data = Convert.FromBase64String(file.Content),
                    Tags = new Dictionary<string, string>()
                    {
                        { Core.Storage.Azure.Domain.Constants.BlobTags.Name, externalOrderId },
                        { Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                    }
                },
                Headers = new Dictionary<string, string>()
                {
                    { Security.Authorization, EasyPrincipal.GetSystem().GetToken() }
                }
            });

            if (response.StatusCode != System.Net.HttpStatusCode.OK)
            {
                throw new EasyException(response.StatusCode, ErrorCodes.Container.Ds.UploadFailed, $"failed {file.Name}");
            }

        }

        private async Task<ECreditDebitType> GetDebitType(OrderDTO order)
        {
            var brand = (await this.epmCache.GetBrands<BrandEPM>()).FirstOrDefault(x => x.Id == order.BrandId);

            if (brand != null)
            {
                var product = brand.Products.FirstOrDefault(x => x.Id == order.Selection.Children[0].Id);
                if (product != null)
                {
                    return product.CreditDebitType;
                }
            }

            return ECreditDebitType.undefined;
        }

        private async Task SetHeaderIdentifier(ConfirmSessionDocument dd, OrderDTO order)
        {
            var cr = await this.GetDebitType(order);

            if (order.BrandId == BrandKeys.Vodafone)
            {
                switch (order.ActivationType)
                {
                    case Easy.Domain.Common.Enums.EActivationType.bookService:
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_CUSTOMER_DATA.ToString();

                        break;
                    case Easy.Domain.Common.Enums.EActivationType.actDefault:
                        if (cr == ECreditDebitType.prepaid)
                            dd.Identifier = EConfirmDocumentIdentifier.EPOS_CALLYA_REG.ToString();
                        else
                            dd.Identifier = EConfirmDocumentIdentifier.EPOS_ACTIVATION.ToString();

                        break;
                    case Easy.Domain.Common.Enums.EActivationType.portDefault:
                    case Easy.Domain.Common.Enums.EActivationType.belatedPorting:
                        if (cr == ECreditDebitType.prepaid)
                            dd.Identifier = EConfirmDocumentIdentifier.EPOS_CALLYA_PORTING.ToString();
                        else
                            dd.Identifier = EConfirmDocumentIdentifier.EPOS_PORTING.ToString();

                        break;
                    case Easy.Domain.Common.Enums.EActivationType.creditDebitChange:
                    case Easy.Domain.Common.Enums.EActivationType.partnerCardPortation:
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_DC_TRANSITION.ToString();

                        break;
                    case Easy.Domain.Common.Enums.EActivationType.updateContract:
                    case Easy.Domain.Common.Enums.EActivationType.vvlMitVfHardware:
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_PROLONGATION.ToString();

                        break;
                }
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                switch (order.ActivationType)
                {
                    case Easy.Domain.Common.Enums.EActivationType.actDefault:
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_FN_ACTIVATION.ToString();

                        break;
                    case Easy.Domain.Common.Enums.EActivationType.portDefault:
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_FN_TRANSITION.ToString();

                        break;
                }
            }
        }

        /// <summary>
        /// Will check the type (IdNow) of the file being added.
        /// </summary>
        /// <param name="document">The Document object being added <see cref="DocumentDTO"/>.</param>
        /// <returns>True if one of IDNOW types.</returns>
        private bool CanAddFile(DocumentDTO document)
        {
            switch (document.Type)
            {
                case Easy.Domain.Common.Enums.EDocumentType.IdCardFront:
                case Easy.Domain.Common.Enums.EDocumentType.IdCardBack:
                case Easy.Domain.Common.Enums.EDocumentType.IdCardResidence:
                case Easy.Domain.Common.Enums.EDocumentType.IdSignedContract:
                    return true;
                default:
                    return false;
            }
        }

        private async Task Load(List<DocumentDTO> documents)
        {
            foreach (var file in documents)
            {
                var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name
                });

                var response = await request.GetResponse<IBlobFileDownloadResponse>();

                file.Content = Convert.ToBase64String(await response.Message.Data.Value);
            }
        }

        private async Task<IEnumerable<Document>> Download(string idnowOrderId, string externalOrderId)
        {
            List<Document> result = new List<Document>();

            result.Add(await this.DownloadSignedBase64Pdf(idnowOrderId));

            result.AddRange(await this.DownloadImagesBase64(idnowOrderId));

            // append the order in front of the name to avoid mutliple files with the same name.
            // the contract file already contains the orderid.
            result
                .ToList()
                .ForEach(x => x.Name = x.Name.StartsWith(externalOrderId) ? x.Name : $"{externalOrderId}-{x.Name}");

            return result;
        }

        private async Task<Document> DownloadSignedBase64Pdf(string externalOrderId)
        {
            if (!this.httpClient.DefaultRequestHeaders.Contains(Constants.Security.Authorization))
            {
                this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Security.Authorization, this.options.AuthAttribute);
            }

            this.logger.LogInformation($"DownloadSignedBase64Pdf {externalOrderId}");

            HttpResponseMessage response = await this.httpClient.GetAsync($"{this.options.ExternalSignerUrl}/getESignPDF/{externalOrderId}");

            if (response.IsSuccessStatusCode)
            {
                string jsonResponseStr = await response.Content.ReadAsStringAsync();

                var responseJson = JsonConvert.DeserializeObject<Domain.Dtos.IdNow.DownloadSignedPdfResponse>(jsonResponseStr);

                if (responseJson.PDFs != null && responseJson.PDFs.Length > 0)
                {
                    this.logger.LogInformation($"DownloadSignedBase64Pdf {responseJson.PDFs[0].Filename} {responseJson.PDFs[0].Base64Data.Length}");

                    return new Document()
                    {
                        ContentType = Constants.HttpContentType.ApplicationPdf,
                        Type = Easy.Domain.Common.Enums.EDocumentType.IdSignedContract,
                        Name = responseJson.PDFs[0].Filename,
                        Content = responseJson.PDFs[0].Base64Data
                    };
                }
                else
                {
                    throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
                }
            }
            else
            {
                throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
            }
        }

        private async Task<IEnumerable<Document>> DownloadImagesBase64(string externalOrderId)
        {
            if (!this.httpClient.DefaultRequestHeaders.Contains(Constants.Security.Authorization))
            {
                this.httpClient.DefaultRequestHeaders.TryAddWithoutValidation(Constants.Security.Authorization, this.options.AuthAttribute);
            }

            this.logger.LogInformation($"DownloadImagesBase64 {externalOrderId}");

            HttpResponseMessage response = await this.httpClient.GetAsync($"{this.options.ExternalSignerUrl}/getImages/{externalOrderId}");

            if (response.IsSuccessStatusCode)
            {
                string jsonResponseStr = await response.Content.ReadAsStringAsync();

                var responseJson = JsonConvert.DeserializeObject<DownloadImagesResponse>(jsonResponseStr);

                if (responseJson.Images != null)
                {
                    foreach (var i in responseJson.Images)
                    {
                        this.logger.LogInformation($"DownloadImagesBase64 {i.Filename} {i.Image.Length}");
                    }

                    return responseJson
                        .Images.Select(x => x.ToDocument())
                        .ToList();
                }
                else
                {
                    throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallImageForSigningFailed);
                }
            }
            else
            {
                throw new EasyException(Constants.ErrorCodes.PdfSigner.DownloadCallImageForSigningFailed);
            }
        }
    }

    internal class SignPdf
    {
        [LogReduce(LogLength = true)]
        public string Data { get; set; }

        public string Filename { get; set; }

        public object Stamping { get; set; }
    }
}
