using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1.Archivos
{
    internal class PowerPoint : IArchivos
    {
        public DateTime FechaHecho { get; }

        public string Autor { get; }

        public DateTime UltimaModi { get; set; }

        public PowerPoint(string autor)
        {
            FechaHecho = DateTime.Now;
            Autor = autor;
            UltimaModi = FechaHecho;
        }

        public void Editar()
        {
            UltimaModi = DateTime.Now;
            Console.WriteLine("Archivo de powerPoint editado correctamente.");
        }

        public void MostrarDetalles()
        {
            Console.WriteLine($"Tipo: PowerPoint");
            Console.WriteLine($"Fecha de creación: {FechaHecho}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Ultima modificación: {UltimaModi}");
        }
    }
}
