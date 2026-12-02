import { useState } from 'react';
import { Badge } from '../components/Badge';
import { SearchIcon } from '../components/Icons';
import { OPERATOR_META } from '../data/mockData';
import shared from '../styles/shared.module.css';
import type { OperatorId, PlayerSession } from '../types/panel';

interface PlayersPageProps {
  players: PlayerSession[];
  onKickPlayer: (playerId: string) => void;
  onBanPlayer: (playerId: string) => void;
}

export function PlayersPage({
  players,
  onKickPlayer,
  onBanPlayer,
}: PlayersPageProps) {
  const [search, setSearch] = useState('');
  const [operatorFilter, setOperatorFilter] = useState<'all' | OperatorId>('all');

  const filtered = players.filter((p) => {
    const matchesSearch =
      p.nickname.toLowerCase().includes(search.toLowerCase()) ||
      p.serverName.toLowerCase().includes(search.toLowerCase());
    const matchesOp = operatorFilter === 'all' || p.operator === operatorFilter;
    return matchesSearch && matchesOp;
  });

  return (
    <div className={shared.page}>
      <div className={shared.toolbar}>
        <div className={shared.filters}>
          <div className={shared.searchBox}>
            <SearchIcon />
            <input
              type="text"
              placeholder="Oyuncu adı veya sunucu ara..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>

          <select
            className={shared.select}
            value={operatorFilter}
            onChange={(e) => setOperatorFilter(e.target.value as 'all' | OperatorId)}
          >
            <option value="all">Tüm Operatörler</option>
            <option value="İZ">İZ (Keşif)</option>
            <option value="KİLİT">KİLİT (Savunma)</option>
            <option value="AKS">AKS (Hareketlilik)</option>
            <option value="EKO">EKO (Aldatma)</option>
          </select>
        </div>

        <span className={shared.muted}>Toplam {filtered.length} kayıt gösteriliyor</span>
      </div>

      <div className={shared.tableWrap}>
        <table className={shared.table}>
          <thead>
            <tr>
              <th>Oyuncu</th>
              <th>Sunucu</th>
              <th>Operatör</th>
              <th>Skor</th>
              <th>Ping</th>
              <th>Durum</th>
              <th>Moderasyon</th>
            </tr>
          </thead>
          <tbody>
            {filtered.length === 0 ? (
              <tr>
                <td colSpan={7} className={shared.empty}>
                  Eşleşen oyuncu bulunamadı.
                </td>
              </tr>
            ) : (
              filtered.map((player) => {
                const opMeta = OPERATOR_META[player.operator];
                return (
                  <tr key={player.id}>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <strong>{player.nickname}</strong>
                        {player.isBot && <Badge tone="neutral">BOT</Badge>}
                      </div>
                    </td>
                    <td>{player.serverName}</td>
                    <td>
                      <div style={{ display: 'flex', alignItems: 'center', gap: '8px' }}>
                        <span
                          style={{
                            width: 8,
                            height: 8,
                            borderRadius: '50%',
                            backgroundColor: opMeta.color,
                          }}
                        />
                        <span>{player.operator}</span>
                      </div>
                    </td>
                    <td className={shared.mono}>{player.kills}</td>
                    <td className={shared.mono}>
                      <span
                        style={{
                          color:
                            player.pingMs > 80
                              ? 'var(--warning)'
                              : 'var(--text-secondary)',
                        }}
                      >
                        {player.pingMs} ms
                      </span>
                    </td>
                    <td>
                      <Badge
                        tone={
                          player.status === 'alive'
                            ? 'success'
                            : player.status === 'spectating'
                              ? 'info'
                              : 'neutral'
                        }
                      >
                        {player.status === 'alive'
                          ? 'Hayatta'
                          : player.status === 'spectating'
                            ? 'İzleyici'
                            : 'Elendi'}
                      </Badge>
                    </td>
                    <td>
                      <div className={shared.actions}>
                        <button
                          className={shared.btn}
                          onClick={() => onKickPlayer(player.id)}
                        >
                          Kick
                        </button>
                        <button
                          className={`${shared.btn} ${shared.btnDanger}`}
                          onClick={() => onBanPlayer(player.id)}
                        >
                          Ban
                        </button>
                      </div>
                    </td>
                  </tr>
                );
              })
            )}
          </tbody>
        </table>
      </div>
    </div>
  );
}
