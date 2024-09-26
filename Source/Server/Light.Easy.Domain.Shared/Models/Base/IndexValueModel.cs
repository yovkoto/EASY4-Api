namespace Light.Easy.Domain.Shared.Models.Base
{
    public class IndexValueModel
    {
        public IndexValueModel()
        {
        }

        public IndexValueModel(int index, char value)
        {
            this.Index = index;

            this.Value = value;
        }

        public int Index { get; set; }

        public char Value { get; set; }
    }
}
