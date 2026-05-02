namespace ConnectFour;

public class GameState
{
    public enum WinState
    {
        None,
        Player1_Wins,
        Player2_Wins,
        Tie
    }

    private int[] board = new int[42];

    public byte PlayerTurn { get; private set; } = 1;
    public int CurrentTurn { get; private set; } = 0;

    public void ResetBoard()
    {
        board = new int[42];
        PlayerTurn = 1;
        CurrentTurn = 0;
    }

    public byte PlayPiece(byte col)
    {
        if (col < 0 || col > 6)
            throw new ArgumentException("Invalid column");

        for (int row = 5; row >= 0; row--)
        {
            int index = row * 7 + col;

            if (board[index] == 0)
            {
                board[index] = PlayerTurn;

                CurrentTurn++;

                var landingRow = (byte)(row + 1);

                PlayerTurn = PlayerTurn == 1 ? (byte)2 : (byte)1;

                return landingRow;
            }
        }

        throw new ArgumentException("Column is full");
    }

    public WinState CheckForWin()
    {
        for (int i = 0; i < 42; i++)
        {
            if (board[i] == 0) continue;

            int row = i / 7;
            int col = i % 7;
            int player = board[i];

            if (CheckDirection(row, col, 0, 1, player) ||
                CheckDirection(row, col, 1, 0, player) ||
                CheckDirection(row, col, 1, 1, player) ||
                CheckDirection(row, col, 1, -1, player))
            {
                return player == 1 ? WinState.Player1_Wins : WinState.Player2_Wins;
            }
        }

        if (CurrentTurn >= 42)
            return WinState.Tie;

        return WinState.None;
    }

    private bool CheckDirection(int row, int col, int dRow, int dCol, int player)
    {
        int count = 1;

        for (int i = 1; i < 4; i++)
        {
            int r = row + dRow * i;
            int c = col + dCol * i;

            if (r < 0 || r >= 6 || c < 0 || c >= 7)
                break;

            if (board[r * 7 + c] != player)
                break;

            count++;
        }

        for (int i = 1; i < 4; i++)
        {
            int r = row - dRow * i;
            int c = col - dCol * i;

            if (r < 0 || r >= 6 || c < 0 || c >= 7)
                break;

            if (board[r * 7 + c] != player)
                break;

            count++;
        }

        return count >= 4;
    }
}