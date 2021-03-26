namespace Light.Easy.Web.Otelo.Domain.Response
{
    using Light.Easy.Brand.Abstractions;
    using Light.Easy.Web.Otelo.Domain.Model.Document;

    public class DocumentResponse : OteloBaseResponse, IApiResponse<Document>
    {
        public new Document data { get; set; }
    }
}
