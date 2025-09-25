namespace ejercicio3;

class Program
{
    static void Main(string[] args)
    {
        // Hacer un programa que solicite una cadena de caracteres y dos caracteres sueltos (tres ingresos).
        // El programa deberá generar una cadena donde todas las ocurrencias del primer carácter dado hayan 
        // sido reemplazadas por el segundo. Mostrar el resultado en pantalla. Ejemplo:
        //CADENA FUENTE: “La mar estaba serena"
        //CARÁCTER 1: ‘a’ CARÁCTER 2: ‘i’
        //CADENA RESULTADO: “Li mir estibi sereni"

        char[] cadenaFuente = new char[40];
        char caracter1, caracter2, letra;
        int indice = 0;

        Console.WriteLine("Ingrese la cadena fuente");
        letra = char.Parse(Console.ReadLine());

        while (letra != '.' && indice < 40)
        {
            cadenaFuente[indice] = letra;
            letra = char.Parse(Console.ReadLine());
            indice++;
        }

        cadenaFuente[indice] = '\0';
        indice = 0;

         while (cadenaFuente[indice] != '\0')
        {
            Console.Write(cadenaFuente[indice]);
            indice++;
        }
        
        Console.WriteLine();
        Console.WriteLine("Ingrese el primer caracter ");
        caracter1 = char.Parse(Console.ReadLine());

        Console.WriteLine("Ingrese el segundo caracter ");
        caracter2 = char.Parse(Console.ReadLine());

        indice = 0;
        while (cadenaFuente[indice] != '\0')
        {
            if (cadenaFuente[indice] == caracter1)
            {
                cadenaFuente[indice] = caracter2;
            }
            indice++;
        }

        indice = 0;

        while (cadenaFuente[indice] != '\0')
        {
            Console.Write(cadenaFuente[indice]);
            indice++;
        }


    }
}
