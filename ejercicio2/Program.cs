namespace ejercicio2;

class Program
{
    static void Main(string[] args)
    {
        //Hacer un programa que solicite 10  números enteros y los guarde en un vector. 
        // Luego recorrer ese vector para calcular el promedio. 
        // Mostrar por pantalla los valores que son mayores al promedio.

        int n, acu = 0;
        float promedio;
        int[] vectorNumeros = new int[10];

        Console.WriteLine("Ingrese 10 numeros enteros");

        for (int x = 0; x < 10; x++)
        {
            n = int.Parse(Console.ReadLine());
            vectorNumeros[x] = n;
            acu += vectorNumeros[x];
        }

        promedio = acu / 10F;

        for (int x = 0; x < 10; x++)
        {
            if (vectorNumeros[x] > promedio)
            {
                Console.WriteLine("El numero " + vectorNumeros[x] + " es mayor al promedio (" + promedio + ")");
            }
        }
    }
}
