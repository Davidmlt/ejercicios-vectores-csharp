namespace ejemplostring;

class Program
{
    static void Main(string[] args)
    {
        // CADENA DE CARACTERES
        // STRING
        // VECTOR DE CHAR

        char letras;
        int indice = 0;
        char[] nombre = new char[11];

        Console.WriteLine("Ingrese su nombre letra por letra...");
        letras = char.Parse(Console.ReadLine());

        while (letras != '.' && indice < 10)
        {
            nombre[indice] = letras;
            letras = char.Parse(Console.ReadLine());
            indice++;
        }

        nombre[indice] = '\0';

        indice = 0;

        Console.Write("Su nombre es ");

        while (nombre[indice] != '\0')
        {
            Console.Write(nombre[indice]);
            indice++;
        }

        string nombre;
        Console.WriteLine("Ingrese su nombre");
        nombre = Console.ReadLine();
        Console.WriteLine(nombre);
    }
}
