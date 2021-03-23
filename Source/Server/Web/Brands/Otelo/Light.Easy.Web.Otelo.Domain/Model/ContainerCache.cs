using Light.Easy.Domain.Abstractions;
using Light.Easy.Domain.Data.DTO;
using System;
using System.Collections.Generic;
using System.Text;
using static Light.Easy.Domain.Common.Constants;

namespace Light.Easy.Web.Otelo.Domain.Model
{
    /// <summary>
    /// Class we use to cache global stuff
    /// </summary>
    public class ContainerCache : ICacheable
    {
        public List<ProductDTO> products { get; set; }

        public string Key {
            get {
                return $"{BrandKeys.Otelo}:cache";
            }
        }
    }
}
