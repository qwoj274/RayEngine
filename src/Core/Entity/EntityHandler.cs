using System;
using System.Collections.Generic;

namespace ConsoleApp.src.Core.Entity
{
    internal class EntityHandler
    {
        private Dictionary<Guid, IEntity> _entities = new();

        public EntityHandler()
        {
            ///
        }

        public Guid? CreateNew(IEntity entity)
        {
            Guid guid = Guid.NewGuid();
            if (_entities.TryAdd(guid, entity))
                return guid;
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

        public void UpdateAndRenderAll()
        {
            foreach (var entity in _entities.Values)
            {
                entity.Update();
                entity.Render();
            }
        }
    }
}
