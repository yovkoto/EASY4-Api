namespace Light.Easy.Osf.BusinessLogic.Profiles
{
    using AutoMapper;
    using Light.Easy.Models.DTO.Booking;
    using Light.Easy.Osf.Domain.DocumentModels;

    class CableResolver : IValueResolver<OrderDTO, CableContractType[], CableContractType[]>
    {
        public CableContractType[] Resolve(OrderDTO source, CableContractType[] destination, CableContractType[] destMember, ResolutionContext context)
        {
            var cableContractType = new CableContractType()
            {
                Tariff = new CableContractTypeTariff[source.selections.children.Count]
            }; // one contract per order

            for (int i = 0; i < source.selections.children.Count; i++)
            {
                var product = source.selections.children[i];
                var prodVal = product.value;
                cableContractType.Tariff[i] = new CableContractTypeTariff()
                {
                    Name = prodVal.name,
                };
            }

            return new CableContractType[] { cableContractType };
        }
    }
}
