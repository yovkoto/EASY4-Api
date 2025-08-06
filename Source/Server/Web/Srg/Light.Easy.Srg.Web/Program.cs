using Light.Easy.Domain.Web;
using Light.Easy.Srg.Web.Hubs;

public class Program : ProgramBase
{
    public static void Main(string[] args)
    {
        MainBase(args);

        HubProvider.StartBackgroundTasks();
    }
}
