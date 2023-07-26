namespace Light.Easy.Web.Log.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations;

    public enum EMonitoringStatus
    {
        Ok = 0,
        Warning = 1,
        Error = 2,
        Info = 4,

        /// <summary>
        /// will be set if the text contains a json object
        /// </summary>
        Json = 8
    }

    public enum EMonitoringType
    {
        Info = 0,
        Status = 1,
        Login = 2,
        Booking = 3,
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
