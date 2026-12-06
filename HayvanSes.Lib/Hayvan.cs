namespace HayvanSes.Lib
{
    public abstract class Hayvan
    {
        public string Ad { get; private set; }

        protected Hayvan(string ad)
        {
            Ad = ad;
        }

      
        public abstract string SesCikar();

        
        public virtual int Frekans
        {
            get { return 500; }
        }

        public abstract string Tur { get; }

        public override string ToString()
        {
            return Tur + " - " + Ad;
        }
    }
}