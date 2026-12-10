# Decisions

Catatan keputusan desain dan teknis beserta alasannya. Yang terbaru di atas.
Jangan hapus keputusan lama. Kalau berubah, tambah entri baru dan tandai yang lama "Digantikan oleh D-xxx".

Format: ID, tanggal, status (Diputuskan / Terbuka), konteks, keputusan, alasan.

---

## Keputusan terbuka

| ID | Pertanyaan | Catatan |
|---|---|---|
| D-001 | Nama game | Masih `[NAMA GAME]` di GDD dan Figma |
| D-002 | ~~Versi Unity final~~ | Terjawab: `6000.6.3f1` (Unity 6), lihat ROADMAP. Tutup |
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

### D-102: 2026-12-10 | Diputuskan
- **Konteks:** CLAUDE.md menyebut sprite sel 64x64 dengan PPU 32, tetapi aset yang ada berupa sheet 2048x2048 (grid 4x4, sel 512 px) dengan PPU 64.
- **Keputusan:** aset sekarang dipertahankan (PPU 64, Point filter, tanpa kompresi). Karakter di scene diskalakan 0,15. Spesifikasi di CLAUDE.md belum diubah, hanya dicatat di sini.
- **Alasan:** tidak perlu menggambar ulang aset, sprint 1 tidak mundur.

### D-103: 2026-12-10 | Diputuskan (ditunda)
- **Konteks:** Pixel Perfect Camera ada di rencana Tahap 0.
- **Keputusan:** belum dipasang. Sprite berukuran besar yang diperkecil lewat scale, bukan grid pixel sejati. Komponen itu akan mengubah ortho size kamera dan merusak framing scene.
- **Alasan:** pasang kembali setelah ukuran sprite/kamera diputuskan (Tahap 5, atau saat sprite dibuat ulang).

### D-104: 2026-12-10 | Diputuskan
- **Konteks:** UI scene lama memakai `Text` legacy dan Canvas `ConstantPixelSize` 800x600.
- **Keputusan:** Tahap 1 tetap memakai `Text` legacy (menghindari dialog impor TMP Essentials). Canvas diubah ke Scale With Screen Size, referensi 778x437,5, match 0,5, agar layout lama tetap utuh di layar 16:9. Migrasi ke TextMeshPro dan layout Figma 1920x1080 dilakukan di Tahap 5.
- **Alasan:** prototipe cepat tanpa merombak UI.

### D-105: 2026-12-10 | Diputuskan
- **Konteks:** scene battle bernama `SampleScene`.
- **Keputusan:** diganti `Battle` (`Assets/_Project/Scenes/Battle.unity`). Urutan build: `MainMenu` (0), `Battle` (1).
- **Alasan:** nama sesuai fungsi, atas permintaan tim.

### D-106: 2026-12-10 | Diputuskan
- **Konteks:** CLAUDE.md memakai bool `Dead` untuk animasi, kode `UnitController` memakai trigger `Death`.
- **Keputusan:** ikuti kode yang ada: trigger `Attack`, `Hit`, `Death`. Pemicu yang tidak ada di Animator dilewati tanpa warning (player belum punya klip attack/hit/death).

### D-107: 2026-12-10 | Diputuskan (angka sementara)
- **Konteks:** angka battle prototipe.
- **Keputusan:** player 70 HP, damage 16, DEF 3. Mumi 64 HP, damage 20, DEF 2. Defend menggandakan DEF sampai giliran berikutnya. Mumi bertahan dengan peluang 25 persen. Semua dapat diubah di Inspector dan perlu playtest.

### D-108: 2026-12-10 | Diputuskan (sementara, untuk presentasi 11 Des)
- **Konteks:** Figma menampilkan Action Points (AP 3/3; Attack 1, Defend 1, Skills 2 AP), sedangkan CLAUDE.md menulis "1 aksi per giliran".
- **Keputusan:** AP diterapkan sekarang. Player mendapat 3 AP per giliran, boleh memakai beberapa aksi sampai AP habis (giliran berakhir otomatis) atau menekan End Turn. Musuh tetap 1 aksi per giliran. Aturan inti di CLAUDE.md diperbarui.
- **Alasan:** presentasi besok perlu demo yang sama dengan desain Figma. Tim bisa mengubah angka AP lewat `PlayerData`/`SkillData` tanpa mengubah kode.
- **Tindak lanjut:** tim memutuskan setelah presentasi apakah AP dipertahankan.

### D-109: 2026-12-10 | Diputuskan (angka sementara)
- **Keputusan:** stat mengikuti Figma. Mumi 64 HP, 8 DMG, 2 DEF (Archive). Player 120 HP (HUD Battle). Damage 14 dan DEF 3 player tidak ada di Figma, dipilih sementara. Menggantikan D-107.
- **Dampak:** pertarungan jadi mudah (mumi hanya 5 damage per serangan, 3 jika player bertahan), kalah hampir mustahil. Balance menyusul saat playtest.

### D-110: 2026-12-10 | Diputuskan (placeholder)
- **Keputusan:** tombol Skills (2 AP, `[D]`) memakai satu skill placeholder: serangan x1,8. Nama aset `Skill_Special`, nama di UI "Skills" mengikuti Figma. Skill sungguhan dan Divine Intervention `[W]` dikerjakan di Tahap 4.

### D-111: 2026-12-10 | Diputuskan
- **Keputusan:** data game berupa ScriptableObject di `Assets/_Project/ScriptableObjects/` (`PlayerData`, `EnemyData`, `SkillData`, `StatCard`, `LevelData`). Enum `BattleAction` diganti `SkillType` (Attack, Defend). Nama dan bonus kartu mengikuti Figma: Vessel of Life +20 Max HP, Fang of Sekhmet +3 Damage, Stone of Geb +2 Defense. Kartu belum dipilih pemain (Tahap 3), `BattleManager.startingCards` dipakai untuk uji.
- **Input:** `BattleInput` memakai Input System: A = Attack, S = Defend, D = Skills, Enter atau Space = End Turn. Ini menjawab sebagian D-005 (ENTER dipakai; ESC dan F belum).

### D-112: 2026-12-10 | Diputuskan
- **Keputusan:** efek skill memakai sprite sheet dari Figma (node `74:608`, 6 frame x 4 baris, sel 416x416, PPU 160) di `Assets/_Project/Art/Effects/battle_effects.png`. Baris 1 sabit turquoise = Attack, baris 2 ledakan merah = impact Attack, baris 3 ledakan emas = Skills, baris 4 percikan ankh = Defend (muncul di pemakai).
- **Desain kode:** `BattleManager.OnActionPerformed` memberi tahu `BattleEffects` (presentasi) yang memutar frame dari `SkillData` (`effectFrames`, `impactFrames`, `effectOnUser`, `effectScale`, `effectFps`). Mengganti efek cukup mengisi field di aset skill, tanpa ubah kode. Musuh memakai efek skill dasar Attack/Defend.

### D-113: 2026-12-10 | Diputuskan
- **Keputusan:** Defend dibuat terlihat. Efek ankh berdiri dari kaki player setinggi karakter (`anchorToFeet`), lalu aura tipis dan tint turquoise bertahan selama bertahan aktif (`lingerWhileActive`, hilang di giliran berikutnya). Saat unit yang bertahan diserang, ledakan merah diganti percikan penahan dan log menulis "guards! Takes X damage (Y blocked)". Angka Defend tetap defense x2 (D-108).

### Keputusan dari CLAUDE.md (sudah ada sebelum sesi ini)
- Unity 2D (URP), C#, view side-view, pixel art, PPU 32, Point filter, Pixel Perfect Camera.
- Data berupa ScriptableObject. Battle memakai state machine. `RunManager` singleton. Logika dipisah dari tampilan.
- Bahasa dokumen tim: Indonesia. Komentar kode dan identifier: Inggris.
