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
    public partial class PromotionChigorinW : Window
    {
        string piece = "";
        bool selected = false;
        ChessBoard creatingFormPromotionChinagonW;

        public PromotionChigorinW()
        {
            InitializeComponent();
        }

        public ChessBoard setCreatingFormPromotionChigorinW
        {
            get { return setCreatingFormPromotionChigorinW; }
            set { creatingFormPromotionChinagonW = value; }
        }
        private void Knight_Click(object sender, RoutedEventArgs e)
        {
            piece = "Knight";
            creatingFormPromotionChinagonW.RecievePromotion(piece);
            this.Close();
        }

        private void Rook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Rook";
            creatingFormPromotionChinagonW.RecievePromotion(piece);
            this.Close();
        }

        private void Knook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Knook";
            creatingFormPromotionChinagonW.RecievePromotion(piece);
            this.Close();
        }
    }
}
