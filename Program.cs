using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using NAudio;
using NAudio.Wave;

namespace s11v
{
    internal class Program
    {
        static string[] listacanciones = { "A Puro Dolor.MP3", "ACDC.MP3", "Agua Marina.MP3" }; 
        static void Main(string[] args)
        {
            mostar();

        }
        static void mostar()
        {
            for (int i = 0; i < listacanciones.Length; i++)
            {
                Console.WriteLine(listacanciones[i]);
                AudioFileReader cancionActual = new AudioFileReader(listacanciones[i]);
                WaveOutEvent reproductor = new WaveOutEvent();
                reproductor.Init(cancionActual);
                reproductor.Play();
                Console.ReadKey();
                reproductor.Stop();
            }
        }
    }
}
