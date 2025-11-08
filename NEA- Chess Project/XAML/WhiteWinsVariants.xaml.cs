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

namespace NEA__Chess_Project.XAML
{
    public partial class WhiteWinsVariants : Window
    {
        Window creatingFormWhiteWins;
        public WhiteWinsVariants()
        {
            InitializeComponent();
        }

        public Window setCreatingFormWhiteWins
        {
            get { return setCreatingFormWhiteWins; }
            set { creatingFormWhiteWins = value; }
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            VariantsMenu vm = new VariantsMenu();
            if (creatingFormWhiteWins != null)
            {
                vm.Show();
                creatingFormWhiteWins.Close();
                this.Close();
            }
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            creatingFormWhiteWins.Close();
            this.Close();
        }
    }
}
