namespace HayvanSes.Lib
{
    public class Kopek : Hayvan
    {
        public Kopek(string ad) : base(ad) { }

        public override string Tur
        {
            get { return "Köpek"; }
        }

        public override int Frekans
        {
            get { return 400; }
        }

        public override string SesCikar()
        {
            return Ad + " (Köpek): Hav hav!";
        }
    }
}