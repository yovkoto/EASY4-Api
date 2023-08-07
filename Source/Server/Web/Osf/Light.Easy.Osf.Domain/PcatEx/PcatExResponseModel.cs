namespace Light.Easy.Osf.Domain.PcatEx
{
    using System.Collections.Generic;

    public class PcatExResponseModel
    {
        public ExportCatalogResponse ExportCatalogResponse { get; set; }
    }

    public class ExportCatalogResponse
    {
        public IEnumerable<Version> versions { get; set; }
    }

    public class Version
    {
        public string date { get; set; }

        public string log { get; set; }

        public string author { get; set; }

        public string file_name { get; set; }

        public string stack { get; set; }

        public string interface_version { get; set; }

        public string reference_data_build { get; set; }
    }
}
