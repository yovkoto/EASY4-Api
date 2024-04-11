namespace Light.Easy.Domain.Common.Configuration
{
    public class EasyCleanUp
    {
        public string KeyPattern { get; set; }

        public int DaysToLive { get; set; }

        public int CleanUpFrequencyInDays { get; set; }
    }
}
