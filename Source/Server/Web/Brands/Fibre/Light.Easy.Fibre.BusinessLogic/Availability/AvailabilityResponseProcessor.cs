namespace Light.Easy.Fibre.BusinessLogic.Availability
{
    using Light.Easy.Fibre.BusinessLogic.ExcelProcessing;
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;
    using System.Runtime.CompilerServices;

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

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Sub ToSub(DetailValue detailValue)
        {
            var result = new Sub()
            {
                Id = detailValue.id
            };

            var requires = detailValue.requires;
            var disallows = detailValue.disallows;

            var hasRequires = requires != null && requires.Any();
            var hasDisallows = disallows != null && disallows.Any();

            if (hasRequires)
            {
                result.Requires = requires!
                                            .SelectMany(x =>
                                                            x
                                                            .values
                                                            .ConvertAll(y =>
                                                                            new SubDependency()
                                                                            {
                                                                                ProductTypeId = x.key,
                                                                                Subs = x.values
                                                                            }
                                                                        )
                                                        )
                                            .ToList();
            }

            if (hasDisallows)
            {
                result.Disallows = disallows!
                                            .SelectMany(x =>
                                                        x
                                                        .values
                                                        .ConvertAll(y =>
                                                                        new SubDependency()
                                                                        {
                                                                            ProductTypeId = x.key,
                                                                            Subs = x.values
                                                                        }
                                                                    )
                                                        )
                .ToList();
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private ProductType ToProductType(Detail detail)
        {
            var result = new ProductType()
            {
                Id = detail.key
            };

            if (detail.values != null)
            {
                result.Subs = detail.values.ConvertAll(x => ToSub(x));
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Product ToProduct(ProductsWithDetail productWithDetail)
        {
            var result = new Product()
            {
                Id = productWithDetail.id
            };

            var details = productWithDetail.details;

            if (details != null)
            {
                result.ProductTypes = details.ConvertAll(x => ToProductType(x));
            }

            return result;
        }

        private void LoadProducts()
        {
            var productsWithDetails = Result.ProductsWithDetails;

            if (productsWithDetails != null)
            {
                Result.Specifics.Products = productsWithDetails.ConvertAll(x => ToProduct(x));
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

            LoadAvailabilityCombination();

            LoadProducts();
        }
    }
}
