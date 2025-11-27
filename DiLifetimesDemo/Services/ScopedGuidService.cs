using System;

namespace DiLifetimesDemo.Services
{
    public class ScopedGuidService : IScopedGuidService, IDisposable
    {
        public Guid Id { get; } = Guid.NewGuid();
        public void Dispose() { /* no-op - present to demonstrate disposal */ }
    }
}
