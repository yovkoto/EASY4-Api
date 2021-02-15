namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class Tel
    {
        public string Prefix { get; set; }

        public string Number { get; set; }

        public ETelType Type { get; set; }
    }
}
