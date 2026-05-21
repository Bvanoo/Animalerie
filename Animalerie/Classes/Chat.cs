using Animalerie.Enum;

namespace Animalerie.Classes
{
    public class Chat : Animaux
    {

        public Chat(string nom, double poids, double taille, string sexe, int age, int ageHumain, DateTime dateArrivee, Caractere Caractere, bool GriffeCoupee, bool PoilLong) : base(nom, poids, taille, sexe, age, dateArrivee)
        {
            _Caractere = Caractere;
            _GriffeCoupee = GriffeCoupee;
            _PoilLong = PoilLong;
        }
        private Caractere _Caractere;
        private bool _GriffeCoupee;
        private bool _PoilLong;

        public override double ProbaDeces { get => base.ProbaDeces; set => base.ProbaDeces = 200; }
        //public override int AgeHumain { get => base.AgeHumain; set => value = base.AgeHumain == 1 ? 15 : base.AgeHumain == 2 ? 24 : 24 + (base.AgeHumain*4 - 8)  ; }
        public bool PoilLong
        {
            get { return _PoilLong; }
            set { _PoilLong = value; }
        }


        public bool GriffeCoupee
        {
            get { return _GriffeCoupee; }
            set { _GriffeCoupee = value; }
        }


        public Caractere Caractere { get => _Caractere; set => _Caractere = value; }
        public override void Cri()
        {
            Console.WriteLine("Le cri du chat : Miaou");
        }
    }
}
