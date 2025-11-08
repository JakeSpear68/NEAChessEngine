using System.Collections.Generic;
using System.Diagnostics;
using System.Windows.Automation;

namespace NEA__Chess_Project.Scripts
{
    internal class Rook : Pieces
    {
        public Rook(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }
        public override void Moves()
        {
            legalMoves.Clear();
            inCheck = false;

            // h-file
            int newPos = position;
            bool posOne = true;
            while (posOne)
            {
                if (newPos == 7 || newPos == 15 || newPos == 23 || newPos == 31 || newPos == 39 || newPos == 47 || newPos == 55 || newPos == 63)
                {
                    posOne = false;
                }
                else
                {
                    if (pieceList[newPos + 1] == null)
                    {
                        legalMoves.Add(newPos + 1);
                        newPos += 1;
                    }
                    else if (pieceList[newPos + 1].side != pieceList[position].side)
                    {
                        legalMoves.Add(newPos + 1);
                        posOne = false;
                    }
                    else posOne = false;
                }
            }

            // a-file
            newPos = position;
            bool negOne = true;
            while (negOne)
            {
                if (newPos == 0 || newPos == 8 || newPos == 16 || newPos == 24 || newPos == 32 || newPos == 40 || newPos == 48 || newPos == 56)
                {
                    negOne = false;
                }
                else
                {
                    if (pieceList[newPos - 1] == null)
                    {
                        legalMoves.Add(newPos - 1);
                        newPos -= 1;
                    }
                    else if (pieceList[newPos - 1].side != pieceList[position].side)
                    {
                        legalMoves.Add(newPos - 1);
                        negOne = false;
                    }
                    else negOne = false;
                }              
            }

            // 8th rank
            newPos = position;
            bool negEight = true;
            while (negEight)
            {
                if (newPos == 0 || newPos == 1 || newPos == 2 || newPos == 3 || newPos == 4 || newPos == 5 || newPos == 6 || newPos == 7)
                {
                    negEight = false;
                }
                else
                {
                    if (pieceList[newPos - 8] == null)
                    {
                        legalMoves.Add(newPos - 8);
                        newPos -= 8;
                    }
                    else if (pieceList[newPos - 8].side != pieceList[position].side)
                    {
                        legalMoves.Add(newPos - 8);
                        negEight = false;
                    }
                    else negEight = false;
                }
            }

            // 1st rank
            newPos = position;
            bool posEight = true;
            while (posEight)
            {
                if (newPos == 56 || newPos == 57 || newPos == 58 || newPos == 59 || newPos == 60 || newPos == 61 || newPos == 62 || newPos == 63)
                {
                    posEight = false;
                }
                else
                {
                    if (pieceList[newPos + 8] == null)
                    {
                        legalMoves.Add(newPos + 8);
                        newPos += 8;
                    }
                    else if (pieceList[newPos + 8].side != pieceList[position].side)
                    {
                        legalMoves.Add(newPos + 8);
                        posEight = false;
                    }
                    else posEight = false;
                }
            }
        }

        public override int GetValue()
        {
            return 5;
        }
    }
}
