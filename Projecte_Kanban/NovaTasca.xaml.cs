using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Projecte_Kanban
{
    public partial class NovaTascaWindow : Window
    {
        private List<Tasca> tasques;

        public NovaTascaWindow(List<Tasca> llistaTasques, List<Responsable> llistaResponsables)
        {
            InitializeComponent();
            tasques = llistaTasques;

            CmbResponsable.ItemsSource = llistaResponsables;
            CmbResponsable.SelectedIndex = 0;

            Refrescar();
        }

        private void Refrescar()
        {
            LlistaTasquesBox.ItemsSource = null;
            LlistaTasquesBox.ItemsSource = tasques;
        }

        private void BtnAdd_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(TxtTitol.Text))
            {
                MessageBox.Show("Posa un nom a la tasca.");
                return;
            }

            string hex = ((ComboBoxItem)CmbColor.SelectedItem).Tag.ToString();

            tasques.Add(new Tasca
            {
                Titol = TxtTitol.Text,
                Descripcio = TxtDescripcio.Text,
                Responsable = (Responsable)CmbResponsable.SelectedItem,
                Prioritat = CmbPrioritat.Text,
                ColorFons = (SolidColorBrush)new BrushConverter().ConvertFromString(hex)
            });

            Refrescar();
            TxtTitol.Clear();
            TxtDescripcio.Clear();
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e)
        {
            if (LlistaTasquesBox.SelectedItem is Tasca t)
            {
                tasques.Remove(t);
                Refrescar();
            }
        }
    }
}