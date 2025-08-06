namespace Light.Easy.Srg.Domain.Classes.Config
{
    public class SRGConfiguration
    {
        public int StatisticsLogIntervalMinutes { get; set; } = 15;

        public SRBConfiguration SRBConfiguration { get; set; } = new SRBConfiguration();
    }
}
