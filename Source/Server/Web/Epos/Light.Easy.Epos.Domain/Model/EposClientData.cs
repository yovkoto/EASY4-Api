namespace Light.Easy.Epos.Domain.Model
{
    using System;

    public class EposClientData
    {
        public string EposClientName { get; set; }

        public DateTime RequestDateTime { get; set; }

        public DateTime ResponseDateTime { get; set; }

        public bool IsEposClientUp { get; set; }

        public int QueueLength { get; set; }
    }
}
