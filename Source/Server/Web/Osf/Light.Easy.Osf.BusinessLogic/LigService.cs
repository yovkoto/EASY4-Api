namespace Light.Easy.Osf.BusinessLogic
{
    using AutoMapper;
    using Light.Easy.ContractSummary.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Common.Extensions;
    using Light.Easy.Domain.Common.Log;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.DataAccess.Abstractions;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Light.Easy.Osf.Domain.Settings;
    using LigReference;
    using MassTransit;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.EntityFrameworkCore;
    using Microsoft.Extensions.Hosting;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using Serilog;
    using System;
    using System.Collections.Generic;
    using System.Linq;
    using System.Net.Http;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Xml.XPath;
    using static Light.Easy.Domain.Common.Constants;

    public enum EContractSummaryUseCase
    {
        FixedNetCS,
        CableCS,
        MobileCS,
        ConvergedCS
    }

    internal class LigService : ILigService
    {
        public const int MaxLenMobileCustomer = 9;
        public const int MaxLenFixedCustomer = 12;
        public const int MaxLenCableCustomer = 10;

        private readonly OsfSettings settings;
        private readonly string callbackUrl;
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<LigService> logger;
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IMapper mapper;
        private readonly IWebHostEnvironment hostingEnv;
        private readonly IContractSummaryRepository contractSummaryRepository;

        public LigService(IOptions<OsfSettings> settings, IServiceProvider serviceProvider,
            ILogger<LigService> logger, IBus bus, ICache cache, IMapper mapper,
            IWebHostEnvironment hostingEnv, IContractSummaryRepository contractSummaryRepository)
        {
            this.settings = settings.Value;
            this.callbackUrl = this.settings.Lig.CallbackUrl;

            this.serviceProvider = serviceProvider;
            this.logger = logger;
            this.bus = bus;
            this.cache = cache;
            this.mapper = mapper;
            this.hostingEnv = hostingEnv;
            this.contractSummaryRepository = contractSummaryRepository;
        }

        public async Task<string> UpdateCustomerReactionStatusServiceAsync(string requestId)
        {
            var sh = new SecurityHeaderType()
            {
            };

            var am = new AppMonDetailsType()
            {
                bpId = "AAA",
                bpName = "BBB",
                callingApp = "EASYPORTAL",
                initiator = "ME",
                boId = "0",
            };

            var client = await this.InitClientAsync();
            var res = await client.UpdateCustomerReactionStatusServiceAsync(sh, am, new updateCustomerReactionStatusService()
            {
                reactionStatus = updateCustomerReactionStatusServiceReactionStatus.confirmed,
                timestamp = DateTime.Now,
                requestId = requestId,
            });

            return res.customerReactionStatusResponse.requestId;
        }

        public async Task<LigDataModel> SendDocumentMobile(
            cs cs,
            OperationContextTyped<CsProcess> context)
        {
            CsProcess process = context.Model as CsProcess;
            CsOrder order = process.Orders[0];

            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                useCase = EContractSummaryUseCase.MobileCS.ToString(), // check this it was not there before
                mandant = Mandant.MMC, // this is correct but it needs to be dynamic based on the if it is an existing customer or not
                archiv = false,
                kommunikationDurchfuehren = true,
                quellenId = Constants.General.EasyPortal.ToUpper(),
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + process.Id.ToString() + string.Empty,
                kostenTraeger = " EASYPORTAL",
                suppressionBestaetigeVersandEvent = false, // this is ok
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "EASYPORTAL", // check it !!!
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "000000000",
                            KundennummerArt = "BAN",
                            Kundenklasse = nameof(EKundenklasse.MFR), // KIAS-Kundensegment für Privatkunden (mit 1260_InfoMail_CCC eingeführt). correct
                            EmailAddress = process.Customer.Email, // check if it is possible to remove it in general
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            Ort = process.Customer.Address.City, // probably this should be the delivery address!!!!! used to be DUMMY BASED ON DOCU
                            ItemsElementName = this.GetReceiverItems(process.Customer).Item1,
                            Items = this.GetReceiverItems(process.Customer).Item2
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            var res = await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs, context);

            return res;
        }

        public async Task<LigDataModel> SendDocumentFixed(cs cs, OperationContextTyped<CsProcess> context)
        {
            CsProcess process = context.Model as CsProcess;
            CsOrder order = process.Orders[0];

            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.A, // this is correct but it needs to be dynamic based on the if it is an exsiting customer or not
                useCase = EContractSummaryUseCase.FixedNetCS.ToString(),
                archiv = false, // here we  check in easy3 parser for the customer/contractid value
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + process.Id.ToString() + string.Empty,
                kostenTraeger = " EASYPORTAL",
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "EASYPORTAL", // used to be COM
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "000000000000",
                            KundennummerArt = "CCB", // it was missing
                            Kundenklasse = nameof(EKundenklasse.VE), // Vodafone-Privatkunden (Massenmarkt)     used to be KDR
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            EmailAddress = process.Customer.Email, // try if it is possible to skip it if it is null
                            ItemsElementName = this.GetReceiverItems(process.Customer).Item1,
                            Items = this.GetReceiverItems(process.Customer).Item2,
                            Strasse = process.Customer.Address.Street,
                            Hausnummer = process.Customer.Address.Nr,
                            Ort = process.Customer.Address.City,
                            PLZ = process.Customer.Address.Zip,
                            Land = "Deutschland",
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs, context);
        }

        public async Task<LigDataModel> SendDocumentCable(cs cs, OperationContextTyped<CsProcess> context)
        {
            CsProcess process = context.Model as CsProcess;
            CsOrder order = process.Orders[0];

            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.KD, // another case for unity make it dynamic
                useCase = EContractSummaryUseCase.CableCS.ToString(),
                archiv = false,
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + process.Id.ToString(),
                kostenTraeger = "EASYPORTAL",
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "EASYPORTAL",
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "0000000000", // work on this easy3 after activation get the customernumber etc
                            KundennummerArt = LigService.AssignCorrectKundennummerArt(order),
                            Kundenklasse = order.Selection.Children[0].BusinessUnitId.Contains(Easy.Domain.Common.Constants.Brands.UnityMediaKey) ? nameof(EKundenklasse.UMC) : nameof(EKundenklasse.KDR),

                            // Kundenklasse = GetCustomerTypeCS(process.Customer),
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            EmailAddress = process.Customer.Email,
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Vorname, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { process.Customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? "Herr" : "Frau", process.Customer.Firstname, process.Customer.Surname },
                            Ort = process.Customer.Address.City
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs, context);
        }

        public async Task<LigDataModel> SendDocumentMulti(cs cs, OperationContextTyped<CsProcess> context)
        {
            CsProcess process = context.Model as CsProcess;

            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.MMC, // currently in their system for converged cs this is not correct
                useCase = EContractSummaryUseCase.ConvergedCS.ToString(),
                archiv = false,
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + process.Id.ToString(), // check in easy3, it can not be the orderid we have more than1
                kostenTraeger = "EASYPORTAL"
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "EASYPORTAL",
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "0", // always zero since we have multicustomerid
                            KundennummerArt = "MULTI",
                            MultiKundennummern = new DispatchInfoTypeReceiverMultiKundennummern()
                            {
                                Kundennummer = new DispatchInfoTypeReceiverMultiKundennummernKundennummer[process.Orders.Count]
                            },
                            Kundenklasse = nameof(EKundenklasse.MFR),
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            Ort = process.Customer.Address.City,
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Vorname, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { process.Customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? "Herr" : "Frau", process.Customer.Firstname, process.Customer.Surname },
                        },
                        Briefdatum = DateTime.Now
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            // kp: liggers only allows one unique type in: <Kundennummer art={type} /> for the Multi (ConvergedCS).
            Dictionary<string, DispatchInfoTypeReceiverMultiKundennummernKundennummer> externalUniqueCustomerNumbersByType = new Dictionary<string, DispatchInfoTypeReceiverMultiKundennummernKundennummer>();

            for (int i = 0; i < process.Orders.Count; i++)
            {
                string externalCustomerNumberType = CustomerMapper.FindCustomerType(process.Orders[i].BrandId);

                if (!externalUniqueCustomerNumbersByType.ContainsKey(externalCustomerNumberType))
                {
                    externalUniqueCustomerNumbersByType.Add(externalCustomerNumberType, new DispatchInfoTypeReceiverMultiKundennummernKundennummer()
                    {
                        art = CustomerMapper.FindCustomerType(process.Orders[i].BrandId),
                        Value = this.AssignDummyCustomerNumber(process.Orders[i]) // fix eventually for activation
                    });
                }
            }

            kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer = externalUniqueCustomerNumbersByType.Values.ToArray();

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs, context);
        }

        public async Task<LigDataModel> SendDocument(object csModel)
        {
            var data = csModel as ContractSummaryModel;

            if (data == null)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfEmptyData);
            }

            if (data.cs.FixedNet == null && data.cs.MobilePostPaid == null && data.cs.Cable == null)
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfUnsupportedDocument);
            }

            return await this.SendRequestToLig(
                data.communicationConfiguration,
                data.communicationOrder,
                data.cs,
                null);
        }

        public async Task<string> SaveDocumentCallback(XmlElement xmlElement)
        {
            var sb = new StringBuilder(@"<soap:Envelope xmlns:soap=""http://www.w3.org/2003/05/soap-envelope"" xmlns:apap=""http://www.vodafone.de/ESB/Service/EAI/Routing/CallbackStatusService/CallbackStatusService-001"">
    <soap:Header/>
    <soap:Body>
        <apap:UpdateCallbackStatusResponse>
            <apap:resultCode>OK</apap:resultCode>
        </apap:UpdateCallbackStatusResponse>
    </soap:Body>
</soap:Envelope>
");
            try
            {
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlElement.OuterXml);

                var nav = xmlElement.CreateNavigator();
                var nsmgr = this.GetAllNamespaces(doc);

                string xPathPrefixOutput = "/*[local-name() = 'Body']/*[local-name() = 'sendDocumentOmCallbackRequest']/*[local-name() = 'BestaetigeVersandEvent']/*[local-name() = 'bestaetigeVersandOutput']";
                string contractSummaryId = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'auftragId']", nsmgr).Value;

                var csEntity = await this.contractSummaryRepository.GetByKey(contractSummaryId);

                if ((this.hostingEnv.IsProduction() || this.hostingEnv.IsEnvironment("Test")) && this.cache.GetObject<bool>($"osf:callbacks#{contractSummaryId}") == false)
                {
                    string urlForCallbackOnStaging = this.settings.StagingCallbackUrl;
                    using (var httpClient = new HttpClient())
                    {
                        StringContent xmlContent = new StringContent(xmlElement.ToString(), Encoding.UTF8, "application/xml");
                        var stagingResp = await httpClient.PostAsync(urlForCallbackOnStaging, xmlContent);
                        if (stagingResp.IsSuccessStatusCode)
                        {
                            this.logger.LogInformation("Success forward xml callback: contract-summary to Staging Env.");
                        }
                        else
                        {
                            this.logger.LogWarning("Error forward xml callback: contract-summary to Staging Env: {Error}", await stagingResp.Content.ReadAsStringAsync());
                        }
                    }
                }
                else if (csEntity == null)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfCacheProblem);
                }

                var errorCheck = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'errorText']", nsmgr);
                string errorText = string.Empty;

                if (errorCheck != null)
                {
                    errorText = errorCheck.Value;
                }

                if (!string.IsNullOrEmpty(errorText))
                {
                    // this.SaveXMLtoBlob(xmlElement.OuterXml, EXmlDocumentType.CsCallbackError, contractSummaryId + "-" + Guid.NewGuid().ToString());
                    this.logger.LogWarning($"Callback error recieved from LIG: {errorText}");

                    throw new EasyException(ErrorCodes.Container.Osf.OsfInvalidCallback, errorText);
                }

                string xPathPrefixDocument = xPathPrefixOutput + "/*[local-name() = 'ausgabeDokumente']/*[local-name() = 'dokument']";
                string base64Pdf = nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'inhaltBase64']", nsmgr).Value;
                string docName = contractSummaryId + "_" + nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'name']", nsmgr).Value;

                this.logger.LogInformation($"Saveing document: {docName}");
                var docBytes = Convert.FromBase64String(base64Pdf);

                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.CallbackDocuments,
                    BlobName = docName,
                    ContentType = "application/pdf",
                    Data = docBytes,
                    Tags = new Dictionary<string, string>()
                    {
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Name, docName },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Date, DateTime.Now.ToString(Defaults.DefaultDateTimeFormatIso) },
                        { Light.Easy.Core.Storage.Azure.Domain.Constants.BlobTags.Id, contractSummaryId },
                    }
                });

                var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

                var savedId = response.Message.Id;

                OperationContextTyped<CsProcess> context = JsonConvert.DeserializeObject<OperationContextTyped<CsProcess>>(csEntity.Context);

                var op = new Easy.Domain.Security.OperationContext()
                {
                    Id = context.Id
                };

                csEntity.Callback = doc.SerializeToXmlString();
                csEntity.FileName = savedId;
                csEntity.CallbackDate = DateTime.Now;

                await this.CsCacheSave(csEntity);

                var document = new Document()
                {
                    Name = docName,
                    ContractSummaryId = contractSummaryId,
                    Content = base64Pdf,
                    ContentType = "application/pdf",
                    Type = Easy.Domain.Common.Enums.EDocumentType.contractsummary
                };

                await this.bus.Publish<IAddDocumentToOrder>(document);

                op.Model = document;

                if (context.Reaction != null)
                {
                    var order = context.GetModel();

                    document.OrderId = order.Id;

                    var res = await context.ReactAsync(this.bus, document);

                    if (res != null && res.Status != System.Net.WebExceptionStatus.Success)
                    {
                        this.logger.LogError(JsonConvert.SerializeObject(res));
                    }
                }
            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
            }

            return sb.ToString();
        }

        public async Task<Document> GetCallbackDocuByProcessId(Guid processId)
        {
            string processIdStr = processId.ToString();
            var contractSummary = await this.contractSummaryRepository.Query()
                .Where(x => x.ProcessId == processIdStr)
                .OrderByDescending(x => x.Created)
                .FirstOrDefaultAsync();

            if (contractSummary != null && !string.IsNullOrEmpty(contractSummary.ContractSummaryId) && !string.IsNullOrEmpty(contractSummary.FileName))
            {
                // download docu from blob storage via our message consumed by our storage micro svc
                var client = this.bus.CreateRequestClient<IBlobFileDownloadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Core.Storage.Azure.Domain.Constants.BlobContainerNames.CallbackDocuments,
                    BlobName = contractSummary.FileName,
                });

                Response<IBlobFileDownloadResponse> blobResponse;
                try
                {
                    blobResponse = await request.GetResponse<IBlobFileDownloadResponse>();
                }
                catch (Exception ex)
                {
                    this.logger.LogError(ex.ToString());
                    return null;
                }

                var document = new Document()
                {
                    Name = contractSummary.FileName,
                    ContractSummaryId = contractSummary.ContractSummaryId,
                    Content = Convert.ToBase64String(await blobResponse.Message.Data.Value),
                    ContentType = blobResponse.Message.ContentType,
                    Type = Easy.Domain.Common.Enums.EDocumentType.contractsummary
                };

                return document;
            }

            return null;
        }

        public string AssignDummyCustomerNumber(OrderDTO order)
        {
            var customerId = string.Empty;

            if (order.BrandId == BrandKeys.Vodafone)
            {
                customerId = this.GetDummyCustomerNumber(EContractSummaryUseCase.MobileCS);
            }
            else if (order.BrandId == BrandKeys.Cable)
            {
                customerId = this.GetDummyCustomerNumber(EContractSummaryUseCase.CableCS);
            }
            else if (order.BrandId == BrandKeys.Dsl || order.BrandId == BrandKeys.Tivano || order.BrandId == BrandKeys.Dsl2)
            {
                customerId = this.GetDummyCustomerNumber(EContractSummaryUseCase.FixedNetCS);
            }

            return customerId;
        }

        private string GetDummyCustomerNumber(EContractSummaryUseCase option)
        {
            if (option == EContractSummaryUseCase.MobileCS)
            {
                return new string('0', MaxLenMobileCustomer);
            }
            else if (option == EContractSummaryUseCase.CableCS)
            {
                return new string('0', MaxLenCableCustomer);
            }
            else if (option == EContractSummaryUseCase.FixedNetCS)
            {
                return new string('0', MaxLenFixedCustomer);
            }

            return string.Empty;
        }

        public static CableContractTypeLegalPartnerId GetCableLegalPartner(CsOrder order)
        {
            CableContractTypeLegalPartnerId result = CableContractTypeLegalPartnerId.VKD;

            switch (order.Selection.Children[0].BusinessUnitId)
            {
                case CableBusinessUnitId.VKD:
                    result = CableContractTypeLegalPartnerId.VKD;
                    break;
                case CableBusinessUnitId.UMEHSN:
                    result = CableContractTypeLegalPartnerId.UnityHE;
                    break;
                case CableBusinessUnitId.UMEKBW:
                    result = CableContractTypeLegalPartnerId.UnityBW;
                    break;
                case CableBusinessUnitId.UMENRW:
                    result = CableContractTypeLegalPartnerId.UnityNRW;
                    break;
            }

            return result;
        }

        public static string AssignCorrectKundennummerArt(CsOrder order) // ultimately this will be called twice if MBC cable
        {
            string result = nameof(EContractSummaryCustomerType.NULL);

            switch (order.Selection.Children[0].BusinessUnitId)
            {
                case CableBusinessUnitId.VKD:
                    result = nameof(EContractSummaryCustomerType.VKD);
                    break;
                case CableBusinessUnitId.UMEHSN:
                    result = nameof(EContractSummaryCustomerType.UnityHE);
                    break;
                case CableBusinessUnitId.UMEKBW:
                    result = nameof(EContractSummaryCustomerType.UnityBW);
                    break;
                case CableBusinessUnitId.UMENRW:
                    result = nameof(EContractSummaryCustomerType.UnityNW);
                    break;
                case CableBusinessUnitId.UNKNOWN: // In some cases when a tariff is not available, also the business unit is unknown
                    result = nameof(EContractSummaryCustomerType.NULL);
                    break;
            }

            return result;
        }

        private async Task<OMTypeClient> InitClientAsync()
        {
            string ligUrl = this.settings.Lig.LigUrl;

            bool passCert = this.settings.Lig.Certificate.UseCert;

            BasicHttpsBinding l_Binding = new BasicHttpsBinding(BasicHttpsSecurityMode.Transport);

            if (passCert)
            {
                l_Binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Certificate; // not needed proxy will do it for us
            }

            CustomBinding binding = new CustomBinding(l_Binding);
            MessageEncodingBindingElement l_EncodingElement = binding.Elements.Find<MessageEncodingBindingElement>();
            l_EncodingElement.MessageVersion = MessageVersion.CreateVersion(EnvelopeVersion.Soap12, AddressingVersion.None);

            var endpoint = new EndpointAddress(ligUrl); // https://ext.vfdelig-viplab.vodafone.com:6082/vf/de/lig3/eecc/om

            OMTypeClient client = new OMTypeClient(binding, endpoint);

            if (passCert)
            {
                X509Certificate2 certificate = new X509Certificate2(this.settings.Lig.Certificate.CertName, this.settings.Lig.Certificate.CertPass);
                client.ClientCredentials.ClientCertificate.Certificate = certificate;
                client.ClientCredentials.ServiceCertificate.DefaultCertificate = certificate;
            }

            client.ChannelFactory.Endpoint.EndpointBehaviors.Add(new Soap.LightEndpointBehavior(this.serviceProvider));

            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication = new System.ServiceModel.Security.X509ServiceCertificateAuthentication();

            client.ChannelFactory.Credentials.ServiceCertificate.SslCertificateAuthentication.CertificateValidationMode = System.ServiceModel.Security.X509CertificateValidationMode.None;

            await client.OpenAsync();

            return client;
        }

        private XmlNamespaceManager GetAllNamespaces(XmlDocument xDoc)
        {
            XmlNamespaceManager result = new XmlNamespaceManager(xDoc.NameTable);
            XPathNavigator xNav = xDoc.CreateNavigator();
            while (xNav.MoveToFollowing(XPathNodeType.Element))
            {
                IDictionary<string, string> localNamespaces = xNav.GetNamespacesInScope(XmlNamespaceScope.Local);
                foreach (var localNamespace in localNamespaces)
                {
                    string prefix = localNamespace.Key;
                    if (string.IsNullOrEmpty(prefix))
                    {
                        prefix = "DEFAULT";
                    }

                    result.AddNamespace(prefix, localNamespace.Value);
                }
            }

            return result;
        }

        public async Task<LigDataModel> SendRequestToLig(
            KommunikationsKonfiguration kommunikationsKonfiguration,
            KommunikationsAuftrag kommunikationsAuftrag,
            cs cs,
            OperationContextTyped<CsProcess> context,
            ConfirmSummaryRequestModel confirm = null)
        {
            if (kommunikationsKonfiguration.archiv && this.hostingEnv.IsStaging())
            {
                throw new EasyException(ErrorCodes.Container.Osf.OsfContractSummaryConfirmationNotAllowedOnStage);
            }

            LigDataModel inner = new LigDataModel();

            Task<SendDocumentResponse1> task;

            new CustomerMapper().Apply(kommunikationsAuftrag, cs, context.GetModel(), confirm);

            var client = await this.InitClientAsync();

            using (var scope = new OperationContextScope(client.InnerChannel))
            {
                System.ServiceModel.OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
                {
                    Headers =
                        {
                            { "CallbackName", this.callbackUrl },
                            { "CallbackServiceName", this.callbackUrl },
                            { "quellenId", "EASYPORTAL" },
                            { "Auftraggeber", "99999999" }, // DO NOT HARD CODE VOID dynamic
                        },
                };

                XmlSerializer xmlserializer = new XmlSerializer(cs.GetType());
                StringBuilder sb = new StringBuilder();
                using XmlWriter writer = XmlWriter.Create(sb);
                xmlserializer.Serialize(writer, cs);
                writer.Close();

                inner.Xml = sb.ToString();

                inner.Xml = inner.Xml.Replace("</Sliding>", "</SlidingPrice>");

                var doc = new XmlDocument();
                doc.LoadXml(inner.Xml);
                var el = doc.DocumentElement;
                var versendeDokumentInput = new VersendeDokumentInput()
                {
                    kommunikationsKonfiguration = kommunikationsKonfiguration,
                    kommunikationsAuftrag = new KommunikationsAuftrag()
                    {
                        version = kommunikationsAuftrag.version,
                        applikationsId = kommunikationsAuftrag.applikationsId,
                        MasterData = kommunikationsAuftrag.MasterData,
                        Inhalt = kommunikationsAuftrag.Inhalt,
                        orderModell = new OrderModellType()
                        {
                            Any = new XmlElement[] { el },
                        },
                    },
                };

                var documentRequest = new sendDocumentRequest()
                {
                    VersendeDokumentInput = versendeDokumentInput,
                    CallbackServiceName = this.callbackUrl,
                };

                var sh = new SecurityHeaderType()
                {
                };

                var am = new AppMonDetailsType()
                {
                    bpId = "AAA",
                    bpName = "BBB",
                    callingApp = "EASYPORTAL",
                    initiator = this.hostingEnv.IsEnvironment("Production") ? "83.169.48.76" : "83.169.48.67",
                    boId = "0",
                };

                task = client.SendDocumentAsync(sh, am, documentRequest);
            }

            SendDocumentResponse1 res = null;

            try
            {
                res = await task;
            }
            catch (Exception ex)
            {
                throw new EasyException(ErrorCodes.Container.Osf.RemoteCsFailed, ex);
            }

            inner.ContractId = res.sendDocumentResponse.VersendeDokumentOutput.auftragId;

            await this.cache.SetObjectAsync($"osf:callbacks#{inner.ContractId}", true, 12 * 60);

            if (!kommunikationsKonfiguration.archiv)
            {
                this.logger.LogInformation("Created new Request to LIG");
            }
            else
            {
                this.logger.LogInformation("Confirmed Request to LIG");
            }

            // 2025-04-02 sm: https://lightds.atlassian.net/browse/LDEV-2005
            this.ApplyCustomerNumber(kommunikationsAuftrag, cs);

            if (!kommunikationsKonfiguration.archiv) // we create lig request so arhive is false
            {
                string voId;
                if (context.Principal.Username != null)
                    voId = context.Principal.Username.Length > 8 ? context.Principal.Username.Substring(0, 8) : context.Principal.Username;
                else
                    voId = context.Principal.VoId;

                context.Principal = null;
                Domain.Entities.ContractSummary csCache = new Domain.Entities.ContractSummary()
                {
                    ContractSummaryId = inner.ContractId,
                    ProcessId = context.Id.ToString(),
                    Request = JsonConvert.SerializeObject(ContractSummaryRequestModel.FromRequest(kommunikationsKonfiguration, cs, kommunikationsAuftrag)),
                    Response = res.SerializeToXmlString(),
                    VoId = voId,
                    Created = DateTime.Now,
                    Context = JsonConvert.SerializeObject(context)
                };

                await this.CsCacheSave(csCache, true);
            }
            else // its confirmation => we re-save the request / response and new contract summary id (ArchivedContractSummaryId) based on the Old (confirm.ContractSummaryId)
            {
                Domain.Entities.ContractSummary csEntity = await this.contractSummaryRepository.GetByKey(confirm.ContractSummaryId);
                csEntity.ArhivedDate = DateTime.Now;
                csEntity.ArchivedContractSummaryId = inner.ContractId;
                csEntity.Request = JsonConvert.SerializeObject(ContractSummaryRequestModel.FromRequest(kommunikationsKonfiguration, cs, kommunikationsAuftrag));
                csEntity.Response = res.SerializeToXmlString();

                await this.CsCacheSave(csEntity);
            }

            return inner;
        }

        /// <summary>
        /// Will assign a dummy customer number depending on the use case if the rules for length are not met.
        /// </summary>
        /// <param name="ka"><see cref="KommunikationsAuftrag"/>.</param>
        /// <param name="cs"><see cref="cs"/>.</param>
        private void ApplyCustomerNumber(KommunikationsAuftrag ka, cs cs)
        {
            try
            {
                if (ka.MasterData.DispatchInfo.Receiver.MultiKundennummern != null)
                {
                    ka.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer = ka.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer.Take(1).ToArray();
                }
                else
                {
                    if (cs.MobilePostPaid != null)
                    {
                        if (string.IsNullOrEmpty(ka.MasterData.DispatchInfo.Receiver.Kundennummer) || ka.MasterData.DispatchInfo.Receiver.Kundennummer.Length > MaxLenMobileCustomer)
                        {
                            ka.MasterData.DispatchInfo.Receiver.Kundennummer = this.GetDummyCustomerNumber(EContractSummaryUseCase.MobileCS);
                        }
                    }

                    if (cs.FixedNet != null)
                    {
                        if (string.IsNullOrEmpty(ka.MasterData.DispatchInfo.Receiver.Kundennummer) || ka.MasterData.DispatchInfo.Receiver.Kundennummer.Length > MaxLenFixedCustomer)
                        {
                            ka.MasterData.DispatchInfo.Receiver.Kundennummer = this.GetDummyCustomerNumber(EContractSummaryUseCase.FixedNetCS);
                        }
                    }

                    if (cs.Cable != null)
                    {
                        if (string.IsNullOrEmpty(ka.MasterData.DispatchInfo.Receiver.Kundennummer) || ka.MasterData.DispatchInfo.Receiver.Kundennummer.Length > MaxLenCableCustomer)
                        {
                            ka.MasterData.DispatchInfo.Receiver.Kundennummer = this.GetDummyCustomerNumber(EContractSummaryUseCase.CableCS);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Log.Error(ex.ToDetailedString());
            }
        }

        public async Task CsCacheSave(Domain.Entities.ContractSummary csEntity, bool insert = false)
        {
            if (insert)
            {
                await this.contractSummaryRepository.Add(csEntity);
            }
            else
            {
                await this.contractSummaryRepository.Update(csEntity);
            }
        }

        public Tuple<LigReference.ItemsChoiceType[], string[]> GetReceiverItems(CustomerDTO customer)
        {
            LigReference.ItemsChoiceType[] itemsChoiceTypes = new LigReference.ItemsChoiceType[3];
            string[] values = new string[3];

            // do not delete
            // if (customer.CustomerType == ECustomerType.business)
            // {
            //    itemsChoiceTypes[0] = LigReference.ItemsChoiceType.Anrede;
            //    itemsChoiceTypes[1] = LigReference.ItemsChoiceType.Firmenname;
            //    itemsChoiceTypes[2] = LigReference.ItemsChoiceType.Namenszusatz;

            // values[0] = SalutationDe.Firma;
            //    values[1] = customer.Firstname;
            //    values[2] = customer.Surname;
            // }
            // else
            // {
            //    itemsChoiceTypes[0] = LigReference.ItemsChoiceType.Anrede;
            //    itemsChoiceTypes[1] = LigReference.ItemsChoiceType.Vorname;
            //    itemsChoiceTypes[2] = LigReference.ItemsChoiceType.Nachname;

            // values[0] = customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs;
            //    values[1] = customer.Firstname;
            //    values[2] = customer.Surname;
            // }

            // temp logic
            itemsChoiceTypes[0] = LigReference.ItemsChoiceType.Anrede;
            itemsChoiceTypes[1] = LigReference.ItemsChoiceType.Vorname;
            itemsChoiceTypes[2] = LigReference.ItemsChoiceType.Nachname;

            values[0] = customer.CustomerType == ECustomerType.business ? SalutationDe.Firma : (customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? SalutationDe.Mr : SalutationDe.Mrs);
            values[1] = customer.Firstname;
            values[2] = customer.Surname;

            return Tuple.Create(itemsChoiceTypes, values);
        }

        public string GetCustomerTypeCS(CustomerDTO customer)
        {
            string custType;
            if (customer.CustomerType == ECustomerType.business)
            {
                custType = nameof(EKundenklasse.OSFB);
            }
            else if (customer.CustomerType == ECustomerType.soho)
            {
                custType = nameof(EKundenklasse.OSFS);
            }
            else
            {
                custType = nameof(EKundenklasse.OSFC);
            }

            return custType;
        }
    }

    public class CustomerMapper
    {
        private bool inConfirmation;

        public void Apply(
            KommunikationsAuftrag ka,
            cs cs,
            CsProcess process,
            ConfirmSummaryRequestModel confirm = null)
        {
            this.inConfirmation = confirm != null;

            this.ApplyCustomerNumber(ka, process, confirm);

            if (this.inConfirmation)
            {
                this.ApplyOrderNumber(cs, process, confirm);
            }
        }

        private void ApplyCustomerNumber(
            KommunikationsAuftrag kommunikationsAuftrag,
            CsProcess process,
            ConfirmSummaryRequestModel confirm = null)
        {
            // v.g. this long if was added -> case was -> otelo login, crosseling vf , otelo is never part of CS so the case will never be MultiKundennummern
            if (process.IsCrossSelling &&
                kommunikationsAuftrag.MasterData != null
                 && kommunikationsAuftrag.MasterData.DispatchInfo != null
                    && kommunikationsAuftrag.MasterData.DispatchInfo.Receiver != null
                    && kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.MultiKundennummern != null)
            {
                List<DispatchInfoTypeReceiverMultiKundennummernKundennummer> all =
                    new List<DispatchInfoTypeReceiverMultiKundennummernKundennummer>(kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer);

                var parent = all.Where(x => x.art == CustomerMapper.FindCustomerType(BrandKeys.Vodafone)).First();

                parent.Value = process.GetCustomerId();
            }

            if (this.NeedsCustomerId(process))
            {
                if (process.NeedsCustomerId && process.HasBrandOnly(BrandKeys.Vodafone))
                {
                    // get for vf only
                    var cid = process.GetCustomerId(BrandKeys.Vodafone);

                    // ensure length
                    if (!string.IsNullOrEmpty(cid) && cid.Length <= LigService.MaxLenMobileCustomer)
                    {
                        kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.Kundennummer = cid;
                    }
                }

                // if null leave it empty
                kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.Kundennummer = process.GetCustomerId() ?? kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.Kundennummer;
            }
        }

        private bool NeedsCustomerId(CsProcess process)
        {
            if (process.HasActivationTypeOnly(EActivationType.bookService)
                || process.HasActivationTypeOnly(EActivationType.updateContract)
                || process.HasActivationTypeOnly(EActivationType.partnerCardPortation)
                || process.HasActivationTypeOnly(EActivationType.partnerCard)
                || process.HasActivationTypeOnly(EActivationType.multiSimBooking)
                || process.HasActivationTypeOnly(EActivationType.dcChangePartnerCard)
                || process.HasSmartTechOneNumberExCustomer()
                || process.NeedsCustomerId)
            {
                return true;
            }

            return false;
        }

        public static string FindCustomerType(string brandId)
        {
            var type = EContractSummaryCustomerType.BAN;

            if (brandId == BrandKeys.Vodafone)
            {
                type = EContractSummaryCustomerType.BAN;
            }
            else if (brandId == BrandKeys.Cable)
            {
                type = EContractSummaryCustomerType.VKD;
            }
            else if (brandId == BrandKeys.Dsl || brandId == BrandKeys.Tivano || brandId == BrandKeys.Dsl2)
            {
                type = EContractSummaryCustomerType.CCB;
            }

            return type.ToString();
        }

        private void ApplyOrderNumber(
            cs cs,
            CsProcess process = null,
            ConfirmSummaryRequestModel confirm = null)
        {
            foreach (var o in process.Orders)
            {
                var confirmation = confirm.Orders.Where(x => x.OrderId == o.Id).FirstOrDefault();

                // parent orders can be not present in the confirmation
                if (confirmation == null && o.Id != Guid.Empty)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfContractSummaryConfirmationMissing);
                }

                // parent orders no confirm
                if (confirmation == null && o.Id == Guid.Empty)
                {
                    continue;
                }

                var container = cs.GetContainer(o.BrandId);

                if (container != null && confirmation != null)
                {
                    container.OrderNumber = confirmation.OrderNumber;
                }
            }
        }
    }
}
