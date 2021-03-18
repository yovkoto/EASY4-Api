namespace Light.Easy.Osf.Api.Controllers
{
    using System;
    using System.Threading.Tasks;
    using Light.Easy.Domain.Security;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.BusinessLogic.Abstractions;
    using Light.Easy.Osf.Domain.DocumentModels;
    using Microsoft.AspNetCore.Mvc;
    using Microsoft.Extensions.Logging;

    [ApiController]
    [Route("api/[controller]")]
    public class DocumentController : ControllerBase
    {
        private readonly ILigService ligService;
        private readonly ILogger<DocumentController> logger;
        private readonly IOrderService orderService;

        public DocumentController(ILigService ligService, IOrderService orderService, ILogger<DocumentController> logger)
        {
            this.ligService = ligService ?? throw new ArgumentNullException(nameof(ligService));
            this.logger = logger ?? throw new ArgumentNullException(nameof(logger));
            this.orderService = orderService ?? throw new ArgumentNullException(nameof(orderService));
        }

        [HttpGet("[action]")]
        public async Task<bool> SendTestMobile()
        {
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
            return await this.ligService.SendDocumentMobile(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Mobile(cs cs)
        {
            this.logger.LogInformation("SendDocumentMobile");
            return await this.ligService.SendDocumentMobile(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Fixed(cs cs)
        {
            this.logger.LogInformation("SendDocumentFixed");
            return await this.ligService.SendDocumentFixed(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Cable(cs cs)
        {
            this.logger.LogInformation("SendDocumentCable");
            return await this.ligService.SendDocumentCable(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Tv(cs cs)
        {
            this.logger.LogInformation("SendDocumentTv");
            return await this.ligService.SendDocumentTv(cs);
        }

        [HttpPost("[action]")]
        public async Task<bool> Order(OperationContext operationContext)
        {
            return await this.orderService.MakeOrder(operationContext);
        }
    }
}
