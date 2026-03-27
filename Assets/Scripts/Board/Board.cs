using UnityEngine;
using System.Collections.Generic;

public class Board : MonoBehaviour
{
    public const int rows = 6;
    public const int cols = 7;
    private Cell[,] cells = new Cell[rows, cols];
    private int[] rowHeights = new int[cols]; //Tracks how "high" a row is. Allows us to just use the column as a button instead of needing a button for each cell

    public Board() //Default constructor
    {
        cells = new Cell[rows, cols];
        rowHeights = new int[cols];
    }

    public Board(Board boardToCopy) //Used to create a new identical board for simulating moves
    {
        cells = new Cell[rows, cols];
        rowHeights = new int[cols];

        for (int i = 0; i < rows; i++)
        {
            for (int ii = 0; ii < cols; ii++)
                cells[i, ii] = boardToCopy.cells[i, ii];
        }

        for (int j = 0; j < cols; j++)
            rowHeights[j] = boardToCopy.rowHeights[j];
    }

    public bool IsValidMove(int col)
    {
        return rowHeights[col] < rows;
    }

    public int MakeMove(int col, Cell player)
    {
        if (!IsValidMove(col)) return -1;

        int row = rowHeights[col];
        cells[row, col] = player;
        rowHeights[col]++;

        return row;
    }

    public void UndoMove(int col)
    {
        rowHeights[col]--;
        int row = rowHeights[col];
        cells[row, col] = Cell.Empty;
    }

    public List<int> GetValidMoves()
    {
        List<int> moves = new List<int>();

        for (int i = 0; i < cols; i++)
        {
            if (IsValidMove(i)) moves.Add(i);
        }

        return moves;
    }

    public Cell GetCell(int row, int col)
    {
        return cells[row, col]; //Used by AI to calculate the scores of a given move
    }

    public bool IsFull()
    {
        for (int i = 0; i < cols; i++)
        {
            if (rowHeights[i] < rows) //Returns false if any rows aren't full
                return false;
        }
        return true;
    }

    public bool IsGameOver(int row, int col, Cell player) //We will check this after every move
    {
        return CountAdjacent(row, col, 1, 0, player)
             + CountAdjacent(row, col, -1, 0, player) > 2 ||

               CountAdjacent(row, col, 0, 1, player)
             + CountAdjacent(row, col, 0, -1, player) > 2 ||

               CountAdjacent(row, col, 1, 1, player)
             + CountAdjacent(row, col, -1, -1, player) > 2 ||

               CountAdjacent(row, col, 1, -1, player)
             + CountAdjacent(row, col, -1, 1, player) > 2;
        //Including the move that was just played, counts pieces of the same type in all directions, to see if there are 4 in a row. We check using '> 2' because we need this piece + 3 others to get a total of 4
    }

    private int CountAdjacent(int row, int col, int rowDirection, int colDirection, Cell player) //This function counts pieces next to the one we just played. Used by IsGameOver to check if there are 4
    {
        int count = 0;

        int r = row + rowDirection;
        int c = col + colDirection;

        while (r >= 0 && r < rows && c >= 0 && c < cols && cells[r, c] == player)
        {
            count++;
            r += rowDirection;
            c += colDirection;
            //When we are checking horizontal, rowDirection = 0, so we can use this to check horizontal, vertical, and both diagonals
        }

        return count;
    }
}
