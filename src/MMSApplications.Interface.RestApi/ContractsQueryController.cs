using Microsoft.AspNetCore.Mvc;
using MMSApplications.Application.Contracts;

namespace MMSApplications.Interface.RestApi;

public class ContractsQueryController : ControllerBase
{
    private readonly IContractQueryRepository _repository;

    public ContractsQueryController(IContractQueryRepository repository)
    {
        _repository = repository;
    }

    [HttpPost("GetContracts")]
    public async Task<IActionResult> GetContracts
        (GetAllContractRequestDto request)
    {
        var result = await _repository.GetAll(request);

        return ToResult(result);
    }
}
