namespace Light.Easy.Web.AM.Domain
{
    using System;
    using Light.Easy.Domain.Data.Base;

    public enum ElearningImportHistoryStatus
    {
        PENDING = 0,
        COMPLETED = 1,
        FAILED = 2
    }

    public class ElearningImportHistory : BaseEntityCreated<int>
    {
        public ElearningImportHistory()
        {
        }

        public new int Id { get; set; }

        public string FileName { get; set; }

        public long FileSize { get; set; }

        public int RecordCount { get; set; }

        public ElearningImportHistoryStatus Status { get; set; }

        public string Container { get; set; }

        public string Data { get; set; }
    }
}
