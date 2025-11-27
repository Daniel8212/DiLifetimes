using System;
using System.Threading.Tasks;

namespace DiLifetimesDemo.Services
{
    public interface ISingletonGuidService
    {
        Guid Id { get; }
        Task<Guid> ResolveScopedGuidAsync(IServiceProvider provider);
    }
}
