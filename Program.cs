using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            GestoreStudenti sm = new GestoreStudenti();

            sm.AggiungiStudente("Luca", "Ciaone");
            sm.AggiungiStudente("Matteo", "ParmiCiaoli");
            sm.AggiungiStudente("Claudio", "Rossi");
            sm.AggiungiStudente("Luigi", "Macioni");
            sm.AggiungiStudente("Gino", "Ricci");
            sm.AggiungiStudente("Gino", "Belli");
            sm.AggiungiStudente("Marco", "Conti");
            sm.AggiungiStudente("Andrea", "Paolo");
            sm.AggiungiStudente("Anna", "Mori");

            Console.Write("Inserisci stringa filtro: ");
            string input = Console.ReadLine();

            string filtrati = sm.Filtra(input);

            Console.WriteLine("\nStudenti filtrati:");
            foreach (var s in filtrati.Split('|'))
                if (s != "") Console.WriteLine(" - " + s);

            string estratti = sm.EstraiTre(filtrati);

            Console.WriteLine("\nStudenti estratti:");
            foreach (var s in estratti.Split('|'))
                if (s != "") Console.WriteLine(" 👉 " + s);
            Console.ReadKey();
        }
    }
}
