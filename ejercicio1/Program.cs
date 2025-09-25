namespace ejercicio1;

class Program
{
    static void Main(string[] args)
    {
        //. Hacer un programa que solicite 10 números enteros y los guarde en un vector. 
        // Luego recorrer los elementos y determinar e informar cuál es el valor máximo 
        // y su posición dentro del vector.

        int maximo, pos;
        int[] vectorNumeros = new int[10];

        Console.WriteLine("Ingrese 10 numeros");

        for (int x = 0; x < 10; x++)
        {
            vectorNumeros[x] = int.Parse(Console.ReadLine());
        }

        maximo = vectorNumeros[0];
        pos = 1;
        for (int x = 0; x < 10; x++)
        {
            if (vectorNumeros[x] > maximo)
            {
                maximo = vectorNumeros[x];
                pos = x + 1;
            }
        }
        Console.WriteLine("El numero maximo en el vector es " + maximo + " y esta en la posicion " + pos);
    }
}
