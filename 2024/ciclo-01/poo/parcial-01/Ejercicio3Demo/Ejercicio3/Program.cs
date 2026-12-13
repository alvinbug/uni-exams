namespace Ejercicio3
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ReproductorMusica reproductor = new ReproductorMusica();

            while (true)
            {
                Console.WriteLine("\n--- Menú ---");
                Console.WriteLine("1. Agregar Canción");
                Console.WriteLine("2. Play");
                Console.WriteLine("3. Pause");
                Console.WriteLine("4. Stop");
                Console.WriteLine("5. Ajustar Volumen");
                Console.WriteLine("6. Salir");
                Console.Write("Seleccione una opción: ");

                string opcion = Console.ReadLine();

                switch (opcion)
                {
                    case "1":
                        Console.Write("Ingrese el nombre de la canción: ");
                        string cancion = Console.ReadLine();
                        reproductor.AgregarCancion(cancion);
                        break;
                    case "2":
                        reproductor.Play();
                        break;
                    case "3":
                        reproductor.Pause();
                        break;
                    case "4":
                        reproductor.Stop();
                        break;
                    case "5":
                        Console.Write("Ingrese el nuevo volumen (0-100): ");
                        if (int.TryParse(Console.ReadLine(), out int nuevoVolumen))
                        {
                            reproductor.AjustarVolumen(nuevoVolumen);
                        }
                        else
                        {
                            Console.WriteLine("Entrada no válida para volumen.");
                        }
                        break;
                    case "6":
                        Console.WriteLine("Saliendo del programa.");
                        return;
                    default:
                        Console.WriteLine("Opción no válida. Intente de nuevo.");
                        break;
                }
            }
        }
    }
}
