using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class Pawn : Pieces
    {
        public Pawn(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }
        public override void Moves()
        {
            legalMoves.Clear();
            inCheck = false;
             
            if (startColour == Colour.White)
            {
                if (turnColour == Colour.White)
                {
                    if (position >= 7 && (position != 15 && position != 23 && position != 31 && position != 39 && position != 47 && position != 55))
                    {
                        if (pieceList[position - 7] != null)
                        {
                            if (pieceList[position - 7].side != turnColour)
                            {
                                legalMoves.Add(position - 7);
                            }
                        }
                        else if (enPassant == "right" && position == passantSquare - 1) legalMoves.Add(position - 7);
                    }
                    if (position >= 9)
                    {
                        if (position != 48 && position != 40 && position != 32 && position != 24 && position != 16 && position != 8)
                        {
                            if (pieceList[position - 9] != null)
                            {
                                if (pieceList[position - 9].side != turnColour)
                                {
                                    legalMoves.Add(position - 9);
                                }
                            }
                            else if (enPassant == "left" && position == passantSquare + 1)
                            {
                                Trace.WriteLine("passanted");
                                legalMoves.Add(position - 9);
                            }
                        }
                    }
                    if (position >= 8)
                    {
                        if (pieceList[position - 8] == null)
                        {
                            legalMoves.Add(position - 8);
                            if (moveCount == 0)
                            {
                                if (position >= 16)
                                {
                                    if (pieceList[position - 16] == null) legalMoves.Add(position - 16);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (position <= 56 && (position != 48 && position != 40 && position != 32 && position != 24 && position != 16 && position != 8))
                    {
                        if (pieceList[position + 7] != null)
                        {
                            if (pieceList[position + 7].side != turnColour)
                            {
                                legalMoves.Add(position + 7);
                            }
                        }
                        else if (enPassant == "left" && position == passantSquare + 1) legalMoves.Add(position + 7);
                    }
                    if (position <= 54 && (position != 15 && position != 23 && position != 31 && position != 39 && position != 47 && position != 55))
                    {
                        if (pieceList[position + 9] != null)
                        {
                            if (pieceList[position + 9].side != turnColour)
                            {
                                legalMoves.Add(position + 9);
                            }
                        }
                        else if (enPassant == "right" && position == passantSquare - 1) legalMoves.Add(position + 9);
                    }
                    if (position <= 55)
                    {
                        if (pieceList[position + 8] == null)
                        {
                            legalMoves.Add(position + 8);
                            if (moveCount == 0)
                            {
                                if (position <= 47)
                                {
                                    if (pieceList[position + 16] == null) legalMoves.Add(position + 16);
                                }
                            }
                        }
                    }
                }
            }
            else
            {
                if (turnColour == Colour.Black)
                {
                    if (position >= 7 && (position != 15 && position != 23 && position != 31 && position != 39 && position != 47 && position != 55))
                    {
                        if (pieceList[position - 7] != null)
                        {
                            if (pieceList[position - 7].side != turnColour)
                            {
                                legalMoves.Add(position - 7);
                            }
                        }
                        else if (enPassant == "right" && position == passantSquare - 1) legalMoves.Add(position - 7);
                    }
                    if (position >= 9 && (position != 48 && position != 40 && position != 32 && position != 24 && position != 16 && position != 8))
                    {
                        if (pieceList[position - 9] != null)
                        {
                            if (pieceList[position - 9].side != turnColour)
                            {
                                legalMoves.Add(position - 9);
                            }
                        }
                        else if (enPassant == "left" && position == passantSquare + 1) legalMoves.Add(position - 9);
                    }
                    if (position >= 8)
                    {
                        if (pieceList[position - 8] == null)
                        {
                            legalMoves.Add(position - 8);
                            if (moveCount == 0)
                            {
                                if (position >= 16)
                                {
                                    if (pieceList[position - 16] == null) legalMoves.Add(position - 16);
                                }
                            }
                        }
                    }
                }
                else
                {
                    if (position <= 56 && (position != 48 && position != 40 && position != 32 && position != 24 && position != 16 && position != 8))
                    {
                        if (pieceList[position + 7] != null)
                        {
                            if (pieceList[position + 7].side != turnColour)
                            {
                                legalMoves.Add(position + 7);
                            }
                        }
                        else if (enPassant == "left" && position == passantSquare + 1) legalMoves.Add(position + 7);
                    }
                    if (position <= 54 && (position != 15 && position != 23 && position != 31 && position != 39 && position != 47 && position != 55))
                    {
                        if (pieceList[position + 9] != null)
                        {
                            if (pieceList[position + 9].side != turnColour)
                            {
                                legalMoves.Add(position + 9);
                            }
                        }
                        else if (enPassant == "right" && position == passantSquare - 1) legalMoves.Add(position + 9);
                    }
                    if (position <= 55)
                    {
                        if (pieceList[position + 8] == null)
                        {
                            legalMoves.Add(position + 8);
                            if (moveCount == 0)
                            {
                                if (position <= 47)
                                {
                                    if (pieceList[position + 16] == null) legalMoves.Add(position + 16);
                                }
                            }
                        }
                    }
                }
            }
        }         

        public override int GetValue()
        {
            return 1;
        }
    }
}
