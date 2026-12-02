export type PageId = 'overview' | 'servers' | 'matches' | 'players' | 'logs';

export type ServerStatus = 'online' | 'starting' | 'offline';
export type GameMode = 'Solo' | 'Duo' | 'Squad';
export type OperatorId = 'İZ' | 'KİLİT' | 'AKS' | 'EKO';
export type LogLevel = 'INFO' | 'WARN' | 'ERROR';

export interface GameServer {
  id: string;
  name: string;
  region: 'TR-IST' | 'EU-WEST' | 'EU-NORTH' | 'NA-EAST';
  map: string;
  mode: GameMode;
  port: number;
  players: number;
  maxPlayers: number;
  tickRate: number;
  cpuUsage: number;
  status: ServerStatus;
}

export interface ActiveMatch {
  id: string;
  serverName: string;
  mode: GameMode;
  map: string;
  phase: 1 | 2 | 3 | 4 | 5;
  alivePlayers: number;
  totalPlayers: number;
  elapsedSeconds: number;
  status: 'in_progress' | 'final_circle';
}

export interface PlayerSession {
  id: string;
  nickname: string;
  serverName: string;
  operator: OperatorId;
  kills: number;
  pingMs: number;
  isBot: boolean;
  status: 'alive' | 'eliminated' | 'spectating';
}

export interface LogEntry {
  id: string;
  timestamp: string;
  level: LogLevel;
  source: string;
  message: string;
}
