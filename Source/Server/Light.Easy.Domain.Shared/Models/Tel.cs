namespace Light.Easy.Domain.Shared.Models
{
    using Light.Easy.Domain.Common.Enums;

    public class Tel
    {
        public string prefix { get; set; }

        public string number { get; set; }

        public ETelType type { get; set; }

        /// <summary>
        /// used in cable activations
        /// </summary>
        public string callBackTime { get; set; }
    }
}
