using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1.Archivos
{
    internal class PDF : IArchivos
    {
        public DateTime FechaHecho { get; }

        public string Autor { get; }

        public DateTime UltimaModi { get; }

        public PDF(string autor)
        {
            FechaHecho = DateTime.Now;
            Autor = autor;
            UltimaModi = FechaHecho;
        }

        public void MostrarDetalles()
        {
            Console.WriteLine($"Tipo: PDF");
            Console.WriteLine($"Fecha de Creación: {FechaHecho}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Última Modificación: {UltimaModi}");
        }
        public void Editar()
        {
            Console.WriteLine("No se puede editar un archivo PDF.");
        }
    }
}
