# Decisions

Catatan keputusan desain dan teknis beserta alasannya. Yang terbaru di atas.
Jangan hapus keputusan lama. Kalau berubah, tambah entri baru dan tandai yang lama "Digantikan oleh D-xxx".

Format: ID, tanggal, status (Diputuskan / Terbuka), konteks, keputusan, alasan.

---

## Keputusan terbuka

| ID | Pertanyaan | Catatan |
|---|---|---|
| D-001 | Nama game | Masih `[NAMA GAME]` di GDD dan Figma |
| D-002 | Versi Unity final (2022.3 LTS atau Unity 6 LTS) | Bisa dibaca dari `ProjectSettings/ProjectVersion.txt` |
| D-003 | Pembagian level final | 5 level di CLAUDE.md hanya usulan |
| D-004 | Aturan kampus/dosen soal penggunaan AI untuk aset | Wajib dicek dan didokumentasikan jika diwajibkan |
| D-005 | Input tambahan dari desain Figma: ENTER (konfirmasi), ESC (pause/kembali), F (yield run) | CLAUDE.md hanya menyebut W/A/S/D dan klik kiri |
| D-006 | Layar yang belum didesain: Osiris restored (Victory), Pause menu, Boss | Perlu desain dari anggota UI |
| D-007 | Nasib wireframe lama "Desktop - 1..5" (Squad/Mission/Lobby, "Orang dipilih 0/3") | Tidak cocok dengan game single-player, diabaikan sementara |

## Keputusan yang sudah diambil

### D-100: 2026-12-10 | Diputuskan
- **Konteks:** perlu cara mendokumentasikan progres kerja.
- **Keputusan:** dokumentasi disimpan di repo (`docs/CHANGELOG.md`, `docs/DECISIONS.md`, `docs/ROADMAP.md`, bagian Catatan sesi di `CLAUDE.md`), bukan di Obsidian atau tool lain.
- **Alasan:** satu sumber kebenaran lewat Git, bisa dibaca agent di sesi berikutnya, tim tetap bebas membuka `docs/` dengan Obsidian.

### D-101: 2026-12-10 | Diputuskan
- **Konteks:** sumber desain UI.
- **Keputusan:** layar bernomor 01-10 (1920x1080) di file Figma `GAGA-GAMING` adalah acuan UI. Wireframe `Desktop - 1..5` (1440x1024) diabaikan. Hasil bacaan ada di `docs/UI_SPEC.md`.
- **Alasan:** layar bernomor sesuai resolusi dan alur layar di CLAUDE.md.

### Keputusan dari CLAUDE.md (sudah ada sebelum sesi ini)
- Unity 2D (URP), C#, view side-view, pixel art, PPU 32, Point filter, Pixel Perfect Camera.
- Data berupa ScriptableObject. Battle memakai state machine. `RunManager` singleton. Logika dipisah dari tampilan.
- Bahasa dokumen tim: Indonesia. Komentar kode dan identifier: Inggris.
