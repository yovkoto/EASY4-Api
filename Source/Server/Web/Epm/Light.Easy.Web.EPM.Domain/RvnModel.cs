namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data;
    using System.Collections.Generic;

    public class RvnModel
    {
        public List<BusinessRvn> Rvn { get; set; }

        public List<BusinessRvnProductDTO> Products { get; set; }
    }

    public class BusinessRvnProductDTO
    {
        public string ProductId { get; set; }

        public string RvnKey { get; set; }

        public string RvnId { get; set; }

        public string OsfKey { get; set; }

        public double? DiscountPercent { get; set; }

        public int? MonthlyFee { get; set; }

        public string Sku { get; set; }
    }
}
