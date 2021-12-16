namespace Light.Easy.Epos.Domain
{
    public class EposResponse<T>
    {
        public bool IsPdf { get; set; }

        public T Xml { get; set; }

        public int EposServerStatus { get; set; }
    }
}
