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
    public partial class PieceInformation : Window
    {
        public PieceInformation()
        {
            InitializeComponent();
            CC.Content = new PawnUC();
        }

        private void Piece_Click(object sender, RoutedEventArgs e)
        {
            string senderName = (sender as Button).Name;
            switch (senderName)
            {
                case "Pawn":
                    CC.Content = new PawnUC();
                    break;
                case "Knight":
                    CC.Content = new KnightUC();
                    break;
                case "Bishop":
                    CC.Content = new BishopUC();
                    break;
                case "Rook":
                    CC.Content = new RookUC();
                    break;
                case "Queen":
                    CC.Content = new QueenUC();
                    break;
                case "King":
                    CC.Content = new KingUC();
                    break;
                default:
                    break;
            }
        }

        private void MainMenu_Click(object sender, RoutedEventArgs e)
        {
            MainWindow mw = new MainWindow();
            mw.Show();
            this.Close();
        }
    }
}
