using System.Runtime.CompilerServices;

[assembly: InternalsVisibleTo("Light.Easy.Ds.Api")]

namespace Light.Easy.Ds.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.Diagnostics;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using Light.Easy.Booking.DataAccess.Abstractions;
    using Light.Easy.Booking.Domain;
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
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Common.Models;
    using Light.Easy.Domain.Common.Utils;
    using Light.Easy.Domain.Common.Vodafone;
    using Light.Easy.Domain.Data.DTO;
    using Light.Easy.Domain.Data.DTO.Base;
    using Light.Easy.Domain.Infrastructure;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Services.Mapping;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Interfaces;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Domain.Shared.Models.Pdfs;
    using Light.Easy.Ds.BusinessLogic.Abstractions;
    using Light.Easy.Ds.Domain.Constants;
    using Light.Easy.Ds.Domain.Dtos;
    using Light.Easy.Ds.Domain.Messages;
    using Light.Easy.Ds.Domain.Model;
    using Light.Easy.Ds.Domain.Settings;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Web.EPM.Domain;
    using MassTransit;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net;
    using System.Net.Http;
    using System.Threading.Tasks;
    using static Easy.Domain.Common.Constants;
    using Constants = Light.Easy.Core.Storage.Azure.Domain.Constants;
    using DownloadSignedPdfResponse = Light.Easy.Ds.Domain.Dtos.IdNow.DownloadSignedPdfResponse;
    using Light.Easy.Domain.Shared.Zip;
    using Microsoft.EntityFrameworkCore;

    internal class SignerService : ISignerService, IDisposable
    {
        private readonly IBus bus;
        private readonly IBrandApiService apiService;
        private readonly IEasyHelperService easyService;
        private readonly ICache cache;
        private readonly IDigitalSignArchiveRepository repo;
        private readonly ILogger<SignerService> logger;
        private readonly DsBackupsSettings backupsSettings;
        private readonly DsSettings options;
        private readonly HttpClient httpClient;
        private readonly EasyContainer gate;
        private readonly IWebHostEnvironment env;
        private readonly GlobalEpmCache epmCache;
        private readonly IPDFService pdfService;
        private readonly IBrandApiService api;

        private SignStartResponse errorResponse = new SignStartResponse
        {
            Error = new ApiError
            {
                Title = "Fehler",
                Detail = new ApiErrorDetail
                {
                    Code = "400",
                    Title = "Fehler",
                    Text = $"Ein Fehler ist bei Digitalen Unterschrift aufgetreten"
                }
            }
        };

        public SignerService(
            IOptions<DsSettings> options,
            IOptions<DsBackupsSettings> dsBackupOptions,
            IBus bus,
            ICache cache,
            ILogger<SignerService> logger,
            IEasyHelperService easyService,
            IBrandApiService apiService,
            IDigitalSignArchiveRepository repo,
            IPDFService pdfService,
            IWebHostEnvironment env,
            IBrandApiService api)
        {
            this.logger = logger;
            this.options = options.Value;
            this.bus = bus;
            this.easyService = easyService;
            this.apiService = apiService;
            this.cache = cache;
            this.backupsSettings = dsBackupOptions.Value;
            this.repo = repo;
            this.pdfService = pdfService;
            this.httpClient = new HttpClient();
            this.epmCache = new GlobalEpmCache(this.cache);
            this.gate = ContainerContext.Current.GetContainer(Containers.Gateway);
            this.env = env;
            this.api = api;

            this.logger.LogDebug("Options: " + JsonConvert.SerializeObject(this.options));

            if (this.gate == null)
            {
                throw new EasyException(ErrorCodes.Internal.ContainerApiNotConfigured);
            }

            this.apiService = apiService;
        }


        public static LogContextBase GetLogContext(string group) => new LogContextBase(Easy.Domain.Common.Constants.LogEvents.DS, group);

        public async Task<SignStartResponse> SendSignRequest(SignStartRequestMessage signStartRequest)
        {
            var pdfs = JsonConvert.DeserializeObject<List<DocumentDTO>>(await signStartRequest.FileCollection.Value);

            if (!Guid.TryParse(signStartRequest.OrderId, out Guid orderId))
            {
                this.errorResponse.Error.Detail.Text = $"Ein Fehler ist bei Digitalen Unterschrift aufgetreten: OrderId is not a guid";
                return this.errorResponse;
            }

            var order = (await this.easyService.GetOrder(orderId)).Data;
            if (order == null || order.Id == Guid.Empty)
            {
                this.errorResponse.Error.Detail.Text = $"Ein Fehler ist bei Digitalen Unterschrift aufgetreten: Order with OrderId:{orderId} does not exist";
                return this.errorResponse;
            }

            var modelToSend = new
            {
                Ref = signStartRequest.OrderId,
                Product = signStartRequest.NoIdScanRequired ? 15 : 19, // was 0
                Add = signStartRequest.NoIdScanRequired ? 4194432 : 132, // if 4194304 -> not working
                signStartRequest.Email,
                getDeepLink = true,

                CustomerAttributes = new
                {
                    WorkflowType = this.GetWorkflowType(signStartRequest.CreditDebitType, signStartRequest.CustomerType),
                },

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
                    signStartRequest.Gender,
                    signStartRequest.Firstname,
                    Surname = !string.IsNullOrWhiteSpace(signStartRequest.Surname) ? signStartRequest.Surname : signStartRequest.Firstname, // g.p. 01-23-2025 => if we login existing business customer there is no surname and the process breaks
                    Birthdate = signStartRequest.CustomerBirthday.ToString(Defaults.DefaultDateFormatIso),
                    CollectedBy = $"{signStartRequest.Username}{signStartRequest.Firstname}{signStartRequest.Surname}" // Collected by is the name of the dealer (VOID (Username) First Name Lastname).
                },
                eSignPDF = this.ApplyStamping(signStartRequest, pdfs)
            };

            //foreach (var f in modelToSend.eSignPDF)
            //{
            //    this.logger.LogDebug($"Stamping {f.Filename}:" + JsonConvert.SerializeObject(f.Stamping, JsonHelper.RawIndented));
            //}

            NetResult response = null;

            try
            {
                response = await this.apiService.RunLogAsync(new NetRequest
                {
                    Url = $"{this.options.ExternalSignerUrl}/putOrder",
                    Data = modelToSend,
                    ContentType = HttpContentType.ApplicationJson,
                    Method = HttpMethod.Put,
                    Headers = new Dictionary<string, string>
                    {
                        { Security.Authorization, this.options.AuthAttribute }
                    }
                });

                if (response.EnsureSuccessStatusThrowable())
                {
                    var responseJson = JsonConvert.DeserializeObject<Domain.Dtos.IdNow.SignStartResponse>(response.Raw);

                    // add an entry for the logging.
                    await this.easyService.PublishOrderHistory(new OrderHistoryDTO
                    {
                        Type = EOrderHistoryType.DigitalSignInitiated,
                        OrderId = Guid.Parse(signStartRequest.OrderId),
                        Text = Messages.Main.Initiated,
                        Details = JsonObject.ToString(responseJson)
                    });

                    await this.easyService.SetOrderEposId(new SetEposIdRequest
                    {
                        OrderId = Guid.Parse(signStartRequest.OrderId),
                        EposId = signStartRequest.UniqueContractId
                    });

                    await this.repo.AutoAsync(new DigitalSignArchiveDTO()
                    {
                        OrderId = Guid.Parse(signStartRequest.OrderId),
                        CreateDate = DateTime.Now,
                        RemoteOrderId = responseJson.OrderID,
                        Creator = signStartRequest.Username,
                        Brand = signStartRequest.Brand,
                        Status = EArchiveStatus.Created,
                        Msisdn = signStartRequest.Msisdn,
                        IsActive = true,
                    });

                    return new SignStartResponse { ExternalOrderId = responseJson.OrderID };
                }

                this.logger.LogError(JsonConvert.SerializeObject(response));

                this.errorResponse.Error.Detail.Text = $"Ein Fehler ist bei Digitalen Unterschrift aufgetreten: {response.Raw}";
                return this.errorResponse;
            }
            catch (Exception e)
            {
                throw new EasyException(ErrorCodes.Internal.UnknownError);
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
                var pdf = new SignPdf
                {
                    Filename = f.Name,
                    Data = f.Content
                };
                pdf.Stamping = signStartRequest.GetTags(f, this.options.Stampings);

                res.Add(pdf);
            }

            return res.ToArray();
        }

        public async Task CancelPrevious(Guid orderId)
        {
            var all = await this.repo.GetOpen(orderId);

            if (all.Count > 0)
            {
                foreach (var x in all)
                {
                    await this.CancelOrder(new CleanupModel()
                    {
                        OrderId = orderId,
                        RemoteOrderId = x.RemoteOrderId
                    });
                }
            }
        }

        /// <summary>
        /// Will downolad all necesserry files, assign them to the order and deliver them.
        /// </summary>
        /// <param name="idnowOrderId">Unique idnow orderid.</param>
        /// <param name="easyOrderId">The Id of the order being signed.</param>
        /// <returns> On success IEnumerable of <see cref="Document"/> otherwise exception.</returns>
        public async Task<IEnumerable<Easy.Domain.Shared.Models.Document>> Process(string idnowOrderId, string easyOrderId, string brandKey = "")
        {
            this.logger.Information($"Start processing {idnowOrderId} {easyOrderId}", SignerService.GetLogContext(easyOrderId));

            var res = await this.Download(idnowOrderId, easyOrderId);

            IEnumerable<Easy.Domain.Shared.Models.Document> documents = res.ToList();

            foreach (var file in documents)
            {
                if (file.ContentType == HttpContentType.ApplicationPdf && !this.ValidateSigned(file.Content, brandKey))
                {
                    this.logger.Error($"PDF does not contain all required strings. With idnow id:{idnowOrderId} and externalOrderId:{easyOrderId}", SignerService.GetLogContext(easyOrderId));
                }

                this.logger.Debug($"Upload {idnowOrderId} {file.Name}", SignerService.GetLogContext(easyOrderId));

                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name,
                    file.ContentType,
                    Data = Convert.FromBase64String(file.Content),
                    LogContext = SignerService.GetLogContext(easyOrderId),
                    Tags = new Dictionary<string, string>
                    {
                        { Constants.BlobTags.Name, easyOrderId },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                    }
                });

                Response<IBlobFileUploadResponse<string>> response = await request.GetResponse<IBlobFileUploadResponse<string>>();
            }

            var docs = documents.Select(x => new DocumentDTO
            {
                Name = x.Name,
                Type = x.Type,
                Content = x.Content,
                ContentType = x.ContentType,
            }).ToList();

            var orderRes = await this.easyService.AddDocumentsToOrderSysAsync(Guid.Parse(easyOrderId), docs);

            return documents;
        }

        public async Task<DigitalSignArchiveDTO> Verify(VerifyModel model)
        {
            var entity = await this.LoadArchive(model.OrderId);

            return await this.repo.ModifyAsync(model.OrderId, null, (m) =>
            {
                if (model.Type == EVerifyType.ReceiveUi)
                {
                    m.ReceiveUi = model.Date;
                }
                else if (model.Type == EVerifyType.RecieveBackend)
                {
                    m.ReceiveApi = model.Date;
                }
            });
        }

        public async Task<DigitalSignArchiveDTO> CancelOrder(CleanupModel model)
        {
            var entity = await this.LoadArchive(model.OrderId);

            return (await this.Cleanup(entity, true)).Order;
        }

        public async Task<DigitalSignArchiveDTO> DeleteIdent(CleanupModel model)
        {
            var entity = await this.LoadArchive(model.OrderId);

            return (await this.Cleanup(entity, false)).Order;
        }

        public async Task CancelOrDeleteIdentLatest()
        {
            var yesterday = DateTime.Today.AddDays(-1);

            await this.repo
                .Query()
                .Where(x => x.CreateDate >= yesterday && x.IsActive == true)
                .ForEachAsync(async o =>
                {
                    var model = MappingProfile.MapperInstance.Map<DigitalSignArchiveDTO>(o);

                    var cleanupModel = await this.Cleanup(model, false);

                    if (!cleanupModel.CleaupSuccessful)
                    {
                        await this.Cleanup(model, true);
                    }
                });
        }

        /// <summary>
        /// Will create a new archive object.
        /// </summary>
        /// <param name="orderId">The orderId which is being processed.</param>
        /// <param name="archive">Wil lcontain the stored information about this DS process <see cref="DigitalSignArchiveDTO"/>.</param>
        /// <param name="isFetch">If true archive will be not loaded completely.</param>
        /// <returns><see cref="Archive"/>.</returns>
        /// <exception cref="EasyException"><see cref="EasyException"/>.</exception>
        public async Task<Archive> PrepareArchive(
            string orderId,
            DigitalSignArchiveDTO archive = null,
            bool isFetch = false)
        {
            var order = await this.easyService.GetOrder(Guid.Parse(orderId));

            // 2025-08-19 sm: prior having functioning TM we need to simulate and add dummy values in the fields below in order to get working archive object.
            if (isFetch)
            {
                if (order.Data.Contract == null)
                {
                    order.Data.Contract = new ContractDTO() { };
                }

                if (string.IsNullOrEmpty(order.Data.Contract.ContractId))
                {
                    order.Data.Contract.ContractId = "x";
                }

                if (string.IsNullOrEmpty(order.Data.Contract.RemoteCustomerId))
                {
                    order.Data.Contract.RemoteCustomerId = "x";
                }
            }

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

            if (archive == null)
            {
                archive = await this.LoadArchive(Guid.Parse(orderId));

                if (archive == null)
                {
                    throw new EasyException(ErrorCodes.Container.Ds.MissingArchive);
                }
            }

            var docs = order.Data.GetActual(archive.RemoteOrderId)
                .Where(x => x.Type == EDocumentType.IdCardFront || x.Type == EDocumentType.IdCardBack || x.Type == EDocumentType.IdCardResidence || x.Type == EDocumentType.IdSignedContract || x.Type == EDocumentType.IdAdditional)
                .ToList();

            if (docs == null || docs.Count == 0)
            {
                throw new EasyException(ErrorCodes.Container.Ds.MissingDocuments);
            }

            await this.Load(docs);

            Archive result = new Archive(order.Data);

            result.AddFile(new ArchiveFile
            {
                IsHeader = true,
                FileName = "HeaderFile.xml",
                BinaryData = this.GetHeader(result, order.Data, docs, archive).ToString()
            });

            foreach (var d in docs)
            {
                if (!this.CanAddFile(d))
                {
                    continue;
                }

                result.AddFile(new ArchiveFile
                {
                    IsHeader = false,
                    Type = d.Type,
                    // 2025-06-03 sm: ensure the new prolongated name does not go to pares
                    FileName = d.Name.Replace($"-{archive.RemoteOrderId}", string.Empty, StringComparison.OrdinalIgnoreCase),
                    BinaryData = d.Content
                });
            }

            return result;
        }

        public void Dispose() => this.httpClient.Dispose();

        public async Task<DsCallbackModel> Fetch(Guid id)
        {
            var innerId = id;

            var entity = await this.LoadArchive(innerId);

            var model = await this.PrepareArchive(innerId.ToString(), entity, true);

            var ident = string.IsNullOrEmpty(entity.Ident) ? new GetIdentDataResponse() : JsonConvert.DeserializeObject<GetIdentDataResponse>(entity.Ident);

            return new DsCallbackModel()
            {
                SecurityCheckFailed = ident.SecurityCheckFailed,
                Pdf = model.SesssionFiles.Where(x => x.Type == EDocumentType.IdSignedContract).First().BinaryData,
                OrderId = id.ToString(),
            };
        }

        public async Task<OrderDTO> Archive(ArchiveModel config)
        {
            var lc = SignerService.GetLogContext(config.OrderId.ToString());

            var entity = await this.LoadArchive(config.OrderId);

            if (entity.ConfirmDate.HasValue)
            {
                throw new EasyException(ErrorCodes.Container.Ds.AlreadyConfirmed);
            }

            var model = await this.PrepareArchive(config.OrderId.ToString(), entity);

            var response = model.Order;

            var archiveStrategy = this.backupsSettings.Backup;

            var kid = Guid.NewGuid();

            if (config.Backup != EDsBackups.None)
            {
                archiveStrategy = config.Backup;
            }

            this.logger.Information($"Archive {archiveStrategy}/{config.Backup}", lc);

            if (config.Backup.HasFlag(EDsBackups.Light) && archiveStrategy.HasFlag(EDsBackups.Light))
            {
                DsBridgeRequest body = new()
                {
                    FileName = model.GetFilename(),
                    Content = JsonConvert.SerializeObject(model)
                };

                var res = await this.apiService.RunLogAsync(new NetRequest()
                {
                    Url = $"{this.options.BridgeUrl}/save-file",
                    Method = HttpMethod.Post,
                    SerializerSettings = JsonHelper.DefaultPreserveJsonProps,
                    Data = body,
                    LogContext = lc
                });
            }

            if (config.Backup.HasFlag(EDsBackups.Azure) && archiveStrategy.HasFlag(EDsBackups.Azure))
            {
                await this.bus.Publish<IBlobFileUploadRequest>(
                    new
                    {
                        ContainerName = Constants.BlobContainerNames.Signed,
                        BlobName = model.GetFilename(),
                        ContentType = HttpContentType.ApplicationJson,
                        Data = JsonHelper.Serialize(model, JsonHelper.DefaultPreserveJsonProps),
                        RequiresLockedStorage = true
                    });
            }

            if (config.Backup.HasFlag(EDsBackups.Pares) && archiveStrategy.HasFlag(EDsBackups.Pares))
            {
                this.logger.Information($"Archive order idnow - {model.Order.Id}", SignerService.GetLogContext(model.Order.Id.ToString()));

                var archive = this.ArchiveRemote(model.Order, model);

                if (archive.Ok)
                {
                    this.apiService.Run<ApiResponse<OrderDTO>, OrderDTO>(new ApiRequest
                    {
                        Url = NetPath.Combine(this.gate.Url, "booking/order/history/"),
                        Method = HttpMethod.Put,
                        NoBrandRelatedRequest = true,
                        Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem()),
                        Model = new OperationContext
                        {
                            Id = Guid.NewGuid(),
                            KId = kid,
                            Model = new OrderHistoryDTO
                            {
                                OrderId = config.OrderId,
                                Type = EOrderHistoryType.DigitalSignConfirmed,
                                Changed = DateTime.Now,
                                Text = JsonObject.ToString(model.GetProperties())
                            }
                        }
                    });
                }
                else
                {
                    throw new EasyException(ErrorCodes.Container.Ds.RemoteArchiveFailed, archive.Error);
                }
            }

            var msisdns = model.Order.GetMsisdns();

            // since we trigger the archive from the easy3 where we dont know the idnowid => null => last active.
            await this.repo.ModifyAsync(config.OrderId, null, (a) =>
            {
                a.ConfirmDate = DateTime.Now;
                a.SessionId = model.SessionId;
                a.ConfirmBy = config.Username;
                a.Msisdn = string.IsNullOrEmpty(a.Msisdn) && msisdns != null ? string.Join(Defaults.DefaultListSeparator, msisdns) : a.Msisdn;
                a.Kid = kid;
                a.Status |= EArchiveStatus.Confirmed;
            });

            this.logger.Information($"Archived {config.OrderId}", SignerService.GetLogContext(config.OrderId.ToString()));

            return response;
        }

        /// <summary>
        /// Will trigger archive to be uploaded either to PARES for vf etc or gigabeam for DSL2.
        /// </summary>
        /// <param name="order"><see cref="OrderDTO"/>.</param>
        /// <param name="model"><see cref="Archive"/>.</param>
        /// <returns><see cref="IApiResponse{T}"/>.</returns>
        /// <exception cref="EasyException">If wrong brand then <see cref="ErrorCodes.Container.Ds.WrongBrand"/> exception.</exception>
        private IApiResponse<OrderDTO> ArchiveRemote(
            OrderDTO order,
            Domain.Model.Archive model)
        {
            if (order.BrandId == BrandKeys.Cable)
            {
                return this.ArchiveGigabeam(order, model);
            }
            else if (BrandKeys.Pares.Contains(order.BrandId))
            {
                return this.ArchivePares(order, model);
            }

            throw new EasyException(ErrorCodes.Container.Ds.WrongBrand);
        }

        private IApiResponse<OrderDTO> ArchiveGigabeam(OrderDTO order, Domain.Model.Archive model)
        {
            var sepa = model.SesssionFiles.Where(x => x.Type == EDocumentType.sepa).FirstOrDefault();

            var storage = ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.Storage).First();

            IApiResponse<DummyStringDTO> res = null;

            foreach (var f in model.SesssionFiles.Where(x => x.Type == EDocumentType.IdSignedContract || x.Type == EDocumentType.contractTv || x.Type == EDocumentType.sepa))
            {
                List<Light.Easy.Domain.Shared.Models.Document> docs = new List<Easy.Domain.Shared.Models.Document>()
                {
                    new Easy.Domain.Shared.Models.Document(){
                        Content = f.BinaryData,
                        Name = $"fhs-{order.Contract.ContractId}{Light.Easy.Domain.Common.Constants.FileExtension.DotPdf}"
                    }
                };

                var post = new
                {
                    StorageDocumentType = (int)EStorageDocumentType.Share,
                    ContainerName = $"{Constants.BlobContainerNames.VfSftp}{Defaults.DefaultKeyValueSeparator}{Constants.BlobContainerNames.OneDMS}",
                    BlobName = $"fhs-{DateTime.Now.ToString(Defaults.GigabeamArchiveTimestamp)}{(f.Type == EDocumentType.contractTv ? "-tv" : string.Empty)}{Light.Easy.Domain.Common.Constants.FileExtension.DotZip}",
                    ContentType = HttpContentType.ApplicationJson,
                    DataX = ZipUtility.CreateZipFromBase64Pdfs(docs),
                    RequiresLockedStorage = false,
                    IsArchive = true
                };

                res = this.apiService.Run<ApiResponse<DummyStringDTO>, DummyStringDTO>(
                    new ApiRequest
                    {
                        Url = NetPath.Combine(storage.Url, "document/upload"),
                        Method = HttpMethod.Post,
                        NoBrandRelatedRequest = true,
                        SerializerSettings = JsonHelper.DefaultPreserveJsonProps,
                        Model = post,
                        ModelReduced = model.CleanSessionFiles(),
                        Headers = new Dictionary<string, string>
                        {
                            { HttpHeaders.UserAgent, General.EasyPortal },
                            { HttpHeaders.Authorization, "Bearer " + SecurityHelper.CreateInstance().Auto(Light.Easy.Domain.Common.Constants.Users.UserSystem) },
                            { HttpHeaders.ContentType, HttpContentType.ApplicationJson }
                        }
                    }, Guid.NewGuid());
            }

            return new ApiResponse<OrderDTO>() { Data = order, Ok = res.Ok, Error = res.Error };
        }

        private IApiResponse<OrderDTO> ArchivePares(OrderDTO order, Domain.Model.Archive model) => this.apiService.Run<ApiResponse<OrderDTO>, OrderDTO>(
            new ApiRequest
            {
                Url = this.options.ArchiveUrl,
                Method = HttpMethod.Post,
                NoBrandRelatedRequest = true,
                SerializerSettings = JsonHelper.DefaultPreserveJsonProps,
                Model = model,
                ModelReduced = model.CleanSessionFiles(),
                Headers = new Dictionary<string, string>
                {
                    { HttpHeaders.UserAgent, General.EasyPortal },
                    { HttpHeaders.ContentType, HttpContentType.ApplicationJson }
                }
            }, Guid.NewGuid());

        /// <summary>
        /// Will deliver the last active entity.
        /// </summary>
        /// <param name="orderId">The guid of the order being processed.</param>
        /// <returns><see cref="DigitalSignArchiveDTO"/>.</returns>
        public async Task<DigitalSignArchiveDTO> LoadArchive(Guid orderId) => await this.repo.Last(orderId);

        /// <summary>
        /// Will deliver the DS entity by unique remoteid.
        /// </summary>
        /// <param name="remoteOrderId">The guid of the order being processed.</param>
        /// <returns><see cref="DigitalSignArchiveDTO"/>.</returns>
        public async Task<DigitalSignArchiveDTO> LoadArchive(string remoteOrderId) => await this.repo.GetByRemote(remoteOrderId);

        public async Task<IEnumerable<DocumentDTO>> TriggerDownload(Guid orderId, string idnowOrderId)
        {
            var o = await this.repo.Load(orderId);

            if (o == null)
            {
                throw new EasyException(ErrorCodes.Container.Ds.OrderNotFound, $"Order with id {orderId} not found.");
            }

            var docs = await this.Process(o.RemoteOrderId, o.OrderId.ToString());

            await this.repo.ModifyAsync(orderId, idnowOrderId, (a) =>
            {
                a.TriggeredDownloadDate = DateTime.Now;
            });

            return docs.Select(x => MappingProfile.MapperInstance.Map<DocumentDTO>(x));
        }

        /// <summary>
        /// Will validate the pdf file against the brand settings.
        /// </summary>
        /// <param name="pdf">Base64 string of the file.</param>
        /// <param name="brand">Current brand.</param>
        /// <returns>True if validation is ok.</returns>
        private bool ValidateSigned(string pdf, string brand)
        {
            var res = this.pdfService.DoesPdfContainsString(new PdfCheckRequest
            {
                File = pdf,
                BrandToValidate = brand
            });

            return res.DoesPdfContainsAllStrings;
        }

        private ConfirmHeader GetHeader(
            Archive archive,
            OrderDTO order,
            List<DocumentDTO> documents,
            DigitalSignArchiveDTO archiveDto)
        {
            var ch = new ConfirmHeader();

            ch.Session = new ConfirmSession
            {
                SessionId = archive.SessionId,
                SessionDate = archive.Timestamp.ToString(Defaults.ParesSessionDate),
                Params = new List<ConfirmSessionParam>
                {
                    new ConfirmSessionParam
                    {
                        Key = EConfirmParamKey.ORDER_ID.ToString(),
                        Value = this.GetOrderId(order)
                    },
                },
                Documents = new List<ConfirmSessionDocument>()
            };

            // EPS-1019.
            if (order.BrandId == BrandKeys.Vodafone
                || order.BrandId == BrandKeys.VodafoneBusiness
                || order.BrandId == BrandKeys.Dsl
                || order.BrandId == BrandKeys.Cable
                || order.BrandId == BrandKeys.Cable2
                || order.BrandId == BrandKeys.Unity
                || order.BrandId == BrandKeys.Dsl2
                || order.BrandId == BrandKeys.Tivano)
            {
                if (!string.IsNullOrEmpty(order.ContractSummaryId))
                {
                    ch.Session.Params.Add(new ConfirmSessionParam
                    {
                        Key = EConfirmParamKey.CONTRACT_SUMMARY_ID.ToString(),
                        Value = order.ContractSummaryId
                    });
                }
            }

            if (order.BrandId == BrandKeys.Vodafone || order.BrandId == BrandKeys.VodafoneBusiness)
            {
                // 2023-10-20 sm check with remotecustomerid
                if (order.Contract == null || string.IsNullOrEmpty(order.Contract.RemoteCustomerId))
                {
                    throw new EasyException(ErrorCodes.Container.Ds.MissingCustomer);
                }

                ch.Session.Params.Add(new ConfirmSessionParam { Key = EConfirmParamKey.BAN.ToString(), Value = order.Contract.RemoteCustomerId });

                foreach (var c in order.Config)
                {
                    if (string.IsNullOrEmpty(c.Msisdn))
                    {
                        continue;
                    }

                    var mo = MobileNumber.Parse(c.Msisdn);

                    ch.Session.Params.Add(new ConfirmSessionParam { Key = EConfirmParamKey.NDC_MSISDN.ToString(), Value = $"{mo.NDC}_{mo.MSISDN}" });
                }
            }
            else if (order.BrandId == BrandKeys.Dsl || order.BrandId == BrandKeys.Dsl2 || order.BrandId == BrandKeys.Tivano)
            {
                if (order.Contract == null || string.IsNullOrEmpty(order.Contract.ContractId))
                {
                    throw new EasyException(ErrorCodes.Container.Ds.MissingContract);
                }

                ch.Session.Params.Add(new ConfirmSessionParam { Key = EConfirmParamKey.ARCNUMBER.ToString(), Value = order.Contract.ContractId });
            }
            else if (order.BrandId == BrandKeys.Unity || order.BrandId == BrandKeys.Otelo || order.BrandId == BrandKeys.Cable || order.BrandId == BrandKeys.Cable2)
            {
                // tbd: what should we put into confirm.session.
            }
            else
            {
                throw new EasyException(ErrorCodes.Container.Ds.BrandNotImplemented);
            }

            foreach (var d in documents)
            {
                var dd = new ConfirmSessionDocument
                {
                    PageNames = new List<string>
                    {
                        d.Name.Replace($"-{archiveDto.RemoteOrderId}", string.Empty, StringComparison.OrdinalIgnoreCase)
                    }
                };

                if (d.Type == EDocumentType.IdSignedContract)
                {
                    dd.Status = EConfirmDocumentStatus.EASYPORTAL_PAD_SIGNED.ToString();

                    this.SetHeaderIdentifier(dd, order).Wait();
                }
                else
                {
                    dd.Identifier = EConfirmDocumentIdentifier.LEGI_SCAN.ToString();

                    dd.Status = EConfirmDocumentStatus.NO_SIGNATURES.ToString();
                }

                ch.Session.Documents.Add(dd);
            }

            return ch;
        }

        private string GetOrderId(OrderDTO order)
        {
            if (order.BrandId == BrandKeys.Vodafone || order.BrandId == BrandKeys.VodafoneBusiness || order.BrandId == BrandKeys.Dsl)
            {
                if (string.IsNullOrEmpty(order.EposId))
                {
                    throw new EasyException(ErrorCodes.Container.Ds.EposIdEmpty);
                }

                return order.EposId;
            }
            else
            {
                return $"{order.Created.ToString(Defaults.EposOrderDate)}{order.Creator.Replace("-", string.Empty)}";
            }
        }

        /// <summary>
        /// Fallback function to handle direct uploads and not a bus push.
        /// </summary>
        /// <param name="file"><see cref="Document"/>.</param>
        /// <exception cref="EasyException"><see cref="EasyException"/>.</exception>
        private void UploadFile(string externalOrderId, Easy.Domain.Shared.Models.Document file)
        {
            var response = NetHelper.Run(new NetRequest
            {
                Url = NetPath.Combine(ContainerContext.Current.Configuration.Global.Containers.Where(x => x.Key == Containers.Storage).First().Url, "document/upload"),
                Method = HttpMethod.Post,
                Data = new
                {
                    ContainerName = Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name,
                    file.ContentType,
                    Data = Convert.FromBase64String(file.Content),
                    Tags = new Dictionary<string, string>
                    {
                        { Constants.BlobTags.Name, externalOrderId },
                        { Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) }
                    }
                },
                Headers = EasyPrincipal.GetAuthorization(EasyPrincipal.GetSystem())
            });

            if (response.StatusCode != HttpStatusCode.OK)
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

            if (order.BrandId == BrandKeys.Vodafone || order.BrandId == BrandKeys.VodafoneBusiness)
            {
                // smart tech one number case  is covered by actDefault.
                if (order.ActivationType == EActivationType.actDefault
                    || order.ActivationType == EActivationType.partnerCard
                    || order.ActivationType == EActivationType.multiSimBooking)
                {
                    // callya is possible only in activate vf in general
                    if (order.CreditDebitType == ECreditDebitType.prepaid)
                    {
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_CALLYA_REG.ToString();
                    }
                    else
                    {
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_ACTIVATION.ToString();
                    }
                }
                else if (order.ActivationType == EActivationType.portDefault
                    || order.ActivationType == EActivationType.partnerCardPortation
                    || order.ActivationType == EActivationType.belatedPorting)
                {
                    if (order.CreditDebitType == ECreditDebitType.prepaid)
                    {
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_CALLYA_PORTING.ToString();
                    }
                    else
                    {
                        dd.Identifier = EConfirmDocumentIdentifier.EPOS_PORTING.ToString();
                    }
                }
                else if (order.ActivationType == EActivationType.vvlMitVfHardware || order.ActivationType == EActivationType.updateContract)
                {
                    dd.Identifier = EConfirmDocumentIdentifier.EPOS_PROLONGATION.ToString();
                }
                else if (order.ActivationType == EActivationType.bookService)
                {
                    dd.Identifier = EConfirmDocumentIdentifier.EPOS_CUSTOMER_DATA.ToString();
                }
                else if (order.ActivationType == EActivationType.creditDebitChange || order.ActivationType == EActivationType.dcChangePartnerCard)
                {
                    dd.Identifier = EConfirmDocumentIdentifier.EPOS_DC_TRANSITION.ToString();
                }
            }
            else if (order.BrandId == BrandKeys.Dsl || order.BrandId == BrandKeys.Dsl2 || order.BrandId == BrandKeys.Tivano)
            {
                // 2025-05-12 sm: dsl2 from https://lightds.atlassian.net/browse/LDEV-2144
                if (order.ActivationType == EActivationType.actDefault || order.ActivationType == EActivationType.bookService)
                {
                    dd.Identifier = EConfirmDocumentIdentifier.EPOS_FN_ACTIVATION.ToString();
                }
                else
                {
                    dd.Identifier = EConfirmDocumentIdentifier.EPOS_FN_TRANSITION.ToString();
                }
            }
        }

        private async Task<DigitalSignCleanupDTO> Cleanup(DigitalSignArchiveDTO model, bool orderOrIdent)
        {
            var lc = SignerService.GetLogContext(model.OrderId.ToString());

            var response = await this.api.RunLogAsync(new NetRequest()
            {
                Url = $"{this.options.ExternalSignerUrl}/{(orderOrIdent ? "cancelOrder" : "delIdentData")}/{model.RemoteOrderId}",
                Method = HttpMethod.Delete,
                LogContext = lc,
                Headers = new Dictionary<string, string>()
                {
                    { Security.Authorization, this.options.AuthAttribute }
                }
            });

            if (response.IsSuccessStatusCode)
            {
                await this.repo.ModifyAsync(Guid.Empty, model.RemoteOrderId, (m) =>
                {
                    if (orderOrIdent)
                    {
                        m.CancelDate = DateTime.Now;
                        m.IsActive = false;
                    }
                    else
                    {
                        m.DeleteDate = DateTime.Now;
                    }
                });

                this.logger.Warning($"Cleanup {orderOrIdent} {model.RemoteOrderId}", lc);
            }

            return new DigitalSignCleanupDTO
            {
                Order = model,
                CleaupSuccessful = response.IsSuccessStatusCode
            };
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
                case EDocumentType.IdCardFront:
                case EDocumentType.IdCardBack:
                case EDocumentType.IdCardResidence:
                case EDocumentType.IdSignedContract:
                case EDocumentType.IdAdditional:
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
                    ContainerName = Constants.BlobContainerNames.IdNow,
                    BlobName = file.Name
                });

                var response = await request.GetResponse<IBlobFileDownloadResponse>();

                file.Content = Convert.ToBase64String(await response.Message.Data.Value);
            }
        }

        private async Task<IEnumerable<Easy.Domain.Shared.Models.Document>> Download(string idnowOrderId, string easyOrderId)
        {
            List<Easy.Domain.Shared.Models.Document> result = await this.DownloadSignedBase64Pdf(idnowOrderId, easyOrderId);

            result.AddRange(await this.DownloadImagesBase64(idnowOrderId, easyOrderId));

            // 2024-01-01 sm: append the order in front of the name to avoid mutliple files with the same name. the contract file already contains the orderid.
            result
                .ToList()
                .ForEach(x => x.Name = x.Name.ToLower().StartsWith(easyOrderId) ? x.Name : $"{easyOrderId.ToLower()}-{x.Name}");

            // 2025-04-16 sm: for the sake of cleanliness of the process we will append the idnow id to the filename.
            result
                .ToList()
                .ForEach(x => x.Name = x.Name.Contains(idnowOrderId) ? x.Name : x.Name.Replace($"{easyOrderId.ToLower()}-", $"{easyOrderId.ToLower()}-{idnowOrderId.ToLower()}-"));

            return result;
        }

        private async Task<List<Easy.Domain.Shared.Models.Document>> DownloadSignedBase64Pdf(string externalOrderId, string easyOrderId)
        {
            var lc = SignerService.GetLogContext(easyOrderId);

            this.logger.Information($"DownloadSignedBase64Pdf {externalOrderId}", lc);

            var response = await this.api.RunLogAsync(new NetRequest()
            {
                Url = $"{this.options.ExternalSignerUrl}/getESignPDF/{externalOrderId}",
                Method = HttpMethod.Get,
                LogContext = lc,
                Headers = new Dictionary<string, string>() {
                            {Security.Authorization, this.options.AuthAttribute }
                        }
            });

            if (!response.IsSuccessStatusCode)
            {
                System.Diagnostics.Trace.WriteLine(response.Raw);

                throw new EasyException(ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
            }

            var responseJson = JsonConvert.DeserializeObject<DownloadSignedPdfResponse>(response.Raw);

            if (responseJson.PDFs == null || responseJson.PDFs.Length <= 0)
            {
                throw new EasyException(ErrorCodes.PdfSigner.DownloadCallPdfForSigningFailed);
            }

            responseJson.PDFs.ForEach(x => this.logger.Information($"DownloadSignedBase64Pdf {x.Filename} {x.Base64Data.Length}", SignerService.GetLogContext(easyOrderId)));

            return responseJson.PDFs.Select(x => new Easy.Domain.Shared.Models.Document()
            {
                ContentType = HttpContentType.ApplicationPdf,
                Type = EDocumentType.IdSignedContract,
                Name = x.Filename,
                Content = x.Base64Data
            }).ToList();
        }

        private async Task<IEnumerable<Easy.Domain.Shared.Models.Document>> DownloadImagesBase64(string externalOrderId, string easyOrderId)
        {
            this.logger.Information($"DownloadImagesBase64 {externalOrderId}", SignerService.GetLogContext(easyOrderId));

            var response = await this.api.RunLogAsync(new NetRequest()
            {
                Url = $"{this.options.ExternalSignerUrl}/getImages/{externalOrderId}",
                Method = HttpMethod.Get,
                Headers = new Dictionary<string, string>()
                {
                    { Security.Authorization, this.options.AuthAttribute }
                }
            });

            if (response.IsSuccessStatusCode)
            {
                // 2025-01-30 sm: in some cases there are no images so just return an empty list.
                // length check because they deliver a wrong response e.g. "[]" which does not corresponds to the expected model.
                if (string.IsNullOrEmpty(response.Raw) || response.Raw.Length < 10)
                {
                    return new List<Easy.Domain.Shared.Models.Document>();
                }

                var responseJson = JsonConvert.DeserializeObject<DownloadImagesResponse>(response.Raw);

                if (responseJson.Images != null)
                {
                    foreach (var i in responseJson.Images)
                    {
                        this.logger.Information($"DownloadImagesBase64 {i.Filename} {i.Image.Length}", SignerService.GetLogContext(easyOrderId));
                    }

                    return responseJson
                        .Images.Select(x => x.ToDocument())
                        .ToList();
                }

                throw new EasyException(ErrorCodes.PdfSigner.DownloadCallImageForSigningFailed);
            }

            throw new EasyException(ErrorCodes.PdfSigner.DownloadCallImageForSigningFailed);
        }

        private string GetWorkflowType(ECreditDebitType creditDebitType, ECustomerType customerType)
        {
            if (creditDebitType == ECreditDebitType.prepaid)
            {
                return DsWorkflowTypes.Prepaid;
            }

            return customerType switch
            {
                ECustomerType.personal => DsWorkflowTypes.Personal,
                ECustomerType.soho => DsWorkflowTypes.Soho,
                ECustomerType.business => DsWorkflowTypes.Business,
                _ => null
            };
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
