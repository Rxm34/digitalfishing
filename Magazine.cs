using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DigitalFishing
{
    public class Magazine
    {
        #region Propriétés
        private int num;
        private DateTime dateBouclage;
        private DateTime dateParution;
        private DateTime datePaiement;
        private double budget;

        #endregion

        #region Accesseurs/Mutateurs
        public int Num
        {
            get { return num; }
            set { num = value; }
        }

        public double Budget
        {
            get { return budget; }
            set { budget = value; }
        }


        public DateTime DatePaiement
        {
            get { return datePaiement; }
            set { datePaiement = value; }
        }


        public DateTime DateParution
        {
            get { return dateParution; }
            set { dateParution = value; }
        }


        public DateTime DateBouclage
        {
            get { return dateBouclage; }
            set { dateBouclage = value; }
        }



        #endregion

        #region Methodes
        public override string ToString()
        {
            return Convert.ToString(Num);
        }
        #endregion

        #region Magazine
        public Magazine(int num, DateTime dateBouclage, DateTime dateParution, DateTime datePaiement, double budget)
        {
            this.num = num;
            this.dateBouclage= dateBouclage;
            this.dateParution= dateParution;
            this.datePaiement= datePaiement;
            this.budget= budget;
        }
        #endregion
    }
}