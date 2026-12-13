using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio2
{
    public class Gerente : Empleado
    {
        public Gerente(string nombre, double salarioBase)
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
            return 0.0;
        }
    }
}
