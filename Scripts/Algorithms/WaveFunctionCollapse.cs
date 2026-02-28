using System;
using System.Collections.Generic;
using System.Numerics;
using Godot;

namespace Algorithms
{
    public static class WaveFunctionCollapse
    {
        private const int NUM_TILES = 16;
        private const int NUM_DIRECTIONS = 4;

        // Constraint rules: [tileId, direction] -> bitmask of allowed neighbors
        private static ushort[,] _constraintRules;

        public static int[,] GenerateGrid(int width, int height, int seed, int[] tileWeights)
        {
            // Initialize constraint rules
            InitializeConstraintRules();

            // Create bitmask of valid tiles (weight > 0)
            ushort validTilesMask = 0;
            for (int i = 0; i < NUM_TILES; i++)
            {
                if (tileWeights[i] > 0)
                {
                    validTilesMask |= (ushort)(1u << i);
                }
            }

            // Initialize grids
            ushort[,] superpositionGrid = new ushort[width, height];
            int[,] collapsedGrid = new int[width, height];

            // Initialize all cells with superposition of valid tiles
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    superpositionGrid[x, y] = validTilesMask;
                    collapsedGrid[x, y] = -1; // -1 means uncollapsed
                }
            }

            // Run the WFC algorithm
            Random rng = new Random(seed);
            WaveFunctionCollapseAlgorithm(superpositionGrid, collapsedGrid, width, height, tileWeights, rng);

            // Convert collapsed grid to result, any uncollapsed cells will be set to 0
            int[,] result = new int[width, height];
            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    result[x, y] = collapsedGrid[x, y] >= 0 ? collapsedGrid[x, y] : 0;
                }
            }

            return result;
        }

        private static void WaveFunctionCollapseAlgorithm(ushort[,] superpositionGrid, int[,] collapsedGrid, int width, int height, int[] tileWeights, Random rng)
        {
            while (true)
            {
                // Find cell with minimum entropy
                (int x, int y)? minEntropyCell = FindMinimumEntropyCell(superpositionGrid, collapsedGrid, width, height, rng);

                // If no uncollapsed cells remain, we're done
                if (!minEntropyCell.HasValue) break;

                int cx = minEntropyCell.Value.x;
                int cy = minEntropyCell.Value.y;

                // Collapse the cell using weighted random
                int chosenTile = WeightedRandomSelect(superpositionGrid[cx, cy], tileWeights, rng);
                collapsedGrid[cx, cy] = chosenTile;
                superpositionGrid[cx, cy] = 0; // Clear superposition (cell is collapsed)

                // Propagate constraints
                PropagateConstraints(superpositionGrid, collapsedGrid, cx, cy, width, height);
            }
        }

        private static (int x, int y)? FindMinimumEntropyCell(ushort[,] superpositionGrid, int[,] collapsedGrid, int width, int height, Random rng)
        {
            int minEntropy = int.MaxValue;
            List<(int, int)> candidates = new List<(int, int)>();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    // Skip collapsed cells
                    if (collapsedGrid[x, y] != -1)
                    {
                        continue;
                    }

                    int entropy = BitCount(superpositionGrid[x, y]);

                    // Skip cells with no possibilities (contradiction)
                    if (entropy == 0)
                    {
                        continue;
                    }

                    if (entropy < minEntropy)
                    {
                        minEntropy = entropy;
                        candidates.Clear();
                        candidates.Add((x, y));
                    }
                    else if (entropy == minEntropy)
                    {
                        candidates.Add((x, y));
                    }
                }
            }

            if (candidates.Count == 0)
            {
                return null;
            }

            // Return random candidate
            int index = rng.Next(candidates.Count);
            return candidates[index];
        }

        private static int BitCount(ushort value)
        {
            // Use BitOperations.PopCount for fast bit counting
            return BitOperations.PopCount(value);
        }

        private static int WeightedRandomSelect(ushort superposition, int[] tileWeights, Random rng)
        {
            // Calculate total weight of all possible tiles in superposition
            int totalWeight = 0;
            for (int i = 0; i < NUM_TILES; i++)
            {
                if ((superposition & (1u << i)) != 0)
                {
                    totalWeight += tileWeights[i];
                }
            }

            // Select random value
            int randomValue = rng.Next(0, totalWeight);

            // Find which tile corresponds to this weight
            int cumulativeWeight = 0;
            for (int i = 0; i < NUM_TILES; i++)
            {
                if ((superposition & (1u << i)) != 0)
                {
                    cumulativeWeight += tileWeights[i];
                    if (randomValue < cumulativeWeight)
                    {
                        return i;
                    }
                }
            }

            // Fallback (shouldn't reach here)
            return 0;
        }

        private static void PropagateConstraints(ushort[,] superpositionGrid, int[,] collapsedGrid, int startX, int startY, int width, int height)
        {
            Queue<(int, int)> queue = new Queue<(int, int)>();
            queue.Enqueue((startX, startY));

            int[] dx = { 0, 1, 0, -1 }; // North, East, South, West
            int[] dy = { -1, 0, 1, 0 };

            while (queue.Count > 0)
            {
                var (cx, cy) = queue.Dequeue();
                
                // If the cell is collapsed, use its single tile. 
                // If not, use its current superposition of possibilities.
                int currentMask = (collapsedGrid[cx, cy] != -1) 
                    ? (1 << collapsedGrid[cx, cy]) 
                    : superpositionGrid[cx, cy];

                for (int dir = 0; dir < NUM_DIRECTIONS; dir++)
                {
                    int nx = cx + dx[dir];
                    int ny = cy + dy[dir];

                    // Bounds check
                    if (nx >= 0 && nx < width && ny >= 0 && ny < height)
                    {
                        // 1. Calculate what is allowed by the CURRENT cell
                        ushort constraint = 0;
                        for (int t = 0; t < NUM_TILES; t++)
                        {
                            // For every tile that is possible in (cx, cy)...
                            if ((currentMask & (1 << t)) != 0)
                            {
                                // ...add its allowed neighbors to the constraint
                                constraint |= _constraintRules[t, dir];
                            }
                        }

                        // 2. Apply that constraint to the NEIGHBOR
                        ushort neighborMask = superpositionGrid[nx, ny];
                        ushort newNeighborMask = (ushort)(neighborMask & constraint);

                        // 3. If the neighbor changed, we must propagate from IT now
                        if (newNeighborMask != neighborMask && collapsedGrid[nx, ny] == -1)
                        {
                            superpositionGrid[nx, ny] = newNeighborMask;
                            if (newNeighborMask != 0) // If not a total failure
                            {
                                queue.Enqueue((nx, ny));
                            }
                        }
                    }
                }
            }
        }

        private static void InitializeConstraintRules()
        {
            if (_constraintRules != null) return;
            _constraintRules = new ushort[NUM_TILES, NUM_DIRECTIONS];

            // 1. Pre-calculate the "Group Masks"
            // We need to know: "What is the bitmask of ALL tiles that have a North connector?" etc.
            
            ushort[] tilesWithNorth = new ushort[1]; // Dummy array to prevent compile error in logic explanation, see loop below
            
            ushort maskNorth_Has = 0; // Tiles that HAVE a North connector (1)
            ushort maskEast_Has  = 0; // Tiles that HAVE an East connector (2)
            ushort maskSouth_Has = 0; // Tiles that HAVE a South connector (4)
            ushort maskWest_Has  = 0; // Tiles that HAVE a West connector (8)

            // Loop 0-15 to classify tiles
            for (int i = 0; i < NUM_TILES; i++)
            {
                if ((i & 1) != 0) maskNorth_Has |= (ushort)(1 << i);
                if ((i & 2) != 0) maskEast_Has  |= (ushort)(1 << i);
                if ((i & 4) != 0) maskSouth_Has |= (ushort)(1 << i);
                if ((i & 8) != 0) maskWest_Has  |= (ushort)(1 << i);
            }

            // The "No" masks are just the inverse of the "Has" masks (all 16 bits flipped)
            // But we must limit it to 16 bits (0xFFFF)
            ushort maskNorth_No = (ushort)(~maskNorth_Has & 0xFFFF);
            ushort maskEast_No  = (ushort)(~maskEast_Has  & 0xFFFF);
            ushort maskSouth_No = (ushort)(~maskSouth_Has & 0xFFFF);
            ushort maskWest_No  = (ushort)(~maskWest_Has  & 0xFFFF);

            // 2. Assign Rules
            for (int t = 0; t < NUM_TILES; t++)
            {
                // NORTH (0): My Top matches Neighbor's Bottom (South)
                bool hasNorth = (t & 1) != 0;
                _constraintRules[t, 0] = hasNorth ? maskSouth_Has : maskSouth_No;

                // EAST (1): My Right matches Neighbor's Left (West)
                bool hasEast = (t & 2) != 0;
                _constraintRules[t, 1] = hasEast ? maskWest_Has : maskWest_No;

                // SOUTH (2): My Bottom matches Neighbor's Top (North)
                bool hasSouth = (t & 4) != 0;
                _constraintRules[t, 2] = hasSouth ? maskNorth_Has : maskNorth_No;

                // WEST (3): My Left matches Neighbor's Right (East)
                bool hasWest = (t & 8) != 0;
                _constraintRules[t, 3] = hasWest ? maskEast_Has : maskEast_No;
            }
        }
    }
}
