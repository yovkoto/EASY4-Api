namespace Light.Easy.Web.Am.Domain
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;
    using Light.Easy.Web.AM.Domain.DTO;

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
