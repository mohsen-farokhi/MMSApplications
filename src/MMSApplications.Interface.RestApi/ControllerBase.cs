using FluentResults;
using Framework.Application;
using Microsoft.AspNetCore.Mvc;

namespace MMSApplications.Interface.RestApi;

[Route("[controller]")]
[ApiController]
public abstract class ControllerBase :
    Microsoft.AspNetCore.Mvc.ControllerBase
{
    protected ControllerBase()
    {
    }

    protected ControllerBase(ICommandBus commandBus)
    {
        CommandBus = commandBus;
    }

    protected ICommandBus CommandBus { get; }

    protected IActionResult ToResult<T>(Result<T> result)
    {
        if (result.IsSuccess)
        {
            return Ok(value: result.ToMinify());
        }
        else
        {
            return BadRequest(error: result.ToResult().ToMinify());
        }
    }

    protected IActionResult ToResult<T>(T value)
    {
        var result = new Result<T>();
        result.WithValue(value);

        return Ok(value: result.ToMinify());
    }

    protected IActionResult ToResult(Result result)
    {
        if (result.IsSuccess)
        {
            return Ok(value: result.ToMinify());
        }
        else
        {
            return BadRequest(error: result.ToMinify());
        }
    }
}