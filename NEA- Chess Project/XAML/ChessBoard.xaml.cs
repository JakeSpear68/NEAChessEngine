using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Diagnostics;
using System.Diagnostics.Eventing.Reader;
using System.DirectoryServices.ActiveDirectory;
using System.IO.Packaging;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ExceptionServices;
using System.Security.RightsManagement;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Media.Media3D;
using System.Windows.Media.TextFormatting;
using System.Windows.Shapes;
using System.Xml.Linq;
using NEA__Chess_Project.Scripts;
using NEA__Chess_Project.XAML;

namespace NEA__Chess_Project
{
    public partial class ChessBoard : Window
    {
        #region Global Variables
        public GameMode gameType;
        public Colour playerColour;
        public Colour turn;
        public Colour botSearchingColour;
        public List<Pieces> promotedPieces = new List<Pieces>();
        public List<StringBuilder> positions = new List<StringBuilder>();
        public Pieces[] legalMovesIconPositions = new Pieces[64];
        public Pieces[] checkSymbolPosition = new Pieces[64];
        public Pieces[] moveIconPositions = new Pieces[64];
        readonly BoardManager boardManager = new BoardManager();
        readonly Pieces checkSymbol = new CheckIcon(Colour.White, "Check_Symbol", "1", PathOfProgram);
        readonly Pieces oldSquareIcon = new CheckIcon(Colour.Black, "Check_Symbol", "1", PathOfProgram);
        readonly Pieces newSquareIcon = new CheckIcon(Colour.Black, "Check_Symbol", "2", PathOfProgram);
        public Pieces selectedPiece;
        public Pieces previousPiece;
        public Pieces previousBotPiece;
        public Pieces capturedPiece;
        public const int SquareSize = 100;
        public int moveCount = 1;
        public int selectedNum = -1;
        public int passantSquare = -1;
        public int promotionSquare = -1;
        public int level = 0;
        public int secondBot = 0;
        public int promotedPieceCount = 0;
        public int promotingNum = 0;
        public int fiftyMoveRule = 0;
        public bool inCheck = false;
        public bool checkMate = false;
        public bool nextMoveNotCheck = true;
        public bool botNextMoveNotCheck = true;
        public bool botActive = true;
        public bool botMoving = false;
        public bool promoting;
        public bool legalMovesVisibilty;
        public bool secondBotMoving = false;
        public bool inProgress = true;
        public string enPassant = "";
        public static string PathOfProgram = System.IO.Path.GetDirectoryName(Assembly.GetExecutingAssembly().CodeBase);
        #endregion

        public ChessBoard(Colour InColour, GameMode InGameMode)
        {
            InitializeComponent();
            playerColour = InColour;
            gameType = InGameMode;

            switch (gameType)
            {
                case GameMode.LevelOne:
                    level = 1; break;
                case GameMode.LevelTwo:
                    level = 2; break;
                case GameMode.LevelThree:
                    level = 3; break;
                case GameMode.LevelFour:
                    level = 4; break;
                case GameMode.KnookBot:
                    level = 1;
                    break;
                case GameMode.CannonBot:
                    level = 3;
                    break;
                default:
                    botActive = false;
                    break;
            }
        }

        // ----- Board Set Up -----

        #region Board Set Up
        private void Window_ContentRendered(object sender, EventArgs e)
        {
            for (int i = 0; i < 8; i++)
            {
                for (int j = 0; j < 8; j++)
                {
                    Rectangle sq = new Rectangle();

                    sq.Height = SquareSize;
                    sq.Width = SquareSize;

                    if ((i + j) % 2 == 0) sq.Fill = Brushes.BlanchedAlmond;      
                    else sq.Fill = Brushes.Sienna;   
                    
                    board.Children.Add(sq);
                    Canvas.SetTop(sq, SquareSize * i);
                    Canvas.SetLeft(sq, SquareSize * j);
                }
            }
            SetUp();
            InitialPieces();
            TranslatePositionToFen();

            if (botActive) { if (playerColour == Colour.Black) BotMove(); }  
        }

        private void SetUp()
        {
            if (botActive) { if (playerColour == Colour.Black) botMoving = true; }

            turn = Colour.White;

            if (gameType == GameMode.KnookChess || gameType == GameMode.KnookBot) boardManager.KnookChessPieceCollection(playerColour);
            else if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot) boardManager.CannonChessPieceCollection();
            else if (gameType == GameMode.Chigorin) boardManager.ChigorinChessPieceCollection(playerColour);
            else boardManager.PieceCollection(playerColour);
        }

        private void InitialPieces()
        {
            Pieces[] pieces = boardManager.GetPieces();
            SquareSetter(pieces);
        }

        private void SquareSetter(Pieces[] pieces)
        {
            int vertPos = 9;
            int horPos = 8;

            for (int i = 0; i < 64; i++)
            {
                if (i == 8)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 16)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 24)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 32)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 40)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 48)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                else if (i == 56)
                {
                    vertPos += SquareSize;
                    horPos -= 8 * SquareSize;
                }
                if (pieces[i] != null)
                {
                    board.Children.Add(pieces[i].image);
                    Canvas.SetLeft(pieces[i].image, (SquareSize * i) + horPos);
                    Canvas.SetTop(pieces[i].image, vertPos);
                    if (pieces[i] is CheckIcon || pieces[i] is LegalMoveIcon) Canvas.SetZIndex(pieces[i].image, 1);               
                    else Canvas.SetZIndex(pieces[i].image, 2);
                }
            }
        }

        #endregion

        // ----- Piece Movement -----

        #region Piece Movement
        private void AddLegalMoveIcons(int pos, Pieces piece)
        {
            if (piece != null && legalMovesVisibilty)
            {
                if (piece.side == turn)
                {
                    for (int i = 0; i < 64; i++) legalMovesIconPositions[i] = null;
                    int count = 0;
                    List<int> moves = PieceMoveGenerator(pos, piece);
                    for (int i = 0; i < moves.Count(); i++)
                    {
                        if (boardManager.GetPiece(moves[i]) != null) legalMovesIconPositions[moves[i]] = new LegalMoveIcon(Colour.Black, "Legal_Move_Icon", count.ToString(), PathOfProgram);
                        else legalMovesIconPositions[moves[i]] = new LegalMoveIcon(Colour.White, "Legal_Move_Icon", count.ToString(), PathOfProgram);
                        count++;
                    }
                    SquareSetter(legalMovesIconPositions);
                }
            }
        }

        private void RemoveLegalMoveIcons()
        {
            for (int i = 0; i < 64; i++) { if (legalMovesIconPositions[i] != null) RemovePiece(legalMovesIconPositions[i]); }
        }

        private void RemoveSymbol(Pieces[] pieces)
        {
            for (int i = 0; i < 64; i++) { if (pieces[i] != null) RemovePiece(pieces[i]); }
        }

        private List<int> PieceMoveGenerator(int pos, Pieces piece)
        {
            List<int> legalMoves = new List<int>();
            Pieces[] board = boardManager.GetPieces();
            PieceSetUp(pos, piece, board);
            List<int> moves = piece.GetLegalMoves();
            for (int i = 0; i < moves.Count(); i++) { if (IsLegal(pos, moves[i], piece) == true) legalMoves.Add(moves[i]); }
            return legalMoves;
        }

        private void Board_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (((!botMoving && botActive) || !botActive) && inProgress)
            {
                Pieces piece;
                int arrayPos = DetermineSquare(e);
                piece = boardManager.GetPiece(arrayPos);
                CurrentPieceSelected(arrayPos, piece);
            }    
        }

        private int DetermineSquare(MouseButtonEventArgs e)
        {
            Point p = e.GetPosition(this);
            double x = p.X;
            double y = p.Y;
            char file = 'x';
            int rank = 0;
            
            if (x <= 850 && x > 750) file = 'H';
            else if (x > 650) file = 'G';
            else if (x > 550) file = 'F';
            else if (x > 450) file = 'E';
            else if (x > 350) file = 'D';
            else if (x > 250) file = 'C';
            else if (x > 150) file = 'B';
            else if (x > 50) file = 'A';

            if (y <= 875 && y > 775) rank = 1;
            else if (y > 675) rank = 2;
            else if (y > 575) rank = 3;
            else if (y > 475) rank = 4;
            else if (y > 375) rank = 5;
            else if (y > 275) rank = 6;
            else if (y > 175) rank = 7;
            else if (y > 75) rank = 8;

            string square = file + Convert.ToString(rank);
            return ArrayPosition(square);
        }

        static int ArrayPosition(string square)
        {
            int arrayPos;

            if (square == "A1") arrayPos = 56;
            else if (square == "A2") arrayPos = 48;
            else if (square == "A3") arrayPos = 40;
            else if (square == "A4") arrayPos = 32;
            else if (square == "A5") arrayPos = 24;
            else if (square == "A6") arrayPos = 16;
            else if (square == "A7") arrayPos = 8;
            else if (square == "A8") arrayPos = 0;
            else if (square == "B1") arrayPos = 57;
            else if (square == "B2") arrayPos = 49;
            else if (square == "B3") arrayPos = 41;
            else if (square == "B4") arrayPos = 33;
            else if (square == "B5") arrayPos = 25;
            else if (square == "B6") arrayPos = 17;
            else if (square == "B7") arrayPos = 9;
            else if (square == "B8") arrayPos = 1;
            else if (square == "C1") arrayPos = 58;
            else if (square == "C2") arrayPos = 50;
            else if (square == "C3") arrayPos = 42;
            else if (square == "C4") arrayPos = 34;
            else if (square == "C5") arrayPos = 26;
            else if (square == "C6") arrayPos = 18;
            else if (square == "C7") arrayPos = 10;
            else if (square == "C8") arrayPos = 2;
            else if (square == "D1") arrayPos = 59;
            else if (square == "D2") arrayPos = 51;
            else if (square == "D3") arrayPos = 43;
            else if (square == "D4") arrayPos = 35;
            else if (square == "D5") arrayPos = 27;
            else if (square == "D6") arrayPos = 19;
            else if (square == "D7") arrayPos = 11;
            else if (square == "D8") arrayPos = 3;
            else if (square == "E1") arrayPos = 60;
            else if (square == "E2") arrayPos = 52;
            else if (square == "E3") arrayPos = 44;
            else if (square == "E4") arrayPos = 36;
            else if (square == "E5") arrayPos = 28;
            else if (square == "E6") arrayPos = 20;
            else if (square == "E7") arrayPos = 12;
            else if (square == "E8") arrayPos = 4;
            else if (square == "F1") arrayPos = 61;
            else if (square == "F2") arrayPos = 53;
            else if (square == "F3") arrayPos = 45;
            else if (square == "F4") arrayPos = 37;
            else if (square == "F5") arrayPos = 29;
            else if (square == "F6") arrayPos = 21;
            else if (square == "F7") arrayPos = 13;
            else if (square == "F8") arrayPos = 5;
            else if (square == "G1") arrayPos = 62;
            else if (square == "G2") arrayPos = 54;
            else if (square == "G3") arrayPos = 46;
            else if (square == "G4") arrayPos = 38;
            else if (square == "G5") arrayPos = 30;
            else if (square == "G6") arrayPos = 22;
            else if (square == "G7") arrayPos = 14;
            else if (square == "G8") arrayPos = 6;
            else if (square == "H1") arrayPos = 63;
            else if (square == "H2") arrayPos = 55;
            else if (square == "H3") arrayPos = 47;
            else if (square == "H4") arrayPos = 39;
            else if (square == "H5") arrayPos = 31;
            else if (square == "H6") arrayPos = 23;
            else if (square == "H7") arrayPos = 15;
            else arrayPos = 7;

            return arrayPos;
        }

        private void CurrentPieceSelected(int num, Pieces piece)
        {
            int prevNum;
            bool newSelect = false;

            if (piece != null) { if (piece.side == turn && piece != selectedPiece) newSelect = true; }

            // Piece is selected
            if (selectedNum == -1 || newSelect)
            {
                RemoveLegalMoveIcons();
                selectedNum = num;
                selectedPiece = piece;
                AddLegalMoveIcons(num, piece);
            }

            // Piece is deselected
            else if (selectedNum == num)
            {
                selectedNum = -1;
                RemoveLegalMoveIcons();
            }

            // Piece is moved if it is legal
            else
            {
                if (boardManager.GetPiece(selectedNum) != null)
                {
                    selectedPiece.GetEnPassantSquare(passantSquare);
                    selectedPiece.GetEnPassant(enPassant);
                    selectedPiece.GetChecks(CheckChecks(boardManager.GetPieces()));
                    selectedPiece.GetPieces(boardManager.GetPieces());
                    selectedPiece.GetPieceColour(turn, playerColour);
                    selectedPiece.GetPosition(selectedNum);

                    if (!inCheck || !nextMoveNotCheck || selectedPiece is King) selectedPiece.Moves();

                    bool isLegal = false;
                    List<int> legalMoves = selectedPiece.ReturnLegalMoves();

                    if (boardManager.GetPiece(selectedNum).side == turn)
                    {
                        piece = selectedPiece;
                        prevNum = selectedNum;
                        selectedNum = -1;

                        for (int i = 0; i < legalMoves.Count; i++) { if (num == legalMoves[i]) isLegal = true; }

                        if (boardManager.GetPiece(num) != null) { if (boardManager.GetPiece(num).side == selectedPiece.side) isLegal = false; }

                        if (isLegal)
                        {
                            isLegal = false;
                            UpdatePosition(num, prevNum, piece);
                        }
                        else
                        {
                            RemoveLegalMoveIcons();
                        }
                    }
                    // Piece is deselected
                    else
                    {
                        selectedNum = -1;
                        RemoveLegalMoveIcons();
                    }
                }
                else
                {
                    selectedNum = -1;
                    RemoveLegalMoveIcons();
                }
            }
        }

        private void UpdatePosition(int newSquare, int oldSquare, Pieces piece)
        {
            promoting = false;
            Colour col;
            bool isLegal = true;
            bool capture;
            string moveType = "knight";
            bool flag = false;
            bool stalemate = false;        

            if (turn == Colour.White) col = Colour.Black;
            else col = Colour.White;

            if (piece is not Knight)
            {
                for (int i = 1; i < 8; i++)
                {
                    if (newSquare - oldSquare == 7 * i || newSquare - oldSquare == -7 * i)
                    {
                        moveType = "positiveDiag";
                        break;
                    }
                    else if (newSquare - oldSquare == 9 * i || newSquare - oldSquare == -9 * i)
                    {
                        moveType = "negativeDiag";
                        break;
                    }
                    else if (newSquare - oldSquare == 8 * i || newSquare - oldSquare == -8 * i)
                    {
                        moveType = "vertical";
                        break;
                    }
                    else if (newSquare - oldSquare == 1 * i || newSquare - oldSquare == -1 * i)
                    {
                        moveType = "horizontal";
                        break;
                    }
                }
            }
            if (piece is Pawn) PromotionCheck(newSquare, false);
            capture = CheckSquare(newSquare, true);

            inCheck = CheckChecks(boardManager.GetPieces());
            boardManager.UpdatePieceListRemove(oldSquare);
            boardManager.UpdatePieceListAdd(newSquare, piece);

            if (enPassant == "right" && passantSquare == oldSquare + 1 && (newSquare - oldSquare == 9 || newSquare - oldSquare == -7))
            {
                RemovePiece(boardManager.GetPiece(oldSquare + 1));
                boardManager.UpdatePieceListRemove(oldSquare + 1);
            }
            else if (enPassant == "left" && passantSquare == oldSquare - 1 && (newSquare - oldSquare == -9 || newSquare - oldSquare == 7))
            {
                RemovePiece(boardManager.GetPiece(oldSquare - 1));
                boardManager.UpdatePieceListRemove(oldSquare - 1);
            }

            if (nextMoveNotCheck == false) flag = true;
            if (!inCheck) nextMoveNotCheck = PinnedPieces(boardManager.GetPieces(), oldSquare, moveType, col);

            if (piece is King)
            {
                if (CheckChecks(boardManager.GetPieces()) == true) isLegal = false;
                else isLegal = true;
                if (newSquare - oldSquare == 2 || newSquare - oldSquare == -2)
                {
                    if (isLegal) { if (!CastleCheck(oldSquare, newSquare)) isLegal = false; }
                }             
            }
            else isLegal = PinnedPieces(boardManager.GetPieces(), oldSquare, moveType, turn);

            if (inCheck && isLegal) { if (CheckChecks(boardManager.GetPieces()) == true) isLegal = false; }
            if (flag && !isLegal) nextMoveNotCheck = false;

            if (isLegal)
            {
                if (piece is Pawn) PromotionCheck(newSquare, true);
                RemoveLegalMoveIcons();
                RemoveSymbol(checkSymbolPosition);
                RemoveSymbol(moveIconPositions);
                RemovePiece(piece);
                AddPiece(newSquare, piece);
                piece.IncreaseMoveCount();

                // Castling
                if (playerColour == Colour.White && piece is King && piece.side == turn)
                {
                    if ((newSquare == 62 && oldSquare == 60) || (newSquare == 6 && oldSquare == 4))
                    {
                        RemovePiece(boardManager.GetPiece(oldSquare + 3));
                        AddPiece(oldSquare + 1, boardManager.GetPiece(oldSquare + 3));
                        boardManager.UpdatePieceListAdd(oldSquare + 1, boardManager.GetPiece(oldSquare + 3));
                        boardManager.UpdatePieceListRemove(oldSquare + 3);
                    }
                    else if ((newSquare == 58 && oldSquare == 60) || newSquare == 2 && oldSquare == 4)
                    {
                        RemovePiece(boardManager.GetPiece(oldSquare - 4));
                        AddPiece(oldSquare - 1, boardManager.GetPiece(oldSquare - 4));
                        boardManager.UpdatePieceListAdd(oldSquare - 1, boardManager.GetPiece(oldSquare - 4));
                        boardManager.UpdatePieceListRemove(oldSquare - 4);
                    }
                }
                else if (playerColour == Colour.Black && piece is King && piece.side == turn)
                {
                    if ((newSquare == 57 && oldSquare == 59) || (newSquare == 1 && oldSquare == 3))
                    {
                        RemovePiece(boardManager.GetPiece(oldSquare - 3));
                        AddPiece(oldSquare - 1, boardManager.GetPiece(oldSquare - 3));
                        boardManager.UpdatePieceListAdd(oldSquare - 1, boardManager.GetPiece(oldSquare - 3));
                        boardManager.UpdatePieceListRemove(oldSquare - 3);
                    }
                    else if ((newSquare == 61 && oldSquare == 59) || (newSquare == 5 && oldSquare == 3))
                    {
                        RemovePiece(boardManager.GetPiece(oldSquare + 4));
                        AddPiece(oldSquare + 1, boardManager.GetPiece(oldSquare + 4));
                        boardManager.UpdatePieceListAdd(oldSquare + 1, boardManager.GetPiece(oldSquare + 4));
                        boardManager.UpdatePieceListRemove(oldSquare + 4);
                    }
                }

                ChangeTurn();

                // En Passant
                enPassant = "";

                if (piece is Pawn && (newSquare - oldSquare == 16 || newSquare - oldSquare == -16))
                {
                    if (boardManager.GetPiece(newSquare - 1) != null)
                    {
                        if (boardManager.GetPiece(newSquare - 1) is Pawn && boardManager.GetPiece(newSquare - 1).side == turn)
                        {
                            passantSquare = newSquare;
                            enPassant = "right";
                        }
                    }
                    else if (boardManager.GetPiece(newSquare + 1) != null)
                    {
                        if (boardManager.GetPiece(newSquare + 1) is Pawn && boardManager.GetPiece(newSquare + 1).side == turn)
                        {
                            passantSquare = newSquare;
                            enPassant = "left";
                        }
                    }
                }

                inCheck = InCheck(piece, newSquare);

                bool cannonCaptured = false;

                if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot)
                {
                    cannonCaptured = true;
                    foreach (Pieces item in boardManager.GetPieces()) { if (item is Cannon) cannonCaptured = false; }       
                }

                if (cannonCaptured) checkMate = true;

                if (checkMate || cannonCaptured)
                {
                    if (turn == Colour.White)
                    {
                        if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                        {
                            BlackWinsVariants BlackVictory = new BlackWinsVariants();
                            BlackVictory.setCreatingFormBlackWins = this;
                            BlackVictory.Show();
                        }
                        else
                        {
                            BlackWins BlackVictory = new BlackWins();
                            BlackVictory.setCreatingFormBlackWins = this;
                            BlackVictory.Show();
                        }                      
                    }
                    else
                    {
                        if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                        {
                            WhiteWinsVariants WhiteVictory = new WhiteWinsVariants();
                            WhiteVictory.setCreatingFormWhiteWins = this;
                            WhiteVictory.Show();
                        }
                        else
                        {
                            WhiteWins WhiteVictory = new WhiteWins();
                            WhiteVictory.setCreatingFormWhiteWins = this;
                            WhiteVictory.Show();
                        }             
                    }
                }
                if (piece is Pawn || capture) fiftyMoveRule = 0;
                else fiftyMoveRule += 1;
                TranslatePositionToFen();

                if (((StalemateCheck(boardManager.GetPieces()) || fiftyMoveRule == 100 || CompareFenPositions() == 2) && !checkMate) || LackOfMaterial())
                {
                    if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                    {
                        DrawVariants Draw = new DrawVariants();
                        Draw.setCreatingFormDraw = this;
                        Draw.Show();
                        stalemate = true;
                    }
                    else
                    {
                        Draw Draw = new Draw();
                        Draw.setCreatingFormDraw = this;
                        Draw.Show();
                        stalemate = true;
                    }               
                }
                
                previousPiece = piece;
            }
            else
            {
                boardManager.UpdatePieceListRemove(newSquare);
                boardManager.UpdatePieceListAdd(oldSquare, piece);

                if (capture)
                {
                    boardManager.UpdatePieceListAdd(newSquare, capturedPiece);
                    AddPiece(newSquare, capturedPiece);
                }
            }   
            if (isLegal)
            {
                for (int i = 0; i < 64; i++) checkSymbolPosition[i] = null;
                if (inCheck)
                {
                    for (int i = 0; i < 64; i++)
                    {
                        if (boardManager.GetPiece(i) != null)
                        {
                            if (boardManager.GetPiece(i) is King && boardManager.GetPiece(i).side == turn) checkSymbolPosition[i] = checkSymbol;                         
                        }
                    }
                    SquareSetter(checkSymbolPosition);
                }

                for (int i = 0; i < 64; i++) moveIconPositions[i] = null;
                for (int i = 0; i < 64; i++)
                {
                    if (i == oldSquare) moveIconPositions[i] = oldSquareIcon;
                    else if (i == newSquare) moveIconPositions[i] = newSquareIcon;
                }
                SquareSetter(moveIconPositions);
            }
            if (isLegal && !checkMate && !stalemate)
            {
                if (!promoting)
                {
                    if (!botMoving && botActive)
                    {
                        botMoving = true;
                        BotMove();
                    }
                }
            }
        }

        private bool CastleCheck(int oldSquare, int newSquare)
        {
            List<int> legalMoves = new List<int>();
            if (oldSquare > newSquare)
            {
                for (int i = newSquare; i < newSquare + oldSquare - newSquare;  i++)
                {
                    for (int j = 0; j < 64; j++)
                    {
                        Pieces piece = boardManager.GetPiece(j);
                        
                        if (piece != null)
                        {
                            if (piece.side != turn)
                            {
                                PieceSetUp(j, piece, boardManager.GetPieces());
                                legalMoves = piece.GetLegalMoves();
                                foreach (int move in legalMoves) if (move == i) return false;         
                            }
                        }
                        
                    }
                }
            }
            else
            {
                for (int i = oldSquare; i < oldSquare + newSquare - oldSquare; i++)
                {
                    for (int j = 0; j < 64; j++)
                    {
                        Pieces piece = boardManager.GetPiece(j);

                        if (piece != null)
                        {
                            if (piece.side != turn)
                            {
                                PieceSetUp(j, piece, boardManager.GetPieces());
                                legalMoves = piece.GetLegalMoves();
                                foreach (int move in legalMoves) if (move == i) return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private bool StalemateCheck(Pieces[] pieces)
        {
            bool capture;
            bool clear;
            bool isLegal;
            List<int> moves = new List<int>();
            int legalMoveCount = 0;

            for (int i = 0; i < pieces.Length; i++)
            {
                Pieces piece = pieces[i];

                if (piece != null)
                {
                    if (piece.side == turn)
                    {
                        moves.Clear();
                        PieceSetUp(i, piece, pieces);
                        moves = piece.GetLegalMoves();

                        int count = 0;
                        for (int j = 0; j < moves.Count; j++) count += 1;
                   
                        for (int j = 0; j < count; j++)
                        {
                            string moveType = "";
                            capture = false;
                            clear = false;
                            isLegal = true;

                            if (piece is not Knight)
                            {
                                for (int k = 1; k < 8; k++)
                                {
                                    if (moves[j] - i == 7 * k || moves[j] - i == -7 * k)
                                    {
                                        moveType = "positiveDiag";
                                        break;
                                    }
                                    else if (moves[j] - i == 9 * k || moves[j] - i == -9 * k)
                                    {
                                        moveType = "negativeDiag";
                                        break;
                                    }
                                    else if (moves[j] - i == 8 * k || moves[j] - i == -8 * k)
                                    {
                                        moveType = "vertical";
                                        break;
                                    }
                                    else if (moves[j] - i == 1 * k || moves[j] - i == -1 * k)
                                    {
                                        moveType = "horizontal";
                                        break;
                                    }
                                }
                            }

                            // Checks if a kings moves into a check
                            capture = CheckSquare(moves[j], true);
                            boardManager.UpdatePieceListRemove(i);
                            boardManager.UpdatePieceListAdd(moves[j], piece);
                            if (piece is King)
                            {
                                if (CheckChecks(boardManager.GetPieces()) == true) clear = true;                            
                            }

                            // Checks if piece is pinned to the king
                            else if (isLegal)
                            {
                                isLegal = PinnedPieces(boardManager.GetPieces(), i, moveType, turn);
                            }                         
                            
                            boardManager.UpdatePieceListRemove(moves[j]);
                            boardManager.UpdatePieceListAdd(i, piece);

                            if (capture)
                            {
                                boardManager.UpdatePieceListAdd(moves[j], capturedPiece);
                                AddPiece(moves[j], capturedPiece);
                            }

                            if (clear) isLegal = false;
                            else if (!isLegal) clear = true;
                            if (!clear || isLegal) legalMoveCount++;                     
                        }       
                        if (legalMoveCount > 0) return false;
                    }
                }
            }
            return true;
        }

        private bool LackOfMaterial()
        {
            string bishopType = "";
            List<Pieces> whitePieces = new List<Pieces>();
            List<int> whiteSquares = new List<int>();
            List<Pieces> blackPieces = new List<Pieces>();
            List<int> blackSquares = new List<int>();

            for (int i = 0; i < 64; i++)
            {
                Pieces piece = boardManager.GetPiece(i);
                if (piece is Pawn || piece is Rook || piece is Queen) return false;
                if (piece != null)
                {
                    if (piece.side == Colour.White)
                    {              
                        whitePieces.Add(piece);
                        whiteSquares.Add(i);
                    }
                    else
                    {
                        blackPieces.Add(piece);
                        blackSquares.Add(i);
                    }
                }
            }
            if (whiteSquares.Count <= 2 && blackSquares.Count <= 2)
            {
                for (int i = 0; i < whiteSquares.Count; i++)
                {                
                    if (whitePieces[i] is Knight) { if (blackSquares.Count > 1) return false; }
                    else if (whitePieces[i] is Bishop)
                    {
                        bishopType = DetermineSquareColour(whiteSquares[i]);
                        for (int j = 0; j < blackSquares.Count; j++)
                        {
                            if (blackPieces[j] is Knight) return false;
                            else if (blackPieces[j] is Bishop)
                            {
                                if (DetermineSquareColour(blackSquares[j]) == "white") { if (bishopType == "dark") return false; }           
                                else { if (bishopType == "white") return false; }    
                            }
                        }
                    }
                }
                return true;
            }      
            return false;
        }

        private static string DetermineSquareColour(int square)
        {
            if (square < 8 || (square < 24 && square > 15) || (square < 40 && square > 31) || (square < 56 && square > 47))
            {
                if (square % 2 == 0) return "white";
                else return "black";
            }
            else
            {
                if (square % 2 == 1) return "white";
                else return "black";
            }
        }

        private bool CheckSquare(int square, bool remove)
        {
            Pieces piece;
            piece = boardManager.GetPiece(square);

            if (piece != null)
            {
                capturedPiece = boardManager.GetPiece(square); 
                boardManager.UpdatePieceListRemove(square);
                if (remove) RemovePiece(piece);
                return true;
            }
            return false;
        }

        private void PromotionCheck(int square, bool moving)
        {
            promotionSquare = square;
            if (playerColour == Colour.White)
            {
                if (turn == Colour.White)
                {
                    if (square == 0 || square == 1 || square == 2 || square == 3 || square == 4 || square == 5 || square == 6 || square == 7)
                    {
                        promoting = true;
                        if (moving)
                        {
                            if (gameType == GameMode.KnookBot || gameType == GameMode.KnookChess)
                            {
                                PromotionKnook promotionKnook = new PromotionKnook();
                                promotionKnook.setCreatingFormPromotionKnook = this;
                                promotionKnook.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.White)
                            {
                                PromotionChigorinW promotionChigorinW = new PromotionChigorinW();
                                promotionChigorinW.setCreatingFormPromotionChigorinW = this;
                                promotionChigorinW.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.Black)
                            {
                                PromotionChigorinB promotionChigorinB = new PromotionChigorinB();
                                promotionChigorinB.setCreatingFormPromotionChigorinB = this;
                                promotionChigorinB.Show();
                            }
                            else
                            {
                                Promotion promotion = new Promotion();
                                promotion.setCreatingFormPromotion = this;
                                promotion.Show();
                            }
                        }         
                    }
                }
                else
                {
                    if (square == 56 || square == 57 || square == 58 || square == 59 || square == 60 || square == 61 || square == 62 || square == 63)
                    {
                        promoting = true;
                        if (moving)
                        {
                            if (gameType == GameMode.KnookBot || gameType == GameMode.KnookChess)
                            {
                                PromotionKnook promotionKnook = new PromotionKnook();
                                promotionKnook.setCreatingFormPromotionKnook = this;
                                promotionKnook.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.White)
                            {
                                PromotionChigorinW promotionChigorinW = new PromotionChigorinW();
                                promotionChigorinW.setCreatingFormPromotionChigorinW = this;
                                promotionChigorinW.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.Black)
                            {
                                PromotionChigorinB promotionChigorinB = new PromotionChigorinB();
                                promotionChigorinB.setCreatingFormPromotionChigorinB = this;
                                promotionChigorinB.Show();
                            }
                            else
                            {
                                Promotion promotion = new Promotion();
                                promotion.setCreatingFormPromotion = this;
                                promotion.Show();
                            }
                        }                
                    }
                }
            }
            else
            {
                if (turn == Colour.Black)
                {
                    if (square == 0 || square == 1 || square == 2 || square == 3 || square == 4 || square == 5 || square == 6 || square == 7)
                    {
                        promoting = true;
                        if (moving)
                        {
                            if (gameType == GameMode.KnookBot || gameType == GameMode.KnookChess)
                            {
                                PromotionKnook promotionKnook = new PromotionKnook();
                                promotionKnook.setCreatingFormPromotionKnook = this;
                                promotionKnook.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.White)
                            {
                                PromotionChigorinW promotionChigorinW = new PromotionChigorinW();
                                promotionChigorinW.setCreatingFormPromotionChigorinW = this;
                                promotionChigorinW.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.Black)
                            {
                                PromotionChigorinB promotionChigorinB = new PromotionChigorinB();
                                promotionChigorinB.setCreatingFormPromotionChigorinB = this;
                                promotionChigorinB.Show();
                            }
                            else
                            {
                                Promotion promotion = new Promotion();
                                promotion.setCreatingFormPromotion = this;
                                promotion.Show();
                            }
                        }         
                    }
                }
                else
                {
                    if (square == 56 || square == 57 || square == 58 || square == 59 || square == 60 || square == 61 || square == 62 || square == 63)
                    {
                        promoting = true;
                        if (moving)
                        {
                            if (gameType == GameMode.KnookBot || gameType == GameMode.KnookChess)
                            {
                                PromotionKnook promotionKnook = new PromotionKnook();
                                promotionKnook.setCreatingFormPromotionKnook = this;
                                promotionKnook.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.White)
                            {
                                PromotionChigorinW promotionChigorinW = new PromotionChigorinW();
                                promotionChigorinW.setCreatingFormPromotionChigorinW = this;
                                promotionChigorinW.Show();
                            }
                            else if (gameType == GameMode.Chigorin && turn == Colour.Black)
                            {
                                PromotionChigorinB promotionChigorinB = new PromotionChigorinB();
                                promotionChigorinB.setCreatingFormPromotionChigorinB = this;
                                promotionChigorinB.Show();
                            }
                            else
                            {
                                Promotion promotion = new Promotion();
                                promotion.setCreatingFormPromotion = this;
                                promotion.Show();
                            }
                        }                
                    }
                }
            }
        }

        public bool DeterminePromoting(int square)
        {
            if (playerColour == Colour.White)
            {
                if (turn == Colour.White) { if (square <= 7) return true; }
                else { if (square >= 56) return true; }
            }
            else
            {
                if (turn == Colour.Black) { if (square <= 7) return true; }
                else { if (square >= 56) return true; }      
            }
            return false;
        }

        public void RecievePromotion(string piece)
        {
            Colour promotionColour;
            bool stalemate = false;

            if (turn == Colour.White) promotionColour = Colour.Black;
            else promotionColour = Colour.White;

            CreatePromotion(promotionSquare, promotionColour, piece);
            inCheck = InCheck(boardManager.GetPiece(promotionSquare), promotionSquare);
            inCheck = CheckChecks(boardManager.GetPieces());
            if (inCheck)
            {
                for (int i = 0; i < 64; i++)
                {
                    if (boardManager.GetPiece(i) != null)
                    {
                        if (boardManager.GetPiece(i) is King && boardManager.GetPiece(i).side == turn) checkSymbolPosition[i] = checkSymbol;
                    }
                }
                SquareSetter(checkSymbolPosition);
            }

            #region end game checks
            bool cannonCaptured = false;

            if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot)
            {
                cannonCaptured = true;
                foreach (Pieces item in boardManager.GetPieces()) { if (item is Cannon) cannonCaptured = false; }
            }

            if (cannonCaptured) checkMate = true;
            if (checkMate || cannonCaptured)
            {
                if (turn == Colour.White)
                {
                    if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                    {
                        BlackWinsVariants BlackVictory = new BlackWinsVariants();
                        BlackVictory.setCreatingFormBlackWins = this;
                        BlackVictory.Show();
                    }
                    else
                    {
                        BlackWins BlackVictory = new BlackWins();
                        BlackVictory.setCreatingFormBlackWins = this;
                        BlackVictory.Show();
                    }
                }
                else
                {
                    if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                    {
                        WhiteWinsVariants WhiteVictory = new WhiteWinsVariants();
                        WhiteVictory.setCreatingFormWhiteWins = this;
                        WhiteVictory.Show();
                    }
                    else
                    {
                        WhiteWins WhiteVictory = new WhiteWins();
                        WhiteVictory.setCreatingFormWhiteWins = this;
                        WhiteVictory.Show();
                    }
                }
            }

            if (((StalemateCheck(boardManager.GetPieces()) || fiftyMoveRule == 100 || CompareFenPositions() == 2) && !checkMate) || LackOfMaterial())
            {
                if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                {
                    DrawVariants Draw = new DrawVariants();
                    Draw.setCreatingFormDraw = this;
                    Draw.Show();
                    stalemate = true;
                }
                else
                {
                    Draw Draw = new Draw();
                    Draw.setCreatingFormDraw = this;
                    Draw.Show();
                    stalemate = true;
                }
            }
            #endregion

            promotedPieceCount += 1;

            if (!botMoving && botActive && !stalemate && !checkMate)
            {
                botMoving = true;
                BotMove();
            }
        }

        private void CreatePromotion(int square, Colour promotionColour, string pieceType)
        {
            switch (pieceType)
            {
                case "Knight":
                    promotedPieces.Add(new Knight(promotionColour, "Knight", promotedPieceCount.ToString(), PathOfProgram));
                    break;
                case "Bishop":
                    promotedPieces.Add(new Bishop(promotionColour, "Bishop", promotedPieceCount.ToString(), PathOfProgram));
                    break;
                case "Rook":
                    promotedPieces.Add(new Rook(promotionColour, "Rook", promotedPieceCount.ToString(), PathOfProgram));
                    break;
                case "Queen":
                    promotedPieces.Add(new Queen(promotionColour, "Queen", promotedPieceCount.ToString(), PathOfProgram));
                    break;
                case "Knook":
                    promotedPieces.Add(new Knook(promotionColour, "Knook", promotedPieceCount.ToString(), PathOfProgram));
                    break;
            }
            RemovePiece(boardManager.GetPiece(square));
            boardManager.UpdatePieceListRemove(square);
            boardManager.UpdatePieceListAdd(square, promotedPieces[promotedPieceCount]);
            AddPiece(square, promotedPieces[promotedPieceCount]);        }

        private void RemovePiece(Pieces piece)
        {
            board.Children.Remove(piece.image);
        }

        private void AddPiece(int location, Pieces piece)
        {  
            int file = -1;
            int rank = -1;
            int mod;

            mod = location % 8;

            for (int i = 0; i < 8; i++)
            {
                if ((8 * i) + mod == location)
                {
                    file = mod;
                    rank = i;
                }
            }

            board.Children.Add(piece.image);

            Canvas.SetLeft(piece.image, (file * SquareSize) + 8);
            Canvas.SetTop(piece.image, (rank * SquareSize) + 9);
            Canvas.SetZIndex(piece.image, 2);
        }

        private bool InCheck(Pieces piece, int square)
        {
            BoardManager tempPieces = new BoardManager();

            Pieces[] pieces = boardManager.GetPieces();
            Pieces[] newPieces = new Pieces[64];
            Pieces[] resetPieces = new Pieces[64];
            pieces.CopyTo(newPieces, 0);
            pieces.CopyTo(resetPieces, 0);

            Pieces newPiece;
            List<int> legalMoves;
            int move;
            bool currentCheck = false;
            bool capture = false;
            int count;
            bool replace;

            piece.GetPieces(newPieces);
            piece.GetPosition(square);
            piece.Moves();

            inCheck = CheckChecks(boardManager.GetPieces());
            if (inCheck)
            {
                checkMate = true;
                for (int i = 0; i < newPieces.Length; i++)
                {
                    resetPieces.CopyTo(newPieces, 0);
                    tempPieces.ClearPieces();
                    tempPieces.RecievePieces(newPieces);
                    if (i != square)
                    {
                        newPiece = newPieces[i];
                        if (newPiece != null)
                        {
                            if (newPiece.side == turn)
                            {
                                count = 0;
                                newPiece.GetPieceColour(turn, playerColour);
                                newPiece.GetPosition(i);
                                newPiece.GetPieces(tempPieces.GetPieces());
                                newPiece.Moves();
                                legalMoves = newPiece.GetLegalMoves();

                                for (int j = 0; j < legalMoves.Count; j++) count += 1;

                                int[] legalMovesDup = new int[count];
                                legalMoves.CopyTo(legalMovesDup, 0);

                                for (int j = 0; j < count; j++)
                                {
                                    capture = false;
                                    replace = false;
                                    currentCheck = true;
                                    move = legalMovesDup[j];

                                    if (move == square)
                                    {
                                        tempPieces.UpdatePieceListRemove(square);
                                        capture = true;
                                    }
    
                                    tempPieces.UpdatePieceListRemove(i);
                                    tempPieces.UpdatePieceListAdd(move, newPiece);

                                    if (!capture)
                                    {
                                        piece.GetPieces(tempPieces.GetPieces());
                                        piece.GetPosition(square);
                                        piece.Moves();
                                        piece.CalculateChecks();
                                        currentCheck = piece.InCheck();
                                    }

                                    if (capture == true) replace = true;

                                    if (currentCheck == false || capture == true)
                                    {
                                        currentCheck = CheckChecks(tempPieces.GetPieces());
                                        if (currentCheck) capture = false;
                                    }

                                    tempPieces.UpdatePieceListRemove(move);
                                    tempPieces.UpdatePieceListAdd(i, newPiece);

                                    if (replace) tempPieces.UpdatePieceListAdd(move, piece);                           
                                    if (j == 0) newPiece.ClearMoves();                              
                                    if (!currentCheck || capture)
                                    {
                                        checkMate = false;
                                        newPiece.MovesInCheck(move);
                                    }
                                }
                            }
                        }
                    }
                }
                return true;
            }
            return false;
        }

        private bool CheckChecks(Pieces[] pieces)
        {
            List<int> legalMoves = new List<int>();
            Colour col;
        
            if (turn == Colour.White) col = Colour.Black;
            else col = Colour.White;
 
            for (int i = 0; i < pieces.Length - 1; i++)
            {
                Pieces piece = pieces[i];
                if (piece != null)
                {
                    if (piece.side != turn)
                    {
                        legalMoves.Clear();
                        piece.GetPieceColour(col, playerColour);
                        piece.GetPosition(i);
                        piece.GetPieces(pieces);
                        piece.Moves();
                        legalMoves = piece.GetLegalMoves();

                        for (int j = 0; j < legalMoves.Count; j++)
                        {
                            int move = legalMoves[j];
                            if (pieces[move]  != null) { if (pieces[move].side == turn && pieces[move] is King) return true; }                
                        }
                    }
                }
            }
            return false;
        }

        private bool PinnedPieces(Pieces[] pieces, int square, string moveType, Colour col)
        {
            List<int> legalMoves = new List<int>();
            bool loop = true;
            int newSquare = square;
            Pieces piece;

            // Diagonal Moves

            if (moveType != "negativeDiag")
            {
                while (loop)
                {
                    newSquare = newSquare - 9;
                    if (newSquare == 0 || newSquare == 8 || newSquare == 16 || newSquare == 24 || newSquare == 32 || newSquare == 40 || newSquare == 48 || newSquare == 56 || newSquare < 8) loop = false;
                    if (newSquare < 0) break;
                    piece = pieces[newSquare];

                    if (piece != null)
                    {
                        if ((piece is Bishop || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;                                    
                            }
                        }
                    }
                }

                loop = true;
                newSquare = square;

                while (loop)
                {
                    newSquare = newSquare + 9;
                    if (newSquare == 7 || newSquare == 15 || newSquare == 23 || newSquare == 31 || newSquare == 39 || newSquare == 47 || newSquare == 55 || newSquare == 63 || newSquare > 55) loop = false;
                    if (newSquare > 63) break;
                    piece = pieces[newSquare];
                    if (piece != null)
                    {
                        if ((piece is Bishop || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];
                                if (pieces[move] != null) if (pieces[move] is King) return false;                         
                            }
                        }
                    }
                }
            }

            loop = true;
            newSquare = square;

            if (moveType != "positiveDiag")
            {
                while (loop)
                {
                    newSquare = newSquare + 7;
                    if (newSquare == 0 || newSquare == 8 || newSquare == 16 || newSquare == 24 || newSquare == 32 || newSquare == 40 || newSquare == 48 || newSquare == 56 || newSquare > 55) loop = false;
                    if (newSquare > 63) break;
                    piece = pieces[newSquare];

                    if (piece != null)
                    {
                        if ((piece is Bishop || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;                          
                            }
                        }
                    }
                }

                loop = true;
                newSquare = square;

                while (loop)
                {
                    newSquare = newSquare - 7;
                    if (newSquare == 7 || newSquare == 15 || newSquare == 23 || newSquare == 31 || newSquare == 39 || newSquare == 47 || newSquare == 55 || newSquare == 63 || newSquare < 8) loop = false;
                    if (newSquare < 0) break;
                    piece = pieces[newSquare];

                    if (piece != null)
                    {
                        if ((piece is Bishop || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;                         
                            }
                        }
                    }
                }
            }

            // Adjacent Moves

            loop = true;
            newSquare = square;

            if (moveType != "horizontal")
            {
                while (loop)
                {
                    newSquare = newSquare - 1;
                    if (newSquare == 0 || newSquare == 8 || newSquare == 16 || newSquare == 24 || newSquare == 32 || newSquare == 40 || newSquare == 48 || newSquare == 56) loop = false;
                    if (newSquare < 0) break;
                    piece = pieces[newSquare];

                    if (piece != null)
                    {
                        if ((piece is Rook || piece is Queen) && piece.side != col)
                        {  
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;                          
                            }
                        }
                    }
                }

                loop = true;
                newSquare = square;
                while (loop)
                {
                    newSquare = newSquare + 1;
                    if (newSquare == 7 || newSquare == 15 || newSquare == 23 || newSquare == 31 || newSquare == 39 || newSquare == 47 || newSquare == 55 || newSquare == 63) loop = false;
                    if (newSquare > 63) break;
                    piece = pieces[newSquare];
                    if (piece != null)
                    {
                        if ((piece is Rook || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();
                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];
                                if (pieces[move] != null) if (pieces[move] is King) return false;                    
                            }
                        }
                    }
                }
            }

            loop = true;
            newSquare = square;
  
            if (moveType != "vertical")
            {
                while (loop)
                {
                    newSquare = newSquare - 8;
                    if (newSquare < 8) loop = false;
                    if (newSquare < 0) break;
                    piece = pieces[newSquare];
                    if (piece != null)
                    {
                        if ((piece is Rook || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();

                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;                          
                            }
                        }
                    }
                }

                loop = true;
                newSquare = square;

                while (loop)
                {
                    newSquare = newSquare + 8;
                    if (newSquare > 55) loop = false;
                    if (newSquare > 63) break;
                    piece = pieces[newSquare];
                    if (piece != null)
                    {
                        if ((piece is Rook || piece is Queen) && piece.side != col)
                        {
                            legalMoves.Clear();
                            piece.GetPieceColour(piece.side, playerColour);
                            piece.GetPosition(newSquare);
                            piece.GetPieces(pieces);
                            piece.Moves();
                            legalMoves = piece.GetLegalMoves();
                            for (int i = 0; i < legalMoves.Count; i++)
                            {
                                int move = legalMoves[i];

                                if (pieces[move] != null) if (pieces[move] is King) return false;
                            }
                        }
                    }
                }
            }
            return true;
        }

        private void TranslatePositionToFen()
        {
            StringBuilder pos = new StringBuilder();
            Pieces[] pieces = boardManager.GetPieces();
            for (int i = 0; i < 64; i++)
            {
                Pieces piece = pieces[i];
                if (piece != null)
                {
                    if (piece.side == Colour.White)
                    {
                        if (piece is Pawn) pos.Append('P');
                        else if (piece is Knight) pos.Append('N');
                        else if (piece is Bishop) pos.Append('B');
                        else if (piece is Rook) pos.Append('R');
                        else if (piece is Queen) pos.Append('Q');
                        else pos.Append('K');
                    }
                    else
                    {
                        if (piece is Pawn) pos.Append('p');
                        else if (piece is Knight) pos.Append('n');
                        else if (piece is Bishop) pos.Append('b');
                        else if (piece is Rook) pos.Append('r');
                        else if (piece is Queen) pos.Append('q');
                        else pos.Append('k');
                    }
                }
                else pos.Append(' ');
            }
            positions.Add(pos);
        }

        private int CompareFenPositions()
        {
            int repeats = 0;

            for (int i = 0; i < positions.Count() - 1; i++) { if (positions[positions.Count() - 1].ToString() == positions[i].ToString()) repeats += 1; }
            return repeats;
        }

        private void PieceSetUp(int position, Pieces piece, Pieces[] pieces)
        { 
            piece.GetEnPassant(enPassant);
            piece.GetEnPassantSquare(passantSquare);
            piece.GetChecks(CheckChecks(boardManager.GetPieces()));
            piece.GetPieceColour(turn, playerColour);
            piece.GetMoveCount();
            piece.GetPosition(position);
            piece.GetPieces(pieces);
            piece.Moves();         
        }

        private void MakeMove(int startSquare, int endSquare, int capturedSquare, Pieces piece, bool capture)
        {
            if (capture) boardManager.UpdatePieceListRemove(capturedSquare); 
            
            if (piece is Pawn)
            {
                if (DeterminePromoting(endSquare) == true)
                {
                    promotingNum++;
                    boardManager.UpdatePieceListAdd(endSquare, new Queen(turn, "Queen", promotingNum.ToString(), PathOfProgram));
                }
                else boardManager.UpdatePieceListAdd(endSquare, piece);
                
            }
            else boardManager.UpdatePieceListAdd(endSquare, piece);
            boardManager.UpdatePieceListRemove(startSquare);
        }

        private void UnmakeMove(int startSquare, int endSquare, int capturedSquare, Pieces piece, bool capture, Pieces capturedPiece)
        {
            boardManager.UpdatePieceListRemove(endSquare);
            boardManager.UpdatePieceListAdd(startSquare, piece);
            if (capture) boardManager.UpdatePieceListAdd(capturedSquare, capturedPiece);     
        }

        private bool IsLegal(int oldSquare, int newSquare, Pieces piece)
        {
            string moveType = "knight";
            bool capture;
            bool isLegal = true;

            inCheck = CheckChecks(boardManager.GetPieces());

            if (piece is not Knight)
            {
                for (int i = 1; i < 8; i++)
                {
                    if (newSquare - oldSquare == 7 * i || newSquare - oldSquare == -7 * i)
                    {
                        moveType = "positiveDiag";
                        break;
                    }
                    else if (newSquare - oldSquare == 9 * i || newSquare - oldSquare == -9 * i)
                    {
                        moveType = "negativeDiag";
                        break;
                    }
                    else if (newSquare - oldSquare == 8 * i || newSquare - oldSquare == -8 * i)
                    {
                        moveType = "vertical";
                        break;
                    }
                    else if (newSquare - oldSquare == 1 * i || newSquare - oldSquare == -1 * i)
                    {
                        moveType = "horizontal";
                        break;
                    }
                }
            }
            capture = CheckSquare(newSquare, false);
            boardManager.UpdatePieceListRemove(oldSquare);
            boardManager.UpdatePieceListAdd(newSquare, piece);
            if (piece is King)
            {
                if (CheckChecks(boardManager.GetPieces()) == true) isLegal = false;
                else isLegal = true;
                if (newSquare - oldSquare == 2 || newSquare - oldSquare == -2)
                {
                    if (isLegal) { if (!CastleCheck(oldSquare, newSquare)) isLegal = false; }
                }
            }
            else isLegal = PinnedPieces(boardManager.GetPieces(), oldSquare, moveType, turn);
            if (inCheck)
            {
                if (CheckChecks(boardManager.GetPieces()) == true) isLegal = false;
                else isLegal = true;
            }
            boardManager.UpdatePieceListRemove(newSquare);
            boardManager.UpdatePieceListAdd(oldSquare, piece);
            if (capture) boardManager.UpdatePieceListAdd(newSquare, capturedPiece);
            if (isLegal) return true;
            else return false;
        }

        private void ChangeTurn()
        {
            if (turn == Colour.White) turn = Colour.Black;
            else turn = Colour.White;
        }

        #endregion

        // ----- Chess Bot -----

        #region Chess Bot
        private void BotMove()
        {
            int kingSquare = -1;
            int decidedMove = -1;
            int initialDepth = 0;
            bool capture = false;
            bool minimizingPlayer;
            bool pieceTaken = false;
            List<int> moves = MoveGenerator();
            List<int> startSquares = InitialSquares();
            List<int> evaluation = new List<int>();
   
            if (playerColour == Colour.White) minimizingPlayer = true;
            else minimizingPlayer = false;
            initialDepth = level;       

            for (int j = 0; j < 64; j++)
            {
                if (boardManager.GetPiece(j) != null) { if (boardManager.GetPiece(j) is King && boardManager.GetPiece(j).side != turn) kingSquare = j; }
            }

            for (int i = 0; i < moves.Count; i++)
            {
                int alpha = -9999;
                int beta = 9999;
                int capturedSquare = -1;
                Pieces piece = boardManager.GetPiece(startSquares[i]);
                Pieces capturedP;

                if (enPassant == "right" && passantSquare == startSquares[i] + 1 && (moves[i] - startSquares[i] == 9 || moves[i] - startSquares[i] == -7))
                {
                    capturedSquare = startSquares[i] + 1;
                    capturedP = boardManager.GetPiece(capturedSquare);
                }
                else if (enPassant == "left" && passantSquare == startSquares[i] - 1 && (moves[i] - startSquares[i] == -9 || moves[i] - startSquares[i] == 7))
                {
                    capturedSquare = startSquares[i] - 1;
                    capturedP = boardManager.GetPiece(capturedSquare);
                }
                else
                {
                    capturedSquare = moves[i];
                    capturedP = boardManager.GetPiece(capturedSquare);
                }

                if (capturedP != null) capture = true;

                MakeMove(startSquares[i], moves[i], capturedSquare, piece, capture);
                ChangeTurn();

                int eval = MiniMax(boardManager.GetPieces(), initialDepth, moves[i], alpha, beta, minimizingPlayer);

                bool moveFile = true;
                bool moveRank = true;
                List<int> opposingMoves = MoveGenerator();
                List<int> oppsoingStartSquares = InitialSquares();
                for (int j = 0; j < opposingMoves.Count; j++)
                {
                    int opposingMove = opposingMoves[j];
                    if (boardManager.GetPiece(oppsoingStartSquares[j]) is King)
                    {
                        if (CalculateDistanceFromEdgeFile(kingSquare) - CalculateDistanceFromEdgeFile(opposingMove) < 0) moveFile = false;
                        if (CalculateDistanceFromEdgeRank(kingSquare) - CalculateDistanceFromEdgeRank(opposingMove) < 0) moveRank = false;
                    }
                }
                if (moveFile)
                {
                    if (minimizingPlayer) eval -= 2;
                    else eval += 2;
                }
                if (moveRank)
                {
                    if (minimizingPlayer) eval -= 2;
                    else eval += 2;
                }

                ChangeTurn();
                UnmakeMove(startSquares[i], moves[i], capturedSquare, piece, capture, capturedP);

                if (moveCount == 1)
                {
                    Random rnd = new Random();
                    int firstMove = rnd.Next(0, 4);
                    if (firstMove <= 2 && moves[i] - startSquares[i] == 16)
                    {
                        if (minimizingPlayer) eval -= 1;
                        else eval += 1;
                    }
                }

                if (CalculateEndGameWeight() > 24)
                {
                    if (piece == previousBotPiece)
                    {
                        if (minimizingPlayer) eval += 1;
                        else eval -= 1;
                    }
                    if (piece is Bishop || piece is Knight)
                    {
                        if (piece is Knight)
                        {
                            if (CalculateDistanceFromEdgeRank(i) - CalculateDistanceFromEdgeRank(moves[i]) > 0)
                            {
                                if (minimizingPlayer) eval += 2;
                                else eval -= 2;
                            }
                            else if ((CalculateDistanceFromEdgeFile(moves[i]) > 1) && CalculateDistanceFromEdgeRank(i) == 0)
                            {
                                if (minimizingPlayer) eval -= 1;
                                else eval += 1;
                            }
                        }
                        else
                        {
                            if (CalculateDistanceFromEdgeRank(moves[i]) == 2)
                            {
                                if (minimizingPlayer) eval += 3;
                                else eval -= 3;
                            }
                        }

                        if (CalculateDistanceFromEdgeRank(i) == 0)
                        {
                            if (minimizingPlayer) eval -= 1;
                            else eval += 1;
                        }
                    }
                    else if (piece is Pawn)
                    {
                        if (CalculateDistanceFromEdgeFile(moves[i]) > 2 && piece.GetMoveCount() == 0)
                        {
                            if (minimizingPlayer) eval -= 2;
                            else eval += 2;
                        }
                    }
                    else if (piece is Queen || piece is Rook)
                    {
                        if (minimizingPlayer) eval += 3;
                        else eval -= 3;
                    }

                    if (playerColour == Colour.White)
                    {
                        if (moves[i] < 57)
                        {
                            if (boardManager.GetPiece(moves[i] + 7) != null)
                            {
                                if (boardManager.GetPiece(moves[i] + 7) is Pawn && boardManager.GetPiece(moves[i] + 7).side == playerColour)
                                {
                                    if (minimizingPlayer) eval += 1;
                                    else eval -= 1;
                                }
                            }
                        }
                        if (moves[i] < 55)
                        {
                            if (boardManager.GetPiece(moves[i] + 9) != null)
                            {
                                if (boardManager.GetPiece(moves[i] + 9) is Pawn && boardManager.GetPiece(moves[i] + 9).side == playerColour)
                                {
                                    if (minimizingPlayer) eval += 1;
                                    else eval -= 1;
                                }
                            }
                        }
                    }
                    else
                    {
                        if (moves[i] > 6)
                        {
                            if (boardManager.GetPiece(moves[i] - 7) != null)
                            {
                                if (boardManager.GetPiece(moves[i] - 7) is Pawn && boardManager.GetPiece(moves[i] - 7).side == playerColour)
                                {
                                    if (minimizingPlayer) eval += 1;
                                    else eval -= 1;
                                }
                            }
                        }
                        if (moves[i] > 8)
                        {
                            if (boardManager.GetPiece(moves[i] - 9) != null)
                            {
                                if (boardManager.GetPiece(moves[i] - 9) is Pawn && boardManager.GetPiece(moves[i] - 9).side == playerColour)
                                {
                                    if (minimizingPlayer) eval += 1;
                                    else eval -= 1;
                                }
                            }
                        }
                    }
                }
                else if (CalculateEndGameWeight() < 6)
                {
                    if (piece is Pawn)
                    {
                        if (minimizingPlayer) eval -= 1;
                        else eval += 1;
                    }
                }

                if (CalculateEndGameWeight() > 26 && piece is King)
                {
                    if (moves[i] - startSquares[i] == 2 || moves[i] - startSquares[i] == -2)
                    {
                        if (CalculateKingSafety(moves[i]) > CalculateKingSafety(startSquares[i]))
                        {
                            if (minimizingPlayer) eval -= 3;
                            else eval += 3;
                        }
                    }
                    else if (piece.GetMoveCount() == 0)
                    {
                        if (minimizingPlayer) eval += 3;
                        else eval -= 3;
                    }
                }
                evaluation.Add(eval);

            }
            int chosenIndex = 0;
            int move = 0;
            if (moves.Count > 0)
            {
                RemoveSymbol(checkSymbolPosition);
                RemoveSymbol(moveIconPositions);
                if (!minimizingPlayer)
                {
                    int max = evaluation.Max();

                    var indices = evaluation.Select((x, i) => new { Index = i, Value = x })
                            .Where(x => x.Value == max)
                            .Select(x => x.Index);                   

                    Random rnd = new Random();
                    move = rnd.Next(0, indices.Count());
                    chosenIndex = indices.ElementAt(move);
                }
                else
                {
                    int min = evaluation.Min();

                    var indices = evaluation.Select((x, i) => new { Index = i, Value = x })
                            .Where(x => x.Value == min)
                            .Select(x => x.Index);

                    Random rnd = new Random();
                    move = rnd.Next(0, indices.Count());
                    chosenIndex = indices.ElementAt(move);
                }

                decidedMove = moves[chosenIndex];
                int startingSquare = startSquares[chosenIndex];

                boardManager.GetPiece(startingSquare).IncreaseMoveCount();

                if (boardManager.GetPiece(decidedMove) != null)
                {
                    RemovePiece(boardManager.GetPiece(decidedMove));
                    boardManager.UpdatePieceListRemove(decidedMove);
                    pieceTaken = true;
                }

                if (boardManager.GetPiece(startingSquare) is Pawn)
                {
                    if (enPassant == "right" && passantSquare == startingSquare + 1 && (decidedMove - startingSquare == 9 || decidedMove - startingSquare == -7))
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare + 1));
                        boardManager.UpdatePieceListRemove(startingSquare + 1);
                        pieceTaken = true;
                    }
                    else if (enPassant == "left" && passantSquare == startingSquare - 1 && (decidedMove - startingSquare == -9 || decidedMove - startingSquare == 7))
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare - 1));
                        boardManager.UpdatePieceListRemove(startingSquare - 1);
                        pieceTaken = true;
                    }

                    if (DeterminePromoting(decidedMove) == true)
                    {
                        promotedPieces.Add(new Queen(turn, "Queen", promotedPieceCount.ToString(), PathOfProgram));
                        RemovePiece(boardManager.GetPiece(startingSquare));
                        boardManager.UpdatePieceListRemove(startingSquare);
                        boardManager.UpdatePieceListAdd(decidedMove, promotedPieces[promotedPieceCount]);
                        AddPiece(decidedMove, promotedPieces[promotedPieceCount]);
                        promotedPieceCount += 1;
                    }
                    else
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare));
                        AddPiece(decidedMove, boardManager.GetPiece(startingSquare));
                        boardManager.UpdatePieceListAdd(decidedMove, boardManager.GetPiece(startingSquare));
                        boardManager.UpdatePieceListRemove(startingSquare);
                    }
                }
                else
                {
                    RemovePiece(boardManager.GetPiece(startingSquare));
                    AddPiece(decidedMove, boardManager.GetPiece(startingSquare));
                    boardManager.UpdatePieceListAdd(decidedMove, boardManager.GetPiece(startingSquare));
                    boardManager.UpdatePieceListRemove(startingSquare);
                }

                // Castling
                if (playerColour == Colour.White && boardManager.GetPiece(decidedMove) is King && boardManager.GetPiece(decidedMove).side == turn)
                {
                    if ((decidedMove == 62 && startingSquare == 60) || (decidedMove == 6 && startingSquare == 4))
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare + 3));
                        AddPiece(startingSquare + 1, boardManager.GetPiece(startingSquare + 3));
                        boardManager.UpdatePieceListAdd(startingSquare + 1, boardManager.GetPiece(startingSquare + 3));
                        boardManager.UpdatePieceListRemove(startingSquare + 3);
                    }
                    else if ((decidedMove == 58 && startingSquare == 60) || decidedMove == 2 && startingSquare == 4)
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare - 4));
                        AddPiece(startingSquare - 1, boardManager.GetPiece(startingSquare - 4));
                        boardManager.UpdatePieceListAdd(startingSquare - 1, boardManager.GetPiece(startingSquare - 4));
                        boardManager.UpdatePieceListRemove(startingSquare - 4);
                    }
                }
                else if (playerColour == Colour.Black && boardManager.GetPiece(decidedMove) is King && boardManager.GetPiece(decidedMove).side == turn)
                {
                    if ((decidedMove == 57 && startingSquare == 59) || (decidedMove == 1 && startingSquare == 3))
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare - 3));
                        AddPiece(startingSquare - 1, boardManager.GetPiece(startingSquare - 3));
                        boardManager.UpdatePieceListAdd(startingSquare - 1, boardManager.GetPiece(startingSquare - 3));
                        boardManager.UpdatePieceListRemove(startingSquare - 3);
                    }
                    else if ((decidedMove == 61 && startingSquare == 59) || (decidedMove == 5 && startingSquare == 3))
                    {
                        RemovePiece(boardManager.GetPiece(startingSquare + 4));
                        AddPiece(startingSquare + 1, boardManager.GetPiece(startingSquare + 4));
                        boardManager.UpdatePieceListAdd(startingSquare + 1, boardManager.GetPiece(startingSquare + 4));
                        boardManager.UpdatePieceListRemove(startingSquare + 4);
                    }
                }
                ChangeTurn();
                inCheck = InCheck(boardManager.GetPiece(decidedMove), decidedMove);

                enPassant = "";
                if (boardManager.GetPiece(decidedMove) is Pawn && (decidedMove - startingSquare == 16 || decidedMove - startingSquare == -16))
                {
                    if (boardManager.GetPiece(decidedMove - 1) != null)
                    {
                        if (boardManager.GetPiece(decidedMove - 1) is Pawn && boardManager.GetPiece(decidedMove - 1).side == turn)
                        {
                            passantSquare = decidedMove;
                            enPassant = "right";
                        }
                    }
                    else if (boardManager.GetPiece(decidedMove + 1) != null)
                    {
                        if (boardManager.GetPiece(decidedMove + 1) is Pawn && boardManager.GetPiece(decidedMove + 1).side == turn)
                        {
                            passantSquare = decidedMove;
                            enPassant = "left";
                        }
                    }
                }

                for (int i = 0; i < 64; i++) moveIconPositions[i] = null;
                for (int i = 0; i < 64; i++)
                {
                    if (i == startingSquare) moveIconPositions[i] = oldSquareIcon;
                    else if (i == decidedMove) moveIconPositions[i] = newSquareIcon;
                }
                SquareSetter(moveIconPositions);

                if (boardManager.GetPiece(decidedMove) is Pawn || capture) fiftyMoveRule = 0;
                else fiftyMoveRule += 1;
            }

            bool cannonCaptured = false;

            if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot)
            {
                cannonCaptured = true;
                foreach (Pieces item in boardManager.GetPieces()) { if (item is Cannon) cannonCaptured = false; }
            }

            if (cannonCaptured) checkMate = true;

            if (checkMate)
            {
                if (turn == Colour.White && playerColour == Colour.White)
                {
                    if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                    {
                        inProgress = false;
                        BlackWinsVariants BlackVictory = new BlackWinsVariants();
                        BlackVictory.setCreatingFormBlackWins = this;
                        BlackVictory.Show();
                    }
                    else
                    {
                        inProgress = false;
                        BlackWins BlackVictory = new BlackWins();
                        BlackVictory.setCreatingFormBlackWins = this;
                        BlackVictory.Show();
                    }
                }
                else if (turn == Colour.Black && playerColour == Colour.Black)
                {
                    if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                    {
                        inProgress = false;
                        WhiteWinsVariants WhiteVictory = new WhiteWinsVariants();
                        WhiteVictory.setCreatingFormWhiteWins = this;
                        WhiteVictory.Show();
                    }
                    else
                    {
                        inProgress = false;
                        WhiteWins WhiteVictory = new WhiteWins();
                        WhiteVictory.setCreatingFormWhiteWins = this;
                        WhiteVictory.Show();
                    }
                }
            }

            TranslatePositionToFen();

            if (((StalemateCheck(boardManager.GetPieces()) || fiftyMoveRule == 100 || CompareFenPositions() == 2) && !checkMate) || LackOfMaterial())
            {
                inProgress = false;
                if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.KnookChess || gameType == GameMode.KnookBot || gameType == GameMode.Chigorin)
                {
                    DrawVariants Draw = new DrawVariants();
                    Draw.setCreatingFormDraw = this;
                    Draw.Show();
                }
                else
                {
                    Draw Draw = new Draw();
                    Draw.setCreatingFormDraw = this;
                    Draw.Show();
                }
            }

            if (decidedMove != -1) previousBotPiece = boardManager.GetPiece(decidedMove);
            
            for (int i = 0; i < 64; i++) checkSymbolPosition[i] = null;
            if (inCheck)
            {
                for (int i = 0; i < 64; i++)
                {
                    if (boardManager.GetPiece(i) != null)
                    {
                        if (boardManager.GetPiece(i) is King && boardManager.GetPiece(i).side == turn)
                        {
                            checkSymbolPosition[i] = checkSymbol;
                        }
                    }
                }
                SquareSetter(checkSymbolPosition);
            }
            
            botMoving = false;
            moveCount++;
        }

        private int MiniMax(Pieces[] position, int depth, int move, int alpha, int beta, bool maximizingPlayer)
        {
            int eval = 0;
            bool capture = false;

            if (depth == 0) return 5 * EvaluatePosition();

            List<int> legalMoves = OrderMoves(MoveGenerator(), move);
            List<int> startSquares = InitialSquares();

            if (legalMoves.Count == 0)
            {
                if (gameType == GameMode.Cannon || gameType == GameMode.CannonBot)
                {
                    if (turn != playerColour)
                    {
                        if (maximizingPlayer) return -9999 * (depth + 1);
                        else return 9999 * (depth + 1);
                    }
                }
                if (CheckChecks(boardManager.GetPieces()) == true)
                {
                    if (maximizingPlayer) return -9999 * (depth + 1);
                    else return 9999 * (depth + 1);
                }
                return 0;
            }

            if (maximizingPlayer)
            {
                int maxEval = -9999;

                for (int i = 0; i < legalMoves.Count; i++)
                {
                    Pieces piece = boardManager.GetPiece(startSquares[i]);
                    Pieces capturedP;
                    int capturedSquare = -1;

                    if (enPassant == "right" && passantSquare == startSquares[i] + 1 && (legalMoves[i] - startSquares[i] == 9 || legalMoves[i] - startSquares[i] == -7))
                    {
                        capturedSquare = startSquares[i] + 1;
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }
                    else if (enPassant == "left" && passantSquare == startSquares[i] - 1 && (legalMoves[i] - startSquares[i] == -9 || legalMoves[i] - startSquares[i] == 7))
                    {
                        capturedSquare = startSquares[i] - 1;
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }
                    else
                    {
                        capturedSquare = legalMoves[i];
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }

                    if (capturedP != null) capture = true;

                    MakeMove(startSquares[i], legalMoves[i], capturedSquare, piece, capture);
                    ChangeTurn();

                    eval = MiniMax(boardManager.GetPieces(), depth - 1, legalMoves[i], alpha, beta, false);

                    ChangeTurn();
                    maxEval = Max(maxEval, eval);
                    UnmakeMove(startSquares[i], legalMoves[i], capturedSquare, piece, capture, capturedP);

                    alpha = Max(alpha, maxEval);
                    if (alpha >= beta) break;         
                }
                return maxEval;
            }
            else
            {
                int minEval = 9999;

                for (int i = 0; i < legalMoves.Count; i++)
                {
                    Pieces piece = boardManager.GetPiece(startSquares[i]);
                    Pieces capturedP;
                    int capturedSquare = -1;

                    if (enPassant == "right" && passantSquare == startSquares[i] + 1 && (legalMoves[i] - startSquares[i] == 9 || legalMoves[i] - startSquares[i] == -7))
                    {
                        capturedSquare = startSquares[i] + 1;
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }
                    else if (enPassant == "left" && passantSquare == startSquares[i] - 1 && (legalMoves[i] - startSquares[i] == -9 || legalMoves[i] - startSquares[i] == 7))
                    {
                        capturedSquare = startSquares[i] - 1;
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }
                    else
                    {
                        capturedSquare = legalMoves[i];
                        capturedP = boardManager.GetPiece(capturedSquare);
                    }

                    if (capturedP != null) capture = true;

                    MakeMove(startSquares[i], legalMoves[i], capturedSquare, piece, capture);
                    ChangeTurn();

                    eval = MiniMax(boardManager.GetPieces(), depth - 1, legalMoves[i], alpha, beta, true);

                    ChangeTurn();
                    minEval = Min(minEval, eval);
                    UnmakeMove(startSquares[i], legalMoves[i], capturedSquare, piece, capture, capturedP);

                    beta = Min(beta, minEval);
                    if (alpha >= beta) break;            
                }
                return minEval;
            }
        }

        static int Max(int maxEval, int eval)
        {
            if (eval > maxEval) maxEval = eval;            
            return maxEval;
        }

        static int Min(int minEval, int eval)
        {
            if (eval < minEval) minEval = eval; 
            return minEval;
        } 

        private List<int> MoveGenerator()
        {
            Pieces[] board = boardManager.GetPieces();
            List<int> legalMoves = new List<int>();
            List<int> moves = new List<int>();

            for (int i = 0; i < 64; i++)
            {
                if (board[i] != null)
                {
                    if (board[i].side == turn)
                    {
                        moves.Clear();
                        Pieces piece = board[i];
                        PieceSetUp(i, piece, board);
                        moves = piece.GetLegalMoves();
                        for (int j = 0; j < moves.Count(); j++) { if (IsLegal(i, moves[j], piece) == true) legalMoves.Add(moves[j]); }
                    }                
                }
            }
            return legalMoves;
        }

        private List<int> InitialSquares()
        {
            Pieces[] board = boardManager.GetPieces();
            List<int> initialSquares = new List<int>();
            List<int> moves = new List<int>();

            for (int i = 0; i < 64; i++)
            {
                if (board[i] != null)
                {
                    if (board[i].side == turn)
                    {
                        moves.Clear();
                        Pieces piece = board[i];
                        PieceSetUp(i, piece, board);
                        moves = piece.GetLegalMoves();
                        for (int j = 0; j < moves.Count(); j++) { if (IsLegal(i, moves[j], piece) == true) initialSquares.Add(i); }                             
                    }
                }
            }
            return initialSquares;
        }

        private int EvaluatePosition()
        {
            Pieces[] board = boardManager.GetPieces();
            int value = 0;
            for (int i = 0; i < 64; i++)
            {
                Pieces piece = board[i];
                if (piece != null)
                {
                    if (piece.side == Colour.White) value += piece.GetValue();
                    else value -= piece.GetValue();
                }    
            }
            return value;
        }

        private int CalculateEndGameWeight()
        {
            int endGameWeight = 0;

            for (int i = 0; i < 64; i++) { if (boardManager.GetPiece(i) != null) endGameWeight++; }
            return endGameWeight;
        }

        static int CalculateDistanceFromEdgeFile(int move)
        {
            int count = 0;
            int pos = move;
            bool edge = false;

            while (!edge)
            {
                if (pos + count == 7 || pos + count == 15 || pos + count == 23 || pos + count == 31 || pos + count == 39 || pos + count == 47 || pos + count == 55 || pos + count == 63) return count; 
                else if (pos - count == 0 || pos - count == 8 || pos - count == 16 || pos - count == 24 || pos - count == 32 || pos - count == 40 || pos - count == 48 || pos - count == 56) return count;
                count++;
            }
            return -1;
        }

        static int CalculateDistanceFromEdgeRank(int move)
        {
            int count = 0;
            int pos = move;
            bool edge = false;

            while (!edge)
            {
                if (pos - 8 * count < 8) return count;             
                else if (pos + 8 * count > 55) return count;      
                count++;
            }
            return -1;
        }

        private int CalculateKingSafety(int move)
        {
            int kingSafety = 0;

            if (CalculateDistanceFromEdgeRank(move) < 1) kingSafety += 30;
            else if (CalculateDistanceFromEdgeRank(move) < 2) kingSafety += 5;
            else if (CalculateDistanceFromEdgeFile(move) < 3) kingSafety += 20;
            if (move + 7 < 64)
            {
                if (boardManager.GetPiece(move + 7) != null && (move != 0 || move != 8))
                {
                    if (boardManager.GetPiece(move + 7) is Pawn) kingSafety += 2;
                    else if (boardManager.GetPiece(move + 7).side == turn) kingSafety += 1;
                }
            }
            if (move + 8 < 64)
            {
                if (boardManager.GetPiece(move + 8) != null)
                {
                    if (boardManager.GetPiece(move + 8) is Pawn) kingSafety += 2;
                    else if (boardManager.GetPiece(move + 8).side == turn) kingSafety += 1;
                }
            }
            if (move + 9 < 64)
            {
                if (boardManager.GetPiece(move + 9) != null && (move != 7 || move != 15))
                {
                    if (boardManager.GetPiece(move + 9) is Pawn) kingSafety += 2;
                    else if (boardManager.GetPiece(move + 9).side == turn) kingSafety += 1;
                }
            }
            return kingSafety;
        }

        private List<int> OrderMoves(List<int> moves, int pos)
        {
            List<int> evalGuesses = new List<int>();
            int moveEvalGuess;
            int pieceScore;
            int capturedPieceScore = 0;
            foreach(int move in moves)
            {
                moveEvalGuess = 0;
                pieceScore = boardManager.GetPiece(pos).GetValue();

                if (boardManager.GetPiece(move) != null)
                {
                    capturedPieceScore = boardManager.GetPiece(move).GetValue();
                    moveEvalGuess = 10 * (capturedPieceScore - pieceScore);
                }

                if (boardManager.GetPiece(pos) is Pawn)
                {
                    if (DeterminePromoting(move) == true) moveEvalGuess += 8;
                }

                evalGuesses.Add(moveEvalGuess);
            }
            return BubbleSort(evalGuesses, moves);
        }

        static List<int> BubbleSort(List<int> evals, List<int> moves)
        {
            int tempEvals;
            int tempMoves;
            bool loop = true;

            while (loop)
            {
                loop = false;
                for (int i = 0; i < evals.Count() - 1; i++)
                {
                    if (evals[i] > evals[i + 1])
                    {
                        tempMoves = moves[i + 1];
                        moves[i + 1] = moves[i];
                        moves[i] = tempMoves;
                        tempEvals = evals[i + 1];
                        evals[i + 1] = evals[i];
                        evals[i] = tempEvals;
                        loop = true;
                    }
                }
            }
            return moves;
        }

        #endregion

        // ----- Chess Board Buttons -----

        #region Chess Board Buttons
        private void New_Click(object sender, RoutedEventArgs e)
        {
            if (gameType == GameMode.KnookBot || gameType == GameMode.KnookChess || gameType == GameMode.Cannon || gameType == GameMode.CannonBot || gameType == GameMode.Chigorin)
            {
                ConfirmationNewVariants confirmationNewVariants = new ConfirmationNewVariants();
                confirmationNewVariants.setCreatingFormNewVariants = this;
                confirmationNewVariants.Show();
            }
            else
            {
                ConfirmationNew confirmationNew = new ConfirmationNew();
                confirmationNew.setCreatingFormNew = this;
                confirmationNew.Show();
            }            
        }

        private void Exit_Click(object sender, RoutedEventArgs e)
        {
            ConfirmationExit confirmationExit = new ConfirmationExit();
            confirmationExit.setCreatingFormExit = this;
            confirmationExit.Show();
        }

        private void Menu_Click(object sender, RoutedEventArgs e)
        {
            ConfirmationMenu confirmationMenu = new ConfirmationMenu();
            confirmationMenu.setCreatingFormMenu = this;
            confirmationMenu.Show();
        }

        private void MoveVisibility_CheckedChanged(object sender, RoutedEventArgs e)
        {
            if (legalMovesVisibilty)
            {
                legalMovesVisibilty = false;
                RemoveLegalMoveIcons();
            }
            else
            {
                if (selectedNum != -1)
                {
                    if (boardManager.GetPiece(selectedNum) != null)
                    {
                        legalMovesVisibilty = true;
                        AddLegalMoveIcons(selectedNum, selectedPiece);
                    }
                    else legalMovesVisibilty = true;
                }
                else legalMovesVisibilty = true;
            }
        }

        #endregion
    }
}