namespace Light.Easy.Fraud.Domain.Model
{
    using Light.Easy.Domain.Common.Interfaces;
    using Light.Easy.Fraud.Domain.Mongo;
    using System;

    public class PasswordMask : FraudEntity, IOperationOffspring
    {
        public string Password { get; set; }

        public string Mask { get; set; }

        public Guid OperationId { get; set; }

        public string Surname { get; set; }

        public string Birthday { get; set; }

        public string Zip { get; set; }

        public string Iban { get; set; }

        public string CustomerId { get; set; }
    }
}
