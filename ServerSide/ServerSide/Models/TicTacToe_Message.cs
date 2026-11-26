namespace ServerSide.Models
{
    public class TicTacToe_Message
    {
        public string[] Board { get; set; } = Array.Empty<string>();
        public string PlayerSymbol { get; set; } = "X";
        public string AiSymbol { get; set; } = "O";
    }
}
