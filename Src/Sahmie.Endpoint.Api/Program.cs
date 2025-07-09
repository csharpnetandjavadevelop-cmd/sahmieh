using Maad.EndPoints.Web;
using Sahmie.Endpoint.Api;

public class Program
{
    public static void Main(string[] args)
    {
        new MaadProgram().Main(args, typeof(Startup), "appsettings.json", "appsettings.maad.json", "appsettings.serilog.json");
    }
}
