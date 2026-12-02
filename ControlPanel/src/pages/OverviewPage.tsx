import { Badge } from '../components/Badge';
import {
  CrosshairIcon,
  ServerIcon,
  TerminalIcon,
  UsersIcon,
} from '../components/Icons';
import { StatCard } from '../components/StatCard';
import { OPERATOR_META } from '../data/mockData';
import shared from '../styles/shared.module.css';
import type {
  ActiveMatch,
  GameServer,
  LogEntry,
  OperatorId,
  PageId,
  PlayerSession,
} from '../types/panel';

interface OverviewPageProps {
  servers: GameServer[];
  matches: ActiveMatch[];
  players: PlayerSession[];
  logs: LogEntry[];
  onNavigate: (page: PageId) => void;
}

export function OverviewPage({
  servers,
  matches,
  players,
  logs,
  onNavigate,
}: OverviewPageProps) {
  const onlineServers = servers.filter((s) => s.status === 'online');
  const totalPlayers = onlineServers.reduce((acc, s) => acc + s.players, 0);
  const totalCapacity = onlineServers.reduce((acc, s) => acc + s.maxPlayers, 0);
  const avgCpu =
    onlineServers.length > 0
      ? Math.round(onlineServers.reduce((acc, s) => acc + s.cpuUsage, 0) / onlineServers.length)
      : 0;

  const operatorIds = Object.keys(OPERATOR_META) as OperatorId[];
  const operatorCounts = operatorIds.map((op) => ({
    id: op,
    meta: OPERATOR_META[op],
    count: players.filter((p) => p.operator === op).length,
  }));

  return (
    <div className={shared.page}>
      <div className={shared.statsGrid}>
        <StatCard
          label="Aktif Sunucular"
          value={`${onlineServers.length} / ${servers.length}`}
          hint="Mirror + KCP Dedicated"
          icon={<ServerIcon />}
        />
        <StatCard
          label="Çevrimiçi Oyuncu"
          value={totalPlayers}
          hint={`Toplam kapasite: ${totalCapacity} slot`}
          icon={<UsersIcon />}
        />
        <StatCard
          label="Canlı Maçlar"
          value={matches.length}
          hint="AURA-01 Saha İstasyonu"
          icon={<CrosshairIcon />}
        />
        <StatCard
          label="Ortalama Sunucu CPU"
          value={`%${avgCpu}`}
          hint="60Hz Sunucu Otoriteli Tick"
          icon={<TerminalIcon />}
        />
      </div>

      <div className={shared.splitGrid}>
        <section className={shared.panelCard}>
          <div className={shared.panelHeader}>
            <h2 className={shared.panelTitle}>Sunucu Kapasite ve Yük Durumu</h2>
            <button className={shared.btn} onClick={() => onNavigate('servers')}>
              Tümünü Yönet
            </button>
          </div>

          <div style={{ display: 'flex', flexDirection: 'column', gap: '14px' }}>
            {servers.map((srv) => {
              const fillPct = srv.maxPlayers > 0 ? Math.round((srv.players / srv.maxPlayers) * 100) : 0;
              return (
                <div key={srv.id} style={{ display: 'flex', flexDirection: 'column', gap: '6px' }}>
                  <div style={{ display: 'flex', justifyContent: 'space-between', alignItems: 'center' }}>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '10px' }}>
                      <strong>{srv.name}</strong>
                      <span className={shared.muted}>{srv.mode}</span>
                    </div>
                    <div style={{ display: 'flex', alignItems: 'center', gap: '12px' }}>
                      <span className={shared.muted}>
                        {srv.players}/{srv.maxPlayers} oyuncu
                      </span>
                      <Badge
                        tone={srv.status === 'online' ? 'success' : 'danger'}
                        withDot
                      >
                        {srv.status === 'online' ? 'Çevrimiçi' : 'Kapalı'}
                      </Badge>
                    </div>
                  </div>
                  <div className={shared.progressTrack}>
                    <div
                      className={shared.progressFill}
                      style={{
                        width: `${fillPct}%`,
                        backgroundColor:
                          fillPct >= 90 ? 'var(--warning)' : 'var(--accent)',
                      }}
                    />
                  </div>
                </div>
              );
            })}
          </div>
        </section>

        <section className={shared.panelCard}>
          <div className={shared.panelHeader}>
            <h2 className={shared.panelTitle}>Operatör Dağılımı</h2>
            <button className={shared.btn} onClick={() => onNavigate('players')}>
              Oyuncular
            </button>
          </div>

          <div style={{ display: 'flex', flexDirection: 'column', gap: '12px' }}>
            {operatorCounts.map(({ id, meta, count }) => (
              <div
                key={id}
                style={{
                  display: 'flex',
                  alignItems: 'center',
                  justifyContent: 'space-between',
                  padding: '10px 12px',
                  borderRadius: 'var(--radius-md)',
                  backgroundColor: 'var(--bg-elevated)',
                }}
              >
                <div>
                  <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                    <span
                      style={{
                        width: 8,
                        height: 8,
                        borderRadius: '50%',
                        backgroundColor: meta.color,
                      }}
                    />
                    <strong>{id}</strong>
                  </div>
                  <div className={shared.muted}>{meta.role}</div>
                </div>
                <Badge tone="neutral">{count} aktif</Badge>
              </div>
            ))}
          </div>
        </section>
      </div>

      <section className={shared.panelCard}>
        <div className={shared.panelHeader}>
          <h2 className={shared.panelTitle}>Son Sistem Olayları</h2>
          <button className={shared.btn} onClick={() => onNavigate('logs')}>
            Canlı Terminali Aç
          </button>
        </div>

        <div style={{ display: 'flex', flexDirection: 'column', gap: '8px' }}>
          {logs.slice(0, 4).map((log) => (
            <div
              key={log.id}
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: '12px',
                padding: '8px 12px',
                borderRadius: 'var(--radius-sm)',
                backgroundColor: 'var(--bg-base)',
                fontSize: '13px',
              }}
            >
              <span className={`${shared.muted} ${shared.mono}`}>{log.timestamp}</span>
              <Badge
                tone={
                  log.level === 'ERROR'
                    ? 'danger'
                    : log.level === 'WARN'
                      ? 'warning'
                      : 'info'
                }
              >
                {log.level}
              </Badge>
              <strong style={{ minWidth: 120 }}>{log.source}</strong>
              <span style={{ color: 'var(--text-secondary)' }}>{log.message}</span>
            </div>
          ))}
        </div>
      </section>
    </div>
  );
}
