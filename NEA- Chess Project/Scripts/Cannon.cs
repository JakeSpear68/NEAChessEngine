using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    internal class Cannon : Pieces
    {
        public Cannon(Colour Incolour, string Intype, string IninputtedID, string fullPath) : base(Incolour, Intype, IninputtedID, fullPath) { }

        public override void Moves()
        {
            legalMoves.Clear();
            inCheck = false;

            // Queen Moves

            // Adjacent moves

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

            // Diagonal moves

            newPos = position;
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

            // Camel Moves

            // a-file
            if (position == 24 || position == 32)
            {
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 25);
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 23);
            }
            // b-file or c-file
            else if (position == 25 || position == 33 || position == 26 || position == 34)
            {
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 25);
            }
            // f-file or g-file
            else if (position == 30 || position == 38 || position == 29 || position == 37)
            {
                legalMoves.Add(position - 11);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 25);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            // h-file
            else if (position == 31 || position == 39)
            {
                legalMoves.Add(position - 11);
                legalMoves.Add(position - 25);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 23);
            }
            // 8th rank
            else if (position == 3 || position == 4)
            {
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            // 6th rank or 7th rank
            else if (position == 11 || position == 12 || position == 19 || position == 20)
            {
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 11);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            // 2nd rank or 3rd rank
            else if (position == 51 || position == 52 || position == 43 || position == 44)
            {
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 11);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 25);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 11);
            }
            // 1st rank 
            else if (position == 59 || position == 60)
            {
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 11);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 25);
            }
            else if (position == 0)
            {
                legalMoves.Add(11);
                legalMoves.Add(25);
            }
            else if (position == 7)
            {
                legalMoves.Add(12);
                legalMoves.Add(30);
            }
            else if (position == 56)
            {
                legalMoves.Add(33);
                legalMoves.Add(51);
            }
            else if (position == 63)
            {
                legalMoves.Add(52);
                legalMoves.Add(38);
            }
            else if (position == 1 || position == 2)
            {
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 25);
                legalMoves.Add(position + 23);
            }
            else if (position == 5 || position == 6)
            {
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            else if (position == 8 || position == 16)
            {
                legalMoves.Add(position - 5);
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 25);
            }
            else if (position == 15 || position == 23)
            {
                legalMoves.Add(position - 11);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 23);
            }
            else if (position == 40 || position == 48)
            {
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 5);
                legalMoves.Add(position + 11);
            }
            else if (position == 47 || position == 55)
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 11);
                legalMoves.Add(position + 5);
            }
            else if (position == 57 || position == 58)
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 5);
                legalMoves.Add(position - 23);
            }
            else if (position == 61 || position == 62)
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 11);
            }
            else if (position == 9 || position == 10 || position == 17 || position == 18)
            {
                legalMoves.Add(position - 5);
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            else if (position == 13 || position == 14 || position == 21 || position == 22)
            {
                legalMoves.Add(position - 11);
                legalMoves.Add(position + 5);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 25);
            }
            else if (position == 41 || position == 42 || position == 49 || position == 50)
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 5);
                legalMoves.Add(position + 11);
            }
            else if (position == 45 || position == 46 || position == 53 || position == 54)
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 11);
                legalMoves.Add(position + 5);
            }
            else
            {
                legalMoves.Add(position - 25);
                legalMoves.Add(position - 23);
                legalMoves.Add(position - 11);
                legalMoves.Add(position - 5);
                legalMoves.Add(position + 25);
                legalMoves.Add(position + 23);
                legalMoves.Add(position + 11);
                legalMoves.Add(position + 5);
            }
        }

        public override int GetValue()
        {
            return 100;
        }
    }
}
