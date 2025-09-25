namespace ejemplo2;

class Program
{
    static void Main(string[] args)
    {
        int dia;
        decimal n;
        decimal[] temperaturaVespertina = new decimal[31];

        for (int x = 0; x < 31; x++)
        {
            Console.WriteLine("Ingrese el dia");
            dia = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la temperatura");
            n = decimal.Parse(Console.ReadLine());

            temperaturaVespertina[dia - 1] = n;
        }

        //LEER ARRAY

        for (int x = 0; x < 31; x++)
        {
            Console.WriteLine(temperaturaVespertina[x]);
        }
    }
}
