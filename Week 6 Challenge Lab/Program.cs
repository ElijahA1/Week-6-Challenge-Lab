namespace Week_6_Challenge_Lab
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int[,] matrix = { { 5, 1, 9, 11 }, { 2, 4, 8, 10 }, { 13, 3, 6, 7 }, { 15, 14, 12, 16 } };
            int[,] newMatrix = ReshapeMatrix(matrix);
            DisplayMatrix(newMatrix);
        }

        static int[,] ReshapeMatrix(int[,] matrix) 
        {
            Queue<int> queue = new();

            for (int row = 0; row < matrix.GetLength(0); row++)
            {
                for (int col = 0; col < matrix.GetLength(1); col++)
                {
                    queue.Enqueue(matrix[row, col] );
                }
            }

            for (int col = matrix.GetLength(0)-1; col >=0 ; col--)
            {
                for (int row = 0; row < matrix.GetLength(0); row++)
                {
                    matrix[row, col] = queue.Dequeue();
                }
            }

            return matrix;
        }
        static void DisplayMatrix(int[,] matrix)
        {
            for (int row = 0; row < matrix.GetLength(0); row++) // Old matrix Rows
            {
                Console.WriteLine();
                for (int col = 0; col < matrix.GetLength(1); col++) // Old matrix Cols
                {
                    Console.Write(matrix[row, col] + " ");
                }
            }
        }
    }
}
