namespace Light.Easy.Osf.Api.Controllers
{
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Domain.Shared.Controllers;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.BusinessLogic.Models;
    using Microsoft.AspNetCore.Mvc;
    using Light.Easy.Osf.Domain.ContractSummaryModels;
    using Light.Easy.Osf.BusinessLogic;
    using Light.Easy.Domain.Abstractions;
    using Light.Easy.Osf.Domain.Entities;

    public class DocumentController : ApiController
    {
        private readonly ILigService ligService;
        private readonly IContractSummaryService contractSummaryService;
        private readonly ICache cache;

        public DocumentController(ILigService ligService, IContractSummaryService contractSummaryService, ICache cache)
        {
            this.ligService = ligService;
            this.contractSummaryService = contractSummaryService;
            this.cache = cache;
        }

        //[HttpGet("[action]")]
        //public async Task<LigDataModel> SendTestMobile()
        //{
        //    var cs = new cs()
        //    {
        //        ContractSummaryId = "1231234",
        //        MobilePostPaid = new csMobilePostPaid()
        //        {
        //            Subscriber = new MobileContractType[]
        //            {
        //                    new MobileContractType()
        //                    {
        //                        Tariff = new MobileContractTypeTariff[]
        //                        {
        //                            new MobileContractTypeTariff()
        //                            {
        //                                TechType = "RED6LH40",
        //                                Name = "Red L",
        //                                Feature = new string[] { "4G/LTE Max und 55G,Telefon- und SMS-Flat,EU Roaming inkl." },
        //                                MinimumRuntime = new RuntimeType()
        //                                {
        //                                    //initial_period
        //                                    Amount = "24",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                CancellationPeriod = new RuntimeType()
        //                                {
        //                                    //init_cnl_notice_unit
        //                                    Amount = "3",
        //                                    //init_cnl_notice_prd
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                AutomaticProlongation = new RuntimeType()
        //                                {
        //                                    //additional_period
        //                                    Amount = "12",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType() { StartingMonth = "1", MonthlyPriceIncTax = 1199.30m },
        //                                    },
        //                                    //hardcoded 0 maybe VAT
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                                // try without it
        //                                Bandwidth = new MobileProductTypeBandwidth()
        //                                {
        //                                    UpstreamMax = 100,
        //                                    DownstreamMax = 500,
        //                                    Unit = BandwidthUnitType.Mbits,

        //                                },

        //                                Option = new MobileProductType[]
        //                                {
        //                                    /* maybe not needed */
        //                                    new MobileProductType()
        //                                    {
        //                                        TechType = "24HATAV19",
        //                                        Name = "Smartphone- und Tablet-Versicherung",
        //                                        Feature = new string[] { "DUMMY" },
        //                                        PriceInfo = new PriceInfoType
        //                                        {
        //                                            SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    StartingMonth = "1",
        //                                                    MonthlyPriceIncTax = 9.99m,
        //                                                },
        //                                            },
        //                                            OneTimeTotalIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                    new MobileProductType()
        //                                    {
        //                                        TechType = "PYPMUSIC",
        //                                        Name = "Music-Pass",
        //                                        Feature = new string[] { "DUMMY" },
        //                                        PriceInfo = new PriceInfoType
        //                                        {
        //                                            SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    //initial_selectable
        //                                                    StartingMonth = "1",
        //                                                    //maf
        //                                                    MonthlyPriceIncTax = 0.00m,
        //                                                },
        //                                            },
        //                                            OneTimeTotalIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                    new MobileProductType()
        //                                    {
        //                                        TechType = "MESSAGE",
        //                                        Name = "Vodafone-SMS",
        //                                        Feature = new string[] { "DUMMY" },
        //                                        PriceInfo = new PriceInfoType
        //                                        {
        //                                            SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    StartingMonth = "1",
        //                                                    MonthlyPriceIncTax = 0.00m,
        //                                                },
        //                                            },
        //                                            OneTimeTotalIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                },
        //                            },
        //                        },
        //                        // works without it too !!!
        //                        Discount = new MobileContractTypeDiscount[]
        //                        {
        //                            new MobileContractTypeDiscount()
        //                            {
        //                                Name = "GigaKombi-Rabatt: Jeden Monat 10 € geschenkt",
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                     SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    StartingMonth = "1",
        //                                                    MonthlyPriceIncTax = -10.00m,
        //                                                },
        //                                            },
        //                                     OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new MobileContractTypeDiscount()
        //                            {
        //                                Name = "AKTION: Anschlusspreis geschenkt – jetzt 39,99 € sparen",
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                     SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    StartingMonth = "1",
        //                                                    MonthlyPriceIncTax = 0.00m,
        //                                                },
        //                                            },
        //                                     OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new MobileContractTypeDiscount()
        //                            {
        //                                Name = "AKTION: Versand geschenkt – jetzt 4,99 € sparen",
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                     SlidingPrice = new SlidingPriceType[]
        //                                            {
        //                                                new SlidingPriceType()
        //                                                {
        //                                                    StartingMonth = "1",
        //                                                    MonthlyPriceIncTax = 0.00m,
        //                                                },
        //                                            },
        //                                     OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                        },
        //                        // works without hardware too
        //                        // - only for VVL
        //                        // - if BNT not necessary
        //                        Hardware = new MobileContractTypeHardware[]
        //                        {
        //                            new MobileContractTypeHardware()
        //                            {
        //                                ItemNo = "302137",
        //                                Name = "Samsung Galaxy Note20 Ultra 5G Mystic Black",
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    OneTimeTotalIncTax = 11898.81m,
        //                                },
        //                            },
        //                        },
        //                        //Fees =  new MobileContractTypeFees[]
        //                        //{
        //                        //    new MobileContractTypeFees()
        //                        //    {
        //                        //        Name = "Anschlusspreis Tarif",

        //                        //    }
        //                        //},
        //                        Totals = new PriceInfoType()
        //                        {
        //                            SlidingPrice = new SlidingPriceType[]
        //                            {
        //                                new SlidingPriceType()
        //                                {
        //                                    StartingMonth = "1",
        //                                    EndMonth = "24",
        //                                    MonthlyPriceIncTax = 99.98m,
        //                                },
        //                            },
        //                            OneTimeTotalIncTax = 11898.81m,
        //                        },
        //                    },
        //            },
        //        },
        //    };

        //    var sa = System.IO.File.ReadAllText($"./Data/csRequestMobile.json");
        //    var order = JsonConvert.DeserializeObject<OrderDTO>(sa);

        //    return await this.ligService.SendDocumentMobile(cs, null, order); // add dummy data for customer object
        //}

        //[HttpGet("[action]")]
        //public async Task<LigDataModel> SendTestCable()
        //{
        //    var sa = System.IO.File.ReadAllText($"./Data/csRequestCable.json");
        //    var order = JsonConvert.DeserializeObject<OrderDTO>(sa);
        //    var cs = new cs()
        //    {
        //        ContractSummaryId = "1231234",
        //        Cable = new CableContractType[]
        //        {
        //            new CableContractType()
        //            {
        //                PackageType = CableContractTypePackageType.KAI,
        //                LegalPartnerId = CableContractTypeLegalPartnerId.VKD,
        //                Tariff = new CableContractTypeTariff[]
        //                {
        //                    new CableContractTypeTariff()
        //                    {
        //                        TechType = "Dummy",
        //                        Name = "Red Internet & Phone 100 Cable",
        //                        Feature = new string[] { "Telefonie Flatrate ins deutsche Festnetz", "Internet Flatrate" },
        //                        MinimumRuntime = new RuntimeType()
        //                        {
        //                            //initial_period
        //                            Amount = "24",
        //                            PeriodType = RuntimeTypePeriodType.Month,
        //                        },
        //                        CancellationPeriod = new RuntimeType()
        //                        {
        //                            Amount = "3",
        //                            PeriodType = RuntimeTypePeriodType.Month,
        //                        },
        //                        PriceInfo = new PriceInfoType()
        //                        {
        //                            SlidingPrice = new SlidingPriceType[]
        //                            {
        //                                new SlidingPriceType()
        //                                {
        //                                    StartingMonth = "1",
        //                                    EndMonth = "12",
        //                                    MonthlyPriceIncTax = 19.99m,
        //                                },
        //                                new SlidingPriceType()
        //                                {
        //                                    StartingMonth = "13",
        //                                    MonthlyPriceIncTax = 34.99m,
        //                                },
        //                            },
        //                            OneTimeTotalIncTax = 0.00m,
        //                        },
        //                        Bandwidth = new CableProductTypeBandwidth()
        //                        {
        //                            Upstream = new BandwidthTypeUpstream()
        //                            {
        //                                Min = 4200m,
        //                                Max = 6000m,
        //                                Avg = 5700m,
        //                            },
        //                            Downstream = new BandwidthTypeDownstream()
        //                            {
        //                                Min = 70000m,
        //                                Max = 100000m,
        //                                Avg = 95000m,
        //                            },
        //                            Unit = BandwidthUnitType.kbits,
        //                        },
        //                        Option = new CableProductType[]
        //                        {
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Option Flat Telefonie (Bundle)",
        //                                Feature = new string[] { "Telefonie Flatrate ins deutsche Festnetz" },
        //                                MinimumRuntime = new RuntimeType()
        //                                {
        //                                    Amount = "0",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                CancellationPeriod = new RuntimeType()
        //                                {
        //                                    //init_cnl_notice_unit
        //                                    Amount = "1",
        //                                    //init_cnl_notice_prd
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType()
        //                                        {
        //                                            StartingMonth = "1",
        //                                            MonthlyPriceIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Option HomeBox (Fritz!Box 6490)",
        //                                Feature = new string[] { "Fritzbox Kabelrouter" },
        //                                MinimumRuntime = new RuntimeType()
        //                                {
        //                                    Amount = "0",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                CancellationPeriod = new RuntimeType()
        //                                {
        //                                    Amount = "1",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType()
        //                                        {
        //                                            StartingMonth = "1",
        //                                            MonthlyPriceIncTax = 5.00m,
        //                                        },
        //                                    },
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Phone (Bundle)",
        //                                Feature = new string[] { "Telefonanschluß mit Minutenabrechung" },
        //                                MinimumRuntime = new RuntimeType()
        //                                {
        //                                    Amount = "0",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                CancellationPeriod = new RuntimeType()
        //                                {
        //                                    Amount = "3",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType()
        //                                        {
        //                                            StartingMonth = "1",
        //                                            MonthlyPriceIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Internetanschluss 100 (Bundle)",
        //                                Feature = new string[] { "Internet Flatrate" },
        //                                MinimumRuntime = new RuntimeType()
        //                                {
        //                                    Amount = "0",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                CancellationPeriod = new RuntimeType()
        //                                {
        //                                    Amount = "1",
        //                                    PeriodType = RuntimeTypePeriodType.Month,
        //                                },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                                Bandwidth = new CableProductTypeBandwidth()
        //                                {
        //                                    Upstream = new BandwidthTypeUpstream()
        //                                    {
        //                                        Min = 4200m,
        //                                        Max = 6000m,
        //                                        Avg = 5700m,
        //                                    },
        //                                    Downstream = new BandwidthTypeDownstream()
        //                                    {
        //                                        Min = 70000m,
        //                                        Max = 100000m,
        //                                        Avg = 95000m,
        //                                    },
        //                                    Unit = BandwidthUnitType.kbits,
        //                                },
        //                            },
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Option Homespot",
        //                                Feature = new string[] { "WLAN Homespot Zugang" },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType()
        //                                        {
        //                                            StartingMonth = "1",
        //                                            MonthlyPriceIncTax = 0.00m,
        //                                        },
        //                                    },
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                            new CableProductType()
        //                            {
        //                                TechType = "Dummy",
        //                                Name = "Mobile & Euro-Flat",
        //                                Feature = new string[] { "Telefonie Flatrate in alle deutschen Mobilfunknetze und ins Festnetz von mehr als 20 europäischen Ländern. Sonderrufnummern abweichend." },
        //                                PriceInfo = new PriceInfoType()
        //                                {
        //                                    SlidingPrice = new SlidingPriceType[]
        //                                    {
        //                                        new SlidingPriceType()
        //                                        {
        //                                            StartingMonth = "1",
        //                                            MonthlyPriceIncTax = 9.99m,
        //                                        },
        //                                    },
        //                                    OneTimeTotalIncTax = 0.00m,
        //                                },
        //                            },
        //                        },
        //                    },
        //                },
        //                Hardware = new MobileContractTypeHardware[]
        //                {
        //                    new MobileContractTypeHardware()
        //                    {
        //                        Name = "HomeBox AVM Fritz!Box 6490",
        //                    },
        //                },
        //                Totals = new PriceInfoType()
        //                {
        //                    SlidingPrice = new SlidingPriceType[]
        //                    {
        //                        new SlidingPriceType()
        //                        {
        //                            StartingMonth = "1",
        //                            EndMonth = "12",
        //                            MonthlyPriceIncTax = 34.98m,
        //                        },
        //                        new SlidingPriceType()
        //                        {
        //                            StartingMonth = "13",
        //                            MonthlyPriceIncTax = 49.98m,
        //                        },
        //                    },
        //                    OneTimeTotalIncTax = 0.00m,
        //                },
        //            },
        //        },
        //    };

        //    return await this.ligService.SendDocumentCable(cs, order: order);
        //}

        //[HttpGet("[action]")]
        //public async Task<LigDataModel> SendTestFixed()
        //{
        //    var cs = new cs()
        //    {
        //        ContractSummaryId = "1231234",
        //        FixedNet = new csFixedNet()
        //        {
        //            Package = new FixedNetContractType[1]
        //            {
        //                new FixedNetContractType()
        //                {
        //                    Tariff = new FixedNetContractTypeTariff[1] {
        //                        new FixedNetContractTypeTariff()
        //                    },
        //                    Hardware = new MobileContractTypeHardware[1]{
        //                        new MobileContractTypeHardware()
        //                    }
        //                }
        //            }
        //        }
        //    };

        //    var sa = System.IO.File.ReadAllText($"./Data/csRequestFixed.json");
        //    var order = JsonConvert.DeserializeObject<OrderDTO>(sa);

        //    return await this.ligService.SendDocumentFixed(cs, order);
        //}

        [HttpPost("[action]")]
        public async Task<IActionResult> Confirm(OperationContextTyped<ConfirmSummaryRequestModel> context)
        {
            ContractSummaryCache csCache = await this.cache.HashGetAsync<ContractSummaryCache>(ContractSummaryCache.HashKey, 
                new ContractSummaryCache(context.model.ContractSummaryId).Key);

            var res = csCache.RequestToLig.ToContractSummaryModel();

            res.communicationConfiguration.archiv = true;

            var ligResp = await (this.ligService as LigService).SendRequestToLig(res.communicationConfiguration, res.communicationOrder, res.cs, 
                (ProcessDTO) csCache.Context.Model,
                (ConfirmSummaryRequestModel) context.Model);

            // Save the new (ArchivedID) to cache
            csCache.ArchivedContractSummaryId = ligResp.ContractId;

            await this.cache.HashSetAsync(ContractSummaryCache.HashKey, csCache.Key, csCache);

            // Transfer Cache to Db
            await this.ligService.CsCacheSaveToDb(context.model.ContractSummaryId);

            // Delete Cache
            await this.cache.HashDeleteAsync(ContractSummaryCache.HashKey, csCache.Key);

            return Ok(new ContractSummary() { ContractSummaryId = csCache.ContractSummaryId, ArchivedContractSummaryId = csCache.ArchivedContractSummaryId });
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> Process(OperationContextTyped<ProcessDTO> context, bool go = false, string contractId = null)
        {
            //CHECK IF IT IS POSSIBLE TO ALWAYS GIVE THE OSFKEY FOR TECHTYPE  for now we give l_key
            //if it is not possible do reverse mapping in EPM in vvl ,crosseling

            var res = (await this.contractSummaryService.Prepare(context.Unwrap(HttpContext)) as ContractSummaryModel);

            if (go)
            {
                LigDataModel output;

                if (res.cs.MobilePostPaid != null && res.cs.FixedNet == null && res.cs.Cable == null) //mobile only
                {
                    //in vvl casea  attach the customer

                    if (context.model.Orders[0].ActivationType == Easy.Domain.Common.Enums.EActivationType.bookService)
                    {
                        context.model.Orders[0].Customer = context.model.Customer;
                    }else if (context.model.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithCurrentTariff || context.model.eEasy3LogicalBusinessCasesForCS == Easy.Domain.Common.Enums.EEasy3LogicalBusinessCasesForCS.contractExtensionWithNewTariff)
                    {
                        context.model.Orders[0].Customer = context.model.Customer;
                    }

                    output = await this.ligService.SendDocumentMobile(res.cs, context.model);
                }
                else if (res.cs.FixedNet != null && res.cs.MobilePostPaid == null && res.cs.Cable == null) // dsl only
                {
                    output = await this.ligService.SendDocumentFixed(res.cs, context.model);
                }
                else if (res.cs.Cable != null && res.cs.MobilePostPaid == null && res.cs.FixedNet == null) //kabel only
                {
                    output = await this.ligService.SendDocumentCable(res.cs, context.model);
                }
                else // mix of them
                {
                    output = await this.ligService.SendDocumentMulti(res.cs, context.model);
                }
                //else
                //{
                //    output = await this.ligService.SendDocument(res);
                //}

                // save the operation context for later reaction to e3
                ContractSummaryCache csCache = await this.cache.HashGetAsync<ContractSummaryCache>(ContractSummaryCache.HashKey, new ContractSummaryCache(output.ContractId).Key);

                csCache.ProcessId = context.model.Id;
                csCache.VoId = context.Principal.VoId;

                context.Principal = null; // resset it to null but here cause i need the void first
                csCache.Context = context;

                await this.cache.HashSetAsync(ContractSummaryCache.HashKey, csCache.Key, csCache);

                res.Lig = output;
            }

            return Ok(new ContractSummary() { ContractSummaryId = res.Lig.ContractId });
        }

    }
}
