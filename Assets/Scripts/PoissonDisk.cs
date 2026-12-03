using System.Collections.Generic;
using UnityEngine;
using Vector2 = System.Numerics.Vector2;

public static class PoissonDisk
{
     public static List<Vector2> Generate(float width, float height, float radius, int attempts, int seed)
    {
        System.Random prng = new System.Random(seed);
        List<Vector2> points = new();
        List<Vector2> active = new();

        // Initialize for Grid
        float cellSize = radius / Mathf.Sqrt(2);
        int columns = Mathf.Max(1, Mathf.CeilToInt(width / cellSize));
        int rows = Mathf.Max(1, Mathf.CeilToInt(height / cellSize));
        int[,] grid = new int[columns, rows];

        for (int c = 0; c < columns; c++)
        {
            for (int r = 0; r < rows; r++)
            {
                // fill every cell with -1
                grid[c, r] = -1;
            }
        }

        // first point coordinates
        float startX = (float)prng.NextDouble() * width;
        float startY = (float)prng.NextDouble() * height;

        Vector2 firstPoint = new(startX, startY);

        points.Add(firstPoint);
        active.Add(firstPoint);

        int startCol = Mathf.Clamp((int)(startX / cellSize), 0, columns - 1);
        int startRow = Mathf.Clamp((int)(startY / cellSize), 0, rows - 1);
        grid[startCol, startRow] = 0;

        float radiusSq = radius * radius;

        while (active.Count > 0)
        {
            int activeIndex = prng.Next(active.Count); // random active point
            Vector2 centre = active[activeIndex];
            bool foundCandidate = false;

            for (int t = 0; t < attempts; t++)
            {
                float angle = (float)prng.NextDouble() * Mathf.PI * 2;
                float distance = radius + (float)prng.NextDouble() * radius; // radius to 2 startX radius
                Vector2 candidate = centre + new Vector2(Mathf.Cos(angle), Mathf.Sin(angle)) * distance;

                if(candidate.X < 0f || candidate.X >= width || candidate.Y < 0f || candidate.Y >= height)
                {
                    continue;
                }

                int cx = (int)(candidate.X / cellSize); // cx, cy - candidateX, and candidatey respectively
                int cy = (int)(candidate.Y / cellSize);

                int minX = Mathf.Max(0, cx - 2);
                int maxX = Mathf.Min(columns - 1, cx + 2);
                int minY = Mathf.Max(0, cy - 2);
                int maxY = Mathf.Min(rows - 1, cy + 2);

                bool isValid = true;

                for (int w = minX; w <= maxX && isValid; w++)
                {
                    for (int h = minY; h <= maxY; h++)
                    {
                        int pointIndex = grid[w, h];
                        // Skip cells outside the grid
                        if(pointIndex != -1)
                        {
                            if (Vector2.DistanceSquared(candidate, points[pointIndex]) < radiusSq)
                            {
                                isValid = false;
                                break;
                            }
                        }
                    }
                }
                if (isValid)
                {
                    points.Add(candidate);
                    active.Add(candidate);
                    grid[cx, cy] = points.Count - 1;
                    foundCandidate = true;
                    break;
                }
            }

            if (!foundCandidate)
            {
                active.RemoveAt(activeIndex);
            }
        }
        return points;
    }
    // Dart Throwing Check
    static bool IsFarEnoughSlow(Vector2 candidate, List<Vector2> points, float radius)
    {
        foreach (Vector2 p in points)
        {
            if (Vector2.Distance(candidate, p) < radius) return false;
        }
        return true;
    }
}
