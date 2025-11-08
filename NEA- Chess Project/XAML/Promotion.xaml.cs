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
    public partial class Promotion : Window
    {
        string piece = "";
        ChessBoard creatingFormPromotion;
        public Promotion()
        {
            InitializeComponent();
        }

        public ChessBoard setCreatingFormPromotion
        {
            get { return setCreatingFormPromotion; }
            set { creatingFormPromotion = value; }
        }

        private void Knight_Click(object sender, RoutedEventArgs e)
        {
            piece = "Knight";
            creatingFormPromotion.RecievePromotion(piece);
            this.Close();
        }

        private void Bishop_Click(object sender, RoutedEventArgs e)
        {
            piece = "Bishop";
            creatingFormPromotion.RecievePromotion(piece);
            this.Close();
        }

        private void Rook_Click(object sender, RoutedEventArgs e)
        {
            piece = "Rook";
            creatingFormPromotion.RecievePromotion(piece);
            this.Close();
        }

        private void Queen_Click(object sender, RoutedEventArgs e)
        {
            piece = "Queen";
            creatingFormPromotion.RecievePromotion(piece);
            this.Close();
        }

        public string GetPiece()
        {
            return piece;
        }       
    }
}
