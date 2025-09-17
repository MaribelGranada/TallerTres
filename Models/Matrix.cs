namespace Models
{
    public abstract class Matrix
    {
        public int Order { get; set; }
        public int[,] Cells { get; set; }

        protected Matrix(int order)
        {
            Order = order;
            Cells = new int[Order, Order];
        }

        public abstract void Fill();

        public void Print()
        {
            for (int i = 0; i < Order; i++)
            {
                for (int j = 0; j < Order; j++)
                {
                    Console.Write(Cells[i, j] + " ");
                }
                Console.WriteLine();
            }
        }

        public int Sum()
        {
            int total = 0;
            for (int i = 0; i < Order; i++)
                for (int j = 0; j < Order; j++)
                    total += Cells[i, j];
            return total;
        }

        public int Max()
        {
            int max = Cells[0, 0];
            for (int i = 0; i < Order; i++)
                for (int j = 0; j < Order; j++)
                    if (Cells[i, j] > max) max = Cells[i, j];
            return max;
        }

        public int Min()
        {
            int min = Cells[0, 0];
            for (int i = 0; i < Order; i++)
                for (int j = 0; j < Order; j++)
                    if (Cells[i, j] < min) min = Cells[i, j];
            return min;
        }
    }
}
