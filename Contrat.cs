using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalFishing
{
    public class Contrat
    {
        #region Propriétés
        private int num;
        private string lettreAccord ;
        private double montantBrut;
        private double montantNet;
        private bool declarationAgessa;
        private bool facture;
        private int etat;
        private Pigiste pigiste;
        private Magazine magazine;

        #endregion

        #region Accesseurs/Mutateurs


        public int Num
        {
            get { return num; }
            set { num = value; }
        }

        public string LettreAccord
        {
            get { return lettreAccord; }
            set { lettreAccord = value; }
        }

        public double MontantBrut
        {
            get { return montantBrut; }
            set { montantBrut = value; }
        }

        public double MontantNet
        {
            get { return montantNet; }
            set { montantNet = value; }
        }

        public bool DeclarationAgessa
        {
            get { return declarationAgessa; }
            set { declarationAgessa = value; }
        }

        public bool Facture
        {
            get { return facture; }
            set { facture = value; }
        }

        public int Etat
        {
            get { return etat; }
            set { etat = value; }
        }

        public Pigiste LePigiste
        {
            get { return pigiste; }
            set { pigiste = value; }
        }

        public Magazine LeMagazine
        {
            get { return magazine; }
            set { magazine = value; }
        }








        #endregion

        #region Methodes

        public override string ToString()
        {
            return $"Etat de la facture \n Facture : {facture} \n Etat : {etat}";
        }

        #endregion

        #region Constructeur
        public Contrat(int num,string lettreAccord, double montantBrut, double montantNet, bool declarationAgessa, bool facture, int etat, Pigiste pigiste, Magazine magazine)
        {
            this.num = num;
            this.lettreAccord = "1m2p_"+ magazine.Num + "_" + pigiste.Num;
            this.montantBrut = montantBrut;
            this.montantNet = montantNet;
            this.declarationAgessa = declarationAgessa;
            this.facture = facture;
            this.etat = etat;
            this.pigiste = pigiste;
            this.magazine = magazine;
        }
        #endregion
    }
}