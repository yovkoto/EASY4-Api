namespace Light.Easy.Ds.Domain.Dtos.IdNow
{
    using Light.Easy.Domain.Common;
    using Light.Easy.Domain.Common.Enums;
    using Light.Easy.Domain.Shared.Models;

    public class IdSignImage
    {
        public string Image { get; set; }

        public string Filename { get; set; }

        public Document ToDocument()
        {
            EDocumentType type = EDocumentType.IdCardResidence;

            if (this.Filename.ToLower().IndexOf("idback") > 0)
            {
                type = EDocumentType.IdCardBack;
            }
            else if (this.Filename.ToLower().IndexOf("idfront") > 0)
            {
                type = EDocumentType.IdCardFront;
            }
            else if (this.Filename.ToLower().IndexOf("additional") > 0)
            {
                type = EDocumentType.IdAdditional;
            }

            return new Document()
            {
                Content = this.Image,
                Name = this.Filename,
                Type = type,
                ContentType = Constants.HttpContentType.ImageJpeg
            };
        }
    }
}
