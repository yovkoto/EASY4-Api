namespace Light.Easy.Web.Log.Domain.Models
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Domain.Shared.Attributes;

    public class MonitoringModel : IAutoValidate
    {
        [MaxLength(150)]
        [Required]
        public string Container { get; set; }

        [Required]
        public string Username { get; set; }

        [Required]
        public EMonitoringStatus Status { get; set; }

        [Required]
        public EMonitoringType Type { get; set; }

        [MaxLength(127)]
        public string Code { get; set; }

        public string Text { get; set; }
    }
}
