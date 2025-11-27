using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/scopes")]
    public class ScopesController : ControllerBase
    {
        private readonly IScopedGuidService _scopedService;
        private readonly IServiceProvider _provider;

        public ScopesController(IScopedGuidService scopedService, IServiceProvider provider)
        {
            _scopedService = scopedService;
            _provider = provider;
        }

        [HttpGet("/api/scopes/compare")]
        public IActionResult Compare()
        {
            using var scope = _provider.CreateScope();
            var scopedInNew = scope.ServiceProvider.GetRequiredService<IScopedGuidService>();
            return Ok(new
            {
                scopedInRequest = _scopedService.Id,
                scopedInNewScope = scopedInNew.Id
            });
        }
    }
}
