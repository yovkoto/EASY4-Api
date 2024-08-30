namespace Light.Easy.Osf.Domain.Base
{
    using Light.Easy.Osf.Domain.Common.Interfaces;
    using System;

    public class BaseOsfRequestModel : IOsfRequestModel
    {
        public string Originator { get; set; }

        public Guid OperationId { get; set; }

        public Guid? ParentOperationId { get; set; }

        public bool SkipOsfProperties { get; set; } = false;
    }
}
