namespace Light.Easy.Web.Log.Domain.Models
{
    using System.ComponentModel.DataAnnotations;
    using Light.Easy.Domain.Common.Interfaces;

    public class MonitoringModel : IAutoValidate
    {
        [MaxLength(150)]
        public string Container { get; set; }

        [Required]
        public string Username { get; set; }

        public EMonitoringStatus Status { get; set; }

        public EMonitoringType Type { get; set; }

        [MaxLength(127)]
        public string Code { get; set; }

        public string Text { get; set; }
    }
}
