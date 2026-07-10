namespace dotnet102;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class DemoController : ControllerBase
{
    [HttpGet]
    public string Get(string name)
    {
        return $"Hello {name}! Congratulations!!!";
    }
}