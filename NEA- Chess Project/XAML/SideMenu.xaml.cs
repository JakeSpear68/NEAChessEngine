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
using NEA__Chess_Project.Scripts;

namespace NEA__Chess_Project
{
    public partial class SideMenu : Window
    {
        private Colour colour;
        private GameMode gameMode;
        Window creatingFormMenu;
        public SideMenu(GameMode InGameMode)
        {
            InitializeComponent();
            gameMode = InGameMode;
        }
        public Window setCreatingFormMenu
        {
            get { return setCreatingFormMenu; }
            set { creatingFormMenu = value; }
        }
        private void White_Click(object sender, RoutedEventArgs e)
        {
            colour = Colour.White;
            GameState.StartGame(colour, gameMode, true);
            if (creatingFormMenu != null)
            {
                creatingFormMenu.Close();
                this.Close();
            }
        }

        private void Black_Click(object sender, RoutedEventArgs e)
        {
            colour = Colour.Black;
            GameState.StartGame(colour, gameMode, true);
            
            if (creatingFormMenu != null)
            {
                creatingFormMenu.Close();
                this.Close();
            }
        }

        private void Random_Click(object sender, RoutedEventArgs e)
        {
            Random rnd = new Random();
            int num = rnd.Next(0, 2);
            if (num == 0) colour = Colour.White;
            else colour = Colour.Black;
            GameState.StartGame(colour, gameMode, true);
            if (creatingFormMenu != null)
            {
                creatingFormMenu.Close();
                this.Close();
            }
        }
    }
}
