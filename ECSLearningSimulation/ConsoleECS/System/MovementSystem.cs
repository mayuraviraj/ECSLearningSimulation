using ECSLearningSimulation.ConsoleECS.Entity;

namespace ECSLearningSimulation.ConsoleECS.System;

public class MovementSystem
{
    public void Update(EntityManager em)
    {
        foreach (var kvp in em.Velocities)
        {
            var id = kvp.Key;
            if (em.Positions.TryGetValue(id, out var pos))
            {
                pos.X += kvp.Value.dX;
                pos.Y += kvp.Value.dY;
            }
        }
    }
}