import { useState, type FormEvent } from 'react';
import { Badge } from '../components/Badge';
import { PlusIcon, SearchIcon } from '../components/Icons';
import { Modal } from '../components/Modal';
import shared from '../styles/shared.module.css';
import type { GameMode, GameServer, ServerStatus } from '../types/panel';

interface ServersPageProps {
  servers: GameServer[];
  onToggleStatus: (id: string) => void;
  onRestartServer: (id: string) => void;
  onCreateServer: (payload: {
    name: string;
    region: GameServer['region'];
    mode: GameMode;
    port: number;
    maxPlayers: number;
  }) => void;
}

export function ServersPage({
  servers,
  onToggleStatus,
  onRestartServer,
  onCreateServer,
}: ServersPageProps) {
  const [search, setSearch] = useState('');
  const [statusFilter, setStatusFilter] = useState<'all' | ServerStatus>('all');
  const [modalOpen, setModalOpen] = useState(false);

  const [name, setName] = useState('TR-Istanbul-02');
  const [region, setRegion] = useState<GameServer['region']>('TR-IST');
  const [mode, setMode] = useState<GameMode>('Squad');
  const [port, setPort] = useState(7781);
  const [maxPlayers, setMaxPlayers] = useState(20);

  const filtered = servers.filter((srv) => {
    const matchesSearch =
      srv.name.toLowerCase().includes(search.toLowerCase()) ||
      srv.region.toLowerCase().includes(search.toLowerCase());
    const matchesStatus = statusFilter === 'all' || srv.status === statusFilter;
    return matchesSearch && matchesStatus;
  });

  function handleSubmit(e: FormEvent) {
    e.preventDefault();
    if (!name.trim()) return;
    onCreateServer({
      name: name.trim(),
      region,
      mode,
      port: Number(port) || 7781,
      maxPlayers: Number(maxPlayers) || 20,
    });
    setModalOpen(false);
    setPort((prev) => prev + 1);
  }

  return (
    <div className={shared.page}>
      <div className={shared.toolbar}>
        <div className={shared.filters}>
          <div className={shared.searchBox}>
            <SearchIcon />
            <input
              type="text"
              placeholder="Sunucu veya bölge ara..."
              value={search}
              onChange={(e) => setSearch(e.target.value)}
            />
          </div>

          <select
            className={shared.select}
            value={statusFilter}
            onChange={(e) => setStatusFilter(e.target.value as 'all' | ServerStatus)}
          >
            <option value="all">Tüm Durumlar</option>
            <option value="online">Çevrimiçi</option>
            <option value="offline">Kapalı</option>
          </select>
        </div>

        <button
          className={`${shared.btn} ${shared.btnPrimary}`}
          onClick={() => setModalOpen(true)}
        >
          <PlusIcon />
          Yeni Sunucu Başlat
        </button>
      </div>

      <div className={shared.tableWrap}>
        <table className={shared.table}>
          <thead>
            <tr>
              <th>Sunucu</th>
              <th>Bölge / Port</th>
              <th>Mod</th>
              <th>Oyuncu</th>
              <th>Tick / CPU</th>
              <th>Durum</th>
              <th>İşlemler</th>
            </tr>
          </thead>
          <tbody>
            {filtered.length === 0 ? (
              <tr>
                <td colSpan={7} className={shared.empty}>
                  Filtreye uyan oyun sunucusu bulunamadı.
                </td>
              </tr>
            ) : (
              filtered.map((srv) => (
                <tr key={srv.id}>
                  <td>
                    <strong>{srv.name}</strong>
                    <div className={shared.muted}>Harita: {srv.map}</div>
                  </td>
                  <td>
                    <div>{srv.region}</div>
                    <div className={`${shared.muted} ${shared.mono}`}>KCP :{srv.port}</div>
                  </td>
                  <td>
                    <Badge tone="info">{srv.mode}</Badge>
                  </td>
                  <td className={shared.mono}>
                    {srv.players} / {srv.maxPlayers}
                  </td>
                  <td className={shared.mono}>
                    {srv.status === 'online' ? `${srv.tickRate}Hz · %${srv.cpuUsage}` : '—'}
                  </td>
                  <td>
                    <Badge
                      tone={srv.status === 'online' ? 'success' : 'danger'}
                      withDot
                    >
                      {srv.status === 'online' ? 'Çevrimiçi' : 'Kapalı'}
                    </Badge>
                  </td>
                  <td>
                    <div className={shared.actions}>
                      <button
                        className={shared.btn}
                        onClick={() => onToggleStatus(srv.id)}
                      >
                        {srv.status === 'online' ? 'Durdur' : 'Başlat'}
                      </button>
                      <button
                        className={shared.btn}
                        disabled={srv.status !== 'online'}
                        onClick={() => onRestartServer(srv.id)}
                      >
                        Yeniden Başlat
                      </button>
                    </div>
                  </td>
                </tr>
              ))
            )}
          </tbody>
        </table>
      </div>

      <Modal
        title="Yeni Dedicated Sunucu Başlat"
        open={modalOpen}
        onClose={() => setModalOpen(false)}
      >
        <form className={shared.form} onSubmit={handleSubmit}>
          <div className={shared.field}>
            <label>Sunucu Adı</label>
            <input
              className={shared.input}
              value={name}
              onChange={(e) => setName(e.target.value)}
              required
            />
          </div>

          <div className={shared.field}>
            <label>Bölge</label>
            <select
              className={shared.select}
              value={region}
              onChange={(e) => setRegion(e.target.value as GameServer['region'])}
            >
              <option value="TR-IST">TR-IST (İstanbul)</option>
              <option value="EU-WEST">EU-WEST (Frankfurt)</option>
              <option value="EU-NORTH">EU-NORTH (Stockholm)</option>
              <option value="NA-EAST">NA-EAST (Virginia)</option>
            </select>
          </div>

          <div className={shared.field}>
            <label>Oyun Modu</label>
            <select
              className={shared.select}
              value={mode}
              onChange={(e) => setMode(e.target.value as GameMode)}
            >
              <option value="Solo">Solo</option>
              <option value="Duo">Duo</option>
              <option value="Squad">Squad</option>
            </select>
          </div>

          <div style={{ display: 'grid', gridTemplateColumns: '1fr 1fr', gap: '12px' }}>
            <div className={shared.field}>
              <label>KCP Port</label>
              <input
                type="number"
                className={shared.input}
                value={port}
                onChange={(e) => setPort(Number(e.target.value))}
              />
            </div>

            <div className={shared.field}>
              <label>Maksimum Oyuncu</label>
              <input
                type="number"
                className={shared.input}
                value={maxPlayers}
                min={2}
                max={60}
                onChange={(e) => setMaxPlayers(Number(e.target.value))}
              />
            </div>
          </div>

          <div className={shared.formActions}>
            <button
              type="button"
              className={shared.btn}
              onClick={() => setModalOpen(false)}
            >
              İptal
            </button>
            <button type="submit" className={`${shared.btn} ${shared.btnPrimary}`}>
              Sunucuyu Başlat
            </button>
          </div>
        </form>
      </Modal>
    </div>
  );
}
