namespace Light.Easy.Web.EPM.Domain
{
    using Light.Easy.Domain.Data.DTO;
    using System;
    using System.Collections.Generic;
    using System.Text;

    public class BaseEpmModel
    {
        public string Id { get; set; }

        public string Name { get; set; }
    }

    public class BaseEpmFeeModel : BaseEpmModel
    {
        public FeeDTO ActivationFee { get; set; }

        public FeeDTO MonthlyFee { get; set; }
    }

    public class BaseEpmFeeFamilyModel : BaseEpmFeeModel
    {
        public int? FamilySort { get; set; }

        public string FamilyName { get; set; }
    }
}
