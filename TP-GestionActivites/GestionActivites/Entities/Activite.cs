namespace GestionActivites.Entities
{
    public class Activite
    {
        private int id;
        private string nomCat;
        private DateTime dateDeb;
        private DateTime dateFin;

        public int Id
        { get { return id; } set { id = value; } }
        public string NomCat
        { get { return nomCat; } set { nomCat = value; } }
        public DateTime DateDeb
        { get { return dateDeb; } set { dateDeb = value; } }
        public DateTime DateFin
        { get { return dateFin; } set { dateFin = value; } }

        public Activite()
        {
            id = 0;
            nomCat = "";
            dateDeb = DateTime.Today;
            dateFin = DateTime.Today;
        }

        public Activite(int id, string nomCat, DateTime dateDeb, DateTime dateFin)
        {
            this.id = id;
            this.nomCat = nomCat;
            this.dateDeb = dateDeb;
            this.dateFin = dateFin;
        }
    }
}
