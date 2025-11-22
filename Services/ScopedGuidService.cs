using System;

namespace ServiceLifetimeDemo.Services
{
    public class ScopedGuidService : IGuidService
    {
        private readonly Guid _guid = Guid.NewGuid();

        public Guid GetGuid()
        {
            return _guid;
        }
    }
}

