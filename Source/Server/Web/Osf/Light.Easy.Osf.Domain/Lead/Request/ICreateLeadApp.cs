namespace Light.Easy.Osf.Domain.Lead.Request
{
    using System.Collections.Generic;

    public interface ICreateLeadApp
    {
        List<string> ProductInterests { get; set; }
    }
}
