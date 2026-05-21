using Animalerie.Enum;

namespace Animalerie.Classes
{
    public class Chien : Animaux
    {
        public Chien(string nom, double poids, double taille, string sexe, int age, DateTime dateArrivee, Couleurs couleurDuCollier, bool dresser, Races races) : base(nom, poids, taille, sexe, age, dateArrivee)
        {
            _CouleurDuCollier = couleurDuCollier;
            _Dresser = dresser;
            _Races = races; 
            AgeHumain = age * 7;
            
        }

        private Couleurs _CouleurDuCollier;
        private bool _Dresser;
        private Races _Races;

        public Races Races
        {
            get { return _Races; }
            set { _Races = value; }
        }

        public override double ProbaDeces { get => base.ProbaDeces; set => base.ProbaDeces = 100; }


        public bool Dresser
        {
            get { return _Dresser; }
            set { _Dresser = value; }
        }


        public Couleurs CouleurDuCollier
        {
            get { return _CouleurDuCollier; }
            set { _CouleurDuCollier = value; }
        }
        public override void Cri()
        {
            Console.WriteLine("Le cri du chien : Wouaf");
        }


    }
}
