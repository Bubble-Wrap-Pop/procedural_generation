using System;
using System.Collections.Generic;

namespace Algorithms
{
    public static class RandomWalk
    {
        private static int branchIdCounter = 0;

        public static Dictionary<(int x, int y), int> GenerateGraph(int minSteps, int maxSteps, float stepChance, float branchChance, bool allowLoops, bool allowBranches, bool connectBranches, int seed)
        {
            Dictionary<(int x, int y), int> dungeon = new Dictionary<(int x, int y), int>();
            Dictionary<(int x, int y), int> visitedRooms = new Dictionary<(int x, int y), int>();
            Random rng = new Random(seed);

            (int x, int y) startRoom = (0, 0);
            dungeon[startRoom] = 0; 
            visitedRooms[startRoom] = 0;

            branchIdCounter = 0; 

            Walk(startRoom, 0, 0, minSteps, maxSteps, stepChance, branchChance, allowLoops, allowBranches, connectBranches, rng, dungeon, visitedRooms, ref branchIdCounter);

            return dungeon;
        }

        private static void Walk((int x, int y) currentRoom, int stepCount, int currentBranchId, int minSteps, int maxSteps, float stepChance, float branchChance, bool allowLoops, bool allowBranches, bool connectBranches, Random rng, Dictionary<(int x, int y), int> dungeon, Dictionary<(int x, int y), int> visitedRooms, ref int globalBranchCounter)
        {
            if (stepCount >= minSteps && (stepCount >= maxSteps || rng.NextDouble() > stepChance))
            {
                return;
            }

            int[] dx = { 0, 1, 0, -1 };
            int[] dy = { -1, 0, 1, 0 };
            int[] dirMasks = { 1, 2, 4, 8 };
            int[] oppositeMasks = { 4, 8, 1, 2 };

            List<int> validDirections = new List<int>();

            for (int i = 0; i < 4; i++)
            {
                (int x, int y) nextRoom = (currentRoom.x + dx[i], currentRoom.y + dy[i]);

                if (!dungeon.ContainsKey(nextRoom))
                {
                    validDirections.Add(i);
                }
                else
                {
                    int visitedBranchId = visitedRooms[nextRoom];
                    bool alreadyConnected = (dungeon[currentRoom] & dirMasks[i]) != 0;

                    if (!alreadyConnected)
                    {
                        if (visitedBranchId == currentBranchId && allowLoops)
                        {
                            validDirections.Add(i);
                        }
                        else if (visitedBranchId != currentBranchId && connectBranches)
                        {
                            validDirections.Add(i);
                        }
                    }
                }
            }

            if (validDirections.Count == 0)
            {
                return;
            }

            int dirIndex = validDirections[rng.Next(validDirections.Count)];
            (int x, int y) nextPos = (currentRoom.x + dx[dirIndex], currentRoom.y + dy[dirIndex]);

            bool isNewRoom = !dungeon.ContainsKey(nextPos);

            dungeon[currentRoom] |= dirMasks[dirIndex];

            if (isNewRoom)
            {
                dungeon[nextPos] = oppositeMasks[dirIndex];
                visitedRooms[nextPos] = currentBranchId;
            }
            else
            {
                dungeon[nextPos] |= oppositeMasks[dirIndex];
            }

            Walk(nextPos, stepCount + 1, currentBranchId, minSteps, maxSteps, stepChance, branchChance, allowLoops, allowBranches, connectBranches, rng, dungeon, visitedRooms, ref globalBranchCounter);

            if (allowBranches && rng.NextDouble() < branchChance)
            {
                globalBranchCounter++;
                int newBranchId = globalBranchCounter;
                Walk(currentRoom, stepCount, newBranchId, minSteps, maxSteps, stepChance, branchChance, allowLoops, allowBranches, connectBranches, rng, dungeon, visitedRooms, ref globalBranchCounter);
            }
        }
    }
}