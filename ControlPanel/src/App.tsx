import { useEffect, useState } from 'react';
import styles from './App.module.css';
import { Sidebar } from './app/Sidebar';
import { Badge } from './components/Badge';
import {
  INITIAL_LOGS,
  INITIAL_MATCHES,
  INITIAL_PLAYERS,
  INITIAL_SERVERS,
} from './data/mockData';
import { LogsPage } from './pages/LogsPage';
import { MatchesPage } from './pages/MatchesPage';
import { OverviewPage } from './pages/OverviewPage';
import { PlayersPage } from './pages/PlayersPage';
import { ServersPage } from './pages/ServersPage';
import type {
  ActiveMatch,
  GameMode,
  GameServer,
  LogEntry,
  LogLevel,
  PageId,
  PlayerSession,
} from './types/panel';

const PAGE_TITLES: Record<PageId, string> = {
  overview: 'Genel Bakış',
  servers: 'Oyun Sunucuları',
  matches: 'Aktif Maçlar',
  players: 'Oyuncu & Bot Yönetimi',
  logs: 'Canlı Sistem Logları',
};

const SIMULATED_EVENTS: { level: LogLevel; source: string; message: string }[] = [
  { level: 'INFO', source: 'TR-Istanbul-01', message: 'AURA Çevreleme Alanı daralıyor: yeni güvenli bölge senkronize edildi.' },
  { level: 'INFO', source: 'EU-West-01', message: 'İz Taraması yeteneği doğrulandı (Server-Authoritative).' },
  { level: 'WARN', source: 'NA-East-01', message: 'KCP paket yeniden iletim oranı %1.4 seviyesinde.' },
  { level: 'INFO', source: 'Matchmaker', message: 'Yeni Squad lobisi için 20/20 oyuncu eşleştirildi.' },
];

function nowTime(): string {
  return new Date().toTimeString().slice(0, 8);
}

export default function App() {
  const [activePage, setActivePage] = useState<PageId>('overview');
  const [servers, setServers] = useState<GameServer[]>(INITIAL_SERVERS);
  const [matches, setMatches] = useState<ActiveMatch[]>(INITIAL_MATCHES);
  const [players, setPlayers] = useState<PlayerSession[]>(INITIAL_PLAYERS);
  const [logs, setLogs] = useState<LogEntry[]>(INITIAL_LOGS);
  const [liveStream, setLiveStream] = useState(true);

  function appendLog(level: LogLevel, source: string, message: string) {
    const entry: LogEntry = {
      id: `log-${Date.now()}-${Math.random().toString(36).slice(2, 6)}`,
      timestamp: nowTime(),
      level,
      source,
      message,
    };
    setLogs((prev) => [entry, ...prev].slice(0, 100));
  }

  // Maç sürelerini her saniye güncelle
  useEffect(() => {
    const timer = window.setInterval(() => {
      setMatches((prev) =>
        prev.map((m) => ({ ...m, elapsedSeconds: m.elapsedSeconds + 1 }))
      );
    }, 1000);
    return () => window.clearInterval(timer);
  }, []);

  // Canlı log akışı simülasyonu
  useEffect(() => {
    if (!liveStream) return;
    const timer = window.setInterval(() => {
      const sample =
        SIMULATED_EVENTS[Math.floor(Math.random() * SIMULATED_EVENTS.length)];
      appendLog(sample.level, sample.source, sample.message);
    }, 6000);
    return () => window.clearInterval(timer);
  }, [liveStream]);

  function handleToggleServer(id: string) {
    setServers((prev) =>
      prev.map((srv) => {
        if (srv.id !== id) return srv;
        const nextStatus = srv.status === 'online' ? 'offline' : 'online';
        appendLog(
          nextStatus === 'online' ? 'INFO' : 'WARN',
          srv.name,
          nextStatus === 'online'
            ? `Dedicated server port ${srv.port} üzerinde başlatıldı.`
            : 'Dedicated server yönetici tarafından durduruldu.'
        );
        return {
          ...srv,
          status: nextStatus,
          players: nextStatus === 'offline' ? 0 : srv.players,
          tickRate: nextStatus === 'online' ? 60 : 0,
          cpuUsage: nextStatus === 'online' ? 28 : 0,
        };
      })
    );
  }

  function handleRestartServer(id: string) {
    const target = servers.find((s) => s.id === id);
    if (!target) return;
    appendLog('WARN', target.name, 'Sunucu yeniden başlatma sinyali gönderildi.');
  }

  function handleCreateServer(payload: {
    name: string;
    region: GameServer['region'];
    mode: GameMode;
    port: number;
    maxPlayers: number;
  }) {
    const newServer: GameServer = {
      id: `srv-${Date.now()}`,
      name: payload.name,
      region: payload.region,
      map: 'AURA-01',
      mode: payload.mode,
      port: payload.port,
      players: 0,
      maxPlayers: payload.maxPlayers,
      tickRate: 60,
      cpuUsage: 18,
      status: 'online',
    };
    setServers((prev) => [newServer, ...prev]);
    appendLog(
      'INFO',
      newServer.name,
      `Yeni ${newServer.mode} sunucusu (${newServer.region}, KCP :${newServer.port}) başlatıldı.`
    );
  }

  function handleAdvancePhase(matchId: string) {
    setMatches((prev) =>
      prev.map((m) => {
        if (m.id !== matchId || m.phase >= 5) return m;
        const nextPhase = (m.phase + 1) as ActiveMatch['phase'];
        appendLog(
          'INFO',
          m.serverName,
          `Maç #${m.id} manuel olarak Faz ${nextPhase} aşamasına geçirildi.`
        );
        return {
          ...m,
          phase: nextPhase,
          status: nextPhase === 5 ? 'final_circle' : 'in_progress',
        };
      })
    );
  }

  function handleTerminateMatch(matchId: string) {
    const target = matches.find((m) => m.id === matchId);
    setMatches((prev) => prev.filter((m) => m.id !== matchId));
    if (target) {
      appendLog(
        'ERROR',
        target.serverName,
        `Maç #${target.id} yönetici tarafından sonlandırıldı.`
      );
    }
  }

  function handleKickPlayer(playerId: string) {
    const target = players.find((p) => p.id === playerId);
    setPlayers((prev) => prev.filter((p) => p.id !== playerId));
    if (target) {
      appendLog(
        'WARN',
        target.serverName,
        `${target.nickname} sunucudan atıldı (Kick).`
      );
    }
  }

  function handleBanPlayer(playerId: string) {
    const target = players.find((p) => p.id === playerId);
    setPlayers((prev) => prev.filter((p) => p.id !== playerId));
    if (target) {
      appendLog(
        'ERROR',
        target.serverName,
        `${target.nickname} kalıcı olarak yasaklandı (Ban).`
      );
    }
  }

  const onlineCount = servers.filter((s) => s.status === 'online').length;

  return (
    <div className={styles.layout}>
      <Sidebar
        activePage={activePage}
        onSelectPage={setActivePage}
        onlineServersCount={onlineCount}
        totalServersCount={servers.length}
      />

      <div className={styles.contentWrap}>
        <header className={styles.topbar}>
          <h1 className={styles.pageTitle}>{PAGE_TITLES[activePage]}</h1>
          <div className={styles.topbarRight}>
            <Badge tone="info" withDot>
              AURA-01 Simülasyon
            </Badge>
          </div>
        </header>

        <main className={styles.main}>
          {activePage === 'overview' && (
            <OverviewPage
              servers={servers}
              matches={matches}
              players={players}
              logs={logs}
              onNavigate={setActivePage}
            />
          )}

          {activePage === 'servers' && (
            <ServersPage
              servers={servers}
              onToggleStatus={handleToggleServer}
              onRestartServer={handleRestartServer}
              onCreateServer={handleCreateServer}
            />
          )}

          {activePage === 'matches' && (
            <MatchesPage
              matches={matches}
              onAdvancePhase={handleAdvancePhase}
              onTerminateMatch={handleTerminateMatch}
            />
          )}

          {activePage === 'players' && (
            <PlayersPage
              players={players}
              onKickPlayer={handleKickPlayer}
              onBanPlayer={handleBanPlayer}
            />
          )}

          {activePage === 'logs' && (
            <LogsPage
              logs={logs}
              liveStream={liveStream}
              onToggleLiveStream={() => setLiveStream((prev) => !prev)}
              onClearLogs={() => setLogs([])}
            />
          )}
        </main>
      </div>
    </div>
  );
}
