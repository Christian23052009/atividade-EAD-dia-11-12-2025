using System;
using System.Collections.Generic;

class Program
{
    static void Main(string[] args)
    {
        Materia portugues  = new Materia("Português", 8.5);
        Materia matematica = new Materia("Matemática", 9.0);
        Materia geografia  = new Materia("Geografia", 7.8);
        Materia historia   = new Materia("História", 9.0);
        Materia fisica     = new Materia("Física", 6.5);

        List<Materia> materias = new List<Materia>
        {
            portugues, matematica, geografia, historia, fisica
        };

        MostrarMelhorNota(materias);
    }

    static void MostrarMelhorNota(List<Materia> materias)
    {
        double maiorNota = materias[0].Nota;

        foreach (Materia m in materias)
        {
            if (m.Nota > maiorNota)
            {
                maiorNota = m.Nota;
            }
        }

        Console.WriteLine("\n====== RESULTADO ======");
        Console.WriteLine("Maior nota encontrada: " + maiorNota);
        Console.WriteLine("Matéria(s) com a maior nota:");

        foreach (Materia m in materias)
        {
            if (m.Nota == maiorNota)
            {
                Console.WriteLine("- " + m.Nome);
            }
        }
    }
}
