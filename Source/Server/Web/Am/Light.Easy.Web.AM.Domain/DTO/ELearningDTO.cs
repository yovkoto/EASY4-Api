namespace Light.Easy.Web.AM.Domain.DTO
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Data.DTO.Base;
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.Text.Json.Serialization;

    public class ELearningDTO : BaseModelContext<int>, IContainsError, IAutoValidate
    {
        [JsonIgnore]
        public new int Id { get; set; }

        [Required]
        [MaxLength(20)]
        public string ActivationCode { get; set; }

        [Required]
        public string Username { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
