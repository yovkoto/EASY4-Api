namespace Light.Easy.Connectivity.Log
{
    using Light.Easy.Domain.Common.Models.Json;

    public class ProcessLogBase : TypedBase
    {
        public int All { get; set; }

        public int Success { get; set; }

        public int Failed { get; set; }
    }
}
