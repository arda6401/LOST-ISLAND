import { useState } from 'react';
import { Badge } from '../components/Badge';
import { SearchIcon } from '../components/Icons';
import shared from '../styles/shared.module.css';
import type { LogEntry, LogLevel } from '../types/panel';

interface LogsPageProps {
  logs: LogEntry[];
  liveStream: boolean;
  onToggleLiveStream: () => void;
  onClearLogs: () => void;
}

export function LogsPage({
  logs,
  liveStream,
  onToggleLiveStream,
  onClearLogs,
}: LogsPageProps) {
  const [search, setSearch] = useState('');
  const [levelFilter, setLevelFilter] = useState<'ALL' | LogLevel>('ALL');

  const filtered = logs.filter((log) => {
    const matchesLevel = levelFilter === 'ALL' || log.level === levelFilter;
    const matchesSearch =
      log.message.toLowerCase().includes(search.toLowerCase()) ||
      log.source.toLowerCase().includes(search.toLowerCase());
    return matchesLevel && matchesSearch;
  });

  return (
    <div className={shared.page}>
      <div className={shared.toolbar}>
        <div className={shared.filters}>
          <div className={shared.searchBox}>
            <SearchIcon />
            <input
              type="text"
              placeholder="Log veya kaynak ara..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>

          <select
            className={shared.select}
            value={levelFilter}
            onChange={(e) => setLevelFilter(e.target.value as 'ALL' | LogLevel)}
          >
            <option value="ALL">Tüm Seviyeler</option>
            <option value="INFO">INFO</option>
            <option value="WARN">WARN</option>
            <option value="ERROR">ERROR</option>
          </select>
        </div>

        <div className={shared.actions}>
          <button
            className={`${shared.btn} ${liveStream ? shared.btnPrimary : ''}`}
            onClick={onToggleLiveStream}
          >
            {liveStream ? 'Canlı Akış: Açık' : 'Canlı Akış: Duraklatıldı'}
          </button>
          <button className={shared.btn} onClick={onClearLogs}>
            Temizle
          </button>
        </div>
      </div>

      <div
        className={shared.panelCard}
        style={{
          backgroundColor: '#070a10',
          fontFamily: 'ui-monospace, SFMono-Regular, Menlo, Monaco, Consolas, monospace',
          fontSize: '13px',
          minHeight: '380px',
          maxHeight: '560px',
          overflowY: 'auto',
          gap: '10px',
        }}
      >
        {filtered.length === 0 ? (
          <div className={shared.empty}>Gösterilecek log kaydı yok.</div>
        ) : (
          filtered.map((log) => (
            <div
              key={log.id}
              style={{
                display: 'flex',
                alignItems: 'center',
                gap: '12px',
                padding: '6px 8px',
                borderRadius: 'var(--radius-sm)',
                backgroundColor: 'rgba(255, 255, 255, 0.02)',
              }}
            >
              <span className={shared.muted}>[{log.timestamp}]</span>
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
              <span style={{ color: 'var(--accent)', minWidth: 130 }}>{log.source}</span>
              <span style={{ color: 'var(--text-primary)' }}>{log.message}</span>
            </div>
          ))
        )}
      </div>
    </div>
  );
}
