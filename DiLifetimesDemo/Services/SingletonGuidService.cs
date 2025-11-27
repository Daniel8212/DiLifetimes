using System;
using System.Threading.Tasks;

namespace DiLifetimesDemo.Services
{
    public class SingletonGuidService : ISingletonGuidService
    {
        public Guid Id { get; } = Guid.NewGuid();

        public async Task<Guid> ResolveScopedGuidAsync(IServiceProvider provider)
        {
            using var scope = provider.CreateScope();
            var scoped = scope.ServiceProvider.GetRequiredService<IScopedGuidService>();
            await Task.CompletedTask;
            return scoped.Id;
        }
    }
}
