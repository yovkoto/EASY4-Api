namespace Light.Easy.Domain.Common.Models.Json
{
    /// <summary>
    /// will be used for all json encoded data objects which will hold information how to be deserialized. 
    /// </summary>
    public class TypedBase
    {
        public string Type { get; set; }

        public object Data { get; set; }

        public int Duration { get; set; }
    }

    public class ProcessCount
    {
        public int All { get; set; }

        public int Ok { get; set; }

        public int Failed { get; set; }

    }
}
