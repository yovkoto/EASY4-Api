namespace Light.Easy.Booking.Domain
{
    public class ArchiveResponse
    {
        public string FileName { get; set; }

        // No LogReduceAttribute here because the full data is needed
        public byte[] Data { get; set; }
    }
}
