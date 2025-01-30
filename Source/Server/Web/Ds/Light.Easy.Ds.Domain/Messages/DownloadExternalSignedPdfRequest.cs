namespace Light.Easy.Ds.Domain.Messages
{
    using Light.Easy.Ds.Domain.Settings;
    using System;

    public class DownloadExternalSignedPdfRequest
    {
        public Guid CorrelationId { get; set; }

        /// <summary>
        /// Ref will contain the easy booking.Order.Id GUID.
        /// </summary>
        public string Ref { get; set; }

        public string ExternalOderId { get; set; }

        public string Brand { get; set; }

        public DsSettings DsSettings { get; set; }

        public bool ShouldPerformSecurityCheck { get; set; }
    }
}