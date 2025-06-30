namespace Light.Easy.Web.Am.Domain
{
    using Light.Easy.Domain.Data.Base;
    using System;

    public class ELearning : BaseEntityCreated<int>
    {
        public ELearning()
        {
            this.Timestamp = DateTime.UtcNow;
        }

        public int Used { get; set; } = 0;

        public new int Id { get; set; }

        public string ActivationCode { get; set; }

        public string Username { get; set; }

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }
}
