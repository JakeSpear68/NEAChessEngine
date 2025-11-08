using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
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
using NEA__Chess_Project.Scripts;

namespace NEA__Chess_Project
{
    public partial class GameModeMenu : Window
    {
        private GameMode gameMode;
        public GameModeMenu()
        {
            InitializeComponent();
        }

        private void TwoPlayer_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.TwoPlayer;
            SideMenu smp = new SideMenu(gameMode);
            smp.setCreatingFormMenu = this;
            smp.Show();
        }

        private void LevelOne_Click(object sender, RoutedEventArgs e)
        { 
            gameMode = GameMode.LevelOne;
            SideMenu smo = new SideMenu(gameMode);
            smo.setCreatingFormMenu = this;
            smo.Show();
        }

        private void LevelTwo_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.LevelTwo;
            SideMenu smt = new SideMenu(gameMode);
            smt.setCreatingFormMenu = this;
            smt.Show();
        }

        private void LevelThree_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.LevelThree;
            SideMenu smth = new SideMenu(gameMode);
            smth.setCreatingFormMenu= this;
            smth.Show();
        }

        private void LevelFour_Click(object sender, RoutedEventArgs e)
        {
            gameMode = GameMode.LevelFour;
            SideMenu smf = new SideMenu(gameMode);
            smf.setCreatingFormMenu = this;
            smf.Show();
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Close();
        }
    }
}
