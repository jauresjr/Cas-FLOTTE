namespace Cas_FLOTTE
{
    public class Voyageur
    {
        private int age;
        private string nom;
        private string prenom;

        public Voyageur(int age, string nom, string prenom)
        {
            this.age = age;
            this.nom = nom;
            this.prenom = prenom;
        }

        public int getAge()
        {
            return age;
        }
        public string getNom()
        {
            return nom;
        }
        public string getPrenom()
        {
            return prenom;
        }

        public override string ToString()
        {
            return "voyageur : " + prenom + " " + nom + ", age : " + age + " ans";
        }

    }
}
// 1 . les trois erreurs dans le code sont :
// public string prenom devrait etre private ( comme age et nom)
// 2. le constructeur n'a que 2 paramettres ( int age , string prenom) alors il manque string nom
// 3. this.nom = nom; le nom n'existe pas en parametre et this.nom n'est jamais initialisé


