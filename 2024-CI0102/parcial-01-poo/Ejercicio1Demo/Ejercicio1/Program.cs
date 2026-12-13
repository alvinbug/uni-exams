using Ejercicio1.Archivos;

namespace Ejercicio1
{
    public class Program
    {
        static void Main(string[] args)
        {
           List<IArchivos> archivo = new List<IArchivos>();

            archivo.Add(new Word("Persona1Word"));
            archivo.Add(new PDF("Persona2PDF"));
            archivo.Add(new Excel("Persona3Excel"));
            archivo.Add(new PowerPoint("Persona4PowerPoint"));

            foreach (var archivos in archivo)
            {
                archivos.MostrarDetalles();
                Console.WriteLine();
            }

            // Editar un archivo word
            if (archivo[0] is Word wordFile)
            {
                wordFile.Editar();
                wordFile.MostrarDetalles();
            }

            // Editar un archivo excel
            if (archivo[2] is Excel excelFile)
            {
                excelFile.Editar();
                excelFile.MostrarDetalles();
            }

            // Editar un archivo power
            if (archivo[3] is PowerPoint powerPointFile)
            {
                powerPointFile.Editar();
                powerPointFile.MostrarDetalles();
            }


            Console.ReadLine();
        }
    }
}
