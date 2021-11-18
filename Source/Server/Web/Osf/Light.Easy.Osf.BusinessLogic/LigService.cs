namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Claims;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Xml.XPath;
    using Light.Easy.Core.Storage.Azure.Domain;
    using Light.Easy.Core.Storage.Azure.Domain.Messaging;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Domain.Messaging.Abstractions;
    using Light.Easy.Domain.Shared.Error;
    using Light.Easy.Domain.Shared.Models;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Light.Easy.Osf.Domain.Settings;
    using LigReference;
    using MassTransit;
    using Microsoft.AspNetCore.Hosting;
    using Microsoft.AspNetCore.Http;
    using Microsoft.Extensions.Configuration;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;
    using Newtonsoft.Json;
    using static Light.Easy.Domain.Common.Constants;

    internal class LigService : ILigService
    {
        private readonly OsfSettings settings;
        private readonly string callbackUrl;
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<LigService> logger;
        private readonly IBus bus;
        private readonly ICache cache;
        private readonly IHttpContextAccessor httpContextAccessor;
        private readonly IHostingEnvironment hostingEnv;

        public LigService(IOptions<OsfSettings> settings, IConfiguration configuration, IServiceProvider serviceProvider, ILogger<LigService> logger, IBus bus, ICache cache, IHttpContextAccessor httpContextAccessor, IHostingEnvironment hostingEnv)
        {
            this.settings = settings.Value;
            this.callbackUrl = this.settings.Lig.CallbackUrl;

            this.serviceProvider = serviceProvider;
            this.logger = logger;
            this.bus = bus;
            this.cache = cache;
            this.httpContextAccessor = httpContextAccessor;
            this.hostingEnv = hostingEnv;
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

        public async Task<LigDataModel> SendDocumentMobile(cs cs, string contractId = null, OrderDTO order = null)
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                useCase = "MobileCS", //check this it was not there before
                mandant = Mandant.MMC, // this is correct but it needs to be dynamic based on the if it is an existing customer or not           
                archiv = contractId == null ? false : true,
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + order.Id.ToString() + "-CS",
                kostenTraeger = " EASYPORTAL",
                suppressionBestaetigeVersandEvent = false, //this is ok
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
                            Kundennummer = contractId == null ? "000000000" : contractId,
                            KundennummerArt = "BAN",
                            Kundenklasse = nameof(EKundenklasse.MFR),// KIAS-Kundensegment für Privatkunden (mit 1260_InfoMail_CCC eingeführt). correct
                            EmailAddress = order != null ? order.Customer.Email : "stefanm.michev@lightds.de", //check if it is possible to remove it in general
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            Ort = order.Customer.Address.City,// probably this should be the delivery address!!!!! used to be DUMMY BASED ON DOCU
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Nachname },//check if this can be gone or modified
                            Items = new string[] { order.Customer.Address.City },// here the city is needed it can not be null at least in the array area
                            //check how this section is done in dsl !!!!!
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs);
        }

        public async Task<LigDataModel> SendDocumentFixed(cs cs, OrderDTO order = null)
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.A, // this is correct but it needs to be dynamic based on the if it is an exsiting customer or not 
                useCase = "FixedNetCS",
                archiv = false, // here we  check in easy3 parser for the customer/contractid value
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + order.Id.ToString() + "-contractSummary",
                kostenTraeger = " EASYPORTAL",
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "EASYPORTAL", //used to be COM
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "000000000000",
                            KundennummerArt = "CCB", //it was missing
                            Kundenklasse = nameof(EKundenklasse.VE), //Vodafone-Privatkunden (Massenmarkt)     used to be KDR
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            EmailAddress = order != null ? order.Customer.Email : "", // try if it is possible to skip it if it is null
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Vorname, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { order.Customer.Salutation == Easy.Domain.Common.Enums.ESalutation.male ? "Herr" : "Frau", order.Customer.Firstname, order.Customer.Surname },
                            Strasse = order == null ? "Street" : order.Customer.Address.Street,
                            Hausnummer = order == null ? "NR" : order.Customer.Address.Nr,
                            Ort = order == null ? "City" : order.Customer.Address.City,
                            PLZ = order == null ? "1234" : order.Customer.Address.Zip,
                            Land = "Deutschland",
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            /*
             var cs = new cs()
            {
                ContractSummaryId = "1231234",
                FixedNet = new csFixedNet()
                {
                    Package = new FixedNetContractType[]
                    {
                        new FixedNetContractType()
                        {
                            PackageType = FixedNetContractTypePackageType.PhoneDSL,
                            Tariff = new FixedNetContractTypeTariff[]
                            {
                                new FixedNetContractTypeTariff()
                                {
                                    TechType = "PI064",
                                    Name = "Red Internet 16 DSL",
                                    Volume = new VolumeType[]
                                    {
                                        new VolumeType()
                                        {
                                            Type = VolumeTypeType.Data,
                                            VolumeType1 = VolumeTypeVolumeType.Flatrate,
                                        },
                                        new VolumeType()
                                        {
                                            Type = VolumeTypeType.Calls,
                                            VolumeType1 = VolumeTypeVolumeType.Usage,
                                            NetworkType = VolumeTypeNetworkType.mobile,
                                            PriceNoTax = 0.167m,
                                            PriceIncTax = 0.199m,
                                            Unit = VolumeTypeUnit.Minute,
                                        },
                                        new VolumeType()
                                        {
                                            Type = VolumeTypeType.Calls,
                                            VolumeType1 = VolumeTypeVolumeType.Usage,
                                            NetworkType = VolumeTypeNetworkType.fixednet,
                                            PriceNoTax = 0.0242m,
                                            PriceIncTax = 0.029m,
                                            Unit = VolumeTypeUnit.Minute,
                                        },
                                    },
                                    MinimumRuntime = new RuntimeType()
                                    {
                                        Amount = "24",
                                        PeriodType = RuntimeTypePeriodType.Month,
                                    },
                                    CancellationPeriod = new RuntimeType()
                                    {
                                        Amount = "3",
                                        PeriodType = RuntimeTypePeriodType.Month,
                                    },
                                    PriceInfo = new PriceInfoType()
                                    {
                                        SlidingPrice = new SlidingPriceType[]
                                        {
                                            new SlidingPriceType()
                                            {
                                                StartingMonth = "1",
                                                MonthlyPriceNoTax = 21.0m,
                                                MonthlyPriceIncTax = 24.99m,
                                            },
                                        },
                                    },
                                    Bandwidth = new FixedNetProductTypeBandwidth()
                                    {
                                        ItemsElementName = new Domain.DocumentModels.ItemsChoiceType[] { Domain.DocumentModels.ItemsChoiceType.MainProductCode, Domain.DocumentModels.ItemsChoiceType.AccessTechnology, Domain.DocumentModels.ItemsChoiceType.BandwidthCode },
                                        Items = new object[] { "I1204", "ADSL", "V018C" },
                                    },
                                },
                            },
                            Totals = new PriceInfoType()
                            {
                                SlidingPrice = new SlidingPriceType[]
                                {
                                    new SlidingPriceType()
                                    {
                                         StartingMonth = "1",
                                         MonthlyPriceNoTax = 21.0m,
                                         MonthlyPriceIncTax = 24.99m,
                                    },
                                },
                            },
                        },
                    },
                },
            };
             */

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs);
        }

        public async Task<LigDataModel> SendDocumentCable(cs cs, string contractId = null, OrderDTO order = null)
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.KD, // another case for unity make it dynamic
                useCase = "CableCS",
                archiv = false, // fix this after u get the contract
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + order.Id.ToString() + "-contractSummary",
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
                            KundennummerArt = this.AssignCorrectKundennummerArt(order), 
                            Kundenklasse = order.Selection.Children[0].BusinessUnitId.Contains("UME")? nameof(EKundenklasse.UMC) : nameof(EKundenklasse.KDR), // for unity a brand new case -->  UMC     ----- UnityMedia für Privatkunden
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { string.Empty, "DUMMY" }, //check dsl
                            Ort = "DUMMY", //once w ehave the order in the method add city otherwise "DUMMY"
                        },
                        //Briefdatum = new DateTime(2020, 12, 10), check docu text --> if not present OM takes the date of document generation.
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs);
        }

        public async Task<LigDataModel> SendDocumentTv(cs cs)
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.KD,
                useCase = "CableCS",
                archiv = false,
                kommunikationDurchfuehren = true,
                quellenId = "WSS_dev2b",
                auftraggeber = "CT",
                externeId = "ae9ecf43-5aaf-4b3c-925c-1e26a5785803",
                kostenTraeger = " CT",
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "WSS_dev2b",
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "131865175",
                            KundennummerArt = "VKD",
                            Kundenklasse = "KDR",
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            EmailAddress = "stefan.michev@lightds.de",
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { string.Empty, "UNBEKANNT" },
                            Ort = "UNBEKANNT",
                        },
                        Briefdatum = new DateTime(2020, 12, 10),
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            /*
            var cs = new cs()
            {
                ContractSummaryId = "1231234",
                Cable = new CableContractType[]
                {
                    new CableContractType()
                    {
                        PackageType = CableContractTypePackageType.TV,
                        LegalPartnerId = CableContractTypeLegalPartnerId.VKD,
                        Tariff = new CableContractTypeTariff[]
                        {
                            new CableContractTypeTariff()
                            {
                                TechType = "Dummy",
                                Name = string.Empty,
                                Feature = new string[]
                                {
                                    "Große Auswahl an SD- und HD-Sendern sowie die größte Mediathek Deutschlands auch unterwegs mit der GigaTV-App",
                                    "Zugriff auf die Videothek & ausgewählte Streaming-Dienste wie Netflix",
                                    "1-TB-Festplatte für bis zu 600 Stunden Aufnahmen",
                                    "Damit alles gut läuft,brauchst Du eine dauerhafte Internet-Verbindung mit mindestens 10 Mbit/s.",
                                    "Zum Empfang aller Sender brauchst Du einen Anschluss an unser modernisiertes Breitbandnetz mit 862 Mhz.",
                                },
                                MinimumRuntime = new RuntimeType()
                                {
                                    Amount = "24",
                                    PeriodType = RuntimeTypePeriodType.Month,
                                },
                                CancellationPeriod = new RuntimeType()
                                {
                                    Amount = "3",
                                    PeriodType = RuntimeTypePeriodType.Month,
                                },
                                PriceInfo = new PriceInfoType()
                                {
                                    SlidingPrice = new SlidingPriceType[]
                                    {
                                        new SlidingPriceType()
                                        {
                                            StartingMonth = "1",
                                            MonthlyPriceIncTax = 0.00m,
                                        },
                                    },
                                    OneTimeTotalIncTax = 0.00m,
                                },
                            },
                        },
                        Totals = new PriceInfoType()
                        {
                            SlidingPrice = new SlidingPriceType[]
                            {
                                new SlidingPriceType()
                                {
                                    StartingMonth = "1",
                                    MonthlyPriceIncTax = 0.00m,
                                },
                            },
                            OneTimeTotalIncTax = 0.00m,
                        },
                    },
                },
            };
            */

            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs);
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

            return await this.SendRequestToLig(data.communicationConfiguration,
                data.communicationOrder,
                data.cs);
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
                string contractId = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'auftragId']", nsmgr).Value;

                var errorCheck = nav.SelectSingleNode(xPathPrefixOutput + "/*[local-name() = 'errorText']", nsmgr);
                string errorText = "";

                if (errorCheck != null)
                {
                    errorText = errorCheck.Value;
                }

                if (!string.IsNullOrEmpty(errorText))
                {
                    this.logger.LogWarning($"Callback error recieved from LIG: {errorText}");
                }

                string xPathPrefixDocument = xPathPrefixOutput + "/*[local-name() = 'ausgabeDokumente']/*[local-name() = 'dokument']";
                string base64Pdf = nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'inhaltBase64']", nsmgr).Value;
                string docName = contractId + "_" + nav.SelectSingleNode(xPathPrefixDocument + "/*[local-name() = 'name']", nsmgr).Value;

                this.logger.LogInformation($"Saveing document: {docName}");
                var docBytes = Convert.FromBase64String(base64Pdf);

                var client = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                using var request = client.Create(new
                {
                    ContainerName = Constants.BlobContainerNames.CallbackDocuments,
                    BlobName = docName,
                    ContentType = "application/pdf",
                    Data = docBytes
                });

                var response = await request.GetResponse<IBlobFileUploadResponse<string>>();

                var savedId = response.Message.Id;

                //return "";
                //string voId = (this.httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity).FindFirst(Easy.Domain.Common.EasyClaimTypes.Dealer.Void).Value;
                string voId = "99999999";
                ContractSummaryCache csCache = await this.cache.HashGetAsync<ContractSummaryCache>(ContractSummaryCache.HashKey, new ContractSummaryCache(contractId, voId).Key);

                if (csCache == null)
                {
                    throw new EasyException(ErrorCodes.Container.Osf.OsfCacheProblem);
                }

                if (csCache != null)
                {
                    var op = new Easy.Domain.Security.OperationContext()
                    {
                        Id = csCache.Context.Id
                    };

                    csCache.ResponseFromLigCallback = doc;
                    await this.cache.SetObjectAsync(csCache);

                    var document = new Document()
                    {
                        Name = docName,
                        ContractSummaryId = csCache.ContractId,
                        Content = base64Pdf,
                        ContentType = "application/pdf",
                        Type = Easy.Domain.Common.Enums.EDocumentType.contractsummary
                    };

                    await this.bus.Publish<IAddDocumentToOrder>(document);

                    op.Model = document;

                    if (csCache.Context.Reaction != null)
                    {
                        var order = JsonConvert.DeserializeObject<ProcessDTO>(csCache.Context.Model.ToString());
                        document.OrderId = order.Id;

                        var test = JsonConvert.SerializeObject(document);

                        csCache.Context.React(document);
                    }
                }

            }
            catch (Exception ex)
            {
                this.logger.LogError(ex.ToString());
            }

            return sb.ToString();
        }

        public async Task SaveXMLtoBlob(object data, bool request, string processId)
        {
            try
            {
                XmlSerializer xmlserializer = new XmlSerializer(data.GetType());
                StringBuilder sb = new StringBuilder();
                XmlWriter writer = XmlWriter.Create(sb);
                xmlserializer.Serialize(writer, data);
                writer.Close();

                var busRequestClient = this.bus.CreateRequestClient<IBlobFileUploadRequest>();

                var encoding = new UnicodeEncoding();
                var rawXMLForBlob = encoding.GetBytes(sb.ToString());

                using var req = busRequestClient.Create(new
                {
                    ContainerName = Constants.BlobContainerNames.ContractSummaryXMLs,
                    BlobName = (request ? "csRequest_" : "csResponse_") + processId,
                    ContentType = "application/soap+xml",
                    Data = rawXMLForBlob
                });

                var response = await req.GetResponse<IBlobFileUploadResponse<string>>();
                var savedId = response.Message.Id;
            }
            catch (Exception e)
            {
                throw e;
            }
        }

        public async Task<LigDataModel> SendDocumentMulti(cs cs, string contractId = null, ProcessDTO order = null)
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.MMC, //  currently in their system for converged cs this is not correct
                useCase = "ConvergedCS",
                archiv = contractId == null ? false : true,
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "EP-" + (order != null ? order.Id.ToString() : "") + "-cs-multi", //check in easy3, it can not be the orderid we have more than1
                kostenTraeger = "EASYPORTAL"
                // suppressionBestaetigeVersandEvent = false,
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
                            Kundennummer = "0", //always zero since we have multicustomerid
                            KundennummerArt = "MULTI",
                            MultiKundennummern = new DispatchInfoTypeReceiverMultiKundennummern()
                            {
                                Kundennummer = new DispatchInfoTypeReceiverMultiKundennummernKundennummer[order.Orders.Count]
                            },
                            // MSISDN = "GSM15770087258",
                            Kundenklasse = nameof(EKundenklasse.MFR), //this is not probably correct but we need to find it it is not in the documentation for multi,probably this should be an array of many values
                                                  // EmailAddress = order != null ? order.Customer.Email : "krastan.petrov@lightds.de",
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            Ort = order != null ? order.Orders[0].Customer.Address.City : "DUMMY",
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { "DUMMY" }, //CHECK DSL FOR THE LAST TWO PROPS
                        },
                        Briefdatum = DateTime.Now
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            for (int i = 0; i < order.Orders.Count; i++)
            {
                kommunikationsAuftrag.MasterData.DispatchInfo.Receiver.MultiKundennummern.Kundennummer[i] = new DispatchInfoTypeReceiverMultiKundennummernKundennummer()
                {
                    art = FindCustomerType(order.Orders[i]),
                    Value = AssignDummyCustomerNumber(order.Orders[i])  // fix eventually for activation
                };
            }


            return await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs);
        }

        public string FindCustomerType(OrderDTO order)
        {
            var type = EContractSummaryCustomerType.BAN;

            if (order.BrandId == BrandKeys.Vodafone)
            {
                type = EContractSummaryCustomerType.BAN;
            }
            else if (order.BrandId == BrandKeys.Cable)
            {
                type = EContractSummaryCustomerType.VKD;
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                type = EContractSummaryCustomerType.CCB;
            }

            return type.ToString();
        }

        public string AssignDummyCustomerNumber(OrderDTO order)
        {
            var customerId = "";

            if (order.BrandId == BrandKeys.Vodafone)
            {
                customerId = "000000000";
            }
            else if (order.BrandId == BrandKeys.Cable)
            {
                customerId = "000000000"; //check this
            }
            else if (order.BrandId == BrandKeys.Dsl)
            {
                customerId = "000000000000";
            }

            return customerId;
        }

        public string AssignCorrectKundennummerArt(OrderDTO order) //ultimately this will be called twice if MBC cable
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
                case CableBusinessUnitId.UNKNOWN: //In some cases when a tariff is not available, also the business unit is unknown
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

            var endpoint = new EndpointAddress(ligUrl); // https://vfdelig.mvtc.vodafone.com:6082/vf/de/lig3/eecc/om

            OMTypeClient client = new OMTypeClient(binding, endpoint);

            if (passCert)
            {
                // security => // not needed proxy will do it for us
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

        public async Task<LigDataModel> SendRequestToLig(KommunikationsKonfiguration kommunikationsKonfiguration, KommunikationsAuftrag kommunikationsAuftrag, cs cs)
        {
            LigDataModel inner = new LigDataModel();

            try
            {
                Task<SendDocumentResponse1> task;

                var client = await this.InitClientAsync();
                SendDocumentResponse1 res = null;
                try
                {
                    using (var scope = new OperationContextScope(client.InnerChannel))
                    {
                        OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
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

                        var doc = new XmlDocument();
                        doc.LoadXml(sb.ToString());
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

                        this.SaveXMLtoBlob(documentRequest, true, cs.ContractSummaryId); // do not await it else => OperationContext scope disposed out of order exception

                        var sh = new SecurityHeaderType()
                        {
                        };

                        var am = new AppMonDetailsType()
                        {
                            bpId = "AAA",
                            bpName = "BBB",
                            callingApp = "EASYPORTAL",
                            initiator = this.hostingEnv.IsProduction() ? "83.169.48.76" : "83.169.48.67",
                            boId = "0",
                        };

                        task = client.SendDocumentAsync(sh, am, documentRequest);
                    }

                    res = await task;
                }
                catch (Exception e)
                {
                    if (e.Message.Contains("out of order"))
                    {
                        // ingore the ex
                    }
                    else
                    {
                        throw;
                    }
                }

                inner.ContractId = res.sendDocumentResponse.VersendeDokumentOutput.auftragId;
                this.SaveXMLtoBlob(res, false, cs.ContractSummaryId);

                this.logger.LogInformation("Created new Request to LIG");

                string voId = (this.httpContextAccessor.HttpContext.User.Identity as ClaimsIdentity).FindFirst(Easy.Domain.Common.EasyClaimTypes.Dealer.Void).Value;
                ContractSummaryCache csCache = new ContractSummaryCache(inner.ContractId, voId)
                {
                    RequestToLig = new ContractSummaryModel()
                    {
                        cs = cs,
                        communicationConfiguration = kommunikationsKonfiguration,
                        communicationOrder = kommunikationsAuftrag
                    },
                    ResponseFromLig = this.SerializeObjectToXmlDocument(res)
                };
                await this.cache.HashSetAsync(ContractSummaryCache.HashKey, csCache.Key, csCache);


                return inner;
            }
            catch (Exception e)
            {
                throw e;
            }
            finally
            {
            }
        }

        public XmlDocument SerializeObjectToXmlDocument(object input)
        {
            XmlSerializer ser = new XmlSerializer(input.GetType());

            XmlDocument xd = null;

            using (MemoryStream memStm = new MemoryStream())
            {
                ser.Serialize(memStm, input);

                memStm.Position = 0;

                XmlReaderSettings settings = new XmlReaderSettings();
                settings.IgnoreWhitespace = true;

                using (var xtr = XmlReader.Create(memStm, settings))
                {
                    xd = new XmlDocument();
                    xd.Load(xtr);
                }
            }

            return xd;
        }

    }
}
