# Project Unity

Deskripsi singkat tentang game atau proyek Unity ini.

## Spesifikasi & Versi
- **Unity Editor:** Sesuaikan dengan versi project (misal: 2022.3.x LTS)

## Cara Clone & Menjalankan Project
1. Clone repository ini:
   ```bash
   git clone https://github.com
   ```
2. Buka **Unity Hub** > klik **Add** > **Add project from disk**.
3. Pilih folder hasil clone dan buka project. *(Tunggu beberapa menit saat pembukaan pertama kali karena Unity akan generate ulang folder Library).*

## Alur Kerja Kolaborasi
1. Sebelum mulai ngerjain, jalankan: `git pull origin main`
2. Jangan mengedit **Scene** (`.unity`) yang sama secara bersamaan.
3. **Tutup Unity Editor** sebelum melakukan `git add` dan `git commit`.
4. Upload perubahan dengan:
   ```bash
   git add .
   git commit -m "Update fitur"
   git push origin main
   ```
