using System;

namespace Algorithms
{
    public static class CellularAutomata
    {
        // 1. Generate the initial noise grid
        public static int[,] GenerateRandomGrid(int width, int height, int fillPercent, int seed)
        {
            int[,] grid = new int[width, height];
            Random pseudoRandom = new Random(seed);

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    grid[x, y] = (pseudoRandom.Next(0, 100) < fillPercent) ? 1 : 0;
                }
            }
            return grid;
        }

        // 2. Smooth the grid (The rules)
        public static int[,] SmoothGrid(int[,] grid, int width, int height)
        {
            int[,] newGrid = new int[width, height];

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    int neighborWallCount = GetSurroundingWallCount(grid, x, y, width, height);

                    if (neighborWallCount > 4)
                        newGrid[x, y] = 1;
                    else if (neighborWallCount < 4)
                        newGrid[x, y] = 0;
                    else
                        newGrid[x, y] = grid[x, y];
                }
            }
            return newGrid;
        }

        private static int GetSurroundingWallCount(int[,] grid, int gridX, int gridY, int width, int height)
        {
            int wallCount = 0;
            for (int neighborX = gridX - 1; neighborX <= gridX + 1; neighborX++)
            {
                for (int neighborY = gridY - 1; neighborY <= gridY + 1; neighborY++)
                {
                    if (neighborX >= 0 && neighborX < width && neighborY >= 0 && neighborY < height)
                    {
                        if (neighborX != gridX || neighborY != gridY)
                        {
                            wallCount += grid[neighborX, neighborY];
                        }
                    }
                }
            }
            return wallCount;
        }
    }
}