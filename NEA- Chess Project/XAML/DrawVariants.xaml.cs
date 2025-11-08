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
    public partial class DrawVariants : Window
    {
        Window creatingFormDraw;
        public DrawVariants()
        {
            InitializeComponent();
        }

        public Window setCreatingFormDraw
        {
            get { return setCreatingFormDraw; }
            set { creatingFormDraw = value; }
        }

        private void Yes_Click(object sender, RoutedEventArgs e)
        {
            VariantsMenu vm = new VariantsMenu();
            if (creatingFormDraw != null)
            {
                vm.Show();
                creatingFormDraw.Close();
                Close();
            }
        }

        private void No_Click(object sender, RoutedEventArgs e)
        {
            creatingFormDraw.Close();
            Close();
        }
    }
}
