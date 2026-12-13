using Market.Application.Modules.Catalog.ProductBundles.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
[Authorize(Policy = "Staff")]
public sealed class ProductBundlesController(ISender sender) : ControllerBase
{
    [HttpGet]
    public Task<PageResult<ListProductBundlesQueryDto>> List(
        [FromQuery] ListProductBundlesQuery query,
        CancellationToken ct) => sender.Send(query, ct);

    // TODO (student): POST /ProductBundles - kreiranje paketa sa stavkama.
}
