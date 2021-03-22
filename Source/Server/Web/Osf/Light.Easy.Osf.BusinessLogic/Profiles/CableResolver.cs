namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.DocumentModels;

    public class CableResolver : IValueResolver<OrderDTO, cs, CableContractType[]>
    {
        public CableContractType[] Resolve(OrderDTO source, cs destination, CableContractType[] destMember, ResolutionContext context)
        {
            var cableContractType = new CableContractType()
            {
                PackageType = CableContractTypePackageType.KIP, // TODO ?
                LegalPartnerId = CableContractTypeLegalPartnerId.VKD, //  TODO ?
                Tariff = new CableContractTypeTariff[source.selections.children.Count]
            }; // one contract per order

            // first element is root -> root.Children is the products selected (tariff)
            for (int i = 0; i < source.selections.children.Count; i++)
            {
                var product = source.selections.children[i];
                var prodVal = product.value;

                var hardwares = product.children;

                var tariff = new CableContractTypeTariff()
                {
                    Name = prodVal.name,
                    TechType = "Dummy" ,// TODO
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

                };

                foreach (var hardware in hardwares)
                {
                    var hardwareVal = hardware.value;

                    var options = hardware.children;
                    foreach (var option in options)
                    {
                        var optVal = option.value;
                    }
                }

                cableContractType.Tariff[i] = tariff;
            }

            return new CableContractType[] { cableContractType };
        }
    }
}
