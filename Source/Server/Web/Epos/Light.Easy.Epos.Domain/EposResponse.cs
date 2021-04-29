namespace Light.Easy.Epos.Domain
{
    public class EposResponse<T>
    {
        public bool IsOkey { get; set; }
        public T Xml { get; set; }
    }
}
