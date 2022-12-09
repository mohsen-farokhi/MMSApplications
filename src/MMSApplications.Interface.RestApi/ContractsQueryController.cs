using Microsoft.AspNetCore.Mvc;

namespace MMSApplications.Interface.RestApi;

[ApiController]
[Route("api/[controller]")]
public class ContractsQueryController : ControllerBase
{
    [HttpGet]
    public IActionResult Get()
    {
        return Ok("Response from get all");
    }
}
