namespace ContentService.Core.EndpointsSettings;

public interface IEndpoint
{
    void MapEndpoint(IEndpointRouteBuilder app);
}