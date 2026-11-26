export type Player = "X" | "O";
export type Cell = Player | "";
export type Board = Cell[];
export type GameMode = "twoPlayers" | "ai";

export type GameResult = {
  winner: Player | null;
  winningLine: number[];
  isFinished: boolean;
};
