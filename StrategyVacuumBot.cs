using System;

namespace StrategyVacuumBot
{
    // 1. Strategy Interface
    public interface ICleaningStrategy
    {
        void Clean(Robot robot, Map map);
    }

    // 2a. Concrete Strategy: S-Pattern
    public class S_PatternStrategy : ICleaningStrategy
    {
        public void Clean(Robot robot, Map map)
        {
            Console.WriteLine("Cleaning using S-Pattern strategy...");

            for (int row = 0; row < map.Rows; row++)
            {
                if (row % 2 == 0) // left to right
                {
                    for (int col = 0; col < map.Cols; col++)
                    {
                        robot.MoveTo(row, col);
                        map.MarkClean(row, col);
                    }
                }
                else // right to left
                {
                    for (int col = map.Cols - 1; col >= 0; col--)
                    {
                        robot.MoveTo(row, col);
                        map.MarkClean(row, col);
                    }
                }
            }
        }
    }

    // 2b. Concrete Strategy: Random Path
    public class RandomPathStrategy : ICleaningStrategy
    {
        private Random random = new Random();

        public void Clean(Robot robot, Map map)
        {
            Console.WriteLine("Cleaning using Random Path strategy...");

            int totalTiles = map.Rows * map.Cols;
            int cleanedTiles = 0;

            while (cleanedTiles < totalTiles)
            {
                int row = random.Next(0, map.Rows);
                int col = random.Next(0, map.Cols);

                if (!map.IsClean(row, col))
                {
                    robot.MoveTo(row, col);
                    map.MarkClean(row, col);
                    cleanedTiles++;
                }
            }
        }
    }

    // 3. Robot Class
    public class Robot
    {
        private ICleaningStrategy _strategy;
        public int CurrentRow { get; private set; }
        public int CurrentCol { get; private set; }

        public void SetStrategy(ICleaningStrategy strategy)
        {
            _strategy = strategy;
        }

        public void StartCleaning(Map map)
        {
            if (_strategy == null)
            {
                Console.WriteLine("No cleaning strategy set!");
                return;
            }

            _strategy.Clean(this, map);
        }

        public void MoveTo(int row, int col)
        {
            CurrentRow = row;
            CurrentCol = col;
            Console.WriteLine($"Robot moved to ({row}, {col})");
        }
    }

    // 4. Map Class
    public class Map
    {
        private bool[,] grid;
        public int Rows { get; }
        public int Cols { get; }

        public Map(int rows, int cols)
        {
            Rows = rows;
            Cols = cols;
            grid = new bool[rows, cols];
        }

        public void MarkClean(int row, int col)
        {
            grid[row, col] = true;
            Console.WriteLine($"Tile ({row}, {col}) cleaned!");
        }

        public bool IsClean(int row, int col)
        {
            return grid[row, col];
        }
    }

    // 5. Main Program
    class Program
    {
        static void Main(string[] args)
        {
            Robot robot = new Robot();
            Map map = new Map(3, 3);

            // Strategy 1: S-Pattern
            robot.SetStrategy(new S_PatternStrategy());
            robot.StartCleaning(map);

            Console.WriteLine("\n--- Switching strategy ---\n");

            // Strategy 2: Random Path
            map = new Map(3, 3); // reset map
            robot.SetStrategy(new RandomPathStrategy());
            robot.StartCleaning(map);

            Console.WriteLine("\nCleaning complete!");
        }
    }
}
