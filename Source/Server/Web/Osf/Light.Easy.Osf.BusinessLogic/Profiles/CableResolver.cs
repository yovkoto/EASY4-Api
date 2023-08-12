namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using System.Collections.Generic;
    using System.Linq;
    using AutoMapper;
    using Light.Easy.Domain.Shared.Models.Selections;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.DocumentModels;
    using PriceInfoType = Light.Easy.Osf.Domain.DocumentModels.PriceInfoType;
    using SlidingPriceType = Light.Easy.Osf.Domain.DocumentModels.SlidingPriceType;

    public class CableResolver : IValueResolver<OrderDTO, cs, CableContractType[]>
    {
        public CableContractType[] Resolve(OrderDTO source, cs destination, CableContractType[] destMember, ResolutionContext context)
        {
            var cableContractType = new CableContractType()
            {
                PackageType = CableContractTypePackageType.KIP, // TODO ?
                LegalPartnerId = CableContractTypeLegalPartnerId.VKD, //  TODO ?
                Tariff = new CableContractTypeTariff[source.Selections.children.Count]
            }; // one contract per order

            List<Selection> allHardware = new List<Selection>();

            // first element is root -> root.Children is the products selected (tariff)
            for (int i = 0; i < source.Selections.children.Count; i++)
            {
                var product = source.Selections.children[i];
                var prodVal = product.value;

                var hardwares = product.children;

                var tariff = new CableContractTypeTariff()
                {
                    Name = prodVal.Name,
                    TechType = "Dummy", // TODO
                    CancellationPeriod = new RuntimeType() // TODO
                    {
                        Amount = "3",
                        PeriodType = RuntimeTypePeriodType.Month,
                    },
                    Bandwidth = new CableProductTypeBandwidth() // TODO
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
                    MinimumRuntime = new RuntimeType() // TODO
                    {
                        Amount = "24",
                        PeriodType = RuntimeTypePeriodType.Month,
                    },
                };

                List<Selection> opts = new List<Selection>();
                foreach (var hardware in hardwares)
                {
                    var hardwareVal = hardware.value;
                    allHardware.Add(hardwareVal);

                    var options = hardware.children;
                    foreach (var option in options)
                    {
                        var optVal = option.value;
                        opts.Add(optVal);
                    }
                }

                tariff.Feature = opts.Select(x => x.Name).ToArray();

                tariff.Option = new CableProductType[opts.Count];

                for (int optIdx = 0; optIdx < opts.Count; optIdx++)
                {
                    var opt = opts[optIdx];
                    tariff.Option[optIdx] = new CableProductType()
                    {
                        TechType = "Dummy",
                        Name = opt.Name,
                        Feature = new string[] { opt.Name },
                        MinimumRuntime = new RuntimeType() // TODO
                        {
                            Amount = "0",
                            PeriodType = RuntimeTypePeriodType.Month,
                        },
                        CancellationPeriod = new RuntimeType() // TODO
                        {
                            Amount = "1",
                            PeriodType = RuntimeTypePeriodType.Month,
                        },
                        PriceInfo = new PriceInfoType() // TODO
                        {
                            SlidingPrice = new SlidingPriceType[]
                                            {
                                                new SlidingPriceType()
                                                {
                                                    StartingMonth = "1",
                                                    MonthlyPriceIncTax = 0.00m,
                                                },
                                            },
                            OneTimeTotalIncTax = 0.00m, // TODO
                        },
                    };
                }

                cableContractType.Tariff[i] = tariff;
            }

            if (allHardware.Count > 0)
            {
                cableContractType.Hardware = allHardware
                    .Select(x => new MobileContractTypeHardware()
                    {
                        Name = x.Name
                    })
                    .ToArray();
            }

            return new CableContractType[] { cableContractType };
        }
    }
}
