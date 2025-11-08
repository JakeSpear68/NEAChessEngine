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
    public partial class PromotionKnook : Window
    {
        string piece = "";
        ChessBoard creatingFormPromotionKnook;
        public PromotionKnook()
        {
            InitializeComponent();
        }

        public ChessBoard setCreatingFormPromotionKnook
        {
            get { return setCreatingFormPromotionKnook; }
            set { creatingFormPromotionKnook = value; }
        }

        private void Knook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Knook";
            creatingFormPromotionKnook.RecievePromotion(piece);
            this.Close();
        }

        private void Bishop_Click(object sender, RoutedEventArgs e)
        {
            piece = "Bishop";
            creatingFormPromotionKnook.RecievePromotion(piece);
            this.Close();
        }

        private void Rook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Rook";
            creatingFormPromotionKnook.RecievePromotion(piece);
            this.Close();
        }

        private void Queen_Click(object sender, RoutedEventArgs e)
        {
            piece = "Queen";
            creatingFormPromotionKnook.RecievePromotion(piece);
            this.Close();
        }

        public string GetPiece()
        {
            return piece;
        }
    }
}
