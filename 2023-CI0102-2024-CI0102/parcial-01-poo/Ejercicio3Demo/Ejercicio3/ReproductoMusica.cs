using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Ejercicio3
{
    sealed class ReproductorMusica
    {
        private List<string> playlist;
        private int pistaActual;
        private bool reproduciendo;
        private int volumen;

        public ReproductorMusica()
        {
            playlist = new List<string>();
            pistaActual = 0;
            reproduciendo = false;
            volumen = 50;
        }

        public void AgregarCancion(string cancion)
        {
            playlist.Add(cancion);
            Console.WriteLine($"Canción '{cancion}' agregada a la playlist.");
        }

        public void Play()
        {
            if (playlist.Count == 0)
            {
                Console.WriteLine("La playlist está vacía. Agregue canciones antes de reproducir.");
                return;
            }

            reproduciendo = true;
            Console.WriteLine($"Reproduciendo: {playlist[pistaActual]}");
        }

        public void Pause()
        {
            if (reproduciendo)
            {
                Console.WriteLine("Pausando la reproducción.");
                reproduciendo = false;
            }
            else
            {
                Console.WriteLine("No hay ninguna canción reproduciéndose para pausar.");
            }
        }

        public void Stop()
        {
            if (reproduciendo)
            {
                Console.WriteLine("Deteniendo la reproducción.");
                reproduciendo = false;
                pistaActual = 0; 
            }
            else
            {
                Console.WriteLine("No hay ninguna canción reproduciéndose para detener.");
            }
        }

        public void AjustarVolumen(int nuevoVolumen)
        {
            if (nuevoVolumen >= 0 && nuevoVolumen <= 100)
            {
                volumen = nuevoVolumen;
                Console.WriteLine($"Volumen ajustado a: {volumen}");
            }
            else
            {
                Console.WriteLine("El volumen debe estar en el rango de 0 a 100.");
            }
        }
    }
}
