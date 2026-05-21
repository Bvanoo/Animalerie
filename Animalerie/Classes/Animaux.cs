namespace Animalerie.Classes
{
    public class Animaux
    {
        public Animaux(string nom, double poids, double taille, string sexe, int age, DateTime dateArrivee)
        {
            _Nom = nom;
            _Poids = poids;
            _Taille = taille;
            _Sexe = sexe;
            _Age = age;
            _DateArrivee = dateArrivee;
        }

        private string _Nom = null!;
        private double _Poids;
        private double _Taille;
        private string _Sexe = null!;
        private int _Age;
        private int _AgeHumain;
        private DateTime _DateArrivee;
        private double _ProbaDeces;
        

        public virtual void Cri()
        {
            Console.WriteLine("Le cri de l'animal");
        }


        public string Nom { get => _Nom; set => _Nom = value; }
        public double Poids { get => _Poids; set => _Poids = value; }
        public double Taille { get => _Taille; set => _Taille = value; }
        public string Sexe { get => _Sexe; set => _Sexe = value; }
        public int Age { get => _Age; set => _Age = value; }
        public int AgeHumain { get => _AgeHumain; set => _AgeHumain = value; }
        public DateTime DateArrivee { get => _DateArrivee; set => _DateArrivee = value; }
        public virtual double ProbaDeces { get => _ProbaDeces; set => _ProbaDeces = 0; }

    }
}
