using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalFishing
{
    internal class Pigiste
    {
        #region Propriétés
        private int num;
        private string nom;
        private string prenom;
        private string adresse;
        private string cp;
        private string ville;
        private string mail;
        private string numSecu;
        private string contratCadre;

        #endregion

        #region Accesseur/Mutateur
        public int Num
        {
            get { return num; }
            set { num = value; }
        }

        public string Nom
        {
            get { return nom; }
            set { nom = value; }
        }

        public string Prenom
        {
            get { return prenom; }
            set { prenom = value; }
        }

        public string Adresse
        {
            get { return adresse; }
            set { adresse = value; }
        }

        public string Cp
        {
            get { return cp; }
            set { cp = value; }
        }

        public string Ville
        {
            get { return ville; }
            set { ville = value; }
        }

        public string Mail
        {
            get { return mail; }
            set { mail = value; }
        }

        public string NumSecu
        {
            get { return numSecu; }
            set { numSecu = value; }
        }

        public string ContratCadre
        {
            get { return contratCadre; }
            set { contratCadre = value; }
        }
        #endregion


        #region Methodes
        public override string ToString()
        {
            return Convert.ToString(Prenom) + " " + Convert.ToString(Nom);
        }
        #endregion

        #region Constructeur
        public Pigiste(int num, string nom, string prenom, string adresse, string cp, string ville, string mail, string numSecu, string contratCadre)
        {
            this.num = num;
            this.nom = nom;
            this.prenom = prenom;
            this.adresse = adresse;
            this.cp = cp;
            this.ville = ville;
            this.mail = mail;
            this.numSecu = numSecu;
            this.contratCadre = contratCadre;
        }
        #endregion
    }
}