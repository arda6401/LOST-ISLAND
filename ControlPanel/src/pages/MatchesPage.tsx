import { Badge } from '../components/Badge';
import shared from '../styles/shared.module.css';
import type { ActiveMatch } from '../types/panel';

interface MatchesPageProps {
  matches: ActiveMatch[];
  onAdvancePhase: (matchId: string) => void;
  onTerminateMatch: (matchId: string) => void;
}

function formatDuration(seconds: number): string {
  const mins = Math.floor(seconds / 60);
  const secs = seconds % 60;
  return `${String(mins).padStart(2, '0')}:${String(secs).padStart(2, '0')}`;
}

export function MatchesPage({
  matches,
  onAdvancePhase,
  onTerminateMatch,
}: MatchesPageProps) {
  return (
    <div className={shared.page}>
      <div className={shared.tableWrap}>
        <table className={shared.table}>
          <thead>
            <tr>
              <th>Maç ID</th>
              <th>Sunucu</th>
              <th>Mod / Harita</th>
              <th>AURA Çevreleme Fazı</th>
              <th>Hayatta Kalan</th>
              <th>Süre</th>
              <th>Durum</th>
              <th>Yönetim</th>
            </tr>
          </thead>
          <tbody>
            {matches.length === 0 ? (
              <tr>
                <td colSpan={8} className={shared.empty}>
                  Şu anda aktif maç bulunmuyor.
                </td>
              </tr>
            ) : (
              matches.map((match) => (
                <tr key={match.id}>
                  <td className={shared.mono}>
                    <strong>#{match.id}</strong>
                  </td>
                  <td>{match.serverName}</td>
                  <td>
                    <Badge tone="info">{match.mode}</Badge>{' '}
                    <span className={shared.muted}>{match.map}</span>
                  </td>
                  <td>
                    <strong>Faz {match.phase} / 5</strong>
                  </td>
                  <td className={shared.mono}>
                    {match.alivePlayers} / {match.totalPlayers}
                  </td>
                  <td className={shared.mono}>{formatDuration(match.elapsedSeconds)}</td>
                  <td>
                    <Badge
                      tone={match.status === 'final_circle' ? 'warning' : 'success'}
                      withDot
                    >
                      {match.status === 'final_circle' ? 'Final Çevreleme' : 'Devam Ediyor'}
                    </Badge>
                  </td>
                  <td>
                    <div className={shared.actions}>
                      <button
                        className={shared.btn}
                        disabled={match.phase >= 5}
                        onClick={() => onAdvancePhase(match.id)}
                      >
                        Faz İlerlet
                      </button>
                      <button
                        className={`${shared.btn} ${shared.btnDanger}`}
                        onClick={() => onTerminateMatch(match.id)}
                      >
                        Maçı Bitir
                      </button>
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
