using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TicTacToeAI : MonoBehaviour
{
    public Button[] buttons;          // 9 ô trên bàn cờ
    public TMP_Text resultText;
    public Button restartButton;

    private string[] board = new string[9];
    private bool playerTurn = true;   // true = người chơi, false = AI
    private bool gameOver = false;

    void Start()
    {
        restartButton.onClick.AddListener(RestartGame);

        for (int i = 0; i < buttons.Length; i++)
        {
            int index = i;
            buttons[i].onClick.AddListener(() => OnCellClicked(index));
        }

        RestartGame();
    }

    void OnCellClicked(int index)
    {
        if (gameOver || board[index] != "" || !playerTurn)
            return;

        MakeMove(index, "X");
        playerTurn = false;

        if (!CheckGameEnd())
            Invoke(nameof(AIMove), 0.5f);
    }

    void AIMove()
    {
        int bestMove = GetBestMove();
        MakeMove(bestMove, "O");
        playerTurn = true;
        CheckGameEnd();
    }

    void MakeMove(int index, string player)
    {
        board[index] = player;
        buttons[index].GetComponentInChildren<TMP_Text>().text = player;
        buttons[index].interactable = false;
    }

    bool CheckGameEnd()
    {
        string winner = GetWinner();

        if (winner != "")
        {
            if (winner == "Draw")
                resultText.text = "Hòa!";
            else
                resultText.text = winner + " thắng!";

            gameOver = true;
            return true;
        }

        return false;
    }

    string GetWinner()
    {
        int[,] wins = new int[,] {
            {0,1,2}, {3,4,5}, {6,7,8},
            {0,3,6}, {1,4,7}, {2,5,8},
            {0,4,8}, {2,4,6}
        };

        for (int i = 0; i < 8; i++)
        {
            int a = wins[i,0], b = wins[i,1], c = wins[i,2];
            if (board[a] != "" && board[a] == board[b] && board[b] == board[c])
                return board[a];
        }

        foreach (var cell in board)
            if (cell == "") return "";

        return "Draw";
    }

    int GetBestMove()
    {
        int bestScore = int.MinValue;
        int move = -1;

        for (int i = 0; i < 9; i++)
        {
            if (board[i] == "")
            {
                board[i] = "O";
                int score = MiniMax(false);
                board[i] = "";

                if (score > bestScore)
                {
                    bestScore = score;
                    move = i;
                }
            }
        }

        return move;
    }

    int MiniMax(bool isMaximizing)
    {
        string winner = GetWinner();

        if (winner == "O") return 1;
        if (winner == "X") return -1;
        if (winner == "Draw") return 0;

        if (isMaximizing)
        {
            int bestScore = int.MinValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "O";
                    int score = MiniMax(false);
                    board[i] = "";
                    bestScore = Mathf.Max(score, bestScore);
                }
            }
            return bestScore;
        }
        else
        {
            int bestScore = int.MaxValue;
            for (int i = 0; i < 9; i++)
            {
                if (board[i] == "")
                {
                    board[i] = "X";
                    int score = MiniMax(true);
                    board[i] = "";
                    bestScore = Mathf.Min(score, bestScore);
                }
            }
            return bestScore;
        }
    }

    void RestartGame()
    {
        for (int i = 0; i < 9; i++)
        {
            board[i] = "";
            buttons[i].GetComponentInChildren<TMP_Text>().text = "";
            buttons[i].interactable = true;
        }
        resultText.text = "";
        gameOver = false;
        playerTurn = true;
    }
}
