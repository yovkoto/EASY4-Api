namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;

    public class AvailabilityResponseProcessor
    {
        private readonly AvailabilityResponseRaw responseRaw;

        public AvailabilityResponse Result { get; private set; }

        public AvailabilityResponseProcessor(AvailabilityResponseRaw responseRaw)
        {
            this.responseRaw = responseRaw;
        }

        private void LoadFromRawAvailabilityResponse()
        {
            Result.ProductsWithDetails = responseRaw.ProductsWithDetails;
            Result.Error = responseRaw.Error;
            Result.Context = responseRaw.Context;
        }

        private void BindAvailabilityCombination()
        {
            //The current assumption is that only a SINGLE combination (supplier & access indicator) is
            //possible for a given address. Therefore, we take the first product to determine it.

            var firstProduct = Result
                                    .ProductsWithDetails
                                    .FirstOrDefault(
                                                        x => !string.IsNullOrWhiteSpace(x.accessSupplier)
                                                        && !string.IsNullOrWhiteSpace(x.availabilityIndicator)
                                                    );

            var supplier = firstProduct?.accessSupplier;
            var availabilityIndicator = firstProduct?.availabilityIndicator;
            //Note: Sales phase is not in use at the moment.

            var combinations = AvailabilityStaticResourcesShim.CachedAvailabilityCombinations;

            var combination = combinations
                                            .FirstOrDefault(
                                                                x => firstProduct != null
                                                                && x.AccessSupplier.Equals(supplier, StringComparison.OrdinalIgnoreCase)
                                                                && x.AvailabilityIndicator.Equals(availabilityIndicator, StringComparison.OrdinalIgnoreCase)
                                                           );

            if (combination == null)
            {
                combination = combinations
                                            .First(
                                                        x => x.AccessSupplier.Equals(AvailabilityRulesInterpreter.DefaultCombinationDescriptorsValue, StringComparison.OrdinalIgnoreCase)
                                                        && x.AvailabilityIndicator.Equals(AvailabilityRulesInterpreter.DefaultCombinationDescriptorsValue, StringComparison.OrdinalIgnoreCase)
                                                    );
            }

            Result.AvailabilityCombination = combination;
        }

        public void Process()
        {
            Result = new AvailabilityResponse();

            LoadFromRawAvailabilityResponse();

            BindAvailabilityCombination();
        }
    }
}
