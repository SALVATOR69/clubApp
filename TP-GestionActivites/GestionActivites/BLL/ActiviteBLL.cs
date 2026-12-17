using GestionActivites.DAL;
using GestionActivites.Entities;

namespace GestionActivites.BLL
{
  
    public class ActiviteBLL
    {
        private ActiviteDAL dal = new ActiviteDAL();

        private void Verifier(Activite a)
        {
            if (a.NomCat == null || a.NomCat.Trim() == "")
                throw new ArgumentException("Le nom de la catégorie est obligatoire.");

            a.NomCat = a.NomCat.Trim();

            if (a.NomCat.Length > 60)
                throw new ArgumentException("Le nom de la catégorie ne doit pas dépasser 60 caractères.");

            if (a.DateFin.Date < a.DateDeb.Date)
                throw new ArgumentException("La date de fin doit être postérieure ou égale à la date de début.");
        }

        private void VerifierId(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Identifiant invalide : sélectionnez une activité.");
        }


        private void VerifierUnicite(Activite a)
        {
            foreach (Activite x in dal.GetAll())
            {
                if (x.Id != a.Id && x.NomCat == a.NomCat &&
                    a.DateDeb.Date <= x.DateFin.Date && x.DateDeb.Date <= a.DateFin.Date)
                {
                    throw new ArgumentException("Une activité « " + a.NomCat +
                        " » existe déjà sur cette période (du " +
                        x.DateDeb.ToString("dd/MM/yyyy") + " au " +
                        x.DateFin.ToString("dd/MM/yyyy") + ").");
                }
            }
        }

        public List<Activite> ObtenirTous()
        {
            return dal.GetAll();
        }

        public List<Activite> Rechercher(string texte)
        {
            return dal.Rechercher(texte.Trim());
        }

        public bool Ajouter(Activite a)
        {
            Verifier(a);
            VerifierUnicite(a);
            return dal.Insert(a);
        }

        public bool Modifier(Activite a)
        {
            VerifierId(a.Id);
            Verifier(a);
            VerifierUnicite(a);
            return dal.Update(a);
        }

        public bool Supprimer(int id)
        {
            VerifierId(id);
            return dal.Delete(id);
        }
    }
}
