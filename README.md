# 404 Health Not Found

**404 Health Not Found** adalah game **2D Platformer Edukasi Kesehatan** berbasis Unity (`6000.6.3f1`) yang menggabungkan petualangan *side-scrolling*, rintangan *platforming*, dan pertarungan kuis kesehatan. Pemain mengendalikan **Milo** untuk menaklukkan tiga dunia kesehatan dan keluar dari dunia simulasi.

> Dokumentasi lengkap seluruh alur game, sistem, dan arsitektur tersedia di [docs/GAME_SUMMARY.md](docs/GAME_SUMMARY.md).

---

## Alur Scene

1. **`MainMenu`** — Menu utama (*New Game*, *Continue* Slot 1 & 2, *How To Play*, *Settings*, *About*, *Exit*).
2. **`IntroStory`** — Prolog interaktif 3 halaman (Story, Pengenalan Karakter & Musuh, Panduan Gameplay & Item).
3. **`level1`** — **Kesehatan Tubuh & Fisik** (30 soal, enemy hijau).
4. **`level2`** — **Kesehatan Mental & Emosi** (30 soal, enemy merah, tersedia `ReturnPortal` ke Level 1).
5. **`level3`** — **Kesehatan Lingkungan, Digital & P3K** (30 soal, enemy biru, tersedia `ReturnPortal` ke Level 2).
6. **`HiddenRoom`** — Scene ending pengungkapan (*"SELAMAT DATANG KEMBALI"*).

---

## Kontrol Permainan

| Tombol | Aksi |
| :--- | :--- |
| `A` / `D` atau Panah Kiri/Kanan | Bergerak ke kiri & kanan |
| `Space` / `W` / Panah Atas | Melompat |
| `F` | Mengambil **Flashdisk Key** & **Water Bottle** (Checkpoint) |
| `E` | Masuk **Portal** (lanjut atau kembali ke level sebelumnya) |
| `Esc` / `\|\| MENU` | Membuka **Pause Menu** & Save Slot 1 / 2 |

---

## Fitur Utama

- **90 Soal Edukasi Kesehatan** (`Level1Questions`, `Level2Questions`, `Level3Questions` — 30 soal per level dengan feedback benar/salah & penjelasan).
- **Kontrol 2D Platformer Responsif**: Dilengkapi *Coyote Time*, *Jump Buffer*, *Variable Jump Height*, dan kontak `MovingPlatform` yang stabil.
- **Enemy Berpatroli & Ambush**: 9 enemy tiap level dengan warna khas level, pergerakan kiri-kanan acak yang halus, deteksi tepi platform, serta kombinasi enemy terlihat dan ambush.
- **Checkpoint, Lava Penalty, & Save Data**: Respawn terpadu ke checkpoint `WaterBottle`, penalti `-10 HP` saat menyentuh `Lava`, dan persistensi `Key 0/3`, `HP`, & `Coffee` per Save Slot.
- **Sistem Streak Coffee**: 3 jawaban benar berurutan memberikan **+1 Coffee** untuk memulihkan HP.
- **Game Over & Restart (HP = 0)**: Menu Game Over otomatis muncul saat HP Milo habis dengan opsi **RESTART GAME** (ulang dari Level 1), **RETRY LEVEL**, dan **MAIN MENU**.
- **Minimap Real-Time**: Tampil di pojok kanan atas mengikuti posisi Milo beserta label tema level dan penanda **Key** (emas) & **Portal** (hijau).
- **Efek Partikel Collectible**: *Shine halo* dan partikel kilau pada setiap `Key` dan `water bottle`.

---

## Cara Menjalankan & Menguji di Unity

1. Buka project menggunakan **Unity `6000.6.3f1`** (atau versi kompatibel).
2. Pastikan urutan scene di `File -> Build Profiles / Build Settings` sudah sesuai (`MainMenu`, `IntroStory`, `level1`, `level2`, `level3`, `HiddenRoom`).
3. Buka `Assets/Scenes/MainMenu.unity` lalu tekan **Play**.
4. Untuk menjalankan unit test Editor: pilih menu `Tools -> Run Save System Tests`.
