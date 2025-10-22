using Microsoft.AspNetCore.Mvc;
using WebApplication1.Interfaces;
using WebApplication1.Logic.External;

namespace WebApplication1.Controllers;

[ApiController]
[Route("[controller]")]
public class CatFactController(ICatFact catFactService) : ControllerBase
{
    [HttpGet(Name = "GetCatFacts")]
    public async Task<IEnumerable<string>> Get()
    {
        return await catFactService.GetRandomFact();
    }
}

