using NEA__Chess_Project.Scripts;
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

namespace NEA__Chess_Project
{
    public partial class VariantsMenu : Window
    {
        private GameMode gameMode;

        public VariantsMenu()
        {
            InitializeComponent();
        }

        private void KnookChess_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.KnookChess;
            SideMenu smp = new SideMenu(gameMode);
            smp.setCreatingFormMenu = this;
            smp.Show();
        }

        private void KnookChessBot_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.KnookBot;
            SideMenu smp = new SideMenu(gameMode);
            smp.setCreatingFormMenu = this;
            smp.Show();
        }

        private void Cannon_Click(object sender, RoutedEventArgs e)
        {
            GameState.StartGame(Colour.Black, GameMode.Cannon, true);
            this.Close();
        }
        private void CannonBot_Click(object sender, RoutedEventArgs e)
        {
            GameState.StartGame(Colour.Black, GameMode.CannonBot, true);
            this.Close();
        }
        private void Chigorin_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.Chigorin;
            SideMenu smp = new SideMenu(gameMode);
            smp.setCreatingFormMenu = this;
            smp.Show();
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Close();
        }
    }
}
