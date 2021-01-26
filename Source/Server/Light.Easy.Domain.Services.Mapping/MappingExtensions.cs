<<<<<<< HEAD
<<<<<<< HEAD:Source/Server/Light.Easy.Domain.Services.Mapping/MappingExtensions.cs
﻿namespace Light.Easy.Domain.Services.Mapping
=======
﻿namespace Light.Easy.Services.Mapping
>>>>>>> sample-saga:Source/Server/Light.Easy.Services.Mapping/MappingExtensions.cs
{
    public static class MappingExtensions
    {
        //public static IServiceCollection AutoMapperAssembly (this IServiceCollection)
=======
﻿namespace Light.Easy.Domain.Services.Mapping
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

>>>>>>> sample-saga
    }
}
