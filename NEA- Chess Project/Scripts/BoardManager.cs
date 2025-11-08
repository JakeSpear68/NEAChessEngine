using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Documents;
using System.Windows.Media.Media3D;
using System.Xml;

namespace NEA__Chess_Project.Scripts
{
    internal class BoardManager
    {
        private Pieces[] PieceList = new Pieces[64];
        public string PathOfProgram = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);

        public void PieceCollection(Colour colour)
        {
            Pieces WhitePawn1 = new Pawn(Colour.White, "Pawn", "1", PathOfProgram);
            Pieces WhitePawn2 = new Pawn(Colour.White, "Pawn", "2", PathOfProgram);
            Pieces WhitePawn3 = new Pawn(Colour.White, "Pawn", "3", PathOfProgram);
            Pieces WhitePawn4 = new Pawn(Colour.White, "Pawn", "4", PathOfProgram);
            Pieces WhitePawn5 = new Pawn(Colour.White, "Pawn", "5", PathOfProgram);
            Pieces WhitePawn6 = new Pawn(Colour.White, "Pawn", "6", PathOfProgram);
            Pieces WhitePawn7 = new Pawn(Colour.White, "Pawn", "7", PathOfProgram);
            Pieces WhitePawn8 = new Pawn(Colour.White, "Pawn", "8", PathOfProgram);

            Pieces WhiteKnight1 = new Knight(Colour.White, "Knight", "1", PathOfProgram);
            Pieces WhiteKnight2 = new Knight(Colour.White, "Knight", "2", PathOfProgram);

            Pieces WhiteBishop1 = new Bishop(Colour.White, "Bishop", "1", PathOfProgram);
            Pieces WhiteBishop2 = new Bishop(Colour.White, "Bishop", "2", PathOfProgram);

            Pieces WhiteRook1 = new Rook(Colour.White, "Rook", "1", PathOfProgram);
            Pieces WhiteRook2 = new Rook(Colour.White, "Rook", "2", PathOfProgram);

            Pieces WhiteQueen1 = new Queen(Colour.White, "Queen", "1", PathOfProgram);

            Pieces WhiteKing = new King(Colour.White, "King", "1", PathOfProgram);

            Pieces BlackPawn1 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn2 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn3 = new Pawn(Colour.Black, "Pawn", "3", PathOfProgram);
            Pieces BlackPawn4 = new Pawn(Colour.Black, "Pawn", "4", PathOfProgram);
            Pieces BlackPawn5 = new Pawn(Colour.Black, "Pawn", "5", PathOfProgram);
            Pieces BlackPawn6 = new Pawn(Colour.Black, "Pawn", "6", PathOfProgram);
            Pieces BlackPawn7 = new Pawn(Colour.Black, "Pawn", "7", PathOfProgram);
            Pieces BlackPawn8 = new Pawn(Colour.Black, "Pawn", "8", PathOfProgram);

            Pieces BlackKnight1 = new Knight(Colour.Black, "Knight", "1", PathOfProgram);
            Pieces BlackKnight2 = new Knight(Colour.Black, "Knight", "2", PathOfProgram);

            Pieces BlackBishop1 = new Bishop(Colour.Black, "Bishop", "1", PathOfProgram);
            Pieces BlackBishop2 = new Bishop(Colour.Black, "Bishop", "2", PathOfProgram);

            Pieces BlackRook1 = new Rook(Colour.Black, "Rook", "1", PathOfProgram);
            Pieces BlackRook2 = new Rook(Colour.Black, "Rook", "2", PathOfProgram);

            Pieces BlackQueen1 = new Queen(Colour.Black, "Queen", "1", PathOfProgram);

            Pieces BlackKing = new King(Colour.Black, "King", "1", PathOfProgram);

            if (colour == Colour.White)
            {
                PieceList[48] = WhitePawn1;
                PieceList[49] = WhitePawn2;
                PieceList[50] = WhitePawn3;
                PieceList[51] = WhitePawn4;
                PieceList[52] = WhitePawn5;
                PieceList[53] = WhitePawn6;
                PieceList[54] = WhitePawn7;
                PieceList[55] = WhitePawn8;
                PieceList[57] = WhiteKnight1;
                PieceList[62] = WhiteKnight2;
                PieceList[58] = WhiteBishop1;
                PieceList[61] = WhiteBishop2;
                PieceList[56] = WhiteRook1;
                PieceList[63] = WhiteRook2;
                PieceList[59] = WhiteQueen1;
                PieceList[60] = WhiteKing;
                PieceList[8] = BlackPawn1;
                PieceList[9] = BlackPawn2;
                PieceList[10] = BlackPawn3;
                PieceList[11] = BlackPawn4;
                PieceList[12] = BlackPawn5;
                PieceList[13] = BlackPawn6;
                PieceList[14] = BlackPawn7;
                PieceList[15] = BlackPawn8;
                PieceList[1] = BlackKnight1;
                PieceList[6] = BlackKnight2;
                PieceList[2] = BlackBishop1;
                PieceList[5] = BlackBishop2;
                PieceList[0] = BlackRook1;
                PieceList[7] = BlackRook2;
                PieceList[3] = BlackQueen1;
                PieceList[4] = BlackKing;
            }
            else
            {
                PieceList[8] = WhitePawn1;
                PieceList[9] = WhitePawn2;
                PieceList[10] = WhitePawn3;
                PieceList[11] = WhitePawn4;
                PieceList[12] = WhitePawn5;
                PieceList[13] = WhitePawn6;
                PieceList[14] = WhitePawn7;
                PieceList[15] = WhitePawn8;
                PieceList[1] = WhiteKnight1;
                PieceList[6] = WhiteKnight2;
                PieceList[2] = WhiteBishop1;
                PieceList[5] = WhiteBishop2;
                PieceList[0] = WhiteRook1;
                PieceList[7] = WhiteRook2;
                PieceList[4] = WhiteQueen1;
                PieceList[3] = WhiteKing;
                PieceList[48] = BlackPawn1;
                PieceList[49] = BlackPawn2;
                PieceList[50] = BlackPawn3;
                PieceList[51] = BlackPawn4;
                PieceList[52] = BlackPawn5;
                PieceList[53] = BlackPawn6;
                PieceList[54] = BlackPawn7;
                PieceList[55] = BlackPawn8;
                PieceList[57] = BlackKnight1;
                PieceList[62] = BlackKnight2;
                PieceList[58] = BlackBishop1;
                PieceList[61] = BlackBishop2;
                PieceList[56] = BlackRook1;
                PieceList[63] = BlackRook2;
                PieceList[60] = BlackQueen1;
                PieceList[59] = BlackKing;
            }

        }

        public void KnookChessPieceCollection(Colour colour)
        {
            Pieces WhitePawn1 = new Pawn(Colour.White, "Pawn", "1", PathOfProgram);
            Pieces WhitePawn2 = new Pawn(Colour.White, "Pawn", "2", PathOfProgram);
            Pieces WhitePawn3 = new Pawn(Colour.White, "Pawn", "3", PathOfProgram);
            Pieces WhitePawn4 = new Pawn(Colour.White, "Pawn", "4", PathOfProgram);
            Pieces WhitePawn5 = new Pawn(Colour.White, "Pawn", "5", PathOfProgram);
            Pieces WhitePawn6 = new Pawn(Colour.White, "Pawn", "6", PathOfProgram);
            Pieces WhitePawn7 = new Pawn(Colour.White, "Pawn", "7", PathOfProgram);
            Pieces WhitePawn8 = new Pawn(Colour.White, "Pawn", "8", PathOfProgram);

            Pieces WhiteKnook1 = new Knook(Colour.White, "Knook", "1", PathOfProgram);
            Pieces WhiteKnook2 = new Knook(Colour.White, "Knook", "2", PathOfProgram);

            Pieces WhiteBishop1 = new Bishop(Colour.White, "Bishop", "1", PathOfProgram);
            Pieces WhiteBishop2 = new Bishop(Colour.White, "Bishop", "2", PathOfProgram);

            Pieces WhiteRook1 = new Rook(Colour.White, "Rook", "1", PathOfProgram);
            Pieces WhiteRook2 = new Rook(Colour.White, "Rook", "2", PathOfProgram);

            Pieces WhiteQueen1 = new Queen(Colour.White, "Queen", "1", PathOfProgram);

            Pieces WhiteKing = new King(Colour.White, "King", "1", PathOfProgram);

            Pieces BlackPawn1 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn2 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn3 = new Pawn(Colour.Black, "Pawn", "3", PathOfProgram);
            Pieces BlackPawn4 = new Pawn(Colour.Black, "Pawn", "4", PathOfProgram);
            Pieces BlackPawn5 = new Pawn(Colour.Black, "Pawn", "5", PathOfProgram);
            Pieces BlackPawn6 = new Pawn(Colour.Black, "Pawn", "6", PathOfProgram);
            Pieces BlackPawn7 = new Pawn(Colour.Black, "Pawn", "7", PathOfProgram);
            Pieces BlackPawn8 = new Pawn(Colour.Black, "Pawn", "8", PathOfProgram);

            Pieces BlackKnook1 = new Knook(Colour.Black, "Knook", "1", PathOfProgram);
            Pieces BlackKnook2 = new Knook(Colour.Black, "Knook", "2", PathOfProgram);

            Pieces BlackBishop1 = new Bishop(Colour.Black, "Bishop", "1", PathOfProgram);
            Pieces BlackBishop2 = new Bishop(Colour.Black, "Bishop", "2", PathOfProgram);

            Pieces BlackRook1 = new Rook(Colour.Black, "Rook", "1", PathOfProgram);
            Pieces BlackRook2 = new Rook(Colour.Black, "Rook", "2", PathOfProgram);

            Pieces BlackQueen1 = new Queen(Colour.Black, "Queen", "1", PathOfProgram);

            Pieces BlackKing = new King(Colour.Black, "King", "1", PathOfProgram);

            if (colour == Colour.White)
            {
                PieceList[48] = WhitePawn1;
                PieceList[49] = WhitePawn2;
                PieceList[50] = WhitePawn3;
                PieceList[51] = WhitePawn4;
                PieceList[52] = WhitePawn5;
                PieceList[53] = WhitePawn6;
                PieceList[54] = WhitePawn7;
                PieceList[55] = WhitePawn8;
                PieceList[57] = WhiteKnook1;
                PieceList[62] = WhiteKnook2;
                PieceList[58] = WhiteBishop1;
                PieceList[61] = WhiteBishop2;
                PieceList[56] = WhiteRook1;
                PieceList[63] = WhiteRook2;
                PieceList[59] = WhiteQueen1;
                PieceList[60] = WhiteKing;
                PieceList[8] = BlackPawn1;
                PieceList[9] = BlackPawn2;
                PieceList[10] = BlackPawn3;
                PieceList[11] = BlackPawn4;
                PieceList[12] = BlackPawn5;
                PieceList[13] = BlackPawn6;
                PieceList[14] = BlackPawn7;
                PieceList[15] = BlackPawn8;
                PieceList[1] = BlackKnook1;
                PieceList[6] = BlackKnook2;
                PieceList[2] = BlackBishop1;
                PieceList[5] = BlackBishop2;
                PieceList[0] = BlackRook1;
                PieceList[7] = BlackRook2;
                PieceList[3] = BlackQueen1;
                PieceList[4] = BlackKing;
            }
            else
            {
                PieceList[8] = WhitePawn1;
                PieceList[9] = WhitePawn2;
                PieceList[10] = WhitePawn3;
                PieceList[11] = WhitePawn4;
                PieceList[12] = WhitePawn5;
                PieceList[13] = WhitePawn6;
                PieceList[14] = WhitePawn7;
                PieceList[15] = WhitePawn8;
                PieceList[1] = WhiteKnook1;
                PieceList[6] = WhiteKnook2;
                PieceList[2] = WhiteBishop1;
                PieceList[5] = WhiteBishop2;
                PieceList[0] = WhiteRook1;
                PieceList[7] = WhiteRook2;
                PieceList[4] = WhiteQueen1;
                PieceList[3] = WhiteKing;
                PieceList[48] = BlackPawn1;
                PieceList[49] = BlackPawn2;
                PieceList[50] = BlackPawn3;
                PieceList[51] = BlackPawn4;
                PieceList[52] = BlackPawn5;
                PieceList[53] = BlackPawn6;
                PieceList[54] = BlackPawn7;
                PieceList[55] = BlackPawn8;
                PieceList[57] = BlackKnook1;
                PieceList[62] = BlackKnook2;
                PieceList[58] = BlackBishop1;
                PieceList[61] = BlackBishop2;
                PieceList[56] = BlackRook1;
                PieceList[63] = BlackRook2;
                PieceList[60] = BlackQueen1;
                PieceList[59] = BlackKing;
            }
        }

        public void CannonChessPieceCollection()
        {
            Pieces WhiteCannon = new Cannon(Colour.White, "Cannon", "1", PathOfProgram);

            Pieces BlackPawn1 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn2 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn3 = new Pawn(Colour.Black, "Pawn", "3", PathOfProgram);
            Pieces BlackPawn4 = new Pawn(Colour.Black, "Pawn", "4", PathOfProgram);
            Pieces BlackPawn5 = new Pawn(Colour.Black, "Pawn", "5", PathOfProgram);
            Pieces BlackPawn6 = new Pawn(Colour.Black, "Pawn", "6", PathOfProgram);
            Pieces BlackPawn7 = new Pawn(Colour.Black, "Pawn", "7", PathOfProgram);
            Pieces BlackPawn8 = new Pawn(Colour.Black, "Pawn", "8", PathOfProgram);

            Pieces BlackKnight1 = new Knight(Colour.Black, "Knight", "1", PathOfProgram);
            Pieces BlackKnight2 = new Knight(Colour.Black, "Knight", "2", PathOfProgram);

            Pieces BlackBishop1 = new Bishop(Colour.Black, "Bishop", "1", PathOfProgram);
            Pieces BlackBishop2 = new Bishop(Colour.Black, "Bishop", "2", PathOfProgram);

            Pieces BlackRook1 = new Rook(Colour.Black, "Rook", "1", PathOfProgram);
            Pieces BlackRook2 = new Rook(Colour.Black, "Rook", "2", PathOfProgram);

            Pieces BlackQueen1 = new Queen(Colour.Black, "Queen", "1", PathOfProgram);

            Pieces BlackKing = new King(Colour.Black, "King", "1", PathOfProgram);

            PieceList[3] = WhiteCannon;
            PieceList[48] = BlackPawn1;
            PieceList[49] = BlackPawn2;
            PieceList[50] = BlackPawn3;
            PieceList[51] = BlackPawn4;
            PieceList[52] = BlackPawn5;
            PieceList[53] = BlackPawn6;
            PieceList[54] = BlackPawn7;
            PieceList[55] = BlackPawn8;
            PieceList[57] = BlackKnight1;
            PieceList[62] = BlackKnight2;
            PieceList[58] = BlackBishop1;
            PieceList[61] = BlackBishop2;
            PieceList[56] = BlackRook1;
            PieceList[63] = BlackRook2;
            PieceList[60] = BlackQueen1;
            PieceList[59] = BlackKing;
        }

        public void ChigorinChessPieceCollection(Colour colour)
        {
            Pieces WhitePawn1 = new Pawn(Colour.White, "Pawn", "1", PathOfProgram);
            Pieces WhitePawn2 = new Pawn(Colour.White, "Pawn", "2", PathOfProgram);
            Pieces WhitePawn3 = new Pawn(Colour.White, "Pawn", "3", PathOfProgram);
            Pieces WhitePawn4 = new Pawn(Colour.White, "Pawn", "4", PathOfProgram);
            Pieces WhitePawn5 = new Pawn(Colour.White, "Pawn", "5", PathOfProgram);
            Pieces WhitePawn6 = new Pawn(Colour.White, "Pawn", "6", PathOfProgram);
            Pieces WhitePawn7 = new Pawn(Colour.White, "Pawn", "7", PathOfProgram);
            Pieces WhitePawn8 = new Pawn(Colour.White, "Pawn", "8", PathOfProgram);

            Pieces WhiteKnight1 = new Knight(Colour.White, "Knight", "1", PathOfProgram);
            Pieces WhiteKnight2 = new Knight(Colour.White, "Knight", "2", PathOfProgram);
            Pieces WhiteKnight3 = new Knight(Colour.White, "Knight", "3", PathOfProgram);
            Pieces WhiteKnight4 = new Knight(Colour.White, "Knight", "4", PathOfProgram);

            Pieces WhiteRook1 = new Rook(Colour.White, "Rook", "1", PathOfProgram);
            Pieces WhiteRook2 = new Rook(Colour.White, "Rook", "2", PathOfProgram);

            Pieces WhiteKnook1 = new Knook(Colour.White, "Knook", "1", PathOfProgram);

            Pieces WhiteKing = new King(Colour.White, "King", "1", PathOfProgram);

            Pieces BlackPawn1 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn2 = new Pawn(Colour.Black, "Pawn", "1", PathOfProgram);
            Pieces BlackPawn3 = new Pawn(Colour.Black, "Pawn", "3", PathOfProgram);
            Pieces BlackPawn4 = new Pawn(Colour.Black, "Pawn", "4", PathOfProgram);
            Pieces BlackPawn5 = new Pawn(Colour.Black, "Pawn", "5", PathOfProgram);
            Pieces BlackPawn6 = new Pawn(Colour.Black, "Pawn", "6", PathOfProgram);
            Pieces BlackPawn7 = new Pawn(Colour.Black, "Pawn", "7", PathOfProgram);
            Pieces BlackPawn8 = new Pawn(Colour.Black, "Pawn", "8", PathOfProgram);

            Pieces BlackBishop1 = new Bishop(Colour.Black, "Bishop", "1", PathOfProgram);
            Pieces BlackBishop2 = new Bishop(Colour.Black, "Bishop", "2", PathOfProgram);
            Pieces BlackBishop3 = new Bishop(Colour.Black, "Bishop", "3", PathOfProgram);
            Pieces BlackBishop4 = new Bishop(Colour.Black, "Bishop", "4", PathOfProgram);

            Pieces BlackRook1 = new Rook(Colour.Black, "Rook", "1", PathOfProgram);
            Pieces BlackRook2 = new Rook(Colour.Black, "Rook", "2", PathOfProgram);

            Pieces BlackQueen1 = new Queen(Colour.Black, "Queen", "1", PathOfProgram);

            Pieces BlackKing = new King(Colour.Black, "King", "1", PathOfProgram);

            if (colour == Colour.White)
            {
                PieceList[48] = WhitePawn1;
                PieceList[49] = WhitePawn2;
                PieceList[50] = WhitePawn3;
                PieceList[51] = WhitePawn4;
                PieceList[52] = WhitePawn5;
                PieceList[53] = WhitePawn6;
                PieceList[54] = WhitePawn7;
                PieceList[55] = WhitePawn8;
                PieceList[57] = WhiteKnight1;
                PieceList[62] = WhiteKnight2;
                PieceList[58] = WhiteKnight3;
                PieceList[61] = WhiteKnight4;
                PieceList[56] = WhiteRook1;
                PieceList[63] = WhiteRook2;
                PieceList[59] = WhiteKnook1;
                PieceList[60] = WhiteKing;
                PieceList[8] = BlackPawn1;
                PieceList[9] = BlackPawn2;
                PieceList[10] = BlackPawn3;
                PieceList[11] = BlackPawn4;
                PieceList[12] = BlackPawn5;
                PieceList[13] = BlackPawn6;
                PieceList[14] = BlackPawn7;
                PieceList[15] = BlackPawn8;
                PieceList[1] = BlackBishop3;
                PieceList[6] = BlackBishop4;
                PieceList[2] = BlackBishop1;
                PieceList[5] = BlackBishop2;
                PieceList[0] = BlackRook1;
                PieceList[7] = BlackRook2;
                PieceList[3] = BlackQueen1;
                PieceList[4] = BlackKing;
            }
            else
            {
                PieceList[8] = WhitePawn1;
                PieceList[9] = WhitePawn2;
                PieceList[10] = WhitePawn3;
                PieceList[11] = WhitePawn4;
                PieceList[12] = WhitePawn5;
                PieceList[13] = WhitePawn6;
                PieceList[14] = WhitePawn7;
                PieceList[15] = WhitePawn8;
                PieceList[1] = WhiteKnight1;
                PieceList[6] = WhiteKnight2;
                PieceList[2] = WhiteKnight3;
                PieceList[5] = WhiteKnight4;
                PieceList[0] = WhiteRook1;
                PieceList[7] = WhiteRook2;
                PieceList[4] = WhiteKnook1;
                PieceList[3] = WhiteKing;
                PieceList[48] = BlackPawn1;
                PieceList[49] = BlackPawn2;
                PieceList[50] = BlackPawn3;
                PieceList[51] = BlackPawn4;
                PieceList[52] = BlackPawn5;
                PieceList[53] = BlackPawn6;
                PieceList[54] = BlackPawn7;
                PieceList[55] = BlackPawn8;
                PieceList[57] = BlackBishop3;
                PieceList[62] = BlackBishop4;
                PieceList[58] = BlackBishop1;
                PieceList[61] = BlackBishop2;
                PieceList[56] = BlackRook1;
                PieceList[63] = BlackRook2;
                PieceList[60] = BlackQueen1;
                PieceList[59] = BlackKing;
            }
        }

        public Pieces[] GetPieces()
        {
            return PieceList;
        }

        public Pieces GetPiece(int num)
        {
            return PieceList[num];
        }

        public void UpdatePieceListAdd(int num, Pieces piece)
        {
            PieceList[num] = piece;
        }

        public void UpdatePieceListRemove(int num)
        {
            PieceList[num] = null;
        }

        public void RecievePieces(Pieces[] pieces)
        {
            int count = 0;
            foreach (Pieces p in pieces)
            {
                PieceList[count] = p;
                count++;
            }
        }

        public void ClearPieces()
        {
            for (int i = 0; i < PieceList.Length; i++) PieceList[i] = null; 
        }
    }
}