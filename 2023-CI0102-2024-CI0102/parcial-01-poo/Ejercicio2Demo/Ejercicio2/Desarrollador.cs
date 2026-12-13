using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Desarrollador : Empleado
    {
        public int ProyectosCompletados { get; set; }

        public Desarrollador(string nombre, double salarioBase)
        {
            Nombre = nombre;
            SalarioBase = salarioBase;
        }

        public override double CalcularSalario()
        {
            return SalarioBase;
        }

        public override double CalcularBono()
        {
            if (ProyectosCompletados >= 4)
                return 1000.0;
            else
                return 0.0;
        }
    }
}
