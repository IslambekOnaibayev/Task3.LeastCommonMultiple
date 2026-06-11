using Task3.LeastCommonMultiple.Services;

namespace Task3.LeastCommonMultiple.Endpoints
{
    public static class LcmEndpoint
    {
        private const string Route = "/islambek_onaibayev_gmail_com";

        public static IEndpointRouteBuilder MapLcmEndpoint(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapGet(Route, HandleAsync)
                .WithName("GetLcm")
                .Produces<string>(StatusCodes.Status200OK, "text/plain");

            return endpoints;
        }

        private static IResult HandleAsync(string? x, string? y, ILcmService lcmService)
        {
            var result = lcmService.Calculate(x, y);

            return Results.Text(result, "text/plain");
        }
    }
}
