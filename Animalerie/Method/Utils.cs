using Animalerie.Classes;
using Animalerie.Enum;

namespace Animalerie.Method
{
    public class Utils
    {
        public static List<Chien> ChienAAdopter { get; } = new List<Chien>();

        public static void AjouterChienAAdopter()
        {
            Console.Clear();
            Console.WriteLine("Quel est le nom du chien ? ");
            string nom = Console.ReadLine()!;
            Console.Clear();

            Console.WriteLine("Quel est le poid du chien ? ");
            bool poid = double.TryParse(Console.ReadLine()!, out double Poid);
            Console.Clear();

            Console.WriteLine("Quel est le taille du chien ? ");
            bool taille = double.TryParse(Console.ReadLine()!, out double Taille);
            Console.Clear();

            Console.WriteLine("Quel est le sexe du chien ? ");
            string sexe = Console.ReadLine()!;
            Console.Clear();

            Console.WriteLine("Quel est le âge du chien ? ");
            bool age = int.TryParse(Console.ReadLine()!, out int Age);
            Console.Clear();

            DateTime dateArrivee = DateTime.Now ;

            Console.WriteLine("Quel est la couleur du collier ? ");
            Console.WriteLine("Couleurs disponnible : ");
            foreach (Couleurs color in Couleurs.GetValues(typeof(Couleurs)))
            {
                Console.WriteLine(color);
            }
            bool couleurCollier = Couleurs.TryParse(Console.ReadLine()!, out Couleurs CouleurCollier);
            Console.Clear();

            Console.WriteLine("A t'il été dresser ? Oui/Non ");
            string dresser = Console.ReadLine()!.ToLower();
            bool isDresser = dresser != "non"? true : false;
            Console.Clear();

            Console.WriteLine("Quelle est la race du chien ? ");
            Console.WriteLine("Race que nous prennons en charge : ");
            foreach (Races r in Races.GetValues(typeof(Races)))
            {
                Console.WriteLine(r);
            }
            string raceInput = Console.ReadLine()!;
            raceInput[0].ToString().ToUpper();
            bool race = Races.TryParse(raceInput, out Races Race);
            Console.Clear();

            Chien chien = new Chien(nom, Poid, Taille, sexe, Age, dateArrivee, CouleurCollier, isDresser, Race);
            Console.Clear();
            
            if (chien != null)
            {
                ChienAAdopter.Add(chien);
            }
            ReAfficherMenu();
        }
        public static void AfficherChienAAdopter()
        {
            Console.Clear();
            MenuTableauChien();
            foreach (Chien dogs in ChienAAdopter)
            {
                Console.WriteLine($"{dogs.Nom.PadRight(10)} {dogs.Age.ToString().PadRight(6)} {dogs.Races.ToString().PadRight(17)} {dogs.Sexe.PadRight(8)} {dogs.Poids.ToString().PadRight(7)} {dogs.Taille.ToString().PadRight(9)} {dogs.DateArrivee.ToString().PadRight(18)} {dogs.CouleurDuCollier.ToString().PadRight(10)} {dogs.Dresser.ToString().PadRight(9)} {dogs.AgeHumain.ToString().PadRight(12)}");
            }
            Console.WriteLine("Appuyer sur une touche pour quitter le tableau des chiens.");
            Console.ReadLine();
            ReAfficherMenu();


            
        }
        public static void MenuTableauChien() {
            string nomHeader = "Nom : ";
            string poidHeader = "Poid : ";
            string tailleHeader = "Taille : ";
            string dateArrivee = "Date d'arrivée : ";
            string couleurCollier = "Collier : ";
            string dresser = "Dresser :";
            string sexe = "Sexe : ";
            string age = "Age : ";
            string race = "Race : ";
            string ageHumain = "Age Humain : ";

            Console.WriteLine($"{nomHeader.PadRight(10)} {age.PadRight(5)} {race.PadRight(17)} {sexe.PadRight(8)} {poidHeader.PadRight(5)} {tailleHeader.PadRight(7)} {dateArrivee.PadRight(18)} {couleurCollier.PadRight(10)} {dresser.PadRight(8)} {ageHumain.PadRight(12)}");
                }

        public static void MenuAnimalerie()
        {
            string[] options = { "Ajouter un chien à adopter", "Afficher les chiens à adopter", "Afficher les chats à adopter", "Afficher les oiseaux à adopter", "Adopter un animal", "Quitter" };
            int index = 0;
            bool actif = true;
            while(actif)
            {
                Console.WriteLine("========== La Bestiolle ==========");
                Console.WriteLine("Veuillez choisir une option : ");
                for (int i = 0; i < options.Length; i++)
                {
                    if (i == index)
                    {
                        Console.WriteLine($"> {options[i]}");
                    }
                    else
                    {
                        Console.WriteLine($"  {options[i]}");
                    }
                }
                ConsoleKeyInfo keyInfo = Console.ReadKey(true);
                switch (keyInfo.Key)
                {
                    case ConsoleKey.UpArrow:
                        index = (index - 1 + options.Length) % options.Length;
                        break;
                    case ConsoleKey.DownArrow:
                        index = (index + 1) % options.Length;
                        break;
                    case ConsoleKey.Enter:
                        switch (index)
                        {
                            case 0:
                                AjouterChienAAdopter();
                                break;
                            case 1:
                                AfficherChienAAdopter();
                                break;
                            case 2:
                                // AfficherChatAAdopter();
                                break;
                            case 3:
                                // AfficherOiseauxAAdopter();
                                break;
                            case 4:
                                // AdopterAnimal();
                                break;
                            case 5:
                                actif = false;
                                break;
                        }
                        break;
                }
                        Console.Clear();
            }

        }

        public static void ReAfficherMenu()
            {
                Console.Clear();
                MenuAnimalerie();
            }
    }
}
