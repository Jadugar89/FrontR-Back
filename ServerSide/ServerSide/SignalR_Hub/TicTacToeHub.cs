using Microsoft.AspNetCore.SignalR;
using ServerSide.Models;
using ServerSide.TicTacToe;

namespace ServerSide.SignalR_Hub;

public class TicTacToeHub : Hub
{
    public Task<int> GetNextMove(TicTacToe_Message message)
    {
        ValidateSymbols(message);
        return Task.FromResult(new Minimax(message.Board, message.AiSymbol).GetBestMove());
    }

    public Task<TicTacToe_Responde> GetGameStatus(TicTacToe_Message message)
    {
        ValidateSymbols(message);
        var minimax = new Minimax(message.Board, message.AiSymbol);
        var winner = minimax.GetWinner();

        return Task.FromResult(new TicTacToe_Responde
        {
            Winner = winner,
            IsFinished = winner is not null || !minimax.IsMovePossible()
        });
    }

    private static void ValidateSymbols(TicTacToe_Message message)
    {
        if (message is null) throw new HubException("Request is required.");
        if (message.PlayerSymbol is not ("X" or "O") || message.AiSymbol is not ("X" or "O") || message.PlayerSymbol == message.AiSymbol)
            throw new HubException("Player and AI symbols must be different X/O values.");
    }
}
