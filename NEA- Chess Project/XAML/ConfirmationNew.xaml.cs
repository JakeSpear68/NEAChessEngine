using NEA__Chess_Project;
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
    public partial class ConfirmationNew : Window
    {
        Window creatingFormNew;
        public ConfirmationNew()
        {
            InitializeComponent();
        }
        public Window setCreatingFormNew
        {
            get { return setCreatingFormNew; }
            set { creatingFormNew = value; }
        }
        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            GameModeMenu gm = new GameModeMenu();
            if (creatingFormNew != null)
            {
                gm.Show();
                creatingFormNew.Close();
                this.Close();
            }
        }
        private void No_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }

    }
}
