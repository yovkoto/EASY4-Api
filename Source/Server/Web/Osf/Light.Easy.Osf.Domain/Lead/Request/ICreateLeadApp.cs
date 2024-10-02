namespace Light.Easy.Osf.Domain.Lead.Request
{
    using System.Collections.Generic;

    public interface ICreateLeadApp
    {
        List<ProductInterest> ProductInterests { get; set; }
    }
}
