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
        await _commandBus.Dispatch
            (new PlaceContract());

        return Ok();
    }

    [HttpPatch("{contractId}/InitialConfirmation")]
    public async Task<IActionResult> InitialConfirmation
        (long contractId)
    {
        await _commandBus.Dispatch
            (new InitialConfirmation(contractId));

        return Ok();
    }

    [HttpPatch("{contractId}/NeedToBeCorrect")]
    public async Task<IActionResult> NeedToBeCorrect
        (long contractId)
    {
        await _commandBus.Dispatch
            (new NeedToBeCorrect(contractId));

        return Ok();
    }
}
