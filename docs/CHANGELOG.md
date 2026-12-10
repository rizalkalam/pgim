# Changelog

Satu entri per sesi kerja, yang terbaru di atas. Isi di akhir setiap sesi.

Format entri:
- **Selesai:** apa yang dikerjakan
- **File:** file yang dibuat atau diubah
- **Belum / lanjut:** sisa pekerjaan
- **Bug diketahui:** masalah yang belum diperbaiki

---

## 2026-12-10: Sesi 3 (Tahap 2, data ScriptableObject dan Action Points)

- **Selesai:**
  - PR #1 (Tahap 0 dan 1) di-merge ke `main` (`d8d863c`). Tahap 2 dikerjakan di branch `tahap-2-data`.
  - ScriptableObject: `PlayerData`, `EnemyData`, `SkillData`, `StatCard`, `LevelData` (`Assets/_Project/Scripts/Data/`), `SkillType` menggantikan `BattleAction`.
  - 9 aset data di `Assets/_Project/ScriptableObjects/`: player, Restless Mummy, skill Attack/Defend/Skills, kartu Vessel of Life, Fang of Sekhmet, Stone of Geb, dan Level 1 Gerbang Duat. Angka dan teks mengikuti Figma.
  - `BattleManager` membaca stat dari data (bukan angka di scene) dan menerapkan sistem AP: 3 AP per giliran, aksi berulang, End Turn, giliran berakhir otomatis saat AP 0.
  - `UnitController.ApplyStats` dan `ApplyCard`. `EnemyAI.Configure(EnemyData)`.
  - `BattleUI`: tombol dari `SkillData`, teks AP dan 3 gem, hint `[A] 1 AP`, tombol End Turn dan tombol hasil terpisah, nama level dari `LevelData`.
  - `BattleInput`: pintasan A, S, D, Enter/Space.
  - Rapikan untuk presentasi: teks Turn kini menghitung giliran player (`BattleManager.TurnNumber`, event `OnTurnChanged`). Background Battle diperbesar (skala 1,3) dan warna kamera disamakan dengan tepi bawah gambar, jadi tidak ada pinggiran biru. Background MainMenu tidak lagi terbalik (flipX dimatikan) dan pas 16:9.
  - Defend diperbaiki (D-113): efek berdiri di kaki, aura dan tint selama bertahan, efek penahan dan teks "blocked" saat diserang. Diuji: player bertahan, mumi menyerang, damage 2 dari 5 (3 tertahan), aura hilang di giliran berikutnya.
  - Efek skill dari Figma: sprite sheet diiris 24 frame, `BattleEffects` memutar efek Attack (sabit + ledakan merah), Skills (ledakan emas), Defend (ankh turquoise), lihat D-112. Diuji lewat screenshot Play Mode, efek hilang sendiri setelah selesai.
  - Diuji di Play Mode: 3x Attack menghabiskan AP lalu giliran musuh otomatis, Skills 2 AP, Skills ditolak saat AP 1, End Turn dini, AP terisi lagi, kartu Vitality (Max HP 120 menjadi 140), menang (VICTORY dan tombol Main Menu). Konsol 0 error dan 0 warning. Screenshot Game view dicek: layout terbaca.
- **File:** `Assets/_Project/Scripts/Data/*`, `Assets/_Project/Scripts/Battle/*`, `Assets/_Project/ScriptableObjects/**`, `Assets/_Project/Scenes/Battle.unity`, `docs/*`, `CLAUDE.md`.
- **Belum / lanjut:**
  - Kartu belum bisa dipilih pemain (Tahap 3: pilih 1 dari 3 kartu, `RunManager`).
  - Skills hanya placeholder (D-110). Divine Intervention belum ada.
  - Tombol "Setting" belum berfungsi.
  - Pertarungan sangat mudah dengan angka Figma (D-109). Uji kalah dan Retry hanya diuji di sesi 2, belum diulang dengan sistem AP.
  - Perubahan Tahap 2 belum di-commit.
- **Bug diketahui:**
  - `Unity_RunCommand` kadang gagal "Unity not detected" selama beberapa menit setelah script dikompilasi (koneksi MCP putus saat domain reload). Cukup tunggu lalu ulangi.

---

## 2026-12-10: Sesi 2 (Tahap 0 dan Tahap 1, battle prototype)

- **Selesai:**
  - Branch `setup-tahap-0-1`. Commit checkpoint `d7ca40e` (docs dan Packages) sebelum memindah aset.
  - Aset dipindah ke `Assets/_Project/` lewat Unity (GUID aman). Sisa template (kucing, Fire, Land, Welcome) dihapus.
  - Scene `SampleScene` diganti nama menjadi `Battle`. Build settings: `MainMenu` lalu `Battle`.
  - Script battle: `BattleState`, `BattleManager` (state machine), `EnemyAI`, `BattleUI`, `TitleMenu`. `UnitController` ditambah event `OnHPChanged`/`OnDied` dan pemicu animasi yang aman.
  - Animator mumi: trigger `Attack`, `Hit`, `Death` dan transisinya. Klip attack/hit/death tidak looping.
  - Scene `Battle` disambungkan: stat unit, `BattleManager`, HP bar player dan musuh, label giliran, combat log, tombol Attack/Defend, tombol hasil (Retry / Main Menu). Tombol Skill disembunyikan.
  - `MainMenu`: tombol Start memuat `Battle`.
  - Diuji di Play Mode: menang (VICTORY, tombol Main Menu), kalah (DEFEAT, tombol Retry), Retry mengulang battle, klik ganda diabaikan, tombol aktif hanya saat `PlayerTurn`. Konsol 0 error dan 0 warning.
- **File:** `Assets/_Project/**` (lihat `git status`), `docs/ROADMAP.md`, `docs/DECISIONS.md`, `docs/CHANGELOG.md`.
- **Belum / lanjut:**
  - Pixel Perfect Camera ditunda (D-103).
  - Player belum punya klip attack/hit/death, jadi hanya mumi yang beranimasi saat bertarung.
  - UI masih `Text` legacy dan layout lama, belum sesuai Figma (Tahap 5).
  - Nama game belum diputuskan. `LobbyPrepare` masih scene kosong.
  - Angka battle (D-107) belum dibalance. Belum diuji lewat build Windows, hanya Play Mode.
  - Perubahan belum di-commit. `ProjectSettings/Packages/com.unity.ai.assistant/` tidak ikut commit.
- **Bug diketahui:**
  - Menjalankan Play Mode saat jendela Unity tidak fokus membuat game berhenti (Run In Background mati). Ini hanya memengaruhi pengujian otomatis.

---

## 2026-12-10: Sesi 1 (UI spec dari Figma dan dokumentasi)

- **Selesai:**
  - Menghubungkan Figma MCP dan membaca file `GAGA-GAMING` (Page 1, 10 layar bernomor + component library).
  - Menulis `docs/UI_SPEC.md` dari struktur layer dan variabel Figma.
  - Menyusun sistem dokumentasi progres (`CHANGELOG.md`, `DECISIONS.md`).
- **File:** `docs/UI_SPEC.md` (baru), `docs/CHANGELOG.md` (baru), `docs/DECISIONS.md` (baru).
- **Belum / lanjut:**
  - Tahap 0 (struktur folder `Assets/_Project/`, `.gitignore`, Pixel Perfect Camera) dan Tahap 1 (battle prototype) belum dimulai.
  - `UI_SPEC.md` belum diverifikasi secara visual (tanpa screenshot).
  - Layar 10 (Osiris restored) belum didesain di Figma.
- **Bug diketahui:** tidak ada.
