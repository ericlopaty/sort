namespace Sort
{
    internal class Program
    {
        private static int _x;
        private static int _y;
        private const string Alphas = "0123456789ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz";
        private static int[] _p = null;
        private static int _delay = 0;
        private static char _choice;
        private static DateTime _start;

        static void Main(string[] args)
        {
            if (args.Length > 0)
                _delay = Int32.Parse(args[0]);
            Console.Title = "Sort Demo";
            while ((_choice = Prompt()) != '0')
            {
                Console.Clear();
                Console.CursorVisible = false;
                FillArray();
                Draw(0, _p.Length - 1);
                _start = DateTime.Now;
                switch (_choice)
                {
                    case 'a':
                        Console.Title = "Ascending Bubble";
                        AscendingBubble(0, _p.Length - 1);
                        break;
                    case 'b':
                        Console.Title = "Descending Bubble";
                        DescendingBubble(0, _p.Length - 1);
                        break;
                    case 'c':
                        Console.Title = "Insertion";
                        Insertion(0, _p.Length - 1);
                        break;
                    case 'd':
                        Console.Title = "Butterfly";
                        Butterfly(0, _p.Length - 1);
                        break;
                    case 'e':
                        Console.Title = "Reverse Butterfly";
                        ReverseButterfly(0, _p.Length - 1);
                        break;
                    case 'f':
                        Console.Title = "Fast Butterfly";
                        FastButterfly(0, _p.Length - 1);
                        break;
                    case 'g':
                        Console.Title = "QuickSort";
                        Quick(0, _p.Length - 1);
                        break;
                    case 'h':
                        Console.Title = "2-Way Merge";
                        Merge2(0, _p.Length - 1);
                        break;
                }
                Console.CursorVisible = true;
                Console.Title = string.Format("{0:#,##0.00}", DateTime.Now.Subtract(_start).TotalSeconds);
                Console.ReadLine();
            }
        }

        private static char GetChar(char defaultValue)
        {
            try
            {
                string s = Console.ReadLine();
                return (s != null) ? s[0] : '-';
            }
            catch
            {
                return defaultValue;
            }
        }

        private static char Prompt()
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("a: Ascending Bubble");
                Console.WriteLine("b: Descending Bubble");
                Console.WriteLine("c: Insertion");
                Console.WriteLine("d: Butterfly");
                Console.WriteLine("e: Reverse Butterfly");
                Console.WriteLine("f: Fast Butterfly");
                Console.WriteLine("g: Quick Sort");
                Console.WriteLine("h: 2-way Merge Sort");
                Console.WriteLine();
                Console.WriteLine("1: Swap Delay");
                Console.WriteLine();
                Console.WriteLine("X: Exit");
                Console.WriteLine();
                Console.Write("> ");
                return GetChar('0');
            }
        }

        // fill array with random characters
        private static void FillArray()
        {
            _x = Console.WindowWidth;
            _y = Console.WindowHeight;
            _p = new int[_x * _y - 1];
            Random r = new Random(DateTime.Now.Day);
            for (int i = 0; i < _p.Length; i++)
                _p[i] = r.Next(Alphas.Length);
        }

        // display screen range
        private static void Draw(int i1, int i2)
        {
            for (int i = i1; i <= i2; i++)
            {
                Console.SetCursorPosition(i % _x, i / _x);
                Console.Write(Alphas[_p[i]]);
            }
        }

        // swaps two positions
        private static bool Swap(int i, int j)
        {
            int t = _p[i];
            _p[i] = _p[j];
            Draw(i, i);
            _p[j] = t;
            Draw(j, j);
            if (_delay > 0)
                Thread.Sleep(_delay);
            return true;
        }

        // standard bubble sort
        private static void DescendingBubble(int x1, int x2)
        {
            bool f = true;
            for (int i = x1; i < x2 && f; i++)
            {
                f = false;
                for (int j = x2; j > i; j--)
                    if (_p[j] < _p[j - 1])
                        f = Swap(j, j - 1);
            }
        }

        // standard bubble sort
        private static void AscendingBubble(int x1, int x2)
        {
            bool f = true;
            for (int i = x2; i > x1 && f; i--)
            {
                f = false;
                for (int j = x1; j < i; j++)
                    if (_p[j] > _p[j + 1])
                        f = Swap(j, j + 1);
            }
        }

        // parallel bubble sort
        private static void ParallelBubble(int x1, int x2)
        {
            bool f = true;
            for (int i = x1; i < x2 && f; i++)
            {
                f = false;
                for (int j = x2; j > i; j--)
                    if (_p[j] < _p[j - 1])
                        f = Swap(j, j - 1);
            }
        }

        // standard butterfly where inner loop increments from start to end
        private static void Butterfly(int x1, int x2)
        {
            for (int i = x1; i < x2; i++)
                for (int j = i + 1; j <= x2; j++)
                    if (_p[i] > _p[j])
                        Swap(i, j);
        }

        // standard butterfly but inner loop decrements from end back to the start
        private static void ReverseButterfly(int x1, int x2)
        {
            for (int i = x1; i < x2; i++)
                for (int j = x2; j > i; j--)
                    if (_p[i] > _p[j])
                        Swap(i, j);
        }

        // standard butterfly but the exchange only occurs after the next element is found
        private static void FastButterfly(int x1, int x2)
        {
            for (int i = x1; i < x2; i++)
            {
                int t = i;
                for (int j = i + 1; j <= x2; j++)
                    if (_p[j] < _p[t])
                        t = j;
                if (t >= i)
                    Swap(i, t);
            }
        }

        // standard insertion sort
        private static void Insertion(int x1, int x2)
        {
            for (int i = x1 + 1; i <= x2; i++)
            {
                int t = _p[i];
                for (int j = x1; j < i; j++)
                    if (t < _p[j])
                    {
                        for (int k = i - 1; k >= j; k--)
                        {
                            _p[k + 1] = _p[k];
                            Draw(k + 1, k + 1);
                        }
                        _p[j] = t;
                        Draw(j, j);
                        break;
                    }
            }
        }

        // standard quicksort, but runs that are less than 50 in length are sorted using fastbutterfly
        private static void Quick(int x1, int x2)
        {
            if (x2 - x1 < 2)
                return;
            bool sorted = true;
            for (int i = x1 + 1; i <= x2 && sorted; i++)
                sorted = sorted && (_p[i] >= _p[i - 1]);
            if (sorted)
                return;
            if (x2 - x1 < 50)
            {
                FastButterfly(x1, x2);
                return;
            }
            List<int> lower = new List<int>();
            List<int> upper = new List<int>();
            int pivot = _p[x1];
            for (int i = x1 + 1; i <= x2; i++)
            {
                if (_p[i] < pivot)
                    lower.Add(_p[i]);
                else
                    upper.Add(_p[i]);
                //Blank(i, i);
            }
            _p[x1 + lower.Count] = pivot;
            Draw(x1 + lower.Count, x1 + lower.Count);
            lower.CopyTo(_p, x1);
            upper.CopyTo(_p, x1 + lower.Count + 1);
            Draw(x1, x2);
            if (upper.Count > lower.Count)
            {
                if (upper.Count > 1)
                    Quick(x1 + lower.Count + 1, x2);
                if (lower.Count > 1)
                    Quick(x1, x1 + lower.Count - 1);
            }
            else
            {
                if (lower.Count > 1)
                    Quick(x1, x1 + lower.Count - 1);
                if (upper.Count > 1)
                    Quick(x1 + lower.Count + 1, x2);
            }
        }

        // standard 2-way merge sort
        private static void Merge2(int x1, int x2)
        {
            int runSize = x2 - x1 + 1;
            int runCount = 1;
            int t1 = 0;
            int t2 = 0;
            List<Pairs> runs = new List<Pairs>();
            List<Pairs> runs2 = new List<Pairs>();
            ConsoleColor color = ConsoleColor.White;

            // split sort target into 'runs' until size is less than 50
            while (runSize > 50)
            {
                runSize /= 2;
                runCount *= 2;
            }
            // build collection of indices for each 'run'
            t1 = 0;
            for (int i = 0; i < runCount; i++)
            {
                t2 = t1 + runSize;
                if (t2 >= x2) t2 = x2;
                runs.Add(new Pairs(t1, t2));
                if (color == ConsoleColor.White)
                    color = ConsoleColor.Gray;
                else
                    color = ConsoleColor.White;
                Console.ForegroundColor = color;
                FastButterfly(t1, t2);
                t1 = t2 + 1;
            }
            while (runs.Count > 1)
            {
                Pairs run1 = runs[0];
                Pairs run2 = runs[1];
                int count1 = run1.High - run1.Low + 1;
                int count2 = run2.High - run2.Low + 1;
                int[] target = new int[count1 + count2];
                int t = 0;
                t1 = run1.Low;
                t2 = run2.Low;
                while (t1 <= run1.High || t2 <= run2.High)
                {
                    if (t1 > run1.High)
                        target[t++] = _p[t2++];
                    else if (t2 > run2.High)
                        target[t++] = _p[t1++];
                    else if (_p[t1] < _p[t2])
                        target[t++] = _p[t1++];
                    else
                        target[t++] = _p[t2++];
                }
                for (int i = 0, j = run1.Low; i < target.Length; i++, j++)
                    _p[j] = target[i];
                if (color == ConsoleColor.White)
                    color = ConsoleColor.Gray;
                else
                    color = ConsoleColor.White;
                Console.ForegroundColor = color;
                Draw(run1.Low, run2.High);
                runs2.Add(new Pairs(run1.Low, run2.High));
                runs.RemoveRange(0, 2);
                if (runs.Count > 0)
                    continue;
                runs.AddRange(runs2);
                runs2.RemoveRange(0, runs2.Count);
            }
            Console.ForegroundColor = ConsoleColor.Gray;
        }
    }

    class Pairs
    {
        public int Low, High;

        public Pairs(int low, int high)
        {
            Low = low;
            High = high;
        }
    }
}
