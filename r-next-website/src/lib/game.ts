import type { Board, Cell, GameResult, Player } from "@/types/game";

const WINNING_LINES = [
  [0, 1, 2],
  [3, 4, 5],
  [6, 7, 8],
  [0, 3, 6],
  [1, 4, 7],
  [2, 5, 8],
  [0, 4, 8],
  [2, 4, 6],
] as const;

export function getGameResult(board: Board): GameResult {
  const winningLine = WINNING_LINES.find(([a, b, c]) => Boolean(board[a]) && board[a] === board[b] && board[a] === board[c]);
  const winner = winningLine ? board[winningLine[0]] as Player : null;

  return {
    winner,
    winningLine: winningLine ? [...winningLine] : [],
    isFinished: winner !== null || board.every(Boolean),
  };
}

export function getAvailableMoves(board: Board): number[] {
  return board.flatMap((cell, index) => (cell === "" ? [index] : []));
}

export function createEmptyBoard(): Board {
  return Array<Cell>(9).fill("");
}

export function getOtherPlayer(player: Player): Player {
  return player === "X" ? "O" : "X";
}
