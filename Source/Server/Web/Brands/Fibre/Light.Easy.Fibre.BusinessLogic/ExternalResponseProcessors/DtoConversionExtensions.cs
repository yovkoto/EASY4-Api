namespace Light.Easy.Fibre.BusinessLogic.ExternalResponseProcessors
{
    using Light.Easy.Fibre.Domain.Classes.DTO.External.Responses;
    using Light.Easy.Fibre.Domain.Classes.DTO.Own.Responses.AvailabilitySpecifics;
    using System.Runtime.CompilerServices;

    public static class DtoConversionExtensions
    {

        //Sometimes, we get duplicates in the Availability, e.g. the same product type twice etc.
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static List<SubDependency> NormalizedList(this IEnumerable<SubDependency> dependencies)
        {
            var dictionaryByProductTypeId = new Dictionary<string, SubDependency>();

            foreach (var dependency in dependencies)
            {
                var productTypeId = dependency.ProductTypeId;

                if (!dictionaryByProductTypeId.ContainsKey(productTypeId))
                {
                    dictionaryByProductTypeId.Add(productTypeId, dependency);
                }

                var prunedDependency = dictionaryByProductTypeId[productTypeId];

                foreach (var sub in dependency.Subs)
                {
                    if (!prunedDependency.Subs.Contains(sub))
                    {
                        prunedDependency.Subs.Add(sub);
                    }
                }
            }
            return dictionaryByProductTypeId.Values.Select(x => x).ToList();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static Sub ToSub(this DetailValue detailValue)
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
                                            .NormalizedList();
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
                                            .NormalizedList();
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private static ProductType ToProductType(this Detail detail)
        {
            var result = new ProductType()
            {
                Id = detail.key
            };

            if (detail.values != null)
            {
                result.Subs = detail.values.ConvertAll(x => x.ToSub());
            }

            return result;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        public static Product ToProduct(this ProductsWithDetail productWithDetail)
        {
            var result = new Product()
            {
                Id = productWithDetail.id
            };

            var details = productWithDetail.details;

            if (details != null)
            {
                result.ProductTypes = details.ConvertAll(x => x.ToProductType());
            }

            return result;
        }
    }
}
