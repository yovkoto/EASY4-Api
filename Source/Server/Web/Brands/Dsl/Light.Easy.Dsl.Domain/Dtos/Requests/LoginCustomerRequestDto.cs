namespace Light.Easy.Dsl.Domain.Dtos.Requests
{
    using System;

    public class LoginCustomerRequestDto
    {
        public string OrderId { get; set; }

        public string Void { get; set; }

        public string AreaCode { get; set; }

        public string LocalNumber { get; set; }

        public DateTime BirthDate { get; set; }
    }
}
