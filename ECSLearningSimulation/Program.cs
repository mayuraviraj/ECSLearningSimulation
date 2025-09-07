// ==== Program ====

using ECSLearningSimulation.ConsoleECS.Components;
using ECSLearningSimulation.ConsoleECS.Entity;
using ECSLearningSimulation.ConsoleECS.System;

internal class Program
{
    private static void Main()
    {
        const int width = 20;
        const int height = 10;

        EntityManager em = new();
        MovementSystem movement = new();
        RenderSystem render = new(width, height);
        DamageSystem damage = new();

        // Create Player
        var player = em.CreateEntity();
        em.AddComponent(player, new Position { X = 0, Y = 0 });
        em.AddComponent(player, new Velocity { dX = 1, dY = 1 });
        em.AddComponent(player, new Health { Value = 5 });
        em.AddComponent(player, new Renderable { Symbol = '@' });

        // Create Enemies
        for (var i = 0; i < 3; i++)
        {
            var enemy = em.CreateEntity();
            em.AddComponent(enemy, new Position { X = 10 + i * 2, Y = 2 });
            em.AddComponent(enemy, new Velocity { dX = 0, dY = 1 });
            em.AddComponent(enemy, new Health { Value = 3 });
            em.AddComponent(enemy, new Renderable { Symbol = 'E' });
        }

        // Simulation loop
        while (em.Positions.ContainsKey(player.Id))
        {
            movement.Update(em);
            damage.Update(em);
            render.Render(em);

            Thread.Sleep(1000); // slow down simulation
        }

        Console.WriteLine("Game Over!");
    }
}