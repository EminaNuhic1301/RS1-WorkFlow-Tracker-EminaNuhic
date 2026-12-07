using Market.Application.Modules.Purchase.Orders.Commands.Update;
using Market.Application.Modules.Purchase.Orders.Commands.Create;
using Market.Application.Modules.Purchase.Orders.Commands.Delete;
using Market.Application.Modules.Purchase.Orders.Queries.GetById;
using Market.Application.Modules.Purchase.Orders.Queries.List;
using Market.Shared.Constants;

namespace Market.API.Controllers;

[ApiController]
[Route("[controller]")]

//[Authorize] MOZDA TREBA tj ako vrati 200 treba, ako vrati 401 ne treba
public class PurchaseOrdersController(ISender sender) : ControllerBase
{
    [HttpGet]
    public async Task<PageResult<ListPurchaseOrderQueryDto>> List(
        [FromQuery] ListPurchaseOrderQuery query, CancellationToken ct)
    {
        return await sender.Send(query, ct);
    }

    [HttpGet("{id:int}")]
    public async Task<GetPurchaseOrderByIdQueryDto> GetById(int id, CancellationToken ct)
    {
        return await sender.Send(new GetPurchaseOrderByIdQuery { Id = id }, ct);
    }

    [HttpPost]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task<ActionResult<int>> Create(CreatePurchaseOrderCommand command, CancellationToken ct)
    {
        int id = await sender.Send(command, ct);

        return CreatedAtAction(nameof(GetById), new { id }, new { id });
    }

    [HttpPut("{id:int}/confirm")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Confirm(int id, CancellationToken ct)
    {
        await sender.Send(new UpdatePurchaseOrderCommand { Id = id }, ct);
        // no return -> 204 No Content
    }

    [HttpDelete("{id:int}")]
    [Authorize(Policy = PolicyNames.Admin)]
    public async Task Delete(int id, CancellationToken ct)
    {
        await sender.Send(new DeletePurchaseOrderCommand { Id = id }, ct);
        // no return -> 204 No Content
    }
}