namespace Light.Easy.Web.Vf.Domain.Xml.SharedModels
{
    public class MiddlewareError
    {
        public int status { get; set; }
        public string title { get; set; }
        public string type { get; set; }
        public MiddlewareErrorDetail detail { get; set; }
    }

    public class MiddlewareErrorDetail
    {
        public int code { get; set; }
        public string title { get; set; }
        public string text { get; set; }
    }
}
