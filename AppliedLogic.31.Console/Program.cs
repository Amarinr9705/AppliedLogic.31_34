using AppliedLogic._31_34.Core;

try
{
    var matrizTriangular = new MatrizGenerator(10);
    var matrizReloj = new MatrizGenerator(11);

    Console.WriteLine("Matriz completa:");
    matrizTriangular.fillMatrix((i, j) => (i + j));
    matrizTriangular.printMatrix((i, j) => true);
    Console.WriteLine("Triangular inferior:");
    matrizTriangular.printMatrix((i, j) => i >= j);

    Console.WriteLine("-------------------------------------------------------\n");

    matrizReloj.fillMatrix((i, j) => (i + j) + j);
    Console.WriteLine("Matriz completa:");
    matrizReloj.printMatrix((i, j) => true);
    Console.WriteLine("Reloj de arena:");
    matrizReloj.printMatrix((i, j) => (i >= j && i + j >= matrizReloj.N - 1) || (i <= j && i + j <= matrizReloj.N - 1));
}
catch (Exception ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}