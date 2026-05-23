using System;
using System.Collections.Generic;
using System.Drawing;

namespace Puzzle15
{
    public class GameEngine
    {
        private int[,] board;
        private int size;
        private int emptyR;
        private int emptyC;

        public int Moves { get; private set; }
        public List<Point> History { get; private set; }

        public GameEngine(int size)
        {
            this.size = size;
            board = new int[size, size];
            History = new List<Point>();
            StartNewGame();
        }

        public void StartNewGame()
        {
            Moves = 0;
            History.Clear();

            int val = 1;
            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    board[i, j] = val++;
                }
            }

            board[size - 1, size - 1] = 0;
            emptyR = size - 1;
            emptyC = size - 1;

            Shuffle();
        }

        private void Shuffle()
        {
            Random rand = new Random();
            int shuffles = size * size * 100;

            for (int i = 0; i < shuffles; i++)
            {
                int dir = rand.Next(4);
                int nr = emptyR;
                int nc = emptyC;

                if (dir == 0) nr--;
                else if (dir == 1) nr++;
                else if (dir == 2) nc--;
                else if (dir == 3) nc++;

                if (nr >= 0 && nr < size && nc >= 0 && nc < size)
                {
                    Swap(emptyR, emptyC, nr, nc);
                    emptyR = nr;
                    emptyC = nc;
                }
            }

            Moves = 0;
            History.Clear();
        }

        private void Swap(int r1, int c1, int r2, int c2)
        {
            int temp = board[r1, c1];
            board[r1, c1] = board[r2, c2];
            board[r2, c2] = temp;
        }

        public bool TryMove(int r, int c)
        {
            if (r < 0 || r >= size || c < 0 || c >= size) return false;
            if (r == emptyR && c == emptyC) return false;

            bool moved = false;

            if (r == emptyR)
            {
                int step = (c > emptyC) ? 1 : -1;
                while (emptyC != c)
                {
                    int nextC = emptyC + step;
                    Swap(emptyR, emptyC, emptyR, nextC);
                    History.Add(new Point(emptyR, emptyC));
                    emptyC = nextC;
                    Moves++;
                    moved = true;
                }
            }
            else if (c == emptyC)
            {
                int step = (r > emptyR) ? 1 : -1;
                while (emptyR != r)
                {
                    int nextR = emptyR + step;
                    Swap(emptyR, emptyC, nextR, emptyC);
                    History.Add(new Point(emptyR, emptyC));
                    emptyR = nextR;
                    Moves++;
                    moved = true;
                }
            }

            return moved;
        }

        public void ReverseMove(int r, int c)
        {
            Swap(emptyR, emptyC, r, c);
            emptyR = r;
            emptyC = c;
            Moves++;
        }

        public bool CheckWin()
        {
            int expected = 1;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    if (i == size - 1 && j == size - 1)
                    {
                        if (board[i, j] != 0) return false;
                    }
                    else
                    {
                        if (board[i, j] != expected++) return false;
                    }
                }
            }

            return true;
        }

        public int GetValue(int r, int c)
        {
            return board[r, c];
        }

        public List<int> GetFlatBoard()
        {
            List<int> flat = new List<int>();

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    flat.Add(board[i, j]);
                }
            }

            return flat;
        }

        public void LoadState(int moves, List<int> flatBoard)
        {
            this.Moves = moves;
            this.History.Clear();
            int index = 0;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    board[i, j] = flatBoard[index++];
                    if (board[i, j] == 0)
                    {
                        emptyR = i;
                        emptyC = j;
                    }
                }
            }
        }

        public class PuzzleNode : IComparable<PuzzleNode>
        {
            public byte[] Board;
            public int G;
            public int H;
            public int F { get { return G + H; } }
            public PuzzleNode Parent;
            public int EmptyR;
            public int EmptyC;

            public int CompareTo(PuzzleNode other)
            {
                int c = F.CompareTo(other.F);
                if (c == 0) c = H.CompareTo(other.H);
                return c;
            }
        }

        public List<Point> SolveAStar()
        {
            byte[] startState = new byte[size * size];
            int index = 0;

            for (int i = 0; i < size; i++)
            {
                for (int j = 0; j < size; j++)
                {
                    startState[index++] = (byte)board[i, j];
                }
            }

            var startNode = new PuzzleNode
            {
                Board = startState,
                G = 0,
                EmptyR = emptyR,
                EmptyC = emptyC
            };
            startNode.H = GetManhattanDistance(startNode.Board);

            var openSet = new List<PuzzleNode>();
            openSet.Add(startNode);
            var closedSet = new HashSet<string>();

            int[] dRow = { -1, 1, 0, 0 };
            int[] dCol = { 0, 0, -1, 1 };

            int maxIterations = 100000;
            int iterations = 0;

            while (openSet.Count > 0 && iterations < maxIterations)
            {
                var current = openSet[0];
                openSet.RemoveAt(0);
                iterations++;

                if (current.H == 0)
                {
                    var path = new List<Point>();
                    while (current.Parent != null)
                    {
                        path.Add(new Point(current.EmptyR, current.EmptyC));
                        current = current.Parent;
                    }
                    path.Reverse();
                    return path;
                }

                string hash = Convert.ToBase64String(current.Board);
                if (closedSet.Contains(hash)) continue;
                closedSet.Add(hash);

                for (int i = 0; i < 4; i++)
                {
                    int nr = current.EmptyR + dRow[i];
                    int nc = current.EmptyC + dCol[i];

                    if (nr >= 0 && nr < size && nc >= 0 && nc < size)
                    {
                        byte[] newState = (byte[])current.Board.Clone();
                        int currIdx = current.EmptyR * size + current.EmptyC;
                        int newIdx = nr * size + nc;

                        newState[currIdx] = newState[newIdx];
                        newState[newIdx] = 0;

                        string newHash = Convert.ToBase64String(newState);
                        if (closedSet.Contains(newHash)) continue;

                        var neighbor = new PuzzleNode
                        {
                            Board = newState,
                            G = current.G + 1,
                            Parent = current,
                            EmptyR = nr,
                            EmptyC = nc
                        };
                        neighbor.H = GetManhattanDistance(neighbor.Board);

                        int insertIdx = openSet.BinarySearch(neighbor);
                        if (insertIdx < 0) insertIdx = ~insertIdx;
                        openSet.Insert(insertIdx, neighbor);
                    }
                }
            }
            return null;
        }

        private int GetManhattanDistance(byte[] state)
        {
            int dist = 0;
            for (int i = 0; i < state.Length; i++)
            {
                int val = state[i];
                if (val == 0) continue;

                int targetR = (val - 1) / size;
                int targetC = (val - 1) % size;
                int currentR = i / size;
                int currentC = i % size;

                dist += Math.Abs(targetR - currentR) + Math.Abs(targetC - currentC);
            }
            return dist;
        }
    }
}