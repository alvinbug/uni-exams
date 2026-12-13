namespace Ejercicio2
{
    internal class Program
    {
        static void Main(string[] args)
        {
            List<Empleado> empleados = new List<Empleado>();

            empleados.Add(new Gerente("Gerente1", 5000.0));
            empleados.Add(new Desarrollador("Desarrollador1", 3000.0) { ProyectosCompletados = 5 });
            empleados.Add(new Gerente("Gerente2", 5500.0));
            empleados.Add(new Desarrollador("Desarrollador2", 3200.0) { ProyectosCompletados = 3 });

            Console.WriteLine("Listado de empleados:");
            foreach (var empleado in empleados)
            {
                Console.WriteLine($"Nombre: {empleado.Nombre}, Salario: {empleado.CalcularSalario()}, Bono: {empleado.CalcularBono()}");
            }

            Console.WriteLine("\nListado por categoría:");
            foreach (var empleado in empleados)
            {
                if (empleado is Gerente)
                    Console.WriteLine($"Gerente: {empleado.Nombre}, Salario: {empleado.CalcularSalario()}, Bono: {empleado.CalcularBono()}");
                else if (empleado is Desarrollador)
                    Console.WriteLine($"Desarrollador: {empleado.Nombre}, Salario: {empleado.CalcularSalario()}, Bono: {empleado.CalcularBono()}");
            }

            double salariosTotales = 0.0;
            foreach (var empleado in empleados)
            {
                salariosTotales += empleado.CalcularSalario() + empleado.CalcularBono();
            }
            Console.WriteLine($"\nSalarios totales: {salariosTotales}");

            Console.ReadLine();
        }
    }
}
