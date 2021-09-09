namespace Light.Easy.Epos.Domain
{
    public class EposResponse<T>
    {
        public bool IsPdf { get; set; }
        public bool IsOkey { get; set; }
        public T Xml { get; set; }
    }
}
