namespace Light.Easy.Domain.Shared.Models
{
    public class EposOutputMessage
    {
        public CustomerLogin UpdatedLoginData { get; set; }

        public byte[] XML { get; set; }
    }
}
