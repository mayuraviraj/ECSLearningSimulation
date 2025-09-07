using ECSLearningSimulation.ConsoleECS.Components;

namespace ECSLearningSimulation.ConsoleECS.Entity;

public class EntityManager
{
    private readonly List<Entity> _entities = new();
    private int _nextId = 1;
    public Dictionary<int, Health> Healths = new();

    public Dictionary<int, Position> Positions = new();
    public Dictionary<int, Renderable> Renderables = new();
    public Dictionary<int, Velocity> Velocities = new();

    public Entity CreateEntity()
    {
        var e = new Entity(_nextId++);
        _entities.Add(e);
        return e;
    }

    public void AddComponent(Entity e, Position p)
    {
        Positions[e.Id] = p;
    }

    public void AddComponent(Entity e, Velocity v)
    {
        Velocities[e.Id] = v;
    }

    public void AddComponent(Entity e, Health h)
    {
        Healths[e.Id] = h;
    }

    public void AddComponent(Entity e, Renderable r)
    {
        Renderables[e.Id] = r;
    }

    public IEnumerable<Entity> GetAllEntities()
    {
        return _entities;
    }
}