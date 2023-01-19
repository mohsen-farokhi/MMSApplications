using Microsoft.AspNetCore.Mvc;

namespace MMSApplications.Interface.RestApi;

public class ContractsQueryController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Response from get all");
    }
}
