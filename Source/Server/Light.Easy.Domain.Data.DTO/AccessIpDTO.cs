namespace Light.Easy.Domain.Data.DTO
{
    using System;

    public class AccessIpDTO
    {
        public int Id { get; set; }
        public string Ip { get; set; }
        public Guid UserId { get; set; }
        public int AccountId { get; set; }
        public Guid ApplicationId { get; set; }
    }
}
