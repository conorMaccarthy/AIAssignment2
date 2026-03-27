using UnityEngine;
using System.Collections.Generic;

public static class AI
{
    private static int[,] scores = new int[Board.rows, Board.cols]
    {
        {3, 4, 5, 7, 5, 4, 3},
        {4, 6, 8, 10, 8, 6, 4},
        {5, 7, 11, 13, 11, 7, 5},
        {5, 7, 11, 13, 11, 7, 5},
        {4, 6, 8, 10, 8, 6, 4},
        {3, 4, 5, 7, 5, 4, 3}
        //These are the scores from the provided video, which the AI will use to prioritize moves near the center of the board
    };

    private const int maxDepth = 4; //To avoid being too slow, we'll use a max depth of 4 (the application freezes for several seconds at a value higher than this)
    
    public static int GetMove(Board board, Cell aiColor)
    {
        List<int> validMoves = board.GetValidMoves();

        int bestMove = validMoves[0]; //Starting "best move" that we will overwrite when we start searching
        int bestScore = int.MinValue; //Start with a low score so any score we check will be better, and we'll save the best

        foreach (int col in validMoves)
        {
            Board simulatedBoard = new Board(board); //Using similar logic to our TicTacToe lab, creating virtual boards to simulate all possible moves

            int row = simulatedBoard.MakeMove(col, aiColor);

            int score;
            if (aiColor == Cell.Red) score = SimulateMove(simulatedBoard, maxDepth - 1, Cell.Yellow, aiColor);
            else score = SimulateMove(simulatedBoard, maxDepth - 1, Cell.Red, aiColor);

            if (score > bestScore)
            {
                bestScore = score;
                bestMove = col;
            }
        }
        return bestMove;
    }

    private static int SimulateMove(Board board, int depth, Cell currentPlayer, Cell aiColor, int alpha = int.MinValue, int beta = int.MaxValue)
    {
        if (board.IsFull())
            return 0; //Draw

        for (int col = 0; col < Board.cols; col++)
        {
            if (!board.IsValidMove(col)) continue;

            Board simulatedBoard = new Board(board);
            int row = simulatedBoard.MakeMove(col, currentPlayer);
            if (simulatedBoard.IsGameOver(row, col, currentPlayer))
            {
                int score;
                if (currentPlayer == aiColor) score = 1000;
                else score = -1000;

                return score; //If this move results in a win for us, return a high score, if it results in a win for the player, return a low score
            }
        }

        if (depth == 0)
            return EvaluateScores(board, aiColor);

        List<int> validMoves = board.GetValidMoves();

        if (currentPlayer == aiColor) //MAXIMIZE
        {
            int maxScore = int.MinValue;
            foreach (int col in validMoves)
            {
                Board simulatedBoard = new Board(board);
                int row = simulatedBoard.MakeMove(col, currentPlayer);

                int score;
                if (currentPlayer == Cell.Red) score = SimulateMove(simulatedBoard, depth - 1, Cell.Yellow, aiColor, alpha, beta);
                else score = SimulateMove(simulatedBoard, depth - 1, Cell.Red, aiColor, alpha, beta);

                maxScore = Mathf.Max(maxScore, score);
                alpha = Mathf.Max(alpha, score);

                if (alpha >= beta) break;
            }
            return maxScore;
        }
        else //MINIMIZE
        {
            int minScore = int.MaxValue;
            foreach (int col in validMoves)
            {
                Board simulatedBoard = new Board(board);
                int row = simulatedBoard.MakeMove(col, currentPlayer);

                int score;
                if (currentPlayer == Cell.Red) score = SimulateMove(simulatedBoard, depth - 1, Cell.Yellow, aiColor, alpha, beta);
                else score = SimulateMove(simulatedBoard, depth - 1, Cell.Red, aiColor, alpha, beta);

                minScore = Mathf.Min(minScore, score);
                beta = Mathf.Min(beta, score);

                if (beta <= alpha) break;
            }
            return minScore;
        }
    }

    private static int EvaluateScores(Board board, Cell aiColor)
    {
        int score = 0;
        for (int row = 0; row < Board.rows; row++)
        {
            for (int col = 0; col < Board.cols; col++)
            {
                Cell cell = board.GetCell(row, col);
                if (cell == aiColor) score += scores[row, col];

                if (aiColor == Cell.Yellow && cell == Cell.Red) score -= scores[row, col];
                if (aiColor == Cell.Red && cell == Cell.Yellow) score -= scores[row, col];
            }
        }
        return score;
    }
}
