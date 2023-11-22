namespace Light.Easy.Ds.Domain.Messages
{
    using System;
    using System.Collections.Generic;
    using System.Text;
    using Light.Easy.Ds.Domain.Dtos.IdNow;
    using Light.Easy.Ds.Domain.Model;

    public class DownloadImagesResponse
    {
        public IEnumerable<IdSignImage> Images { get; set; }
    }
}
