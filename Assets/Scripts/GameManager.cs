using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public BoardUI boardUI;
    public TextMeshProUGUI endText;
    public GameObject colorButtonsHolder;

    private Board board;
    private Cell playerColor;
    private Cell aiColor;
    private Cell currentTurn;
    
    private enum GameState
    {
        BetweenGames,
        Playing
    }

    private GameState state = GameState.BetweenGames;

    private void Start()
    {
        colorButtonsHolder.SetActive(true);
    }

    public void StartAsRed()
    {
        StartGame(Cell.Red);
    }

    public void StartAsYellow()
    {
        StartGame(Cell.Yellow);
    }

    private void StartGame(Cell chosenColor)
    {
        board = new Board();
        boardUI.ClearBoard();

        playerColor = chosenColor;
        if (chosenColor == Cell.Red) aiColor = Cell.Yellow;
        else aiColor = Cell.Red;

        currentTurn = Cell.Red;

        colorButtonsHolder.SetActive(false);
        endText.text = "";

        state = GameState.Playing;

        if (currentTurn == aiColor) AIMove();
    }

    public void PlayerMove(int col)
    {
        if (state != GameState.Playing) return;
        if (currentTurn != playerColor) return;
        if (!board.IsValidMove(col)) return; //We can use these instead of disabling all of the buttons whenever it's not the player's turn

        MakeMove(col, playerColor);
    }

    private void MakeMove(int col, Cell color)
    {
        int row = board.MakeMove(col, color);
        boardUI.PlacePiece(row, col, color);

        if (board.IsGameOver(row, col, color))
        {
            EndGame(color);
            return;
        }

        if (board.IsFull())
        {
            EndGame(Cell.Empty);
            return;
        }

        if (currentTurn == Cell.Red) currentTurn = Cell.Yellow;
        else currentTurn = Cell.Red;

        if (currentTurn == aiColor) AIMove();
    }

    private void AIMove()
    {
        if (state != GameState.Playing) return;

        MakeMove(AI.GetMove(board, aiColor), aiColor);
    }

    private void EndGame(Cell winner)
    {
        state = GameState.BetweenGames;

        if (winner == Cell.Empty)
            endText.text = "Draw!";
        else if (winner == Cell.Red)
            endText.text = "Red wins!";
        else
            endText.text = "Yellow wins!";

        colorButtonsHolder.SetActive(true);
    }
}
