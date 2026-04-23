using Microsoft.AspNetCore.Mvc;
using OrderRouter.Application.DTOs;
using OrderRouter.Application.UseCases;

namespace OrderRouter.Api.Controllers;

[ApiController]
[Route("api")]
public sealed class OrderRoutingController : ControllerBase
{
    private readonly RouteOrderUseCase _useCase;

    public OrderRoutingController(RouteOrderUseCase useCase)
    {
        _useCase = useCase;
    }

    /// <summary>
    /// Routes a multi-item order to the best available supplier(s).
    /// Always returns HTTP 200 — feasibility is expressed in the response body.
    /// </summary>
    [HttpPost("route")]
    public async Task<IActionResult> Route([FromBody] RouteOrderRequest request)
    {
        var response = await _useCase.ExecuteAsync(request);
        return Ok(response);
    }
}
