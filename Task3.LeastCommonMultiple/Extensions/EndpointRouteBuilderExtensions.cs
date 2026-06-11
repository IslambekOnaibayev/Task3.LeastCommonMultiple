using Task3.LeastCommonMultiple.Endpoints;

namespace Task3.LeastCommonMultiple.Extensions
{
    public static class EndpointRouteBuilderExtensions
    {
        public static IEndpointRouteBuilder MapLcmEndpoints(this IEndpointRouteBuilder endpoints)
        {
            endpoints.MapLcmEndpoint();

            return endpoints;
        }
    }
}
