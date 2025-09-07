using ECSLearningSimulation.ConsoleECS.Entity;

namespace ECSLearningSimulation.ConsoleECS.System;

public class DamageSystem
{
    public void Update(EntityManager em)
    {
        var positions = em.Positions;
        var healths = em.Healths;

        // Simple collision detection: if two entities occupy same cell, both lose health
        var posGroups = positions.GroupBy(kvp => (kvp.Value.X, kvp.Value.Y))
            .Where(g => g.Count() > 1);

        foreach (var group in posGroups)
        foreach (var kvp in group)
            if (healths.ContainsKey(kvp.Key))
            {
                healths[kvp.Key].Value -= 1; // each collision reduces 1 HP
                if (healths[kvp.Key].Value <= 0)
                {
                    // Entity “dies” -> remove from world
                    Console.WriteLine($"Entity {kvp.Key} died!");
                    em.Positions.Remove(kvp.Key);
                    em.Velocities.Remove(kvp.Key);
                    em.Healths.Remove(kvp.Key);
                    em.Renderables.Remove(kvp.Key);
                }
            }
    }
}