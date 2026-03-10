
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using MySql.Data.MySqlClient;


namespace DigitalFishing
{
    public class bdd
    {
        private static MySqlConnection connection;
        private static string server;
        private static string database;
        private static string uid;
        private static string password;



        //Initialisation des valeurs
        public static void Initialize()
        {
            server = "localhost";
            database = "digitalfishing";
            uid = "root";
            password = "root";
            string connectionString;
            connectionString = "SERVER=" + server + ";" + "DATABASE=" +
            database + ";" + "UID=" + uid + ";" + "PASSWORD=" + password + ";";

            connection = new MySqlConnection(connectionString);
        }

        //open connection to database
        private static bool OpenConnection()
        {
            if (connection.State != System.Data.ConnectionState.Open)
            {
                try
                {
                    connection.Open();
                    return true;
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine("Erreur connexion BDD");
                    switch (ex.Number)
                    {
                        case 0:
                            Console.WriteLine("Cannot connect to server. Contact administrator");
                            break;

                        case 1045:
                            Console.WriteLine("Invalid username/password, please try again");
                            break;
                    }
                }
            }
            return false; // Ajout pour garantir un retour de valeur
        }


        //Close connection
        private static bool CloseConnection()
        {
            if (connection.State != System.Data.ConnectionState.Closed)
            {
                try
                {
                    connection.Close();
                    return true;
                }
                catch (MySqlException ex)
                {
                    Console.WriteLine(ex.Message);
                    return false;
                }
            }
            return false; // Ajout pour garantir un retour de valeur
        }



        public static void InsertMagazine(int numM, string dateB, string dateP, string datePt, double budget)
        {
            //Requête Insertion Magazine
            string query = "INSERT INTO magazines (NumMagazine,DateBouclageMagazine, DateSortieMagazine, DatePaiementMagazine, BudgetMagazine) VALUES('" + numM + "','" + dateB + "','" + dateP + "','" + datePt + "'," + budget + ")";
            Console.WriteLine(query);

            //open connection
            if (bdd.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(query, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }
        public static void InsertPigiste(int numP, string nomP, string prenomP, string adresseP, string CPP, string villeP, string mailP, string numSecuP, string ccP)
        {
            //Requête Insertion Magazine
            string query = "INSERT INTO pigistes (NumPigiste, NomPigiste, PrenomPigiste, AdressePigiste, CPPigiste, VillePigiste, MailPigiste, NumSecuPigiste, ContratCadrePigiste) " + "VALUES ('" + numP + "','" + nomP + "', '" + prenomP + "', '" + adresseP + "', " + CPP + ", '" + villeP + "', '" + mailP + "', '" + numSecuP + "', '" + ccP + "')";

            Console.WriteLine(query);

            //open connection
            if (bdd.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(query, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }
        public static void InsertContrat(string la, double mttB, double mttN, int etat, bool fact, bool agessa, Pigiste lePigiste, Magazine leMagazine)
        {
            int numFact = 0;
            int numAgessa = 0;

            if (fact)
            {
                numFact = 1;
            }
            if (agessa)
            {
                numAgessa = 1;
            }
            //Requête Insertion Magazine
            string query = "INSERT INTO contrats (LettreAccordCollaboration, MontantCollaboration, MontantNCollaboration, EtatCollaboration, FactureCollaboration, AgessaCollaboration, NumPigiste, NumMagazine) " + "VALUES ('" + la + "', '" + mttB.ToString().Replace(",", ".") + "', '" + mttN.ToString().Replace(",", ".") + "', " + etat + ", " + numFact + ", " + numAgessa + ", '" + lePigiste.Num + "', '" + leMagazine.Num + "')";

            Console.WriteLine(query);


            Console.WriteLine(query);

            //open connection
            if (bdd.OpenConnection() == true)
            {
                //create command and assign the query and connection from the constructor
                MySqlCommand cmd = new MySqlCommand(query, connection);

                //Execute command
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }


        public static void UpdateMagazine(int numM, string dateB, string dateP, string datePt, double budget)
        {
            //Update Magazine
            string query = "UPDATE magazines SET DateBouclageMagazine='" + dateB + "', DateSortieMagazine='" + dateP + "', DatePaiementMagazine='" + datePt + "', BudgetMagazine = " + budget + " WHERE NumMagazine=" + numM;
            Console.WriteLine(query);
            //Open connection
            if (bdd.OpenConnection() == true)
            {
                //create mysql command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Assign the query using CommandText
                //cmd.CommandText = query;
                //Assign the connection using Connection
                //cmd.Connection = connection;

                //Execute query
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }
        public static void UpdatePigiste(int numP, string nomP, string prenomP, string adresseP, string CPP, string villeP, string mailP, string numSecuP, string ccP)
        {
            //Update Magazine
            string query = "UPDATE pigistes SET NomPigiste='" + nomP + "', PrenomPigiste='" + prenomP + "', AdressePigiste='" + adresseP + "', CPPigiste = '" + CPP + "', VillePigiste='" + villeP + "', MailPigiste='" + mailP + "', NumSecuPigiste='" + numSecuP + "', ContratCadrePigiste='" + ccP + "' WHERE NumPigiste=" + numP;
            Console.WriteLine(query);
            //Open connection
            if (bdd.OpenConnection() == true)
            {
                //create mysql command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Assign the query using CommandText
                //cmd.CommandText = query;
                //Assign the connection using Connection
                //cmd.Connection = connection;

                //Execute query
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }
        public static void UpdateContrat(int numC, string la, double mttB, double mttNet, int etat, bool fact, bool agessa, int NumPigiste, int NumMagazine)
        {
            int numFact = 0;
            int numAgessa = 0;

            if (fact)
            {
                numFact = 1;
            }
            if (agessa)
            {
                numAgessa = 1;
            }
            //Update Magazine
            string query = "UPDATE contrats SET LettreAccordCollaboration='" + la + "', MontantCollaboration='" + mttB + "', MontantNCollaboration='" + mttNet + "', EtatCollaboration=" + etat + ", FactureCollaboration='" + numFact + "', AgessaCollaboration='" + numAgessa + "', NumPigiste='" + NumPigiste + "', NumMagazine='" + NumMagazine + "' WHERE NumCollaboration=" + numC;

            Console.WriteLine(query);
            //Open connection
            if (bdd.OpenConnection() == true)
            {
                //create mysql command
                MySqlCommand cmd = new MySqlCommand(query, connection);
                //Assign the query using CommandText
                //cmd.CommandText = query;
                //Assign the connection using Connection
                //cmd.Connection = connection;

                //Execute query
                cmd.ExecuteNonQuery();

                //close connection
                bdd.CloseConnection();
            }
        }


        public static void DeleteMagazine(int numM)
        {
            //Delete Magazine
            string query = "DELETE FROM magazines WHERE NumMagazine=" + numM;

            if (bdd.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                bdd.CloseConnection();
            }
        }
        public static void DeletePigiste(int numP)
        {
            //Delete Magazine
            string query = "DELETE FROM pigistes WHERE NumPigiste=" + numP;

            if (bdd.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                bdd.CloseConnection();
            }
        }
        public static void DeleteContrat(int numC)
        {
            //Delete Magazine
            string query = "DELETE FROM contrats WHERE NumCollaboration=" + numC;

            if (bdd.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand(query, connection);
                cmd.ExecuteNonQuery();
                bdd.CloseConnection();
            }
        }


        public static List<Magazine> SelectMagazine()
        {
            //Select statement
            string query = "SELECT * FROM magazines";

            //Create a list to store the result
            List<Magazine> dbMagazine = new List<Magazine>();

            //Ouverture connection
            if (bdd.OpenConnection() == true)
            {
                //Creation Command MySQL
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    //Création d'un DataReader et execution de la commande
                    using (MySqlDataReader dataReader = cmd.ExecuteReader())
                    {

                        //Lecture des données et stockage dans la collection
                        while (dataReader.Read())
                        {
                            Magazine leMagazine = new Magazine(Convert.ToInt16(dataReader["NumMagazine"]), Convert.ToDateTime(dataReader["DateBouclageMagazine"]), Convert.ToDateTime(dataReader["DateSortieMagazine"]), Convert.ToDateTime(dataReader["DatePaiementMagazine"]), Convert.ToInt16(dataReader["BudgetMagazine"]));
                            dbMagazine.Add(leMagazine);
                        }
                    }
                }
                //fermeture Connection
                bdd.CloseConnection();

                //retour de la collection pour être affichée
                return dbMagazine;
            }
            else
            {
                return dbMagazine;
            }
        }
        public static List<Pigiste> SelectPigiste()
        {
            //Select statement
            string query = "SELECT * FROM pigistes";

            //Create a list to store the result
            List<Pigiste> dbPigiste = new List<Pigiste>();

            //Ouverture connection
            if (bdd.OpenConnection() == true)
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    //Création d'un DataReader et execution de la commande
                    using (MySqlDataReader dataReader = cmd.ExecuteReader())
                    {
                        //Lecture des données et stockage dans la collection
                        while (dataReader.Read())
                        {
                            Pigiste lePigiste = new Pigiste(Convert.ToInt16(dataReader["NumPigiste"]), Convert.ToString(dataReader["NomPigiste"]), Convert.ToString(dataReader["PrenomPigiste"]), Convert.ToString(dataReader["AdressePigiste"]), Convert.ToString(dataReader["CPPigiste"]), Convert.ToString(dataReader["VillePigiste"]), Convert.ToString(dataReader["MailPigiste"]), Convert.ToString(dataReader["NumSecuPigiste"]), Convert.ToString(dataReader["ContratCadrePigiste"]));
                            dbPigiste.Add(lePigiste);
                        }
                    }
                }
                //fermeture Connection
                bdd.CloseConnection();
                //retour de la collection pour être affichée
                return dbPigiste;
            }
            else
            {
                return dbPigiste;
            }
        }
        public static List<Contrat> SelectContrat()
        {
            // Requête SQL
            string query = "SELECT * FROM contrats";

            // Liste pour stocker les contrats
            List<Contrat> dbContrat = new List<Contrat>();

            // Vérifier l'ouverture de la connexion
            if (bdd.OpenConnection())
            {
                using (MySqlCommand cmd = new MySqlCommand(query, connection))
                {
                    using (MySqlDataReader dataReader = cmd.ExecuteReader())
                    {
                        // Lire toutes les lignes
                        while (dataReader.Read())
                        {
                            // Recherche du Pigiste et du Magazine
                            Pigiste lePigiste = SearchPigiste(Convert.ToInt16(dataReader["NumPigiste"]));
                            Magazine leMagazine = SearchMagazine(Convert.ToInt16(dataReader["NumMagazine"]));

                            // Vérification si les objets sont bien trouvés
                            if (lePigiste == null || leMagazine == null)
                            {
                                Console.WriteLine("Erreur : Pigiste ou Magazine introuvable !");
                                continue; // Passe au contrat suivant sans créer un objet null
                            }

                            // Création du contrat seulement si les données sont valides
                            Contrat leContrat = new Contrat(
                                Convert.ToInt16(dataReader["NumCollaboration"]),
                                Convert.ToString(dataReader["LettreAccordCollaboration"]),
                                Convert.ToDouble(dataReader["MontantCollaboration"]),
                                Convert.ToDouble(dataReader["MontantNCollaboration"]),
                                Convert.ToBoolean(dataReader["AgessaCollaboration"]),
                                Convert.ToBoolean(dataReader["FactureCollaboration"]),
                                Convert.ToInt16(dataReader["EtatCollaboration"]),
                                lePigiste,
                                leMagazine
                            );

                            dbContrat.Add(leContrat);
                        }
                    }
                }

                // Fermer la connexion après la lecture
                bdd.CloseConnection();
            }

            // Retourner la liste des contrats
            return dbContrat;
        }



        public static Pigiste SearchPigiste(int numP)
        {
            // Select statement
            string query = "SELECT * FROM pigistes WHERE NumPigiste = " + numP;

            // Ouverture connexion
            if (bdd.OpenConnection() == true)
            {
                using (MySqlCommand cmdS = new MySqlCommand(query, connection))
                using (MySqlDataReader dataReaderS = cmdS.ExecuteReader())
                {
                    // Vérifier s'il y a des résultats avant de lire
                    if (dataReaderS.Read())
                    {
                        Pigiste lePigiste = new Pigiste(
                            Convert.ToInt32(dataReaderS["NumPigiste"]),
                            Convert.ToString(dataReaderS["NomPigiste"]),
                            Convert.ToString(dataReaderS["PrenomPigiste"]),
                            Convert.ToString(dataReaderS["AdressePigiste"]),
                            Convert.ToString(dataReaderS["CPPigiste"]),
                            Convert.ToString(dataReaderS["VillePigiste"]),
                            Convert.ToString(dataReaderS["MailPigiste"]),
                            Convert.ToString(dataReaderS["NumSecuPigiste"]),
                            Convert.ToString(dataReaderS["ContratCadrePigiste"])
                        );

                        bdd.CloseConnection(); // Fermer connexion après lecture
                        return lePigiste;
                    }
                }

                // Fermer la connexion proprement si aucun résultat trouvé
                bdd.CloseConnection();
            }

            // Aucun résultat trouvé
            return null;
        }


        public static Magazine SearchMagazine(int numM)
        {
            // Select statement
            string query = "SELECT * FROM magazines WHERE NumMagazine = " + numM;

            // Ouverture connexion
            if (bdd.OpenConnection() == true)
            {
                using (MySqlCommand cmdS = new MySqlCommand(query, connection))
                using (MySqlDataReader dataReaderS = cmdS.ExecuteReader())
                {
                    // Vérifier s'il y a des résultats avant de lire
                    if (dataReaderS.Read())
                    {
                        Magazine leMagazine = new Magazine(
                            Convert.ToInt16(dataReaderS["NumMagazine"]),
                            Convert.ToDateTime(dataReaderS["DateBouclageMagazine"]),
                            Convert.ToDateTime(dataReaderS["DateSortieMagazine"]),
                            Convert.ToDateTime(dataReaderS["DatePaiementMagazine"]),
                            Convert.ToInt16(dataReaderS["BudgetMagazine"])
                        );

                        bdd.CloseConnection(); // Fermer connexion après lecture
                        return leMagazine;
                    }
                }

                // Fermer la connexion proprement si aucun résultat trouvé
                bdd.CloseConnection();
            }

            // Aucun résultat trouvé
            return null;
        }


    }
}