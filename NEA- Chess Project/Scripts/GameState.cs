using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace NEA__Chess_Project.Scripts
{
    public enum Colour { Black, White };
    public enum GameMode { TwoPlayer, LevelOne, LevelTwo, LevelThree, LevelFour, KnookChess, KnookBot, Cannon, CannonBot, Chigorin };
    internal static class GameState
    {
        public static ChessBoard board;
        public static bool GameInProgress;
        public static Colour turn = Colour.White;
        public static GameMode Mode;
        public static void StartGame(Colour playerColour, GameMode mode, bool gameInProgress)
        {
            Mode = mode;
            gameInProgress = true;
            board = new ChessBoard(playerColour, mode);
            board.Show();
        }
    }
}
