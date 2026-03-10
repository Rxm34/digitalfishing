using System;
using System.Collections.Generic;
using System.Data.SqlTypes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using Org.BouncyCastle.Tls.Crypto.Impl.BC;

namespace DigitalFishing
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        // Crée une liste de Magazine, de Pigiste et de Contrat. readonly car elles ne sont jamais réassignées après leur création.
        private readonly List<Magazine> listMagazine = new List<Magazine>();
        private readonly List<Pigiste> listPigiste = new List<Pigiste>();
        private readonly List<Contrat> listContrat = new List<Contrat>();


        public MainWindow()
        {
            bdd.Initialize();
            InitializeComponent();
            //Lie les Datagrids avec les collections associées
            listPigiste = bdd.SelectPigiste();
            listMagazine = bdd.SelectMagazine();
            listContrat = bdd.SelectContrat();

            DtgMagazine.ItemsSource = listMagazine;
            DtgPigiste.ItemsSource = listPigiste;
            DtgContrat.ItemsSource = listContrat;

            // Lie les 2 comboboxs de l'onglet contrat et les 2 comboboxs de filtres avec les collections
            CboPigiste.ItemsSource = listPigiste;
            CboMagazine.ItemsSource = listMagazine;
            CboFiltreMagazine.ItemsSource = listMagazine;
            CboFiltrePigiste.ItemsSource = listPigiste;

            //Selection de la première ligne dans les 3 datagrids
            DtgContrat.SelectedIndex = 0;
            DtgMagazine.SelectedIndex = 0;
            DtgPigiste.SelectedIndex = 0;
        }


        private void DtgPigiste_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Remplissage des Textboxs avec les données de l'objet Magazine si un selectedMagazine est sélectionné dans le Datagrid DtgMagazine
            if (DtgPigiste.SelectedItem is Pigiste selectedPigiste)
            {
                TxtNumPigiste.Text = Convert.ToString(selectedPigiste.Num);
                TxtNomPigiste.Text = Convert.ToString(selectedPigiste.Nom);
                TxtPrenomPigiste.Text = Convert.ToString(selectedPigiste.Prenom);
                TxtAdressePigiste.Text = Convert.ToString(selectedPigiste.Adresse);
                TxtCPPigiste.Text = Convert.ToString(selectedPigiste.Cp);
                TxtVillePigiste.Text = Convert.ToString(selectedPigiste.Ville);
                TxtMailPigiste.Text = Convert.ToString(selectedPigiste.Mail);
                TxtNumSecuPigiste.Text = Convert.ToString(selectedPigiste.NumSecu);
                TxtContratCadrePigiste.Text = Convert.ToString(selectedPigiste.ContratCadre);


            }
        }

        private void DtgMagazine_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            //Remplissage des Textboxs avec les données de l'objet Magazine si un selectedMagazine est sélectionné dans le Datagrid DtgMagazine
            if (DtgMagazine.SelectedItem is Magazine selectedMagazine)
            {
                TxtNumMagazine.Text = Convert.ToString(selectedMagazine.Num);
                DtpBouclageMagazine.SelectedDate = selectedMagazine.DateBouclage;
                DtpParutionMagazine.SelectedDate = selectedMagazine.DateParution;
                DtpPaiementMagazine.SelectedDate = selectedMagazine.DatePaiement;
                TxtBudgetMagazine.Text = Convert.ToString(selectedMagazine.Budget);
            }
        }


        private void DtgContrat_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (DtgContrat.SelectedItem is Contrat selectedContrat)
            {
                TxtNumContrat.Text = Convert.ToString(selectedContrat.Num);
                TxtLettreAccordContrat.Text = Convert.ToString(selectedContrat.LettreAccord);
                TxtMontantBrutContrat.Text = Convert.ToString(selectedContrat.MontantBrut);
                TxtMontantNetContrat.Text = Convert.ToString(selectedContrat.MontantNet);
                CboEtatContrat.SelectedIndex = selectedContrat.Etat;
                CboPigiste.SelectedItem = selectedContrat.LePigiste;
                CboMagazine.SelectedItem = selectedContrat.LeMagazine;
                ChkFacture.IsChecked = selectedContrat.Facture;
                ChkAgessa.IsChecked = selectedContrat.DeclarationAgessa;
            }
        }

        private void BtnAjouterMagazine_Click(object sender, RoutedEventArgs e)
        {
            // Vérifie que toutes les dates sont sélectionnées avant de créer le magazine
            if (DtpBouclageMagazine.SelectedDate.HasValue &&
                DtpPaiementMagazine.SelectedDate.HasValue &&
                DtpParutionMagazine.SelectedDate.HasValue)
            {
                Magazine tmpMag = new Magazine(
                    Convert.ToInt16(TxtNumMagazine.Text),
                    DtpBouclageMagazine.SelectedDate.Value,
                    DtpPaiementMagazine.SelectedDate.Value,
                    DtpParutionMagazine.SelectedDate.Value,
                    Convert.ToInt16(TxtBudgetMagazine.Text)
                );

                listMagazine.Add(tmpMag);
                DtgMagazine.Items.Refresh();
                bdd.InsertMagazine(Convert.ToInt16(TxtNumMagazine.Text), Convert.ToString(DtpBouclageMagazine.SelectedDate.Value), Convert.ToString(DtpPaiementMagazine.SelectedDate.Value), Convert.ToString(DtpParutionMagazine.SelectedDate.Value), Convert.ToDouble(TxtBudgetMagazine.Text));

            }
            else
            {
                // Affiche un message pour demander de remplir toutes les dates
                MessageBox.Show("Veuillez sélectionner toutes les dates requises avant d'ajouter un magazine.", "Date manquante", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnModifierMagazine_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Magazine selectedMagazine = (Magazine)DtgMagazine.SelectedItem;

            if (selectedMagazine != null)
            {
                // Met à jour les propriétés du magazine sélectionné. On utilise l'opérateur ?? pour conserver la date actuelle de selectedMagazine si SelectedDate est null. Cela garantit que, si aucune date n'est sélectionnée, les valeurs existantes ne seront pas modifiées.
                selectedMagazine.DateParution = DtpParutionMagazine.SelectedDate ?? selectedMagazine.DateParution;
                selectedMagazine.DatePaiement = DtpPaiementMagazine.SelectedDate ?? selectedMagazine.DatePaiement;
                selectedMagazine.DateBouclage = DtpBouclageMagazine.SelectedDate ?? selectedMagazine.DateBouclage;

                // Mise à jour du budget avec conversion en int
                selectedMagazine.Budget = Convert.ToInt32(TxtBudgetMagazine.Text);

                // Rafraîchit le DataGrid pour afficher les modifications
                DtgMagazine.Items.Refresh();
                bdd.UpdateMagazine(Convert.ToInt16(TxtNumMagazine.Text), Convert.ToString(DtpBouclageMagazine.SelectedDate.Value), Convert.ToString(DtpPaiementMagazine.SelectedDate.Value), Convert.ToString(DtpParutionMagazine.SelectedDate.Value), Convert.ToDouble(TxtBudgetMagazine.Text));
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un magazine à modifier.", "Modification impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSupprimerMagazine_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Magazine selectedMagazine = (Magazine)DtgMagazine.SelectedItem;

            if (selectedMagazine != null)
            {
                // Supprime le magazine sélectionné de la liste
                listMagazine.Remove(selectedMagazine);

                // Rafraîchit le DataGrid pour afficher les modifications
                DtgMagazine.Items.Refresh();
                bdd.DeleteMagazine(Convert.ToInt16(TxtNumMagazine.Text));
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un magazine à supprimer.", "Suppression impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnAjouterPigiste_Click(object sender, RoutedEventArgs e)
        {
            Pigiste tmpPig = new Pigiste(
                Convert.ToInt16(TxtNumPigiste.Text),
                TxtNomPigiste.Text,
                TxtPrenomPigiste.Text,
                TxtAdressePigiste.Text,
                TxtCPPigiste.Text,
                TxtVillePigiste.Text,
                TxtMailPigiste.Text,
                TxtNumSecuPigiste.Text,
                TxtContratCadrePigiste.Text
            );

            listPigiste.Add(tmpPig);
            DtgPigiste.Items.Refresh();
            bdd.InsertPigiste(Convert.ToInt16(TxtNumPigiste.Text), TxtNomPigiste.Text, TxtPrenomPigiste.Text, TxtAdressePigiste.Text, TxtCPPigiste.Text, TxtVillePigiste.Text, TxtMailPigiste.Text, TxtNumSecuPigiste.Text, TxtContratCadrePigiste.Text);
        }



        private void BtnModifierPigiste_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Pigiste selectedPigiste = (Pigiste)DtgPigiste.SelectedItem;

            if (selectedPigiste != null)
            {
                // Mise à jour du budget avec conversion en string
                selectedPigiste.Nom = TxtNomPigiste.Text;
                selectedPigiste.Prenom = TxtPrenomPigiste.Text;
                selectedPigiste.Adresse = TxtAdressePigiste.Text;
                selectedPigiste.Cp = TxtCPPigiste.Text;
                selectedPigiste.Ville = TxtVillePigiste.Text;
                selectedPigiste.Mail = TxtMailPigiste.Text;
                selectedPigiste.NumSecu = TxtNumSecuPigiste.Text;
                selectedPigiste.ContratCadre = TxtAdressePigiste.Text;


                // Rafraîchit le DataGrid pour afficher les modifications
                DtgPigiste.Items.Refresh();
                bdd.UpdatePigiste(Convert.ToInt16(TxtNumPigiste.Text), TxtNomPigiste.Text, TxtPrenomPigiste.Text, TxtAdressePigiste.Text, TxtCPPigiste.Text, TxtVillePigiste.Text, TxtMailPigiste.Text, TxtNumSecuPigiste.Text, TxtContratCadrePigiste.Text);
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un pigiste à modifier.", "Modification impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSupprimerPigiste_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Pigiste selectedPigiste = (Pigiste)DtgPigiste.SelectedItem;

            if (selectedPigiste != null)
            {
                // Supprime le magazine sélectionné de la liste
                listPigiste.Remove(selectedPigiste);

                // Rafraîchit le DataGrid pour afficher les modifications
                DtgPigiste.Items.Refresh();
                bdd.DeletePigiste(Convert.ToInt16(TxtNumPigiste.Text));
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un pigiste à supprimer.", "Suppression impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }


        private void BtnAjouterContrat_Click(object sender, RoutedEventArgs e)
        {
            bool isAgessaChecked = ChkAgessa.IsChecked.GetValueOrDefault();
            bool isFactureChecked = ChkFacture.IsChecked.GetValueOrDefault();
            Contrat tmpCon = new Contrat(
                Convert.ToInt32(TxtNumContrat.Text),
                TxtLettreAccordContrat.Text,
                Convert.ToDouble(TxtMontantBrutContrat.Text),
                Convert.ToDouble(TxtMontantNetContrat.Text),
                isAgessaChecked,
                isFactureChecked,
                CboEtatContrat.SelectedIndex,
                (Pigiste)CboPigiste.SelectedItem,
                (Magazine)CboMagazine.SelectedItem
            );

            listContrat.Add(tmpCon);
            DtgContrat.Items.Refresh();
            bdd.InsertContrat(TxtLettreAccordContrat.Text, Convert.ToDouble(TxtMontantBrutContrat.Text), Convert.ToDouble(TxtMontantNetContrat.Text), Convert.ToInt16(CboEtatContrat.SelectedIndex), isFactureChecked, isAgessaChecked, (Pigiste)CboPigiste.SelectedItem, (Magazine)CboMagazine.SelectedItem);
        }

        private void BtnModifierContrat_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Contrat selectedContrat = (Contrat)DtgContrat.SelectedItem;

            if (selectedContrat != null)
            {
                // Mise à jour du budget avec conversion en string
                selectedContrat.LettreAccord = TxtLettreAccordContrat.Text;
                selectedContrat.MontantBrut = Convert.ToInt32(TxtMontantBrutContrat.Text);
                selectedContrat.MontantNet = Convert.ToInt32(TxtMontantNetContrat.Text);
                selectedContrat.Etat = CboEtatContrat.SelectedIndex;
                selectedContrat.LePigiste = (Pigiste)CboPigiste.SelectedItem;
                selectedContrat.LeMagazine = (Magazine)CboMagazine.SelectedItem;
                selectedContrat.Facture = ChkFacture.IsChecked.GetValueOrDefault();
                selectedContrat.DeclarationAgessa = ChkAgessa.IsChecked.GetValueOrDefault();

                // Rafraîchit le DataGrid pour afficher les modifications
                DtgPigiste.Items.Refresh();
                bdd.UpdateContrat(Convert.ToInt16(TxtNumContrat.Text), TxtLettreAccordContrat.Text, Convert.ToDouble(TxtMontantBrutContrat.Text), Convert.ToDouble(TxtMontantNetContrat.Text), Convert.ToInt16(CboEtatContrat.SelectedItem), ChkFacture.IsChecked.GetValueOrDefault(), ChkAgessa.IsChecked.GetValueOrDefault(), Convert.ToInt16((Pigiste)CboPigiste.SelectedItem), Convert.ToInt16((Magazine)CboMagazine.SelectedItem));
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un contrat à modifier.", "Modification impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void BtnSupprimerContrat_Click(object sender, RoutedEventArgs e)
        {
            // Récupère le magazine sélectionné dans le DataGrid
            Contrat selectedContrat = (Contrat)DtgContrat.SelectedItem;

            if (selectedContrat != null)
            {
                // Supprime le magazine sélectionné de la liste
                listContrat.Remove(selectedContrat);

                // Rafraîchit le DataGrid pour afficher les modifications
                DtgContrat.Items.Refresh();
                bdd.DeleteContrat(Convert.ToInt16(TxtNumContrat.Text));
            }
            else
            {
                // Affiche un message si aucun magazine n'est sélectionné
                MessageBox.Show("Veuillez sélectionner un contrat à supprimer.", "Suppression impossible", MessageBoxButton.OK, MessageBoxImage.Warning);
            }

        }

        private void TxtMontantBrutContrat_TextChanged(object sender, TextChangedEventArgs e)
        {
            if (TxtMontantBrutContrat.Text.Length > 0)
            {
                TxtMontantNetContrat.Text = Convert.ToInt32(TxtMontantBrutContrat.Text) * 0.8 + "";
            }
            else
            {
                MessageBox.Show("Veuillez remplir le champs montant brut", "Erreur", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        #region Gestion erreurs saisie
        // Méthode pour n'accepter que les chiffres
        private void TxtOnlyNumbers_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !IsTextNumeric(e.Text);
        }

        // Méthode pour n'accepter que les lettres
        private void TxtOnlyLetters_PreviewTextInput(object sender, System.Windows.Input.TextCompositionEventArgs e)
        {
            e.Handled = !IsTextAlphabetic(e.Text);
        }

        // Méthode utilitaire pour vérifier si le texte contient uniquement des chiffres
        private static bool IsTextNumeric(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsDigit(c))
                    return false;
            }
            return true;
        }

        // Méthode utilitaire pour vérifier si le texte contient uniquement des lettres
        private static bool IsTextAlphabetic(string text)
        {
            foreach (char c in text)
            {
                if (!char.IsLetter(c))
                    return false;
            }
            return true;
        }
        #endregion

        private void BtnFiltrer_Click(object sender, RoutedEventArgs e)
        {
            List<Contrat> contratsFiltres = new List<Contrat>();

            foreach (Contrat contrat in listContrat)
            {
                bool filtrePigiste = CboFiltrePigiste.SelectedItem == null || contrat.LePigiste == (Pigiste)CboFiltrePigiste.SelectedItem;
                bool filtreMagazine = CboFiltreMagazine.SelectedItem == null || contrat.LeMagazine == (Magazine)CboFiltreMagazine.SelectedItem;

                if (filtrePigiste == true && filtreMagazine == true)
                {
                    contratsFiltres.Add(contrat);
                }
            }

            DtgContrat.ItemsSource = contratsFiltres;
            bdd.SearchPigiste(Convert.ToInt16(TxtNumPigiste.Text));
            bdd.SearchMagazine(Convert.ToInt16(TxtNumMagazine.Text));
        }

        private void BtnReinitialiser_Click(object sender, RoutedEventArgs e)
        {
            CboFiltrePigiste.SelectedIndex = -1;
            CboFiltreMagazine.SelectedIndex = -1;
            DtgContrat.ItemsSource = listContrat;
        }
    }
}
