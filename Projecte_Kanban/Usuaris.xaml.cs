using System;
using System.Collections.Generic;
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
using System.Windows.Shapes;

namespace Projecte_Kanban
{
    /// <summary>
    /// Interaction logic for Usuaris.xaml
    /// </summary>
    public partial class Usuaris : Window
    {
        public Responsable NouResponsable { get; private set; }

        public Usuaris()
        {
            InitializeComponent();
            TxtNom.Focus(); // Automatically puts the cursor in the Name box
        }

        private void BtnSave_Click(object sender, RoutedEventArgs e)
        {
            string nom = TxtNom.Text.Trim();
            string gmail = TxtGmail.Text.Trim();

            // Basic validation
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

            // Create the object and close with DialogResult = true
            NouResponsable = new Responsable { Nom = nom, Gmail = gmail };
            this.DialogResult = true;
            this.Close();
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}