using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace lokadora_api.Controllers;

[ApiController]
[Route("[controller]")]
[Route("/")] 
[Produces("application/json")]
[Consumes("application/json")]
public class PingController : ControllerBase
{
    [HttpGet("ping")]
    public async Task<IActionResult> Handler()
    {
        var result = new {
            date = DateTime.Now.ToString()
        };
        return Ok(result);
    }

}