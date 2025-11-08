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
    public partial class PromotionChigorinB : Window
    {
        string piece = "";
        bool selected = false;
        ChessBoard creatingFormPromotionChinagonB;

        public PromotionChigorinB()
        {
            InitializeComponent();
        }

        public ChessBoard setCreatingFormPromotionChigorinB
        {
            get { return setCreatingFormPromotionChigorinB; }
            set { creatingFormPromotionChinagonB = value; }
        }
        private void Bishop_Click(object sender, RoutedEventArgs e)
        {
            piece = "Knight";
            creatingFormPromotionChinagonB.RecievePromotion(piece);
            this.Close();
        }

        private void Rook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Rook";
            creatingFormPromotionChinagonB.RecievePromotion(piece);
            this.Close();
        }

        private void Queen_Click(object sender, RoutedEventArgs e)
        {
            piece = "Queen";
            creatingFormPromotionChinagonB.RecievePromotion(piece);
            this.Close();
        }
    }
}
