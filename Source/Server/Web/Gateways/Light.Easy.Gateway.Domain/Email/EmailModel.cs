namespace Light.Easy.Gateway.Domain.Email
{
    public class EmailModel
    {
        public string To { get; set; }

        public string Subject { get; set; }

        public string Body { get; set; }

        public bool IsBodyHtml { get; set; } = true;
    }
}
