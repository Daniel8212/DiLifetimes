using Microsoft.AspNetCore.Mvc;
using DiLifetimesDemo.Services;

namespace DiLifetimesDemo.Controllers
{
    [ApiController]
    [Route("api/diagnostics")]
    public class DiagnosticsController : ControllerBase
    {
        private readonly ITransientGuidService _transient1;
        private readonly ITransientGuidService _transient2;
        private readonly IScopedGuidService _scoped1;
        private readonly IScopedGuidService _scoped2;
        private readonly ISingletonGuidService _singleton1;
        private readonly ISingletonGuidService _singleton2;

        public DiagnosticsController(
            ITransientGuidService transient1,
            ITransientGuidService transient2,
            IScopedGuidService scoped1,
            IScopedGuidService scoped2,
            ISingletonGuidService singleton1,
            ISingletonGuidService singleton2)
        {
            _transient1 = transient1;
            _transient2 = transient2;
            _scoped1 = scoped1;
            _scoped2 = scoped2;
            _singleton1 = singleton1;
            _singleton2 = singleton2;
        }

        [HttpGet("/api/diagnostics/lifetimes")]
        public IActionResult Lifetimes()
        {
            return Ok(new
            {
                transient1 = _transient1.Id,
                transient2 = _transient2.Id,
                scoped1 = _scoped1.Id,
                scoped2 = _scoped2.Id,
                singleton1 = _singleton1.Id,
                singleton2 = _singleton2.Id
            });
        }
    }
}
