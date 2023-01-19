using Framework.Application;
using Microsoft.AspNetCore.Mvc;
using MMSApplications.Application.Contracts;

namespace MMSApplications.Interface.RestApi;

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

        return ToResult(result);
    }

    [HttpPatch("{contractId}/InitialConfirmation")]
    public async Task<IActionResult> InitialConfirmation
        (long contractId)
    {
        var result = await _commandBus.Dispatch
            (new InitialConfirmation(contractId));

        return ToResult(result);
    }

    [HttpPatch("{contractId}/NeedToBeCorrect")]
    public async Task<IActionResult> NeedToBeCorrect
        (long contractId)
    {
        var result = await _commandBus.Dispatch
            (new NeedToBeCorrect(contractId));

        return ToResult(result);
    }
}


