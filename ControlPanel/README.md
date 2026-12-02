# LOST ISLAND — Control Panel

LOST ISLAND sunucularını, maçlarını, oyuncularını ve sistem loglarını izlemek için hazırlanmış React + TypeScript + Vite tabanlı yönetim paneli.

> **Durum:** Arayüz iskeleti. Veriler `src/data/mockData.ts` içindeki örnek kayıtlardan gelir; gerçek backend API'sine, maç eşleştirmeye veya sunucu tahsisine bağlı değildir.

## Sayfalar

- **Genel Bakış:** Sunucu, maç, oyuncu ve log özetleri.
- **Oyun Sunucuları:** Sunucu listesi, açma/kapatma, yeniden başlatma ve yeni sunucu oluşturma (simülasyon).
- **Aktif Maçlar:** Maç fazı ilerletme ve maç sonlandırma (simülasyon).
- **Oyuncu & Bot Yönetimi:** Oyuncu listesi, kick ve ban işlemleri (simülasyon).
- **Canlı Sistem Logları:** Örnek log akışı, canlı akışı açıp kapatma ve logları temizleme.

## Çalıştırma

```bash
npm install
npm run dev
```

Vite geliştirme sunucusunu başlatır. Üretim derlemesi için:

```bash
npm run build
npm run preview
```

## Komutlar

| Komut | Açıklama |
|---|---|
| `npm run dev` | Geliştirme sunucusunu başlatır. |
| `npm run build` | TypeScript derlemesi + üretim çıktısı üretir. |
| `npm run lint` | ESLint kontrolü çalıştırır. |
| `npm run preview` | Üretim derlemesini önizler. |

## Yapı

```text
src/
├── app/            # Sidebar ve uygulama kabuğu
├── components/     # Badge, Modal, StatCard, Icons
├── data/           # Mock sunucu/maç/oyuncu/log verileri
├── pages/          # Overview, Servers, Matches, Players, Logs
├── styles/         # Ortak CSS değişkenleri ve stiller
├── types/          # Panel veri tipleri
└── App.tsx         # Sayfa yönlendirme ve simülasyon mantığı
```
