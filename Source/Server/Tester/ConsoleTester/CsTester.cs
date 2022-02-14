using Light.Easy.Web.EPM.DataAccess;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using System.Linq;
using Light.Easy.Domain.Data.DTO;
using Light.Easy.Domain.Data;
using System.Threading.Tasks;

namespace ConsoleTester
{
    public class CsTester
    {
        IConfiguration config;

        public CsTester(IConfiguration config)
        {
            this.config = config;
        }

        public async Task Run()
        {
            using (var epm = new EpmDbContext(this.config))
            {
                var osfmaps = epm.OsfPropertyMaps.ToList();

                var product = new ProductDTO()
                {
                    Id = "SM2L",
                    Hardware = new List<HardwareDTO>()
                    {
                        new HardwareDTO()
                        {
                            Id = "H05"
                        }
                    },
                    Options = new List<OptionDTO>() { 
                        new OptionDTO(){ Id = "aaa" },
                        new OptionDTO(){ Id = "bbb" },
                    }
                };
            }
        }

        //public List<OsfPropertyMap> FilterMaps(ProductDTO product, List<OsfPropertyMap> maps)
        //{ 
            
        //}
    }
}
