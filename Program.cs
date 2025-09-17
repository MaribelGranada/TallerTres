using Models;

class Program
{
    static void Main()
    {
        Console.Write("Ingrese orden de la matriz: ");
        int n = int.Parse(Console.ReadLine()!);

        Matrix matrix = new SquareMatrix(n);
        matrix.Fill();

        Console.WriteLine("\nMatriz generada:");
        matrix.Print();

        Console.WriteLine($"\nLa sumatoria es: {matrix.Sum()}");
        Console.WriteLine($"El valor máximo es: {matrix.Max()}");
        Console.WriteLine($"El valor mínimo es: {matrix.Min()}");
    }
}
