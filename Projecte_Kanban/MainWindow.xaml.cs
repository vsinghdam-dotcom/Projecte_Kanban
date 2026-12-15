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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Projecte_Kanban
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        public List<Responsable> LlistaResponsables { get; set; } = new List<Responsable>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AgregarStatus_Click(object sender, RoutedEventArgs e)
        {

        }

        private void Responsable_Click(object sender, RoutedEventArgs e)
        {
            Usuaris finestraLateral = new Usuaris();
            finestraLateral.Owner = this;

            finestraLateral.WindowStartupLocation = WindowStartupLocation.Manual;
            finestraLateral.Left = this.Left + this.Width - 10;
            finestraLateral.Top = this.Top + 60;

            if (finestraLateral.Left + finestraLateral.Width > SystemParameters.WorkArea.Width)
            {
                finestraLateral.Left = this.Left + this.Width - finestraLateral.Width - 70;
            }

            if (finestraLateral.ShowDialog() == true)
            {
                LlistaResponsables.Add(finestraLateral.NouResponsable);
                MessageBox.Show($"S'ha afegit a {finestraLateral.NouResponsable.Nom}!", "Correcte", MessageBoxButton.OK, MessageBoxImage.Information);
            }
        }

        private void Tasques_Click(object sender, RoutedEventArgs e)
        {

        }
    }
    public class Responsable
    {
        public string Nom { get; set; }
        public string Gmail { get; set; }

        public override string ToString()
        {
            return $"{Nom} ({Gmail})";
        }
    }
}