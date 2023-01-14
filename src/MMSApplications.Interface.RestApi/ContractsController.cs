using Framework.Application;
using Microsoft.AspNetCore.Mvc;
using MMSApplications.Application.Contracts;

namespace MMSApplications.Interface.RestApi;

[ApiController]
[Route("api/[controller]")]
public class ContractsController : ControllerBase
{
    private readonly ICommandBus _commandBus;

    public ContractsController(ICommandBus commandBus)
    {
        _commandBus = commandBus;
    }

    [HttpPost]
    public async Task<IActionResult> Post()
    {
        var result = await _commandBus.Dispatch<PlaceContract, long>
            (new PlaceContract());

        if (result.IsFailed)
            return BadRequest(result.ToResult());

        return Ok(result);
    }

    [HttpPatch("{contractId}/InitialConfirmation")]
    public async Task<IActionResult> InitialConfirmation
        (long contractId)
    {
        var result = await _commandBus.Dispatch
            (new InitialConfirmation(contractId));

        if (result.IsFailed)
            return BadRequest(result);

        return Ok();
    }

    [HttpPatch("{contractId}/NeedToBeCorrect")]
    public async Task<IActionResult> NeedToBeCorrect
        (long contractId)
    {
        var result = await _commandBus.Dispatch
            (new NeedToBeCorrect(contractId));

        if (result.IsFailed)
            return BadRequest(result);

        return Ok();
    }
}
