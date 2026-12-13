using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1.Archivos
{
    internal class Excel : IArchivos
    {
        public DateTime FechaHecho { get; }

        public string Autor { get;  }

        public DateTime UltimaModi { get; private set;  }

        public Excel(string autor)
        {
            FechaHecho = DateTime.Now;
            Autor = autor;
            UltimaModi = FechaHecho;
        }

        public void Editar()
        {
            UltimaModi = DateTime.Now;
            Console.WriteLine("Archivo Excel editado correctamente.");

        }

        public void MostrarDetalles()
        {
            Console.WriteLine($"Tipo: Excel");
            Console.WriteLine($"Fecha de creación: {FechaHecho}");
            Console.WriteLine($"Autor: {Autor}");
            Console.WriteLine($"Ultima Modificación: {UltimaModi}");
        }
    }
}
