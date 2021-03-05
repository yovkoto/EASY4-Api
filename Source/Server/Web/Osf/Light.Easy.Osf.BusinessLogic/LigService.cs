namespace Light.Easy.Osf.BusinessLogic
{
    using System;
    using System.Collections.Generic;
    using System.IO;
    using System.Security.Cryptography.X509Certificates;
    using System.ServiceModel;
    using System.ServiceModel.Channels;
    using System.Text;
    using System.Threading.Tasks;
    using System.Xml;
    using System.Xml.Serialization;
    using System.Xml.XPath;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Cs;
    using Light.Easy.Osf.Domain.Settings;
    using LigReference;
    using Microsoft.Extensions.Logging;
    using Microsoft.Extensions.Options;

    internal class LigService : ILigService
    {
        private readonly OsfSettings settings;
        private readonly string callbackUrl;
        private readonly IServiceProvider serviceProvider;
        private readonly ILogger<LigService> logger;

        public LigService(IOptionsMonitor<OsfSettings> settings, IServiceProvider serviceProvider, ILogger<LigService> logger)
        {
            this.settings = settings.CurrentValue;
            this.callbackUrl = this.settings.Lig.CallbackUrl;

            this.serviceProvider = serviceProvider;
            this.logger = logger;
        }

        public async Task<bool> UpdateCustomerReactionStatusServiceAsync(string requestId)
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

            return res.customerReactionStatusResponse.errorCode == null;
        }

        public async Task<bool> SendDocumentMobile()
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb,
                mandant = Mandant.MMC,
                archiv = false,
                kommunikationDurchfuehren = true,
                quellenId = "EASYPORTAL",
                auftraggeber = "EASYPORTAL",
                externeId = "666AC7B8581643618787BF32081CD93387F1158F-contractSummary",
                kostenTraeger = " EASYPORTAL",
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "?",
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "000000000",
                            KundennummerArt = "BAN",
                            Kundenklasse = "MFR",
                            EmailAddress = "krastan.petrov@lightds.de",
                            Sprache = DispatchInfoTypeReceiverSprache.eng,
                            Ort = "UNBEKANNT",
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Firmenname },
                            Items = new string[] { "UNBEKANNT" },
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            var cs = new cs()
            {
                ContractSummaryId = "1231234",
                MobilePostPaid = new csMobilePostPaid()
                {
                    Subscriber = new MobileContractType[]
                    {
                            new MobileContractType()
                            {
                                Tariff = new MobileContractTypeTariff[]
                                {
                                    new MobileContractTypeTariff()
                                    {
                                        TechType = "RED6LH40",
                                        Name = "Red L",
                                        Feature = new string[] { "4G/LTE Max und 55G,Telefon- und SMS-Flat,EU Roaming inkl." },
                                        MinimumRuntime = new RuntimeType()
                                        {
                                            Amount = "24", PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        CancellationPeriod = new RuntimeType()
                                        {
                                            Amount = "3", PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        AutomaticProlongation = new RuntimeType()
                                        {
                                            Amount = "12", PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        PriceInfo = new PriceInfoType()
                                        {
                                            SlidingPrice = new SlidingPriceType[]
                                            {
                                                new SlidingPriceType() { StartingMonth = "1", MonthlyPriceIncTax = 1199.30m },
                                            },
                                            OneTimeTotalIncTax = 0.00m,
                                        },
                                        Bandwidth = new MobileProductTypeBandwidth()
                                        {
                                            UpstreamMax = 100,
                                            DownstreamMax = 500,
                                            Unit = BandwidthUnitType.Mbits,
                                            Throttle = new MobileBandwidthType()
                                            {
                                                UpstreamMax = 32,
                                                DownstreamMax = 32,
                                                Unit = BandwidthUnitType.kbits,
                                            },
                                        },
                                        Option = new MobileProductType[]
                                        {
                                            new MobileProductType()
                                            {
                                                TechType = "24HATAV19",
                                                Name = "Smartphone- und Tablet-Versicherung",
                                                Feature = new string[] { "DUMMY" },
                                                PriceInfo = new PriceInfoType
                                                {
                                                    SlidingPrice = new SlidingPriceType[]
                                                    {
                                                        new SlidingPriceType()
                                                        {
                                                            StartingMonth = "1",
                                                            MonthlyPriceIncTax = 9.99m,
                                                        },
                                                    },
                                                    OneTimeTotalIncTax = 0.00m,
                                                },
                                            },
                                            new MobileProductType()
                                            {
                                                TechType = "PYPMUSIC",
                                                Name = "Music-Pass",
                                                Feature = new string[] { "DUMMY" },
                                                PriceInfo = new PriceInfoType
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
                                            new MobileProductType()
                                            {
                                                TechType = "MESSAGE",
                                                Name = "Vodafone-SMS",
                                                Feature = new string[] { "DUMMY" },
                                                PriceInfo = new PriceInfoType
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
                                    },
                                },
                                Discount = new MobileContractTypeDiscount[]
                                {
                                    new MobileContractTypeDiscount()
                                    {
                                        Name = "GigaKombi-Rabatt: Jeden Monat 10 € geschenkt",
                                        PriceInfo = new PriceInfoType()
                                        {
                                             SlidingPrice = new SlidingPriceType[]
                                                    {
                                                        new SlidingPriceType()
                                                        {
                                                            StartingMonth = "1",
                                                            MonthlyPriceIncTax = -10.00m,
                                                        },
                                                    },
                                             OneTimeTotalIncTax = 0.00m,
                                        },
                                    },
                                    new MobileContractTypeDiscount()
                                    {
                                        Name = "AKTION: Anschlusspreis geschenkt – jetzt 39,99 € sparen",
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
                                    new MobileContractTypeDiscount()
                                    {
                                        Name = "AKTION: Versand geschenkt – jetzt 4,99 € sparen",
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
                                Hardware = new MobileContractTypeHardware[]
                                {
                                    new MobileContractTypeHardware()
                                    {
                                        ItemNo = "302137",
                                        Name = "Samsung Galaxy Note20 Ultra 5G Mystic Black",
                                        PriceInfo = new PriceInfoType()
                                        {
                                            OneTimeTotalIncTax = 11898.81m,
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
                                            EndMonth = "24",
                                            MonthlyPriceIncTax = 99.98m,
                                        },
                                    },
                                    OneTimeTotalIncTax = 11898.81m,
                                },
                            },
                    },
                },
            };

            return (await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs)) != null;
        }

        public async Task<bool> SendDocumentFixed()
        {
            var kommunikationsKonfiguration = new KommunikationsKonfiguration()
            {
                kommunikationsZeitpunkt = DateTime.Now,
                dokumentenFormat = DokumentenFormat.letter,
                Item = KommunikationsArt.esb, 
                mandant = Mandant.A,
                useCase = "FixedNetCS",
                archiv = true,
                kommunikationDurchfuehren = true,
                quellenId = "COM",
                auftraggeber = "dkeller",
                externeId = "dkeller",
                kostenTraeger = string.Empty,
                suppressionBestaetigeVersandEvent = false,
            };

            var kommunikationsAuftrag = new KommunikationsAuftrag()
            {
                version = "01.00",
                applikationsId = "COM",
                MasterData = new MasterData()
                {
                    Identification = new IdentificationType() { DocumentType = "3100_Gen_ContractSummary" },
                    DispatchInfo = new DispatchInfoType()
                    {
                        Receiver = new DispatchInfoTypeReceiver()
                        {
                            Kundennummer = "001935812822",
                            Kundenklasse = "E",
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            EmailAddress = "krastan.petrov@lightds.de",
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Vorname, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { "Frau", "Peter", "Amoah" },
                            Strasse = "Untere Mühle",
                            Hausnummer = "17",
                            Ort = "Hürth",
                            PLZ = "50354",
                            Land = "Deutschland",
                        },
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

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
                                        ItemsElementName = new Cs.ItemsChoiceType[] { Cs.ItemsChoiceType.MainProductCode, Cs.ItemsChoiceType.AccessTechnology, Cs.ItemsChoiceType.BandwidthCode },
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

            return (await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs)) != null;
        }

        public async Task<bool> SendDocumentCable()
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
                auftraggeber = "CSC",
                externeId = "1da152c6-2aa4-45d5-acb3-6926797e155a",
                kostenTraeger = "CSC",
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
                            Kundennummer = "933386615",
                            KundennummerArt = "VKD",
                            Kundenklasse = "KDR",
                            Sprache = DispatchInfoTypeReceiverSprache.ger,
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { string.Empty, "UNBEKANNT" },
                            Ort = "UNBEKANNT",
                        },
                        Briefdatum = new DateTime(2020, 12, 10),
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

            var cs = new cs()
            {
                ContractSummaryId = "1231234",
                Cable = new CableContractType[]
                {
                    new CableContractType()
                    {
                        PackageType = CableContractTypePackageType.KAI,
                        LegalPartnerId = CableContractTypeLegalPartnerId.VKD,
                        Tariff = new CableContractTypeTariff[]
                        {
                            new CableContractTypeTariff()
                            {
                                TechType = "Dummy",
                                Name = "Red Internet & Phone 100 Cable",
                                Feature = new string[] { "Telefonie Flatrate ins deutsche Festnetz", "Internet Flatrate" },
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
                                            EndMonth = "12",
                                            MonthlyPriceIncTax = 19.99m,
                                        },
                                        new SlidingPriceType()
                                        {
                                            StartingMonth = "13",
                                            MonthlyPriceIncTax = 34.99m,
                                        },
                                    },
                                    OneTimeTotalIncTax = 0.00m,
                                },
                                Bandwidth = new CableProductTypeBandwidth()
                                {
                                    Upstream = new BandwidthTypeUpstream()
                                    {
                                        Min = 4200m,
                                        Max = 6000m,
                                        Avg = 5700m,
                                    },
                                    Downstream = new BandwidthTypeDownstream()
                                    {
                                        Min = 70000m,
                                        Max = 100000m,
                                        Avg = 95000m,
                                    },
                                    Unit = BandwidthUnitType.kbits,
                                },
                                Option = new CableProductType[]
                                {
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Option Flat Telefonie (Bundle)",
                                        Feature = new string[] { "Telefonie Flatrate ins deutsche Festnetz" },
                                        MinimumRuntime = new RuntimeType()
                                        {
                                            Amount = "0",
                                            PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        CancellationPeriod = new RuntimeType()
                                        {
                                            Amount = "1",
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
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Option HomeBox (Fritz!Box 6490)",
                                        Feature = new string[] { "Fritzbox Kabelrouter" },
                                        MinimumRuntime = new RuntimeType()
                                        {
                                            Amount = "0",
                                            PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        CancellationPeriod = new RuntimeType()
                                        {
                                            Amount = "1",
                                            PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        PriceInfo = new PriceInfoType()
                                        {
                                            SlidingPrice = new SlidingPriceType[]
                                            {
                                                new SlidingPriceType()
                                                {
                                                    StartingMonth = "1",
                                                    MonthlyPriceIncTax = 5.00m,
                                                },
                                            },
                                            OneTimeTotalIncTax = 0.00m,
                                        },
                                    },
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Phone (Bundle)",
                                        Feature = new string[] { "Telefonanschluß mit Minutenabrechung" },
                                        MinimumRuntime = new RuntimeType()
                                        {
                                            Amount = "0",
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
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Internetanschluss 100 (Bundle)",
                                        Feature = new string[] { "Internet Flatrate" },
                                        MinimumRuntime = new RuntimeType()
                                        {
                                            Amount = "0",
                                            PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        CancellationPeriod = new RuntimeType()
                                        {
                                            Amount = "1",
                                            PeriodType = RuntimeTypePeriodType.Month,
                                        },
                                        PriceInfo = new PriceInfoType()
                                        {
                                            OneTimeTotalIncTax = 0.00m,
                                        },
                                        Bandwidth = new CableProductTypeBandwidth()
                                        {
                                            Upstream = new BandwidthTypeUpstream()
                                            {
                                                Min = 4200m,
                                                Max = 6000m,
                                                Avg = 5700m,
                                            },
                                            Downstream = new BandwidthTypeDownstream()
                                            {
                                                Min = 70000m,
                                                Max = 100000m,
                                                Avg = 95000m,
                                            },
                                            Unit = BandwidthUnitType.kbits,
                                        },
                                    },
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Option Homespot",
                                        Feature = new string[] { "WLAN Homespot Zugang" },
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
                                    new CableProductType()
                                    {
                                        TechType = "Dummy",
                                        Name = "Mobile & Euro-Flat",
                                        Feature = new string[] { "Telefonie Flatrate in alle deutschen Mobilfunknetze und ins Festnetz von mehr als 20 europäischen Ländern. Sonderrufnummern abweichend." },
                                        PriceInfo = new PriceInfoType()
                                        {
                                            SlidingPrice = new SlidingPriceType[]
                                            {
                                                new SlidingPriceType()
                                                {
                                                    StartingMonth = "1",
                                                    MonthlyPriceIncTax = 9.99m,
                                                },
                                            },
                                            OneTimeTotalIncTax = 0.00m,
                                        },
                                    },
                                },
                            },
                        },
                        Hardware = new MobileContractTypeHardware[]
                        {
                            new MobileContractTypeHardware()
                            {
                                Name = "HomeBox AVM Fritz!Box 6490",
                            },
                        },
                        Totals = new PriceInfoType()
                        {
                            SlidingPrice = new SlidingPriceType[]
                            {
                                new SlidingPriceType()
                                {
                                    StartingMonth = "1",
                                    EndMonth = "12",
                                    MonthlyPriceIncTax = 34.98m,
                                },
                                new SlidingPriceType()
                                {
                                    StartingMonth = "13",
                                    MonthlyPriceIncTax = 49.98m,
                                },
                            },
                            OneTimeTotalIncTax = 0.00m,
                        },
                    },
                },
            };

            return (await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs)) != null;
        }

        public async Task<bool> SendDocumentTv()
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
                            EmailAddress = "krastan.petrov@lightds.de",
                            ItemsElementName = new LigReference.ItemsChoiceType[] { LigReference.ItemsChoiceType.Anrede, LigReference.ItemsChoiceType.Nachname },
                            Items = new string[] { string.Empty, "UNBEKANNT" },
                            Ort = "UNBEKANNT",
                        },
                        Briefdatum = new DateTime(2020, 12, 10),
                    },
                },
                Inhalt = new Inhalt() { mitRueckantwort = false },
            };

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

            return (await this.SendRequestToLig(kommunikationsKonfiguration, kommunikationsAuftrag, cs)) != null;
        }

        public async Task<string> SaveDocument(XmlElement xmlElement)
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
                this.logger.LogInformation("Recieved callback");
                XmlDocument doc = new XmlDocument();
                doc.LoadXml(xmlElement.OuterXml);

                var nav = xmlElement.CreateNavigator();
                var nsmgr = this.GetAllNamespaces(doc);

                string xPathPrefixOutput = "/env:Body/ns5:sendDocumentOmCallbackRequest/ns5:BestaetigeVersandEvent/ns3:bestaetigeVersandOutput";
                string auftragId = nav.SelectSingleNode(xPathPrefixOutput + "/ns3:auftragId", nsmgr).Value;

                string xPathPrefixDocument = xPathPrefixOutput + "/ns3:ausgabeDokumente/ns4:dokument";
                string base64Pdf = nav.SelectSingleNode(xPathPrefixDocument + "/ns4:inhaltBase64", nsmgr).Value;
                string docName = auftragId + "_" + nav.SelectSingleNode(xPathPrefixDocument + "/ns4:name", nsmgr).Value;

                string docSavePath = Path.Combine(this.settings.Lig.StoragePath, docName);

                this.logger.LogInformation($"Saved document {docName} to: {docSavePath}");

                await File.WriteAllBytesAsync(docSavePath, Convert.FromBase64String(base64Pdf));
            }
            catch
            {
            }

            return sb.ToString();
        }

        private async Task<SendDocumentResponse1> SendRequestToLig(KommunikationsKonfiguration kommunikationsKonfiguration, KommunikationsAuftrag kommunikationsAuftrag, cs cs)
        {
            OperationContextScope scope = null;
            try
            {
                var client = await this.InitClientAsync();

                scope = new OperationContextScope(client.InnerChannel); // use to add headers

                OperationContext.Current.OutgoingMessageProperties[HttpRequestMessageProperty.Name] = new HttpRequestMessageProperty()
                {
                    Headers =
                        {
                            { "CallbackName", this.callbackUrl },
                            { "CallbackServiceName", this.callbackUrl },
                            { "quellenId", "EASYPORTAL" },
                            { "Auftraggeber", "99999999" },
                        },
                };

                XmlSerializer xmlserializer = new XmlSerializer(cs.GetType());
                StringBuilder sb = new StringBuilder();
                using XmlWriter writer = XmlWriter.Create(sb);
                xmlserializer.Serialize(writer, cs);
                writer.Close();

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

                return client.SendDocumentAsync(sh, am, documentRequest).GetAwaiter().GetResult();
            }
            catch (Exception)
            {
                throw;
            }
            finally
            {
                scope.Dispose();
            }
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

            await client.OpenAsync();

            return client;
        }

        private XmlNamespaceManager GetAllNamespaces(XmlDocument xDoc)
        {
            XmlNamespaceManager result = new XmlNamespaceManager(xDoc.NameTable);

            IDictionary<string, string> localNamespaces = null;
            XPathNavigator xNav = xDoc.CreateNavigator();
            while (xNav.MoveToFollowing(XPathNodeType.Element))
            {
                localNamespaces = xNav.GetNamespacesInScope(XmlNamespaceScope.Local);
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

        /*
        private void ReadDocumentCallback()
        {
            WSHttpBinding l_Binding = new WSHttpBinding(SecurityMode.Transport);

            // l_Binding.Security.Transport.ClientCredentialType = HttpClientCredentialType.Certificate; // not needed proxy will do it for us
            CustomBinding binding = new CustomBinding(l_Binding);
            MessageEncodingBindingElement l_EncodingElement = binding.Elements.Find<MessageEncodingBindingElement>();
            l_EncodingElement.MessageVersion = MessageVersion.Soap12;

            var endpoint = new EndpointAddress("https://83.169.48.67:8000/ligproxy/vf/de/lig3/eecc/omc"); // https://vfdelig.mvtc.vodafone.com:6082/vf/de/lig3/eecc/omc
            LigCallbackReference.OMCallbackTypeClient c = new LigCallbackReference.OMCallbackTypeClient(binding, endpoint);
            InstanceContext context = new InstanceContext(c);
            context.Open();
            //// security // not needed proxy will do it for us
            //X509Certificate2 certificate = new X509Certificate2("STAR.tradelight.net.p12", "zoo4bo9U");
            //c.ClientCredentials.ClientCertificate.Certificate = certificate;
            //c.ClientCredentials.ServiceCertificate.DefaultCertificate = certificate;
            //// security end

            c.ChannelFactory.Endpoint.EndpointBehaviors.Add(new Soap.LightEndpointBehavior());
            c.Open();

            var scope = new OperationContextScope(c.InnerChannel); // use to add headers
            try
            {
                var sc = new LigCallbackReference.SecurityHeaderType() { };
                var req = new LigCallbackReference.sendDocumentOmCallbackRequest()
                {

                };



                c.SendDocumentCallback(sc, req);
            }
            catch (Exception)
            {

                throw;
            }
            finally
            {
                scope.Dispose();
            }
        }
        */
    }
}
