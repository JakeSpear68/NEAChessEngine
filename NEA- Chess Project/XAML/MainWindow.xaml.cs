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
using System.Reflection;

namespace NEA__Chess_Project
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void StartGame_Click(object sender, RoutedEventArgs e)
        {
            GameModeMenu game = new GameModeMenu();
            game.Show();
            this.Close();
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

        private void Variants_Click(object sender, RoutedEventArgs e)
        {
            VariantsMenu variant = new VariantsMenu();
            variant.Show();
            this.Close();
        }

        private void PieceInformation_Click(object sender, RoutedEventArgs e)
        {
            PieceInformation pi = new PieceInformation();
            pi.Show();
            this.Close();
        }
    }
}
