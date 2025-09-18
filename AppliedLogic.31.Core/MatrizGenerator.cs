namespace AppliedLogic._31_34.Core;

public class MatrizGenerator
{
    private int _n;
    private int[,] _matriz;

    public int N
    {
        get => _n;
        set => _n = ValidateN(value);
    }

    public MatrizGenerator(int n)
    {
        N = n;
        _matriz = new int[N, N];
    }

    private int ValidateN(int n)
    {
        if (n < 1)
            throw new Exception($"The order  ({n}) must be greater than 0.");
        return n;
    }

    public void printMatrix(Func<int, int, bool> condicion)
    {
        for (int i = 0; i < _n; i++)
        {
            for (int j = 0; j < _n; j++)
            {
                if (condicion(i, j))
                    Console.Write($"{_matriz[i, j],5}");
                else
                    Console.Write("     ");
            }
            Console.WriteLine();
        }
    }

    public void fillMatrix(Func<int, int, int> condition)
    {
        for (int i = 0; i < _n; i++)
        {
            for (int j = 0; j < _n; j++)
            {
                _matriz[i, j] = condition(i, j);
            }
        }
    }
}