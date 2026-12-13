using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio1
{
    internal interface IArchivos
    {
        DateTime FechaHecho { get; }

        string Autor { get; }

        DateTime UltimaModi { get; }

        void MostrarDetalles();

        void Editar();
    }
}
