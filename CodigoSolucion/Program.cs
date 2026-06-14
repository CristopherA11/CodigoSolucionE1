class Program
{
   
    static void Main()
    {
        //string[] catalogo = { "A", "C", "D", "E" };
        string[] catalogo = { "A", "B", "C", "D" };
        // Catálogo de items, inclido el item "B", ya que se le menciona al usuario que puede elegirlo pero no esta en el vector.
        double[] precios = { 10.0, 15.0, 20.0, 25.0 };
        //int[,] matriz = new int[50, 3];
        double[,] matriz = new double[50, 3];
        // se cambia a double para almacenar el precio total con decumales, ya que el precio de los items es un número decimal.
        int contador = 0;
        int opcion;

        do
        {
            Console.WriteLine("\n1. Registrar evento");
            Console.WriteLine("2. Mostrar registro");
            Console.WriteLine("3. Salir");
            opcion = Convert.ToInt32(Console.ReadLine());

            switch (opcion)
            {
                case 1:
                    RegistrarEvento(matriz, catalogo, precios,ref contador); // Se pasa el contador por referencia para que se actualice en la función
                    break;
                    
                case 2:
                    MostrarRegistros(matriz, catalogo, contador);
                    break;
            }
        } while (opcion != 3);
    }
    // se cambia el int a double
    static void RegistrarEvento(double[,] matriz, string[] catalogo, double[] precios, ref int contador) // se pasa el contador por ref para no hacerla golval

    {
        string codigo;
        //Console.WriteLine("Ingrese código (ej:A,B,C...):");
        Console.WriteLine("Ingrese código (ej:A,B,C,D):");
        // El mensaje debe de indicar que el código debe ser uno de los items del catálogo, para evitar confusiones al usuario.
        codigo = Console.ReadLine();

        int pos = -1;
        for (int i = 0; i < catalogo.Length; i++)
        {

            // El código debe ser comparado sin importar mayúsculas o minúsculas, para mejorar la experiencia del usuario.
            if (catalogo[i].Equals(codigo, StringComparison.OrdinalIgnoreCase))
            {
                pos = i;
                break;
            }   // Error: El break debe estar dentro del if para salir del ciclo solo cuando se encuentra el código
        }

        if (pos == -1)
            Console.WriteLine("Código no encontrado");
        else
        {
            
            Console.Write("Cantidad: ");
            double cantidad = Convert.ToDouble(Console.ReadLine());

            matriz[contador, 0] = pos;
            matriz[contador, 1] = cantidad;
            //matriz[contador, 2] = 1;
            matriz[contador, 2] = precios[pos] * cantidad; // con este cambio guarda el precio total y multiplica el precio

            contador++;
        }
    }
    // se cambia el int a double
    static void MostrarRegistros(double[,] matriz, string[] catalogo, int contador)
    {
        for (int i = 0; i < contador; i++)
        {                                     // se le coloca int porque no se puede usar double como índice de un array
            Console.WriteLine("Item: " + catalogo[(int)matriz[i, 0]] + " | Cantidad: " + matriz[i, 1] +
                              " | Precio: " + matriz[i, 2]);
           
        }
    }
}

