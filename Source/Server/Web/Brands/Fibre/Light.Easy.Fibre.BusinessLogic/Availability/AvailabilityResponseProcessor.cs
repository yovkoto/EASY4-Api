namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;

    public class AvailabilityResponseProcessor
    {
        private readonly AvailabilityResponseRaw responseRaw;

        public AvailabilityResponse Result { get; private set; }

        public AvailabilityResponseProcessor(AvailabilityResponseRaw responseRaw)
        {
            this.responseRaw = responseRaw;

            Result = new AvailabilityResponse();
        }

        private void LoadFromRawAvailabilityResponse()
        {
            Result.ProductsWithDetails =
                                            responseRaw
                                            .ProductsWithDetails
                                            .Where(x => x.productCategory == ProductCategories.Fibre)
                                            .ToList();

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
            //Note: Sales phase is not in use at the moment for combination matching.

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

            Result.Specifics.AvailabilityCombination = combination;
        }

        private void BindProductDependencies()
        {
            var allProducts = new List<Product>();

            foreach (var product in Result.ProductsWithDetails)
            {
                var productDto = new Product()
                {
                    ProductId = product.id
                };

                var details = product.details;

                if (details != null)
                {
                    foreach (var detail in details)
                    {
                        foreach (var value in detail.values)
                        {
                            var id = value.id;

                            var requires = value.requires;
                            var disallows = value.disallows;

                            var hasRequires = requires != null && requires.Any();
                            var hasDisallows = disallows != null && disallows.Any();

                            if (hasRequires || hasDisallows)
                            {
                                var subDependencies = new SubDependencies();

                                subDependencies.SubId = id;

                                if (hasRequires)
                                {
                                    subDependencies.Requires = requires!
                                                                    .SelectMany(x =>
                                                                                    x
                                                                                    .values
                                                                                    .ConvertAll(y =>
                                                                                                    new SubDependency()
                                                                                                    {
                                                                                                        DetailKey = x.key,
                                                                                                        Products = x.values
                                                                                                    }
                                                                                                )
                                                                                )
                                                                    .ToList();
                                }

                                if (hasDisallows)
                                {
                                    subDependencies.Disallows = disallows!
                                                                      .SelectMany(x =>
                                                                                  x
                                                                                  .values
                                                                                  .ConvertAll(y =>
                                                                                                    new SubDependency()
                                                                                                    {
                                                                                                        DetailKey = x.key,
                                                                                                        Products = x.values
                                                                                                    }
                                                                                              )
                                                                                  )
                                                                      .ToList();
                                }

                                productDto.SubDependencies = subDependencies;
                            }
                        }
                    }
                }

                allProducts.Add(productDto);
            }

            Result.Specifics.Products = allProducts;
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

            BindAvailabilityCombination();

            BindProductDependencies();
        }
    }
}
