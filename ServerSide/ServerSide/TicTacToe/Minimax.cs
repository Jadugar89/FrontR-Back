namespace ServerSide.TicTacToe
{
    public class Minimax
    {
        private readonly TicTacToe _ticTacToe;
        private readonly string _aiSymbol;
        private readonly string _playerSymbol;

        public Minimax(string[] board, string aiSymbol = "O")
        {
            if (aiSymbol is not ("X" or "O")) throw new ArgumentException("AI symbol must be X or O", nameof(aiSymbol));
            _ticTacToe = new TicTacToe(board);
            _aiSymbol = aiSymbol;
            _playerSymbol = aiSymbol == "X" ? "O" : "X";
        }
        public int IsWinner()
        {
            var winner = GetWinner();
            return winner == _aiSymbol ? 10 : winner == _playerSymbol ? -10 : 0;
        }
        public bool IsMovePossible()
        {
            return _ticTacToe.IsMovePossible();
        }

        public int GetBestMove()
        {
            int bestVal = int.MinValue;
            int bestMove = -1;
            if (IsWinner() == 0)
            {
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (string.IsNullOrEmpty(_ticTacToe.Board[i, j]))
                        {
                            _ticTacToe.Board[i, j] = _aiSymbol;
                            int moveVal = MiniMaxFun(_ticTacToe.Board, 0, false);
                            _ticTacToe.Board[i, j] = String.Empty;

                            if (moveVal > bestVal)
                            {
                                bestMove = 3 * i + j;
                                bestVal = moveVal;
                            }
                        }
                    }
                }
            }
            return bestMove;
        }

       private int MiniMaxFun(string[,] board,int depth,bool isMaximizingPlayer)
       {
            
            int score=IsWinner();
            if (score!=0)
            {
                return score;
            }

            if(!_ticTacToe.IsMovePossible())
            {
                return 0;
            }

            if (isMaximizingPlayer)
            { 
                int bestVal = int.MinValue;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (string.IsNullOrEmpty(_ticTacToe.Board[i,j]))
                        {
                            _ticTacToe.Board[i, j] = _aiSymbol;
                            bestVal = Math.Max(bestVal, MiniMaxFun(board, depth + 1, !isMaximizingPlayer));
                            _ticTacToe.Board[i, j] = String.Empty;
                        }
                    }
                }
                return bestVal;
            }
            else
            {
                int bestVal = int.MaxValue;
                for (int i = 0; i < 3; i++)
                {
                    for (int j = 0; j < 3; j++)
                    {
                        if (string.IsNullOrEmpty(_ticTacToe.Board[i, j]))
                        {
                            _ticTacToe.Board[i, j] = _playerSymbol;
                            bestVal = Math.Min(bestVal, MiniMaxFun(board, depth + 1, !isMaximizingPlayer));
                            _ticTacToe.Board[i, j] = String.Empty;
                        }
                    }
                }
                return bestVal;
            }
        }

        public string? GetWinner()
        {
            for (var i = 0; i < 3; i++)
            {
                if (!string.IsNullOrEmpty(_ticTacToe.Board[i, 0]) && _ticTacToe.Board[i, 0] == _ticTacToe.Board[i, 1] && _ticTacToe.Board[i, 1] == _ticTacToe.Board[i, 2]) return _ticTacToe.Board[i, 0];
                if (!string.IsNullOrEmpty(_ticTacToe.Board[0, i]) && _ticTacToe.Board[0, i] == _ticTacToe.Board[1, i] && _ticTacToe.Board[1, i] == _ticTacToe.Board[2, i]) return _ticTacToe.Board[0, i];
            }
            if (!string.IsNullOrEmpty(_ticTacToe.Board[1, 1]) && ((_ticTacToe.Board[0, 0] == _ticTacToe.Board[1, 1] && _ticTacToe.Board[1, 1] == _ticTacToe.Board[2, 2]) || (_ticTacToe.Board[0, 2] == _ticTacToe.Board[1, 1] && _ticTacToe.Board[1, 1] == _ticTacToe.Board[2, 0]))) return _ticTacToe.Board[1, 1];
            return null;
        }

    }
}
