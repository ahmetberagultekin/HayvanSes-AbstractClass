namespace HayvanSes.Lib
{
    public class Ordek : Hayvan
    {
        public Ordek(string ad) : base(ad) { }

        public override string Tur
        {
            get { return "Ördek"; }
        }

        public override int Frekans
        {
            get { return 900; }
        }

        public override string SesCikar()
        {
            return Ad + " (Ördek): Vak vak!";
        }
    }
}