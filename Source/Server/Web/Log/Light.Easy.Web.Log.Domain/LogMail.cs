namespace Light.Easy.Web.Log.Domain
{
    using System;

    /// <summary>
    /// We will track who got which email when by subject.
    /// </summary>
    public class LogMail : LogEntityBase
    {
        public LogMail()
        {
            this.Created = DateTime.Now;
        }

        public string Target { get; set; }

        public string Subject { get; set; }

        public string Username { get; set; }

        public DateTime Created { get; set; }
    }
}
