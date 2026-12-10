# Changelog

Satu entri per sesi kerja, yang terbaru di atas. Isi di akhir setiap sesi.

Format entri:
- **Selesai:** apa yang dikerjakan
- **File:** file yang dibuat atau diubah
- **Belum / lanjut:** sisa pekerjaan
- **Bug diketahui:** masalah yang belum diperbaiki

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
