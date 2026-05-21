using Animalerie.Enum;

namespace Animalerie.Classes
{
    public class Oiseaux : Animaux
    {
        public Oiseaux(string nom, double poids, double taille, string sexe, int age, int ageHumain, DateTime dateArrivee, Couleurs couleurPlumage, bool voliere, bool cage) : base(nom, poids, taille, sexe, age, dateArrivee)
        {

            _CouleurPlumage = couleurPlumage;
            _Voliere = voliere;
            _Cage = cage;
        }
        private Couleurs _CouleurPlumage;
        private bool _Voliere;
        private bool _Cage;

        public bool Cage
        {
            get { return _Cage; }
            set { _Cage = value; }
        }


        public bool Voliere
        {
            get { return _Voliere; }
            set { _Voliere = value; }
        }

        public Couleurs CouleurPlumage
        {
            get { return _CouleurPlumage; }
            set { _CouleurPlumage = value; }
        }
        public override double ProbaDeces { get => base.ProbaDeces; set => base.ProbaDeces = 33; }
        //public override int AgeHumain { get => base.AgeHumain; set => base.AgeHumain = base.AgeHumain*15; }
        public override void Cri()
        {
            Console.WriteLine("Le cri de l'oiseau : Cui Cui");
        }

    }
}
