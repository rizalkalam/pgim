# ROADMAP (Kelompok 06)

Deadline aman: **6 Januari 2027**. Presentasi final: **7 Januari 2027**.
Mulai: 10 Desember 2026. Unity: `6000.6.3f1` (Unity 6), 2D URP.

Prinsip: di akhir setiap sprint harus ada build yang bisa dimainkan. Merge ke `main` minimal tiap akhir sprint.

## Pembagian tugas

| Orang | Fokus |
|---|---|
| 1 | Battle system dan turn manager |
| 2 | Data (ScriptableObject), sistem kartu dan upgrade, RunManager |
| 3 | UI dan scene flow (menu, settings, game over) |
| 4 | Aset pixel art, audio, cutscene, Archive |

## Sprint 1: 10-16 Des (Tahap 0 + 1, Battle prototype)

- [x] Versi Unity final: 6000.6.3f1
- [ ] Nama game sementara
- [x] Rapikan struktur ke `Assets/_Project/` (Art, Audio, Prefabs, Scenes, Scripts, ScriptableObjects, UI)
- [x] Hapus sisa template (`Cat.cs`, aset kucing yang tidak dipakai)
- [x] Pengaturan sprite: Point filter, Compression None, PPU 64 (aset sekarang, lihat D-102)
- [ ] Pixel Perfect Camera (ditunda, lihat D-103)
- [x] Scene Battle: 1 player + 1 mumi (scene `Battle`, sebelumnya `SampleScene`)
- [x] Turn state machine: Start -> PlayerTurn -> EnemyTurn -> Won / Lost
- [x] Tombol Attack / Defend (aktif hanya saat PlayerTurn)
- [x] Damage + HP bar, AI musuh sederhana
- [x] Menu minimal: MainMenu -> Start -> Battle

**Build target:** satu pertarungan player vs mumi bisa dimenangkan dan dikalahkan.

## Sprint 2: 17-23 Des (Tahap 2 + 3, Data dan roguelike)

- [x] ScriptableObject: `EnemyData`, `StatCard`, `SkillData`, `LevelData`, `PlayerData` (+ battle membaca data, lihat D-111)
- [x] Action Points di battle (3 AP per giliran, End Turn, lihat D-108)
- [ ] Pilih 1 dari 3 kartu acak setelah menang
- [ ] `RunManager` (HP, kartu, level saat ini)
- [ ] Urutan ruangan linear
- [ ] Game Over + meta-progression sederhana (JSON/PlayerPrefs)
- [ ] Sprite sheet musuh berikutnya mulai disiapkan (Orang 4)

**Build target:** beberapa ruangan berturut-turut dengan kartu upgrade, kalah kembali ke awal.

## Sprint 3: 24-30 Des (Tahap 4, Konten)

- [ ] Musuh: Iblis, Prajurit Anubis
- [ ] Boss Anubis (staff slam + shockwave)
- [ ] Skills dan Divine Intervention (meter terisi, serangan pamungkas)
- [ ] Scene flow lengkap: MainMenu -> GameMode -> Battle <-> Upgrade -> Boss -> Victory / GameOver
- [ ] Dialog Osiris dan cutscene sederhana (awal dan ending)
- [ ] Background level 2-5

**Build target:** satu run penuh dari menu sampai kalahkan Anubis.

## Sprint 4: 31 Des-6 Jan (Tahap 5 + buffer)

**Feature freeze: 2 Januari.** Setelah itu hanya bugfix dan balancing.

- [ ] HUD dan UI dari Figma (9-slice), TextMeshPro
- [ ] Settings: volume BGM/SFX, resolusi
- [ ] SFX dan musik
- [ ] Animasi dan VFX seperlunya
- [ ] Archive versi sederhana
- [ ] Playtest berulang dan balancing
- [ ] Build final PC dan uji di komputer lain
- [ ] Latihan presentasi dan demo (cadangan: rekaman video)

## Jika waktu mepet, potong sesuai urutan ini

1. Archive
2. Keybinding di Settings
3. Mode Roguelike (cukup Story Mode)
4. Cutscene (ganti dialog teks)
5. Level dikurangi dari 5 ke 3 + boss

## Pertanyaan terbuka

- Nama game
- Aturan dosen soal penggunaan aset AI
- Pembagian level final
- Format presentasi (demo langsung atau video)
