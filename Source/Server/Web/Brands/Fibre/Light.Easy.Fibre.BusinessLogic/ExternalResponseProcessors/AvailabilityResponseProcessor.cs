namespace Light.Easy.Fibre.BusinessLogic.ExternalResponseProcessors
{
    using Light.Easy.Fibre.BusinessLogic;
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;
    using Light.Easy.Fibre.Domain.Enumerations;

    public class AvailabilityResponseProcessor
    {
        private readonly AvailabilityResponseRaw responseRaw;
        private readonly ProductCategories productCategory;
        private readonly bool loadAvailabilityCombination;

        public AvailabilityResponse Result { get; private set; }

        public AvailabilityResponseProcessor(
                                                AvailabilityResponseRaw responseRaw,
                                                ProductCategories productCategory,
                                                bool loadAvailabilityCombination
                                            )
        {
            this.responseRaw = responseRaw;
            this.productCategory = productCategory;
            this.loadAvailabilityCombination = loadAvailabilityCombination;

            Result = new AvailabilityResponse();
        }

        private void LoadFromRawAvailabilityResponse()
        {
            Result.ProductsWithDetails =
                                            responseRaw
                                            .ProductsWithDetails
                                            .Where(x => x.productCategory == productCategory)
                                            .ToList();

            Result.Error = responseRaw.Error;
            Result.Context = responseRaw.Context;
        }

        private void LoadAvailabilityCombination()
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
            //Note: Sales phase is not in use at the moment for combination matching.

            var combinations = StaticResourcesShim.CachedAvailabilityCombinations;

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

            Result.Specifics.AvailabilityCombination = combination;
        }

        private void LoadProducts()
        {
            var productsWithDetails = Result.ProductsWithDetails;

            if (productsWithDetails != null)
            {
                Result.Specifics.Products = productsWithDetails.ConvertAll(x => x.ToProduct());
            }
        }

        private void HandleRemoteErrors()
        {
            var error = responseRaw.Error;

            if (error != null)
            {
                throw error;
            }
        }

        public void Process()
        {
            HandleRemoteErrors();

            LoadFromRawAvailabilityResponse();

            if (loadAvailabilityCombination)
            {
                LoadAvailabilityCombination();
            }

            LoadProducts();
        }
    }
}
