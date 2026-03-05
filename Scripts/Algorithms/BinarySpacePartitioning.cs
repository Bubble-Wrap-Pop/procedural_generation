using System;

namespace Algorithms
{
    public class BspNode
    {
        public int X, Y, Width, Height;
        public BspNode Left, Right;
        public int RoomX, RoomY, RoomWidth, RoomHeight;
        
        public bool IsLeaf => Left == null && Right == null;

        public BspNode(int x, int y, int width, int height)
        {
            X = x;
            Y = y;
            Width = width;
            Height = height;
        }
    }

    public static class BinarySpacePartitioning
    {
        private const int MIN_REGION_SIZE = 10;
        private const int MIN_ROOM_SIZE = 4;

        public static int[,] GenerateGrid(int width, int height, int minDepth, int maxDepth, float splitChance, int seed)
        {
            // 0 will be walls, 1 will be floors
            int[,] grid = new int[width, height];
            Random rng = new Random(seed);

            // 1. Build the tree
            BspNode root = BuildTree(0, 0, width, height, 0, minDepth, maxDepth, splitChance, rng);
            
            // 2. Place the rooms
            PlaceRooms(root, rng, grid);
            
            // 3. Connect the regions
            ConnectRegions(root, grid, rng);

            return grid;
        }

        private static BspNode BuildTree(int x, int y, int w, int h, int depth, int minDepth, int maxDepth, float splitChance, Random rng)
        {
            BspNode node = new BspNode(x, y, w, h);

            // Stop splitting if we reached max depth
            if (depth >= maxDepth) return node;
            
            // If we have reached min depth, check if we should randomly stop early
            if (depth >= minDepth && rng.NextDouble() > splitChance) return node;

            bool canSplitH = h >= MIN_REGION_SIZE * 2;
            bool canSplitV = w >= MIN_REGION_SIZE * 2;

            // Stop if the region is too small to split any further
            if (!canSplitH && !canSplitV) return node;

            bool splitH;
            if (canSplitH && canSplitV)
            {
                if (h > w)
                {
                    splitH = true; 
                }
                else if (w > h)
                {
                    splitH = false; 
                }
                else
                {
                    splitH = rng.NextDouble() > 0.5; 
                }
            }
            else
            {
                splitH = canSplitH;
            }

            if (splitH)
            {
                // Split horizontally closer to the middle (between 40% and 60%)
                int minSplit = Math.Max(MIN_REGION_SIZE, (int)(h * 0.3f));
                int maxSplit = Math.Min(h - MIN_REGION_SIZE, (int)(h * 0.7f));
                if (maxSplit <= minSplit) maxSplit = minSplit + 1; // Safety fallback
                
                int split = rng.Next(minSplit, maxSplit);
                node.Left = BuildTree(x, y, w, split, depth + 1, minDepth, maxDepth, splitChance, rng);
                node.Right = BuildTree(x, y + split, w, h - split, depth + 1, minDepth, maxDepth, splitChance, rng);
            }
            else
            {
                // Split vertically closer to the middle (between 40% and 60%)
                int minSplit = Math.Max(MIN_REGION_SIZE, (int)(w * 0.3f));
                int maxSplit = Math.Min(w - MIN_REGION_SIZE, (int)(w * 0.7f));
                if (maxSplit <= minSplit) maxSplit = minSplit + 1; // Safety fallback
                
                int split = rng.Next(minSplit, maxSplit);
                node.Left = BuildTree(x, y, split, h, depth + 1, minDepth, maxDepth, splitChance, rng);
                node.Right = BuildTree(x + split, y, w - split, h, depth + 1, minDepth, maxDepth, splitChance, rng);
            }
            
            return node;
        }

        private static void PlaceRooms(BspNode node, Random rng, int[,] grid)
        {
            if (node.IsLeaf)
            {
                int margin = 2;

                // Make rooms take up at least 60% of their region
                int minRoomW = Math.Max(MIN_ROOM_SIZE, (int)(node.Width * 0.4f));
                int minRoomH = Math.Max(MIN_ROOM_SIZE, (int)(node.Height * 0.4f));
                
                int maxRoomW = Math.Max(minRoomW, node.Width - (margin * 2));
                int maxRoomH = Math.Max(minRoomH, node.Height - (margin * 2));

                int roomW = rng.Next(minRoomW, maxRoomW + 1);
                int roomH = rng.Next(minRoomH, maxRoomH + 1);
                
                int cx = node.X + node.Width / 2;
                int cy = node.Y + node.Height / 2;

                // Constrain the room placement so it must overlap the region's center
                int minX = Math.Max(node.X + margin, cx - roomW + margin);
                int maxX = Math.Min(cx - margin, node.X + node.Width - margin - roomW);
                if (maxX < minX) maxX = minX; // Safety catch for large rooms
                
                int minY = Math.Max(node.Y + margin, cy - roomH + margin);
                int maxY = Math.Min(cy - margin, node.Y + node.Height - margin - roomH);
                if (maxY < minY) maxY = minY; // Safety catch for large rooms

                int roomX = rng.Next(minX, maxX + 1);
                int roomY = rng.Next(minY, maxY + 1);

                node.RoomX = roomX;
                node.RoomY = roomY;
                node.RoomWidth = roomW;
                node.RoomHeight = roomH;

                for (int ix = roomX; ix < roomX + roomW; ix++)
                {
                    for (int iy = roomY; iy < roomY + roomH; iy++)
                    {
                        grid[ix, iy] = 1; // Mark as floor
                    }
                }
            }
            else
            {
                if (node.Left != null) PlaceRooms(node.Left, rng, grid);
                if (node.Right != null) PlaceRooms(node.Right, rng, grid);
            }
        }

        private static void ConnectRegions(BspNode node, int[,] grid, Random rng)
        {
            if (node.IsLeaf) return;

            if (node.Left != null) ConnectRegions(node.Left, grid, rng);
            if (node.Right != null) ConnectRegions(node.Right, grid, rng);

            int leftCenterX = node.Left.X + node.Left.Width / 2;
            int leftCenterY = node.Left.Y + node.Left.Height / 2;
            
            int rightCenterX = node.Right.X + node.Right.Width / 2;
            int rightCenterY = node.Right.Y + node.Right.Height / 2;

            CreateCorridor(leftCenterX, leftCenterY, rightCenterX, rightCenterY, grid, rng);
        }

        private static void CreateCorridor(int x1, int y1, int x2, int y2, int[,] grid, Random rng)
        {
            int w = grid.GetLength(0);
            int h = grid.GetLength(1);
            int x = x1;
            int y = y1;

            bool horizontalFirst = rng.NextDouble() > 0.5;

            if (horizontalFirst)
            {
                while (x != x2) { CarvePoint(x, y, grid, w, h); x += Math.Sign(x2 - x); }
                while (y != y2) { CarvePoint(x, y, grid, w, h); y += Math.Sign(y2 - y); }
                CarvePoint(x, y, grid, w, h);
            }
            else
            {
                while (y != y2) { CarvePoint(x, y, grid, w, h); y += Math.Sign(y2 - y); }
                while (x != x2) { CarvePoint(x, y, grid, w, h); x += Math.Sign(x2 - x); }
                CarvePoint(x, y, grid, w, h);
            }
        }

        private static void CarvePoint(int cx, int cy, int[,] grid, int w, int h)
        {
            for (int ix = -1; ix <= 1; ix++)
            {
                for (int iy = -1; iy <= 1; iy++)
                {
                    int nx = cx + ix;
                    int ny = cy + iy;
                    
                    if (nx > 0 && nx < w - 1 && ny > 0 && ny < h - 1)
                    {
                        grid[nx, ny] = 1;
                    }
                }
            }
        }
    }
}