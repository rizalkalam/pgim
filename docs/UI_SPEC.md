# UI Spec (dari Figma)

Sumber: Figma file `GAGA-GAMING` (fileKey `RUXs0rfckEf1SJmzMrZEQM`), Page 1 (`0:1`).
Dibuat dari struktur layer dan variabel Figma, **belum diverifikasi secara visual** (tanpa screenshot).
Verifikasi warna dan gaya langsung di Figma sebelum impor aset.

- Resolusi desain: 1920x1080, grid 8 px, bingkai pixel 2 px.
- Wireframe lama `Desktop - 1..5` (1440x1024) adalah draf awal, **abaikan**. Pakai layar bernomor 01-10.
- Teks UI memakai bahasa Inggris (judul layar, tombol, hint).
- Semua layar punya footer hint input: `W/A/S/D Select · ENTER / Click Confirm` dan hint ESC di kanan.
- Fokus keyboard: tiap elemen interaktif punya frame "Keyboard focus · <nama>" (outline emas, hanya satu tampil).
- Placeholder judul game masih `[NAMA GAME]`.

## Daftar layar

| # | Layar (node) | Scene Unity | Isi utama |
|---|---|---|---|
| 01 | Title screen (`6:136761`, `57:607`) | Title | Judul, tagline "A TURN-BASED DESCENT INTO DUAT", tombol Press Start (blink Bright/Dim), teks "SINGLE PLAYER / TURN-BASED ROGUELIKE" |
| 02 | Main menu (`6:136762`) | MainMenu | Start Game / Continue, Archive, Settings, Exit |
| 03 | Game mode select (`6:136763`) | GameMode | "Choose Your Path": kartu Story Mode (PvE, 5 sectors) dan Roguelike Mode (random modifiers, permadeath). ESC kembali ke Main menu |
| 04 | Battle in Duat (`6:136764`) | Battle | Lihat bagian Battle |
| 05 | Choose your blessing (`6:136765`) | Upgrade | 3 kartu stat (Vitality, Power, Guard), badge "DILEMMA · 1 OF 3", tanpa reroll |
| 06 | Archive (`6:136766`) | Archive | 3 tab (Trait Cards, Story Notes, Enemy Bestiary), grid entri, entri belum ditemukan = siluet "?" |
| 07 | Settings overlay (`6:136767`) | Settings (overlay) | BGM, SFX, Resolution, Keybindings, tombol close (X) |
| 08 | Story cutscene (`6:136768`) | Cutscene | Komik 3 panel (I The Usurper, II The Gift, III The Descent), dialog Osiris, tombol Skip dan Next |
| 09 | Your soul has faded (`6:136769`) | GameOver | Memorial run (sectors cleared, enemies defeated, obols earned), tombol Retry Run dan Main Menu |
| 10 | Osiris restored (`6:136770`) | Victory | **Masih kosong di Figma** (aset "Victory artwork" ada di library) |

## Battle (layar 04)

- **Top HUD** (tinggi 184): "SECTOR II / ROOM 04", nama level, TURN ORDER (YOU, MUMMY, DEMON, SOLDIER), "TURN 07", tombol Settings.
- **Arena** (tinggi 760): player di kiri, musuh di kanan, tiap karakter punya nama dan HP bar.
- **Action deck** (bawah, y=744):
  - Player status: nama, `96 / 120 HP`, level dan Obols.
  - Action Points: 3 AP gem, teks `3 / 3`.
  - Tombol Attack `[A] 1 AP`, Defend `[S] 1 AP`, Skills `[D] 2 AP`.
  - Divine Intervention `[W]`, status "CHARGED · 100%".
  - Combat log (3 baris terakhir).
- Pesan giliran: "YOUR TURN / Choose an action. Make it count."
- Footer: `ESC Pause · F Yield run`.
- Tombol aksi hanya aktif saat state `PlayerTurn`, selain itu pakai state Disabled.

Catatan selaras CLAUDE.md: input W/A/S/D + klik kiri sudah sesuai. Perhatikan bahwa Figma menambah ENTER (konfirmasi), ESC (pause/kembali), dan F (yield run). Keputusan tim: tambahkan ke aturan input atau tidak.

## Choose your blessing (layar 05)

Tiga kartu stat berukuran 464x600: `Vitality [A]` (Max HP), `Power [S]` (Damage), `Guard [D]` (Defense). Cocok dengan `StatCard` (bonusMaxHP, bonusDamage, bonusDefense). Contoh di Archive: "Vessel of Life, +20 Max HP".

## Komponen (library "Duat · Component library")

| Komponen | Varian / state | Ukuran |
|---|---|---|
| Primary button | Default, Hover, Pressed, Disabled | 448x80 (tombol aksi battle 248x80) |
| Press Start | Bright, Dim (blink) | 448x80 |
| HP bar | Team=Player, Team=Enemy (+ varian per karakter) | 240x40 |
| AP gem | on/off | 40x40 |
| Stat card | Vitality, Power, Guard | 464x600 |
| Tab bar | Selected=Traits, Notes, Bestiary | 1080x72 (tab 360x72) |
| Slider | Value 25 / 70 / 100 (BGM, SFX) | 640x96 |
| Resolution dropdown | Closed, Open | 640x80 / 640x272 |
| Archive browser | Category=Traits, Notes, Bestiary | 1728x688 |
| Dialogue box | Osiris | 1728x216 |
| Modal panel | Settings | 912x848 |

Artwork: Title, Battle, Comic, Victory (symbol di library).

## Impor ke Unity

- Export PNG per elemen per state (default/hover/pressed/disabled), skala 1x (sudah 1920x1080).
- Panel dan tombol: 9-slice, border bingkai 2 px.
- Sprite UI: Filter Mode Point, Compression None.
- Canvas Scaler: Scale With Screen Size, reference 1920x1080.
- Teks: TextMeshPro, pixel font untuk heading (Press Start 2P atau Pixelify Sans).
- HP bar: Image fill. Nilai contoh di Figma: Mortal soul 96/120, Mummy 48/64, Demon 72, Soldier 60.
- Settings: BGM/SFX lewat AudioMixer, resolusi default "1920 × 1080 · Fullscreen".

## Warna

Palet di Figma (swatch: bg, night, gold, lapis, blue, teal, sand, red, hot, orange, muted, line) sejalan dengan palet di CLAUDE.md. Hex yang terbaca langsung dari variabel: Lapis `#1F3A5F`, Gold `#C9A227`, Night `#1B1A2E`, garis pasif `#45414C`. Untuk sisanya pakai palet CLAUDE.md sampai diverifikasi.

## Belum jelas / perlu keputusan tim

- Layar 10 (Osiris restored) belum didesain.
- Tidak ada layar Boss khusus dan Pause menu (ESC di Battle).
- Tidak ada layar Continue/Lobby. Wireframe lama punya "Lobby/Rest Area" dengan Squad, Upgrade, Mission, apakah masih dipakai?
- Nama game masih `[NAMA GAME]`.
- Wireframe lama menyebut "Orang dipilih 0/3" (pilih karakter), padahal CLAUDE.md single-player.
