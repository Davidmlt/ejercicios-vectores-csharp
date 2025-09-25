namespace ejemplo;

class Program
{
    static void Main(string[] args)
    {
        // VECTORES / ARRAY / ARREGLO.

        // 0 1 2 3 4 5 6 7 8 9   // INDICES
        //| | | | | | | | | | |

        int n, acu = 0, promedio;
        int[] numeros = new int[10];

        for (int x = 0; x < 10; x++)
        {
            Console.WriteLine("Ingrese un numero");
            n = int.Parse(Console.ReadLine());

            numeros[x] = n;
        }


        for (int x = 0; x < 10; x++)
        {
            acu += numeros[x];
        }

        promedio = acu / 10;

        for (int x = 0; x < 10; x++)
        {
            Console.WriteLine(numeros[x]);
        }

    }
}
