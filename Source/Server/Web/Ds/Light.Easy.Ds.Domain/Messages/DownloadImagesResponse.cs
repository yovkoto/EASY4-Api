namespace Light.Easy.Ds.Domain.Messages
{
    using System.Collections.Generic;
    using Light.Easy.Ds.Domain.Dtos.IdNow;

    public class DownloadImagesResponse
    {
        public IEnumerable<IdSignImage> Images { get; set; }
    }
}
