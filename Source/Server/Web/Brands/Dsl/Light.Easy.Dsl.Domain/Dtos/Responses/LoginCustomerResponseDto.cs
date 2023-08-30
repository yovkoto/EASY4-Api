namespace Light.Easy.Dsl.Domain.Dtos.Responses
{
    using Light.Easy.Models.DTO.Booking;

    public class LoginCustomerResponseDto
    {
        public string OrderId { get; set; }

        public ProcessDTO Process { get; set; }
    }
}
