namespace Models
{
    public class SquareMatrix : Matrix
    {
        public SquareMatrix(int order) : base(order) { }

        public override void Fill()
        {
            for (int i = 0; i < Order; i++)
            {
                for (int j = 0; j < Order; j++)
                {
                    Cells[i, j] = (i + 1) - j;
                }
            }
        }
    }
}
