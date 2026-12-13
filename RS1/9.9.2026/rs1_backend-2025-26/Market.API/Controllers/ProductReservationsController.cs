using Market.Application.Modules.Catalog.ProductReservations.Commands.Create;
using Market.Application.Modules.Catalog.ProductReservations.Commands.Delete;
using Market.Application.Modules.Catalog.ProductReservations.Commands.Update;
using Market.Application.Modules.Catalog.ProductReservations.Queries.GetById;
using Market.Application.Modules.Catalog.ProductReservations.Queries.List;
using Market.Application.Modules.Catalog.Products.Commands.Create;
using Market.Application.Modules.Catalog.Products.Commands.Delete;
using Market.Application.Modules.Catalog.Products.Commands.Update;
using Market.Application.Modules.Catalog.Products.Queries.GetById;
using Market.Application.Modules.Catalog.Products.Queries.List;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]
public class ProductReservationsController(ISender sender) : ControllerBase
{
    [HttpPost]
    [Authorize(Policy = "Staff")]
    public async Task<ActionResult<int>> Create(CreateProductReservationsCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}")]
    [Authorize(Policy = "Staff")]
    public async Task Update(int id, UpdateProductReservationsCommand command, CancellationToken ct)
    {
        // ID from the route takes precedence
        command.Id = id;
        await sender.Send(command, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = "Staff")]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeleteProductReservationsCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<GetProductReservationByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        var category = await sender.Send(new GetProductReservationByIdQuery { Id = id }, ct);
        return category; // if NotFoundException -> 404 via middleware
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<PageResult<ListProductReservationsQueryDto>> List([FromQuery] ListProductReservationsQuery query, CancellationToken ct)
    {
        var result = await sender.Send(query, ct);
        return result;
    }

    //[HttpPut("{id:int}/disable")]
    //public async Task Disable(int id, CancellationToken ct)
    //{
    //    await sender.Send(new DisableProductCategoryCommand { Id = id }, ct);
    //    // no return -> 204 No Content
    //}

    //[HttpPut("{id:int}/enable")]
    //public async Task Enable(int id, CancellationToken ct)
    //{
    //    await sender.Send(new EnableProductCategoryCommand { Id = id }, ct);
    //    // no return -> 204 No Content
    //}
}
