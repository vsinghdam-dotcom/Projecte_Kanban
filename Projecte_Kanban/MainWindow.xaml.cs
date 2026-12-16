using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Projecte_Kanban
{
    public partial class MainWindow : Window
    {
        public List<Responsable> LlistaResponsables = new List<Responsable>();
        public List<Tasca> LlistaTasques = new List<Tasca>();

        public MainWindow()
        {
            InitializeComponent();
        }

        private void AgregarStatus_Click(object sender, RoutedEventArgs e)
        {
        }

        private void Responsable_Click(object sender, RoutedEventArgs e)
        {
            Usuaris finestra = new Usuaris(LlistaResponsables);
            finestra.Owner = this;
            finestra.ShowDialog();
        }

        private void Tasques_Click(object sender, RoutedEventArgs e)
        {
            if (LlistaResponsables.Count == 0)
            {
                MessageBox.Show("Afegeix primer un responsable al botó 👤.");
                return;
            }

            NovaTascaWindow finestra = new NovaTascaWindow(LlistaTasques, LlistaResponsables);
            finestra.Owner = this;
            finestra.ShowDialog();

            // Actualitzem les targetes a To Do amb les tasques de la llista
            ToDoPanel.Children.Clear();
            foreach (Tasca t in LlistaTasques)
            {
                Border targeta = new Border
                {
                    Background = t.ColorFons,
                    BorderBrush = Brushes.Gray,
                    BorderThickness = new Thickness(1),
                    Margin = new Thickness(0, 0, 0, 8),
                    Padding = new Thickness(8),
                    Child = new TextBlock
                    {
                        Text = $"{t.Titol} [{t.Prioritat}]\n{t.Descripcio}\n👤 {t.Responsable.Nom}",
                        TextWrapping = TextWrapping.Wrap
                    }
                };
                ToDoPanel.Children.Add(targeta);
            }
        }
    }

    public class Responsable
    {
        public string Nom { get; set; }
        public string Gmail { get; set; }

        public override string ToString() => $"{Nom} ({Gmail})";
    }

    public class Tasca
    {
        public string Titol { get; set; }
        public string Descripcio { get; set; }
        public Responsable Responsable { get; set; }
        public string Prioritat { get; set; }
        public Brush ColorFons { get; set; }

        public override string ToString() => $"{Titol} ({Responsable.Nom})";
    }
}