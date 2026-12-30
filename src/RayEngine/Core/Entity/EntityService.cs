using System;
using System.Collections.Generic;
using RayEngine.Logging;

namespace RayEngine.Core.Entity
{
    internal class EntityService
    {
        private readonly Dictionary<Guid, IEntity> _entities = new();

        public EntityService()
        {
        }

        public Guid? Register(IEntity entity)
        {
            var guid = Guid.NewGuid();
            if (_entities.TryAdd(guid, entity))
            {
                Logger.Log($"Entity {guid} has been registered (GUID : {guid})", nameof(EntityService), LogType.Info);
                return guid;
            }
            Logger.Log($"Entity \"{entity.GetType().Name}\" could not be registered", nameof(EntityService), LogType.Error);
            return null;
        }

        public IEntity GetEntity(Guid guid)
        {
            return _entities[guid];
        }

        public void UpdateAll()
        {
            foreach (var entity in _entities.Values)
            {
                entity.Update();
            }
        }

        public void RenderAll()
        {
            foreach (var entity in _entities.Values)
            {
                entity.Render();
            }
        }
    }
}
