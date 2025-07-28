namespace Light.Easy.Ds.Domain.Messages
{
    using Light.Easy.Ds.Domain.Dtos.IdNow;
    using System.Collections.Generic;

    public class DownloadImagesResponse
    {
        public IEnumerable<IdSignImage> Images { get; set; }
    }
}
