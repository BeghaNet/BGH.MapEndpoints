
using Microsoft.AspNetCore.Routing;
namespace BGH.MapEndpoints;
public interface IEndpoint
{
	void MapEndpoint(IEndpointRouteBuilder app);
}
