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
    public partial class BlackWinsVariants : Window
    {
        Window creatingFormBlackWins;
        public BlackWinsVariants()
        {
            InitializeComponent();
        }

        public Window setCreatingFormBlackWins
        {
            get { return setCreatingFormBlackWins; }
            set { creatingFormBlackWins = value; }
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            VariantsMenu vm = new VariantsMenu();
            if (creatingFormBlackWins != null)
            {
                vm.Show();
                creatingFormBlackWins.Close();
                this.Close();
            }
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            creatingFormBlackWins.Close();
            this.Close();
        }
    }
}
