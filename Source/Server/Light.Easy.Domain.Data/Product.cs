namespace Light.Easy.Domain.Data
{
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Data.Base;
    using Newtonsoft.Json;
    using System;
    using System.Linq;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations.Schema;

    [Table("Product", Schema = Brand.Schema)]
    public class Product : BaseEntityNameKey<int>
    {
        public string osfKey { get; set; }

        public int brandId { get; set; }

        public int businessCases { get; set; }

        public int creditDebitType { get; set; }

        public virtual Brand brand { get; set; }

        public ICollection<ProductHardware> productHardware { get; set; }

        public ICollection<ProductProperty> properties { get; set; }

<<<<<<< HEAD
        //[NotMapped]
        //[JsonIgnore]
        //public List<EBusinessCase> BusinessCasesList {
        //    get {
        //        return Enum.GetValues(typeof(EBusinessCase))
        //                    .Cast<EBusinessCase>()
        //                    .ToList();
        //    }
        //}
=======
        [NotMapped]
        [JsonIgnore]
        public List<EBusinessCase> BusinessCasesList
        {
            get
            {
                return Enum.GetValues(typeof(EBusinessCase))
                            .Cast<EBusinessCase>()
                            .ToList();
            }
        }
>>>>>>> 26f294362ef0d35a8b5a2980a4043e6f2d4ee2d6

        [JsonIgnore]
        public int? ActivationFee { get; set; }

        //todo: move objects to EPM.Domain
        /*
        [NotMapped]
        public FeeDTO ActivationPrice
        {
            get
            {
                return new FeeDTO(this.ActivationFee ?? 0);
            }
            set
            {
                this.ActivationFee = value.price;
            }
        }
        */
    }
}
