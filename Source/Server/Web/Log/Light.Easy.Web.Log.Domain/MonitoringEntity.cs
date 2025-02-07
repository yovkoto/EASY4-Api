namespace Light.Easy.Web.Log.Domain
{
    using Light.Easy.Connectivity.Log;
    using System;
    using System.ComponentModel.DataAnnotations;

    public enum EMonitoringStatus
    {
        Undefined = 0,
        Ok = 1,
        Warning = 2,
        Error = 4,
        Info = 8,

        /// <summary>
        /// will be set if the text contains a json object. <see cref="ProcessLogBase"/>.
        /// </summary>
        Json = 16
    }

    public enum EMonitoringType
    {
        Undefined = 0,
        Info = 1,
        Status = 2,
        Login = 3,
        Booking = 4,
    }

    public class MonitoringEntity : LogEntityBase
    {
        public MonitoringEntity()
        {
            this.Created = DateTime.Now;
        }

        [MaxLength(150)]
        public string Container { get; set; }

        public string Username { get; set; }

        public EMonitoringStatus Status { get; set; }

        public EMonitoringType Type { get; set; }

        [MaxLength(127)]
        public string Code { get; set; }

        public string Text { get; set; }

        public DateTime? Created { get; set; }
    }
}
