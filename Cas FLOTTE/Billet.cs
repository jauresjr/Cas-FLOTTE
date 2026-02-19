namespace Cas_FLOTTE
{
    public class Billet
    {
        // Attributs (tous private)
        private string numeroBillet;
        private DateTime dateEmission;
        private Voyageur proprietaire; // corrigé : private

        // Constructeur corrigé avec 2 paramètres
        public Billet(string numeroBillet, Voyageur voyageur)
        {
            this.numeroBillet = numeroBillet;
            this.dateEmission = DateTime.Now;
            this.proprietaire = voyageur; // corrigé : était manquant
        }

        // Méthodes getters
        public string GetNumeroBillet()
        {
            return numeroBillet;
        }

        public DateTime GetDateEmission()
        {
            return dateEmission;
        }

        public Voyageur GetProprietaire()
        {
            return proprietaire;
        }

        // Méthode ToString
        public override string ToString()
        {
            return "Billet n°" + numeroBillet + " pour " + proprietaire.getPrenom() + " " + proprietaire.getNom();
        }
    }
}