namespace Light.Easy.Epos.Domain
{
    public class EposRequest<T>
    {
        public T Xml { get; set; }

        // public RequestCallbackSettings Settings { get; set; }
    }
}
