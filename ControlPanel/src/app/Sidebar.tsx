import type { ReactNode } from 'react';
import {
  CrosshairIcon,
  LayoutDashboardIcon,
  ServerIcon,
  TerminalIcon,
  UsersIcon,
} from '../components/Icons';
import type { PageId } from '../types/panel';
import styles from './Sidebar.module.css';

interface SidebarProps {
  activePage: PageId;
  onSelectPage: (page: PageId) => void;
  onlineServersCount: number;
  totalServersCount: number;
}

const NAV_ITEMS: { id: PageId; label: string; icon: ReactNode }[] = [
  { id: 'overview', label: 'Genel Bakış', icon: <LayoutDashboardIcon /> },
  { id: 'servers', label: 'Oyun Sunucuları', icon: <ServerIcon /> },
  { id: 'matches', label: 'Aktif Maçlar', icon: <CrosshairIcon /> },
  { id: 'players', label: 'Oyuncular', icon: <UsersIcon /> },
  { id: 'logs', label: 'Canlı Loglar', icon: <TerminalIcon /> },
];

export function Sidebar({
  activePage,
  onSelectPage,
  onlineServersCount,
  totalServersCount,
}: SidebarProps) {
  return (
    <aside className={styles.sidebar}>
      <div className={styles.top}>
        <div className={styles.brand}>
          <span className={styles.brandTitle}>LOST ISLAND</span>
          <span className={styles.brandSub}>AURA Control Panel</span>
        </div>

        <nav className={styles.nav}>
          {NAV_ITEMS.map((item) => {
            const isActive = item.id === activePage;
            return (
              <button
                key={item.id}
                onClick={() => onSelectPage(item.id)}
                className={`${styles.navItem} ${isActive ? styles.active : ''}`}
              >
                {item.icon}
                <span>{item.label}</span>
              </button>
            );
          })}
        </nav>
      </div>

      <div className={styles.footer}>
        <div>Mimari: Mirror + KCP</div>
        <div>
          Sunucular: {onlineServersCount}/{totalServersCount} Aktif
        </div>
      </div>
    </aside>
  );
}
