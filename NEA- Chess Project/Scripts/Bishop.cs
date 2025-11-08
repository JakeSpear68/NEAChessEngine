using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class Bishop : Pieces
    {
        public Bishop(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }
        public override void Moves()
        {
            legalMoves.Clear();
            inCheck = false;

            // h-file
            int newPos = position;
            bool negSev = true;
            while (negSev)
            {
                if (newPos == 7 || newPos == 15 || newPos == 23 || newPos == 31 || newPos == 39 || newPos == 47 || newPos == 55 || newPos == 63)
                {
                    negSev = false;
                }
                else
                {
                    if (newPos >= 7)
                    {
                        if (pieceList[newPos - 7] == null)
                        {
                            legalMoves.Add(newPos - 7);
                            newPos -= 7;
                        }
                        else if (pieceList[newPos - 7].side != pieceList[position].side)
                        {
                            legalMoves.Add(newPos - 7);
                            negSev = false;
                        }
                        else negSev = false;
                    }
                    else negSev = false;
                }
            }

            newPos = position;
            bool posNine = true;
            while (posNine)
            {
                if (newPos == 7 || newPos == 15 || newPos == 23 || newPos == 31 || newPos == 39 || newPos == 47 || newPos == 55 || newPos == 63)
                {
                    posNine = false;
                }
                else
                {
                    if (newPos <= 54)
                    {
                        if (pieceList[newPos + 9] == null)
                        {
                            legalMoves.Add(newPos + 9);
                            newPos += 9;
                        }
                        else if (pieceList[newPos + 9].side != pieceList[position].side)
                        {
                            legalMoves.Add(newPos + 9);
                            posNine = false;
                        }
                        else posNine = false;
                    }
                    else posNine = false;
                }
            }

            // a-file
            newPos = position;
            bool negNine = true;
            while (negNine)
            {
                if (newPos == 0 || newPos == 8 || newPos == 16 || newPos == 24 || newPos == 32 || newPos == 40 || newPos == 48 || newPos == 56)
                {
                    negNine = false;
                }
                else
                {
                    if (newPos >= 9)
                    {
                        if (pieceList[newPos - 9] == null)
                        {
                            legalMoves.Add(newPos - 9);
                            newPos -= 9;
                        }
                        else if (pieceList[newPos - 9].side != pieceList[position].side)
                        {
                            legalMoves.Add(newPos - 9);
                            negNine = false;
                        }
                        else negNine = false;
                    }
                    else negNine = false;
                }
            }

            newPos = position;
            bool posSev = true;
            while (posSev)
            {
                if (newPos == 0 || newPos == 8 || newPos == 16 || newPos == 24 || newPos == 32 || newPos == 40 || newPos == 48 || newPos == 56)
                {
                    posSev = false;
                }
                else
                {
                    if (newPos <= 56)
                    {
                        if (pieceList[newPos + 7] == null)
                        {
                            legalMoves.Add(newPos + 7);
                            newPos += 7;
                        }
                        else if (pieceList[newPos + 7].side != pieceList[position].side)
                        {
                            legalMoves.Add(newPos + 7);
                            posSev = false;
                        }
                        else posSev = false;
                    }
                    else posSev = false;    
                }
            }
        }

        public override int GetValue()
        {
            return 3;
        }
    }
}
