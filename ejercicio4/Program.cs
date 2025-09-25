namespace ejercicio4;

class Program
{
    static void Main(string[] args)
    {
        //Una empresa comercializa 15 tipos de artículos y por cada venta realizada genera un registro 
        // con los siguientes datos:
        /*- Número de Artículo (1 a 15)
         - Cantidad Vendida 

         Puede haber varios registros para el mismo artículo y el último se indica con número 
         de artículo igual a 0.
         Se pide determinar e informar:
         a) El número de artículo que más se vendió en total.
         b) Los números de artículos que no registraron ventas.
         c) Cuantas unidades se vendieron del número de artículo 10.*/

        int nroArticulo, cantVendida, masVendido = 0, pos = 0;
        int[] vectorArticulo = new int[15];
        int[] vectorVentas = new int[15];
        int[] vectorNo = new int[15];

        for (int x = 0; x < 15; x++)
        {
            vectorVentas[x] = 0;
        }
        Console.WriteLine("Ingrese el articulo ");
        nroArticulo = int.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese la cantidad vendida");
        cantVendida = int.Parse(Console.ReadLine());

        while (nroArticulo != 0)
        {
            vectorVentas[nroArticulo - 1] += cantVendida;

            Console.WriteLine("Ingrese el articulo ");
            nroArticulo = int.Parse(Console.ReadLine());

            Console.WriteLine("Ingrese la cantidad vendida");
            cantVendida = int.Parse(Console.ReadLine());
        }

        for (int x = 0; x < 15; x++)
        {
            if (vectorVentas[x] > masVendido)
            {
                masVendido = vectorVentas[x];
                pos = x + 1;
            }

            if (vectorVentas[x] == 0)
            {
                vectorNo[x] = x + 1;
            }
            
        }

        Console.WriteLine("El numero de articulo mas vendido fue el " + pos);
        Console.Write("Los articulos que no registraron ventas son los numeros ");

        for (int x = 0; x < 15; x++)
        {
            if (vectorNo[x] > 0)
                Console.Write(vectorNo[x] + ",");
        }

        Console.WriteLine();
        Console.WriteLine("Del articulo 10 se vendieron " + vectorVentas[9] + " unidades");


    }
}
