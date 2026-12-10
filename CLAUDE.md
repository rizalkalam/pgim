# Project: Anubis Ascendant (Kelompok 06)

Game 2D pixel-art, single-player, turn-based roguelike action-adventure bertema mitologi Mesir kuno.
Pemain adalah jiwa manusia yang tiba di Duat (alam kematian). Anubis mengkudeta Osiris; pemain diberi
sebagian kekuatan suci Osiris untuk melawan pasukan Anubis dan mengalahkan Anubis di boss fight terakhir.

- Platform: PC
- Engine: Unity [ISI VERSI: 2022.3 LTS atau Unity 6 LTS], template 2D (URP)
- Bahasa: C#
- View: side-view, kamera tetap di samping scene
- Grafis: 2D pixel art
- Tim: Magrata Fatih Haris Wibowo, Khoiru Rizal Kalam Ismail, Muhamad Rafi Raditya, Muhammad Ali Kadir
- Bahasa dokumen tim: Indonesia. Komentar kode dan nama identifier: Inggris.

## Dokumen acuan (baca sesuai kebutuhan, jangan baca semuanya sekaligus)

Jika file di bawah belum ada, tanyakan ke user sebelum berasumsi.

- `docs/GDD.md`         : GDD lengkap dari tim (elemen formal, dramatis, gameplay outline)
- `docs/ROADMAP.md`     : tahap pengerjaan dan pembagian tugas
- `docs/ART_PROMPTS.md` : palet, spesifikasi sprite, prompt aset dan background
- `docs/UI_SPEC.md`     : daftar layar UI dan komponen (berasal dari desain Figma)

## Ringkasan game design (dari GDD)

**Genre:** turn-based combat, rogue-like, adventure, fantasy, action.

**Tujuan pemain:** Exploration (menjelajahi level Duat) dan Outwit (mengakali taktik musuh).

**Aturan inti:**
- Pemain mendapat 3 Action Points (AP) per giliran dan boleh memakai beberapa aksi sampai AP habis atau menekan End Turn. Biaya: Attack 1, Defend 1, Skills 2 AP. Keputusan sementara mengikuti Figma (D-108), tim dapat menyesuaikan. Musuh 1 aksi per giliran.
- Aksi: Attack, Defend, Skills, dan Divine Intervention (serangan pamungkas dari kekuatan Osiris).
- Resource: HP, jatah aksi (action points), power-up.
- Setelah mengalahkan musuh / menyelesaikan ruangan, pemain memilih 1 dari beberapa kartu upgrade (dilemma).
  - Kartu Atribut (Stat Card): tambah Max HP, Damage, Defense (permanen selama run).
  - Kartu Aksi (Active Skill): menambah opsi serangan/bertahan baru di menu combat.
- Kalah: HP habis, kembali ke awal, membawa sedikit mata uang/pengalaman untuk peningkatan permanen (meta-progression).
- Menang: kalahkan Anubis di level terakhir, Osiris dipulihkan, cutscene ending (jiwa pemain ke Aaru).

**Mode:** Story Mode (Single-Player PvE, sektor demi sektor) dan Roguelike Mode (run berulang dengan modifier lingkungan dan musuh lebih kuat).

**Key features:** tactical turn-based combat, rogue-like progression, mythological pixel art world, Divine Intervention.

**Tuning:** sistem turn-based dan upgrade harus diuji (playtest) berulang agar terasa fair dan seimbang.

## Alur layar (scene flow)

```
Title -> MainMenu -> GameMode -> Battle <-> Upgrade -> (ulang per level) -> Boss -> Victory
                                    \-> GameOver -> MainMenu
MainMenu juga -> Settings (overlay), Archive
Cutscene (pixel comic) dipanggil sebelum level 1 dan saat ending.
```

Main Menu: Start Game / Continue, Archive, Settings, Exit.
Settings: volume BGM, volume SFX, resolusi, keybinding.
Archive: tab Trait Cards, Story Notes, Enemy Bestiary (item belum ditemukan tampil siluet "?").

## Konten (usulan tim, boleh disesuaikan)

Musuh:
- Mumi (Mummy)
- Iblis Mesir kuno (Demon), melayang, serangan cakar
- Prajurit Anubis (Anubis Soldier), tombak dan perisai
- Boss: Anubis (sprite 128x128, serangan staff slam dengan shockwave merah)

Level (urutan awal linear, bukan peta bercabang):
1. Gerbang Duat (Mumi)
2. Lorong Makam (Mumi)
3. Sungai Jiwa (Iblis)
4. Aula Penghakiman (Prajurit Anubis)
5. Takhta Osiris (Boss Anubis)

## Arsitektur kode

Struktur folder:
```
Assets/_Project/
  Art/  Audio/  Prefabs/  Scenes/  Scripts/  ScriptableObjects/  UI/
```

Aturan:
- **Data = ScriptableObject**, bukan hardcode: `EnemyData` (HP, damage, sprite, pola serangan), `StatCard` (nama, ikon, bonusMaxHP, bonusDamage, bonusDefense), `SkillData`, `LevelData`.
- **Battle** memakai state machine: `Start -> PlayerTurn -> EnemyTurn -> Won / Lost`. Tombol aksi hanya aktif saat `PlayerTurn`.
- **RunManager** (singleton) menyimpan state run: HP, kartu yang dimiliki, level saat ini. Meta-progression (mata uang permanen) disimpan lewat JSON atau PlayerPrefs.
- Pisahkan logika dan tampilan: logika battle jangan bergantung langsung pada komponen UI.
- UI teks pakai **TextMeshPro**. HP bar memakai `Slider` atau Image fill.
- Input: W/A/S/D untuk memilih character/aksi, klik kiri mouse untuk memilih UI/Character/Turn/Action. Utamakan Input System bawaan, atau `Input.GetKeyDown` untuk prototipe cepat.
- Animasi lewat `Animator` dengan trigger: `Attack`, `Hit`, bool `Dead`.
- Pindah scene lewat `SceneManager.LoadScene`.
- Fitur dibuat kecil dulu (Attack + 3 kartu), lalu diperluas (Defend, Skills, Divine Intervention).
- Placeholder (kotak warna) boleh dipakai sampai aset final siap. Jangan menunggu aset.

## Aturan Unity (penting untuk agent)

- Jangan edit file `.meta` dan jangan ubah GUID manual.
- Jangan commit folder `Library`, `Temp`, `Logs`, `obj`, `UserSettings`.
- Asset Serialization harus **Force Text**, Version Control **Visible Meta Files**.
- Satu Scene dikerjakan satu orang. Pecah menjadi Prefab untuk mengurangi konflik merge.
- Setelah mengubah script, pastikan tidak ada compile error di Console sebelum menyatakan selesai.
- Commit sebelum perubahan besar (banyak file) agar mudah rollback.

## Pipeline aset

**Setting impor sprite:** Filter Mode Point (no filter), Compression None, Pixels Per Unit 32 (konsisten di semua sprite). Kamera memakai **Pixel Perfect Camera**.

**Sprite sheet karakter:** grid 4x4, sel 64x64 (boss 128x128), baris: idle, attack, hit, death (4 frame per baris), posisi kaki sejajar. Sprite Mode Multiple, slice Grid By Cell Size. Player menghadap kanan, musuh menghadap kiri.

**Background:** 480x270 (diperbesar 4x ke 1920x1080), idealnya 4 layer untuk parallax. Tanpa karakter, lantai di sepertiga bawah.

**UI:** desain di Figma (resolusi 1920x1080, grid 8px, ukuran bilangan bulat), export PNG per elemen per state (default/hover/pressed/disabled), pakai 9-slice untuk panel dan tombol.

**Sumber aset:**
- UI: Figma
- Sprite dan animasi: Aseprite / LibreSprite / Piskel / Pixelorama
- Konsep dan ilustrasi besar: AI generator (hasil harus dirapikan: nearest-neighbor, palet terbatas, hapus background)
- Penggunaan AI untuk aset wajib dicek terhadap aturan dosen/kompetisi dan didokumentasikan jika diwajibkan.
- Agent tidak membuat sprite. Agent hanya mengatur impor, slicing, animasi, dan pemakaiannya di Unity.

## Palet warna (gunakan konsisten)

| Peran | Hex |
|---|---|
| Obsidian (background gelap) | #0D0D14 |
| Night blue | #1B1A2E |
| Lapis (panel) | #1F3A5F |
| Lapis terang | #2F5D8A |
| Turquoise (HP player, Osiris, divine) | #2BB3A3 |
| Gold (judul, border, seleksi) | #C9A227 |
| Sand parchment (teks) | #F2E6C9 |
| Danger red (Anubis, musuh, damage) | #9E2A2B |
| Red terang | #E04B4B |
| Hellfire orange (action points, warning) | #E8862E |

Font: pixel font untuk heading (Press Start 2P atau Pixelify Sans), pixel/sans-serif terbaca untuk teks isi.

## Roadmap

- [ ] **Tahap 0 Setup:** versi Unity, repo GitHub + .gitignore, struktur folder, pengaturan pixel (Point filter, Pixel Perfect Camera)
- [ ] **Tahap 1 Battle prototype:** scene Battle, 1 player + 1 musuh (placeholder), turn state machine, tombol Attack/Defend/Skills, damage + HP bar, AI musuh sederhana
- [ ] **Tahap 2 Data:** ScriptableObject `EnemyData`, `StatCard`, `SkillData`
- [ ] **Tahap 3 Roguelike:** pemilihan 3 kartu acak setelah menang, `RunManager`, urutan ruangan linear sampai Boss, game over + meta-progression
- [ ] **Tahap 4 Konten:** 3 musuh + boss Anubis, Divine Intervention (meter terisi lalu serangan pamungkas), scene flow lengkap, dialog Osiris dan cutscene
- [ ] **Tahap 5 Polish:** impor UI dari Figma (9-slice), TextMeshPro, Settings (AudioMixer, resolusi), Archive (JSON), animasi, VFX, SFX, musik

Menu minimal (Title -> tombol Start -> langsung Scene Battle) dibuat di awal. Menu lengkap menyusul setelah inti battle jalan.

Pembagian tugas awal:
| Orang | Fokus |
|---|---|
| 1 | Battle system dan turn manager |
| 2 | Data (ScriptableObject), sistem kartu dan upgrade |
| 3 | UI dan scene flow (menu, settings, game over) |
| 4 | Aset pixel art, audio, cutscene, Archive |

## Cara kerja agent

1. Baca file ini dan hanya dokumen `docs/` yang relevan dengan tugas.
2. Untuk tugas besar, gunakan Plan Mode dulu dan minta persetujuan sebelum eksekusi.
3. Kerjakan per langkah kecil, jangan membuat seluruh game sekaligus.
4. Selalu sisakan build yang bisa dimainkan di akhir setiap tahap.
5. Di akhir sesi, perbarui bagian **Roadmap** (centang) dan **Catatan sesi** di bawah.

## Pertanyaan terbuka (tanyakan ke user, jangan menebak)

- Nama game belum ditentukan ("Game Name: -" di GDD).
- Versi Unity final.
- Pembagian level final (5 level di atas hanya usulan).
- Apakah ada aturan kampus/dosen soal penggunaan AI.
- Bagian GDD yang masih kosong: Design Guidelines, Game Design Definitions, Game Flowchart, Player Definition/Properties/Rewards, UI.

## Catatan sesi

(isi di akhir setiap sesi: apa yang selesai, apa yang belum, bug yang diketahui. Detail lengkap ada di `docs/CHANGELOG.md`, keputusan di `docs/DECISIONS.md`.)

- 2026-12-10 (sesi 2): Tahap 0 dan Tahap 1 selesai. Aset dirapikan ke `Assets/_Project/`, scene battle bernama `Battle`, state machine `BattleManager`, Attack/Defend, HP bar, AI musuh, menu `MainMenu` -> `Battle`. Diuji menang, kalah, dan Retry di Play Mode. Belum: Pixel Perfect Camera, animasi player, UI Figma, build Windows. Unity: `6000.6.3f1`. Sprite PPU 64 (menyimpang dari spesifikasi di atas, lihat D-102).
- 2026-12-10 (sesi 3): Tahap 2 selesai. ScriptableObject `PlayerData`, `EnemyData`, `SkillData`, `StatCard`, `LevelData` + 9 aset (angka dari Figma), battle membaca data, sistem AP (3 AP per giliran), pintasan A/S/D/Enter. Branch `tahap-2-data`. Belum: pemilihan kartu (Tahap 3), skill sungguhan, Divine Intervention, background belum memenuhi layar.
- 2026-12-10 (sesi 4): Audio + UI MainMenu. `AudioManager` singleton (bgmSource, sfxSource, defendSfxSource), SFX battle (attack.mp3, defend.mp3 crop 1.8s, skill.mp3), defend SFX fade-out sesuai durasi animasi, stop semua SFX saat battle selesai. BGM menu `bg_menuu.mp3`. Nama game sementara "Anubis Ascendant" (ProjectSettings + CLAUDE.md). MainMenu: `TitleText` "ANUBIS ASCENDANT" font Press Start 2P (menggantikan sprite "Game Names"), BGM menu, `defend_original_18s.mp3` jangan di-commit. Belum: tampilan button belum rapi, font belum di-assign manual via Inspector jika .meta diabaikan Unity, Tahap 3 roguelike belum dimulai.
