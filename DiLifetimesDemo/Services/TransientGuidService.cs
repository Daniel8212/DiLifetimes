using System;

namespace DiLifetimesDemo.Services
{
    public class TransientGuidService : ITransientGuidService
    {
        public Guid Id { get; } = Guid.NewGuid();
    }
}
