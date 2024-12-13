namespace Light.Easy.Ds.Domain.Dtos.IdNow
{
    using System;

    public class DownloadSignedPdfResponse
    {
        public Guid CorrelationId { get; set; }

        public DownloadSignedPdfResponseItem[] PDFs { get; set; }
    }
}
