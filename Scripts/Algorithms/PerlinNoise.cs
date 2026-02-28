using System;

namespace Algorithms
{
    public static class PerlinNoise
    {
        // Simple internal 2D vector type so this class has no dependency on Godot.
        private struct Vec2
        {
            public float X;
            public float Y;

            public Vec2(float x, float y)
            {
                X = x;
                Y = y;
            }

            public static float Dot(in Vec2 a, in Vec2 b)
            {
                return a.X * b.X + a.Y * b.Y;
            }
        }

        private static int[] _permutationTable;
        private static Vec2[] _gradientTable;

        public static int[,] GeneratePerlinNoiseGrid(int width, int height, bool fBm, int octave, float persistence, float scale, float deepThreshold, float shallowThreshold, float beachThreshold, float grassThreshold, float mountainThreshold, int seed)
        {
            int[,] grid = new int[width, height];
            InitializePermutationTable(seed);
            InitializeGradientTable();

            for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < height; y++)
                {
                    float noiseValue = fBm ? FractalNoise2D(x, y, octave, persistence, scale) : PerlinNoise2D(x * 0.01f, y * 0.01f);
                    if (noiseValue < deepThreshold)
                    {
                        grid[x, y] = 0;
                    }
                    else if (noiseValue < shallowThreshold)
                    {
                        grid[x, y] = 1;
                    }
                    else if (noiseValue < beachThreshold)
                    {
                        grid[x, y] = 2;
                    }
                    else if (noiseValue < grassThreshold)
                    {
                        grid[x, y] = 3;
                    }
                    else if (noiseValue < mountainThreshold)
                    {
                        grid[x, y] = 4;
                    }
                    else
                    {
                        grid[x, y] = 5;
                    }
                }
            }
            return grid;
        }

        private static void InitializePermutationTable(int seed)
        {
            Random pseudoRandom = new Random(seed);
            _permutationTable = new int[256];
            for (int i = 0; i < 256; i++)
            {
                _permutationTable[i] = i;
            }
            Array.Sort(_permutationTable, (a, b) => pseudoRandom.Next(-1, 2));

            // Extend the permutation table to size 512 by duplicating the first 256 values
            Array.Resize(ref _permutationTable, 512);
            for (int i = 256; i < 512; i++)
            {
                _permutationTable[i] = _permutationTable[i - 256];
            }
        }

        private static void InitializeGradientTable()
        {
            _gradientTable = new Vec2[4];
            _gradientTable[0] = new Vec2(1, 1);
            _gradientTable[1] = new Vec2(-1, 1);
            _gradientTable[2] = new Vec2(-1, -1);
            _gradientTable[3] = new Vec2(1, -1);
        }

        private static float PerlinNoise2D(float x, float y)
        {
            int floorX = (int)Math.Floor(x);
            int floorY = (int)Math.Floor(y);

            // 1. Wrap them for the table lookup (0-255)
            int x0 = floorX & 255;
            int y0 = floorY & 255;
            int x1 = (x0 + 1) & 255;
            int y1 = (y0 + 1) & 255;
            
            // 2. Calculate distance vectors using the ABSOLUTE integer (Fixes the static)
            float dx = x - floorX;
            float dy = y - floorY;
            
            // 3. Get the permutation values for each grid corner
            int p00 = _permutationTable[_permutationTable[x0] + y0];
            int p10 = _permutationTable[_permutationTable[x1] + y0];
            int p01 = _permutationTable[_permutationTable[x0] + y1];
            int p11 = _permutationTable[_permutationTable[x1] + y1];

            // 4. Map the permutation values to the gradient table indices
            int gIndex00 = p00 % 4;
            int gIndex10 = p10 % 4;
            int gIndex01 = p01 % 4;
            int gIndex11 = p11 % 4;

            // 5. Select the gradient vectors from the gradient table
            Vec2 g00 = _gradientTable[gIndex00];
            Vec2 g10 = _gradientTable[gIndex10];
            Vec2 g01 = _gradientTable[gIndex01];
            Vec2 g11 = _gradientTable[gIndex11];

            // 6. Calculate the dot products of the gradient vectors and the distance vectors
            float d00 = Vec2.Dot(g00, new Vec2(dx, dy));
            float d10 = Vec2.Dot(g10, new Vec2(dx - 1, dy));
            float d01 = Vec2.Dot(g01, new Vec2(dx, dy - 1));
            float d11 = Vec2.Dot(g11, new Vec2(dx - 1, dy - 1));

            // 7. Apply smooth interpolation function
            float sx = SmoothStep(dx);
            float sy = SmoothStep(dy);
            float ix0 = Lerp(d00, d10, sx);
            float ix1 = Lerp(d01, d11, sx);
            float result = Lerp(ix0, ix1, sy);
            return result;
        }

        private static float SmoothStep(float t) => t*t*t*(t*(t*6-15)+10);
        private static float Lerp(float a, float b, float t) => a + (b - a) * t;

        private static float FractalNoise2D(float x, float y, int octaves, float persistence, float scale)
        {
            float total = 0;
            float amplitude = 1;
            float frequency = .01f;
            float maxValue = 0;
            
            for (int i = 0; i < octaves; i++)
            {
                total += PerlinNoise2D(x * frequency, y * frequency) * amplitude;
                maxValue += amplitude;
                amplitude *= persistence;
                frequency *= scale;
            }
            return total / maxValue;
        }
    }
}