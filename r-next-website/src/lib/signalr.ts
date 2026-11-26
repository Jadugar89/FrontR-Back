import { HubConnectionBuilder, LogLevel, type HubConnection } from "@microsoft/signalr";

export function createGameConnection(): HubConnection {
  const baseUrl = process.env.NEXT_PUBLIC_API_URL;
  if (!baseUrl) throw new Error("NEXT_PUBLIC_API_URL is not configured");

  return new HubConnectionBuilder()
    .withUrl(`${baseUrl}/hubs/TicTacToe`)
    .configureLogging(LogLevel.Warning)
    .withAutomaticReconnect()
    .build();
}
