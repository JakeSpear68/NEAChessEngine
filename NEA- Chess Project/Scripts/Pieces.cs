using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO.Packaging;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.TextFormatting;
using System.Windows.Shapes;


namespace NEA__Chess_Project.Scripts
{
    public abstract class Pieces
    {
        public Colour side;
        protected string type;
        protected string inputtedID;
        protected string ID;
        protected Pieces[] pieceList = new Pieces[64];
        protected int position;
        protected List<int> legalMoves = new List<int>();
        protected Colour turnColour;
        protected Colour startColour;
        protected int moveCount = 0;
        protected int passantSquare = 0;
        protected bool inCheck;
        protected bool stopCastle;
        protected string enPassant;

        // Image of a chess piece
        public Image image { get; private set; } = new Image();

        public Pieces(Colour Incolour, string Intype, string IninputtedID, string fullPath)
        {
            // Set up properties
            side = Incolour;
            type = Intype;
            inputtedID = IninputtedID;
            ID = Convert.ToString(Incolour) + Convert.ToString(Intype) + IninputtedID;
            if (fullPath.Length > 1)
            {
                image = new Image
                {
                    MaxWidth = 80,
                    MaxHeight = 80,
                };

                // Initialises the image
                BitmapImage bitmap = new BitmapImage();
                bitmap.BeginInit();
                bitmap.UriSource = new Uri(fullPath + @"\Images\Chess_Pieces\" + Incolour + "_" + Intype + ".png");
  
                bitmap.EndInit();
                image.Source = bitmap;

                image.Name = ID;
            }
        }
        public abstract void Moves();  

        public abstract int GetValue();

        public void MovesInCheck(int num)
        {
            legalMoves.Add(num);
        }

        public void GetPieces(Pieces[] pieces)
        {
            pieceList = pieces;
        }

        public void GetPosition(int num)
        {
            position = num;
        }

        public void IncreaseMoveCount()
        {
            moveCount += 1;
        }
        public int GetMoveCount()
        {
            return moveCount;
        }

        public void ClearMoves()
        {
            legalMoves.Clear();
        }

        public List<int> ReturnLegalMoves()
        {
            return legalMoves;
        }

        public void GetPieceColour(Colour turnCol, Colour startCol)
        {
            turnColour = turnCol;
            startColour = startCol;
        }

        public void GetChecks(bool check)
        {
            stopCastle = check;
        }

        public void GetEnPassant(string passant)
        {
            enPassant = passant;
        }

        public void GetEnPassantSquare(int num)
        {
            passantSquare = num;
        }

        public List<int> GetLegalMoves()
        {
            return legalMoves;
        }

        public bool InCheck()
        {
            return inCheck;
        }

        public void CalculateChecks()
        {
            for (int i = 0; i < legalMoves.Count; i++)
            {
                if (pieceList[legalMoves[i]] is King && pieceList[legalMoves[i]].side != turnColour)
                {
                    inCheck = true;
                }
            }
        }
    }
}
