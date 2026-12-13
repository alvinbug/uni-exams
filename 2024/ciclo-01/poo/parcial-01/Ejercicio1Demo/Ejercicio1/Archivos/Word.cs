using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1.Archivos
{
    public class Word : IArchivos
    {
        public DateTime FechaHecho { get; }

        public string Autor { get; }

        public DateTime UltimaModi { get; private set; }

        public Word(string autor)
        {
            FechaHecho = DateTime.Now;
            Autor = autor;
            UltimaModi = FechaHecho;
        }
        public void MostrarDetalles()
        {
            Console.WriteLine($"Hice lo que pude inge");
            Console.WriteLine($"Tipo: Word");
            Console.WriteLine($"Fecha de Creación: {FechaHecho}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Última Modificación: {UltimaModi}");
        }

        public void Editar()
        {
            // Lógica para la edición de un archivo Word
            UltimaModi = DateTime.Now;
            Console.WriteLine("Archivo Word editado correctamente.");
        }
    }
}
