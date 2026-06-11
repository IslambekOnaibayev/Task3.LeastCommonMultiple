using Task3.LeastCommonMultiple.Extensions;
using Task3.LeastCommonMultiple.Services;

namespace Task3.LeastCommonMultiple
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddScoped<ILcmService, LcmService>();

            var app = builder.Build();

            app.MapLcmEndpoints();

            app.Run();
        }
    }
}
