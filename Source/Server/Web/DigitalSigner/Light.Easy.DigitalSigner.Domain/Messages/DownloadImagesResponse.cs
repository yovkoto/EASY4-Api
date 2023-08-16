namespace Light.Easy.DigitalSigner.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.DigitalSigner.Domain.Dtos.IdNow;
    using Light.Easy.DigitalSigner.Domain.Model;

    public class DownloadImagesResponse
    {
        public IEnumerable<IdSignImage> Images { get; set; }
    }
}
