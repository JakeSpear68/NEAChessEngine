using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class King : Pieces
    {
        public King(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }
        public override void Moves()
        {
            
            legalMoves.Clear();
            inCheck = false;

            legalMoves.Add(position - 9);
            legalMoves.Add(position - 8);
            legalMoves.Add(position - 7);
            legalMoves.Add(position - 1);
            legalMoves.Add(position + 1);
            legalMoves.Add(position + 7);
            legalMoves.Add(position + 8);
            legalMoves.Add(position + 9);

            // h-file

            if (position == 15 || position == 23 || position == 31 || position == 39 || position == 47 || position == 55)
            {
                legalMoves.Remove(position - 7);
                legalMoves.Remove(position + 1);
                legalMoves.Remove(position + 9);
            }

            // a-file

            else if (position == 8 || position == 16 || position == 24 || position == 32 || position == 40 || position == 48)
            {
                legalMoves.Remove(position - 9);
                legalMoves.Remove(position - 1);
                legalMoves.Remove(position + 7);
            }

            // 8th rank

            else if (position == 1 || position == 2 || position == 3 || position == 4 || position == 5 || position == 6)
            {
                legalMoves.Remove(position - 9);
                legalMoves.Remove(position - 8);
                legalMoves.Remove(position - 7);
            }

            // 1st rank

            else if (position == 57 || position == 58 || position == 59 || position == 60 || position == 61 || position == 62)
            {
                legalMoves.Remove(position + 9);
                legalMoves.Remove(position + 8);
                legalMoves.Remove(position + 7);
            }

            // Other squares

            else if (position == 0)
            {
                legalMoves.Remove(position - 7);
                legalMoves.Remove(position - 8);
                legalMoves.Remove(position - 9);
                legalMoves.Remove(position - 1);
                legalMoves.Remove(position + 7);
            }

            else if (position == 7)
            {
                legalMoves.Remove(position - 9);
                legalMoves.Remove(position - 8);
                legalMoves.Remove(position - 7);
                legalMoves.Remove(position + 1);
                legalMoves.Remove(position + 9);
            }

            else if (position == 63)
            {
                legalMoves.Remove(position - 7);
                legalMoves.Remove(position + 1);
                legalMoves.Remove(position + 9);
                legalMoves.Remove(position + 8);
                legalMoves.Remove(position + 7);
            }

            else if (position == 56)
            {
                legalMoves.Remove(position - 9);
                legalMoves.Remove(position - 1);
                legalMoves.Remove(position + 7);
                legalMoves.Remove(position + 8);
                legalMoves.Remove(position + 9);
            }
            
            if (position > 7)
            {
                if (pieceList[position - 8] != null)
                {
                    if (pieceList[position - 8].side == turnColour) legalMoves.Remove(position - 8);
                }
                if (position >= 9)
                {
                    if (pieceList[position - 9] != null)
                    {
                        if (pieceList[position - 9].side == turnColour) legalMoves.Remove(position - 9);
                    }
                }             
                if (pieceList[position - 7] != null)
                {
                    if (pieceList[position - 7].side == turnColour) legalMoves.Remove(position - 7);
                }
            }
            if (position < 56)
            {
                if (pieceList[position + 8] != null)
                {
                    if (pieceList[position + 8].side == turnColour) legalMoves.Remove(position + 8);
                }
                if (pieceList[position + 7] != null)
                {
                    if (pieceList[position + 7].side == turnColour) legalMoves.Remove(position + 7);
                }
                if (position <= 54)
                {
                    if (pieceList[position + 9] != null)
                    {
                        if (pieceList[position + 9].side == turnColour) legalMoves.Remove(position + 9);
                    }
                }          
            }
            if ((position != 8  || position != 16 || position != 24 || position != 32 || position != 40 || position != 48) && position != 0)
            {
                if (pieceList[position - 1] != null)
                {
                    if (pieceList[position - 1].side == turnColour) legalMoves.Remove(position - 1);
                }
            }
            if ((position != 15 || position != 23 || position != 31 || position != 39 || position != 47 || position != 55) && position != 63)
            {
                if (pieceList[position + 1] != null)
                {
                    if (pieceList[position + 1].side == turnColour) legalMoves.Remove(position + 1);
                }
            }
            List<int> ints = new List<int>();
            for (int i = 0; i < legalMoves.Count; i++)
            {
                if (pieceList[legalMoves[i]] != null)
                {
                    if (pieceList[legalMoves[i]].side == turnColour)
                    {
                        ints.Add(legalMoves[i]);
                    }
                }
            }
            for (int i = 0; i < ints.Count; i++)
            {
                legalMoves.Remove(ints[i]);
            }
            if (stopCastle == false)
            {
                if (moveCount == 0)
                {
                    if (startColour == Colour.White)
                    {
                        if (position <= 60)
                        {
                            if (pieceList[position + 3] != null)
                            {
                                if (pieceList[position + 3].side == turnColour && pieceList[position + 3] is Rook && pieceList[position + 3].GetMoveCount() == 0)
                                {
                                    if (pieceList[position + 1] == null && pieceList[position + 2] == null)
                                    {
                                        legalMoves.Add(position + 2);
                                    }
                                }
                            }
                        }
                        if (position >= 4)
                        {
                            if (pieceList[position - 4] != null)
                            {
                                if (pieceList[position - 4].side == turnColour && pieceList[position - 4] is Rook && pieceList[position - 4].GetMoveCount() == 0)
                                {
                                    if (pieceList[position - 1] == null && pieceList[position - 2] == null && pieceList[position - 3] == null)
                                    {
                                        legalMoves.Add(position - 2);
                                    }
                                }
                            }
                        }
                    }
                    else
                    {
                        if (position >= 3)
                        {
                            if (pieceList[position - 3] != null)
                            {
                                if (pieceList[position - 3].side == turnColour && pieceList[position - 3] is Rook && pieceList[position - 3].GetMoveCount() == 0)
                                {
                                    if (pieceList[position - 1] == null && pieceList[position - 2] == null)
                                    {
                                        legalMoves.Add(position - 2);
                                    }
                                }
                            }
                        }
                        if (position <= 59)
                        {
                            if (pieceList[position + 4] != null)
                            {
                                if (pieceList[position + 4].side == turnColour && pieceList[position + 4] is Rook && pieceList[position + 4].GetMoveCount() == 0)
                                {
                                    if (pieceList[position + 1] == null && pieceList[position + 2] == null && pieceList[position + 3] == null)
                                    {
                                        legalMoves.Add(position + 2);
                                    }
                                }
                            }
                        }

                    }
                }
            }
        }

        public override int GetValue()
        {
            return 100;
        }
    }
}