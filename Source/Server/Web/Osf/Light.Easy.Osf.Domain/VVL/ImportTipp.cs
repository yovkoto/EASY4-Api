namespace Light.Easy.Osf.Domain.VVL
{
    using System;
    using System.ComponentModel.DataAnnotations.Schema;
    using Light.Easy.Domain.Data.Base;

    public class ImportTipp : BaseEntityCreated<int>
    {
        public string CampCode { get; set; }

        public string CellCode { get; set; }

        public string ProductFamilyIds { get; set; }

        public string ProductFamilyName { get; set; }

        public string TippType { get; set; }

        public string TransActionType { get; set; }

        public string Beschreibung { get; set; }

        public string TariffOption { get; set; }

        public string SOC { get; set; }

        public string Ebene { get; set; }

        public string Hinweis { get; set; }

        public string CatKey { get; set; }

        public string BrandKey { get; set; }
    }
}
