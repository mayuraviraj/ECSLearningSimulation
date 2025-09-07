using ECSLearningSimulation.ConsoleECS.Entity;

namespace ECSLearningSimulation.ConsoleECS.System;

public class RenderSystem
{
    private readonly int width;
    private readonly int height;

    public RenderSystem(int width, int height)
    {
        this.width = width;
        this.height = height;
    }

    public void Render(EntityManager em)
    {
        var grid = new char[height, width];
        for (var y = 0; y < height; y++)
        for (var x = 0; x < width; x++)
            grid[y, x] = '.';

        foreach (var kvp in em.Renderables)
        {
            var id = kvp.Key;
            if (!em.Positions.ContainsKey(id)) continue;
            var pos = em.Positions[id];
            if (pos.X >= 0 && pos.X < width && pos.Y >= 0 && pos.Y < height)
                grid[pos.Y, pos.X] = kvp.Value.Symbol;
        }

        Console.Clear();
        for (var y = 0; y < height; y++)
        {
            for (var x = 0; x < width; x++)
                Console.Write(grid[y, x]);
            Console.WriteLine();
        }
    }
}