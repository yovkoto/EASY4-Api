namespace Light.Easy.Osf.Domain.VVL
{
    using Light.Easy.Domain.Data.Base;

    public class ImportVVL : BaseEntityCreated<int>
    {
        public string Cellcode { get; set; }

        public string TariffOption { get; set; }

        public string RabattSOC { get; set; }

        public string SOCTwo { get; set; }

        public string TippText { get; set; }

        public int MtId { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
