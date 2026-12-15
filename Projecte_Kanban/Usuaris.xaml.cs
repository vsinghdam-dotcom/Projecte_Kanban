using System;
using System.Collections.Generic;
using System.Windows;

namespace Projecte_Kanban
{
    public partial class Usuaris : Window
    {
        private List<Responsable> responsables;

        public Usuaris(List<Responsable> llistaActual)
        {
            InitializeComponent();
            responsables = llistaActual;
            ActualitzarLlista();
            TxtNom.Focus();
        }

        private void ActualitzarLlista()
        {
            LlistaBox.ItemsSource = null;
            LlistaBox.ItemsSource = responsables;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            string nom = TxtNom.Text.Trim();
            string gmail = TxtGmail.Text.Trim();

            if (string.IsNullOrEmpty(nom) || string.IsNullOrEmpty(gmail))
            {
                MessageBox.Show("Si us plau, omple el nom i el Gmail.", "Camps buits", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (!gmail.Contains("@"))
            {
                MessageBox.Show("Introdueix un correu electrònic vàlid.", "Gmail invàlid", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            responsables.Add(new Responsable { Nom = nom, Gmail = gmail });
            ActualitzarLlista();

            // Netegem els camps per si en vols afegir un altre seguit
            TxtNom.Clear();
            TxtGmail.Clear();
            TxtNom.Focus();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (LlistaBox.SelectedItem is Responsable seleccionat)
            {
                responsables.Remove(seleccionat);
                ActualitzarLlista();
            }
            else
            {
                MessageBox.Show("Selecciona primer una persona de la llista per esborrar-la.", "Cap selecció", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}