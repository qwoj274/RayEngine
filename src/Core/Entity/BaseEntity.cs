namespace ConsoleApp.src.Core.Entity
{
    internal abstract class BaseEntity : IEntity
    {
        public abstract void Render();

        public abstract void Update();
    }
}
