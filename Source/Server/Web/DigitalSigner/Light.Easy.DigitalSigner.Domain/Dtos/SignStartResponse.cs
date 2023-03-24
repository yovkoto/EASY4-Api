namespace Light.Easy.DigitalSigner.Domain.Dtos
{
    using System;

    public class SignStartResponse
    {
        public Guid OrderId { get; set; }
        public int OrderIdExternal { get; set; }
    }
}
