using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;
using System.Threading.Tasks;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/singletons")]
    public class SingletonsController : ControllerBase
    {
        private readonly ISingletonGuidService _singleton;
        private readonly IServiceProvider _provider;

        public SingletonsController(ISingletonGuidService singleton, IServiceProvider provider)
        {
            _singleton = singleton;
            _provider = provider;
        }

        [HttpGet("/api/singletons/safe-scoped")]
        public async Task<IActionResult> SafeScoped()
        {
            var scopedId = await _singleton.ResolveScopedGuidAsync(_provider);
            return Ok(new
            {
                singletonId = _singleton.Id,
                scopedResolvedId = scopedId
            });
        }
    }
}
