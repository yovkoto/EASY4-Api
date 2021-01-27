namespace Light.Easy.Domain.Services.Mapping
{
    using System;

    public static class MappingExtensions
    {
        public static TDestination To<TDestination>(this object source)
            => source switch
            {
                null => throw new ArgumentNullException(nameof(source)),

                _ => MappingProfile.MapperInstance.Map<TDestination>(source)
            };

        public static TDestination To<TSource, TDestination>(this TSource source, TDestination destination)
            => source switch
            {
                null => throw new ArgumentNullException(nameof(source)),

                _ => MappingProfile.MapperInstance.Map(source, destination)
            };

    }
}
