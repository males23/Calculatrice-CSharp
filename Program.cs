using System;

class Program
{
    static void Main()
    {
        Console.WriteLine("=== CALCULATRICE ===");

        Console.Write("Entrez le premier nombre : ");
        double nombre1 = Convert.ToDouble(Console.ReadLine());

        Console.Write("Entrez le deuxième nombre : ");
        double nombre2 = Convert.ToDouble(Console.ReadLine());

        Console.WriteLine("\nChoisissez une opération :");
        Console.WriteLine("1 - Addition (+)");
        Console.WriteLine("2 - Soustraction (-)");
        Console.WriteLine("3 - Multiplication (*)");
        Console.WriteLine("4 - Division (/)");

        Console.Write("Votre choix : ");
        string choix = Console.ReadLine();

        double resultat;

        switch (choix)
        {
            case "1":
                resultat = nombre1 + nombre2;
                Console.WriteLine($"Résultat : {nombre1} + {nombre2} = {resultat}");
                break;

            case "2":
                resultat = nombre1 - nombre2;
                Console.WriteLine($"Résultat : {nombre1} - {nombre2} = {resultat}");
                break;

            case "3":
                resultat = nombre1 * nombre2;
                Console.WriteLine($"Résultat : {nombre1} * {nombre2} = {resultat}");
                break;

            case "4":
                if (nombre2 != 0)
                {
                    resultat = nombre1 / nombre2;
                    Console.WriteLine($"Résultat : {nombre1} / {nombre2} = {resultat}");
                }
                else
                {
                    Console.WriteLine("Erreur : impossible de diviser par zéro.");
                }
                break;

            default:
                Console.WriteLine("Erreur : choix invalide.");
                break;
        }

        Console.WriteLine("\nAppuyez sur une touche pour quitter...");
        Console.ReadKey();
    }
}
