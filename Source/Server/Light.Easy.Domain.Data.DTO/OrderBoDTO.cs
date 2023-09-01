namespace Light.Easy.Domain.Data.DTO
{
    using Light.Easy.Domain.Common.Enums;
    using System;

    public class OrderBoDTO
    {
        public Guid Id { get; set; }

        public string BrandId { get; set; }

        public int Status { get; set; }

        public EActivationType ActivationType { get; set; }

        public EBusinessCase BusinessCase { get; set; }
    }
}
