using NEA__Chess_Project.Scripts;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project
{
    internal class Knook : Pieces
    {
        public Knook(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }
        public override void Moves()
        {
            legalMoves.Clear();
            inCheck = false;

            // Knight Moves

            // a-file
            if (position == 16 || position == 24 || position == 32 || position == 40)
            {
                legalMoves.Add(position + 10);
                legalMoves.Add(position + 17);
                legalMoves.Add(position - 6);
                legalMoves.Add(position - 15);
            }
            //b-file
            else if (position == 17 || position == 25 || position == 33 || position == 41)
            {
                legalMoves.Add(position + 10);
                legalMoves.Add(position + 15);
                legalMoves.Add(position + 17);
                legalMoves.Add(position - 6);
                legalMoves.Add(position - 15);
                legalMoves.Add(position - 17);
            }
            // g-file
            else if (position == 22 || position == 30 || position == 38 || position == 46)
            {
                legalMoves.Add(position + 6);
                legalMoves.Add(position + 15);
                legalMoves.Add(position + 17);
                legalMoves.Add(position - 10);
                legalMoves.Add(position - 15);
                legalMoves.Add(position - 17);
            }
            // h-file
            else if (position == 23 || position == 31 || position == 39 || position == 47)
            {
                legalMoves.Add(position + 6);
                legalMoves.Add(position + 15);
                legalMoves.Add(position - 10);
                legalMoves.Add(position - 17);
            }
            // 8th rank
            else if (position == 2 || position == 3 || position == 4 || position == 5)
            {
                legalMoves.Add(position + 6);
                legalMoves.Add(position + 10);
                legalMoves.Add(position + 15);
                legalMoves.Add(position + 17);
            }
            // 7th rank
            else if (position == 10 || position == 11 || position == 12 || position == 13)
            {
                legalMoves.Add(position + 6);
                legalMoves.Add(position + 10);
                legalMoves.Add(position + 15);
                legalMoves.Add(position + 17);
                legalMoves.Add(position - 6);
                legalMoves.Add(position - 10);
            }
            // 2nd rank
            else if (position == 50 || position == 51 || position == 52 || position == 53)
            {
                legalMoves.Add(position + 6);
                legalMoves.Add(position + 10);
                legalMoves.Add(position - 6);
                legalMoves.Add(position - 10);
                legalMoves.Add(position - 15);
                legalMoves.Add(position - 17);
            }
            // 1st rank 
            else if (position == 58 || position == 59 || position == 60 || position == 61)
            {
                legalMoves.Add(position - 6);
                legalMoves.Add(position - 10);
                legalMoves.Add(position - 15);
                legalMoves.Add(position - 17);
            }
            else if (position == 0)
            {
                legalMoves.Add(10);
                legalMoves.Add(17);
            }
            else if (position == 1)
            {
                legalMoves.Add(11);
                legalMoves.Add(18);
                legalMoves.Add(16);
            }
            else if (position == 8)
            {
                legalMoves.Add(2);
                legalMoves.Add(18);
                legalMoves.Add(25);
            }
            else if (position == 9)
            {
                legalMoves.Add(3);
                legalMoves.Add(19);
                legalMoves.Add(26);
                legalMoves.Add(24);
            }
            else if (position == 7)
            {
                legalMoves.Add(13);
                legalMoves.Add(22);
            }
            else if (position == 6)
            {
                legalMoves.Add(12);
                legalMoves.Add(21);
                legalMoves.Add(23);
            }
            else if (position == 15)
            {
                legalMoves.Add(5);
                legalMoves.Add(21);
                legalMoves.Add(30);
            }
            else if (position == 14)
            {
                legalMoves.Add(4);
                legalMoves.Add(20);
                legalMoves.Add(29);
                legalMoves.Add(31);
            }
            else if (position == 63)
            {
                legalMoves.Add(53);
                legalMoves.Add(46);
            }
            else if (position == 62)
            {
                legalMoves.Add(52);
                legalMoves.Add(45);
                legalMoves.Add(47);
            }
            else if (position == 55)
            {
                legalMoves.Add(61);
                legalMoves.Add(45);
                legalMoves.Add(38);
            }
            else if (position == 54)
            {
                legalMoves.Add(60);
                legalMoves.Add(44);
                legalMoves.Add(37);
                legalMoves.Add(39);
            }
            else if (position == 56)
            {
                legalMoves.Add(50);
                legalMoves.Add(41);
            }
            else if (position == 48)
            {
                legalMoves.Add(33);
                legalMoves.Add(42);
                legalMoves.Add(58);
            }
            else if (position == 57)
            {
                legalMoves.Add(40);
                legalMoves.Add(42);
                legalMoves.Add(51);
            }
            else if (position == 49)
            {
                legalMoves.Add(32);
                legalMoves.Add(34);
                legalMoves.Add(43);
                legalMoves.Add(59);
            }
            else
            {
                if (position <= 57) legalMoves.Add(position + 6);
                if (position <= 53) legalMoves.Add(position + 10);
                if (position <= 48) legalMoves.Add(position + 15);
                if (position <= 46) legalMoves.Add(position + 17);
                if (position >= 6) legalMoves.Add(position - 6);
                if (position >= 10) legalMoves.Add(position - 10);
                if (position >= 15) legalMoves.Add(position - 15);
                if (position >= 17) legalMoves.Add(position - 17);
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

            // Rook Moves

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
            return 8;
        }
    }
}
