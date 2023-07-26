namespace Light.Easy.Domain.Data
{
    public class OptionRule
    {
        public int OptionId { get; set; }

        public virtual Option Option { get; set; }

        public int TypeId { get; set; }

        public string RemoveSOC { get; set; }
    }
}
