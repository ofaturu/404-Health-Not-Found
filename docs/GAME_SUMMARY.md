# 404 Health Not Found — Rangkuman Lengkap Game & Pengembangan

Dokumentasi ini merangkum keseluruhan game **404 Health Not Found**, mulai dari alur cerita (*story*), struktur scene (`MainMenu` hingga `HiddenRoom`), mekanik *gameplay*, fitur UI/HUD, bank soal edukasi, hingga arsitektur teknis pengembangannya.

---

## 1. Gambaran Umum & Konsep

**404 Health Not Found** adalah game **2D Platformer Edukasi Kesehatan** yang memadukan eksplorasi *side-scrolling*, rintangan *platforming*, dan pertarungan kuis (*quiz encounter*). Pemain mengendalikan **Milo**, seorang mahasiswa yang kelelahan akibat pola hidup kurang sehat hingga terjebak di dunia simulasi digital, dan harus memulihkan dirinya dengan menaklukkan tiga dunia tantangan kesehatan.

---

## 2. Alur Cerita (*Story*)

1. **Prolog (`IntroStory`)**:
   Milo sering begadang, lupa minum air putih, dan menumpuk stres hingga jatuh sakit. Saat tersadar, ia terjebak di dunia digital *"404 Health Not Found"* dan harus melewati 3 dunia tantangan kesehatan untuk pulih.
2. **Perjalanan 3 Dunia Kesehatan (`level1` → `level2` → `level3`)**:
   - **Level 1**: Menguji pengetahuan **Kesehatan Tubuh & Fisik** (nutrisi, tidur, hidrasi, olahraga, kebersihan).
   - **Level 2**: Menguji pengetahuan **Kesehatan Mental & Emosi** (manajemen stres, *burnout*, relaksasi, *healthy boundaries*).
   - **Level 3**: Menguji pengetahuan **Kesehatan Lingkungan, Digital & P3K** (ergonomi layar, sanitasi, pencegahan penyakit, pertolongan pertama).
3. **Pengungkapan Akhir (`HiddenRoom`)**:
   Di akhir perjalanan, Milo terbangun dengan efek kedipan mata (*blink effect* pada `HiddenRoomEnding.cs`) dan disambut pesan sistem **"SELAMAT DATANG KEMBALI"**: seluruh rintangan sebelumnya adalah sebuah simulasi pemulihan, dan Milo berhasil kembali sadar.

---

## 3. Struktur & Urutan Scene (`EditorBuildSettings.asset`)

| Urutan | Scene | Fungsi & Konten Utama |
| :-: | :--- | :--- |
| 1 | `Assets/Scenes/MainMenu.unity` | Menu utama (`New Game`, `Continue` Slot 1 & 2, `How To Play`, `Settings` audio/resolusi, `About`, `Exit Game`). |
| 2 | `Assets/Scenes/IntroStory.unity` | **Prolog interaktif 3 halaman**: (1) Story, (2) Pengenalan Karakter Milo & Virus Hijau/Merah/Biru, (3) Panduan Kontrol & Item. Dilengkapi tombol `SKIP`, `BACK`, `NEXT`, dan `START`. |
| 3 | `Assets/Scenes/level1.unity` | **Level 1: Kesehatan Tubuh**. Enemy berwarna **Hijau**, 30 soal kesehatan fisik, `Key_01`, `water bottle`, lava & platform bergerak, serta `Portal` menuju `level2`. |
| 4 | `Assets/Scenes/level2.unity` | **Level 2: Kesehatan Mental**. Enemy berwarna **Merah**, 30 soal kesehatan mental, `Key_02`, `water bottle`, `ReturnPortal` kembali ke `level1`, dan `Portal` menuju `level3`. |
| 5 | `Assets/Scenes/level3.unity` | **Level 3: Lingkungan, Digital & P3K**. Enemy berwarna **Biru**, 30 soal lingkungan/digital/P3K, `Key_03`, `water bottle`, `ReturnPortal` kembali ke `level2`, dan `Portal` menuju `HiddenRoom`. |
| 6 | `Assets/Scenes/HiddenRoom.unity` | **Bonus / Ending Scene**. Animasi kelopak mata terbuka (`HiddenRoomEnding`) dan panel pengungkapan *"SELAMAT DATANG KEMBALI"*. |

---

## 4. Mekanik Gameplay & Kontrol

### Kontrol & Feel Pemain (`PlayerController.cs`)
- **`A` / `D` atau Panah Kiri / Kanan**: Bergerak ke kiri & kanan.
- **`Space` / `W` / Panah Atas**: Melompat melewati celah lava dan menaiki platform (dilengkapi **Coyote Time**, **Jump Buffer**, dan **Variable Jump Height** saat tombol dilepas lebih awal, serta stabilisasi kontak `MovingPlatform` saat bergerak turun).
- **`F`**: Mengambil item **Flashdisk Key** (`KeyCollectible.cs`) dan **Water Bottle** (`WaterBottlePickup.cs`, mendukung multi-checkpoint dalam satu level).
- **`E`**: Masuk **Portal** maju ke level berikutnya atau **ReturnPortal** kembali ke level sebelumnya (`PortalInteraction.cs`).
- **`Esc` atau Tombol `|| MENU`**: Membuka **Pause Menu** & penyimpanan progres (`PauseMenuController.cs`).

### Sistem Pertarungan Kuis & Enemy (`QuizManager.cs`, `EnemyBehaviorController.cs`)
- **Perilaku Enemy**:
  - Setiap level memiliki **9 enemy** dengan warna khas level (Hijau / Merah / Biru).
  - Kombinasi enemy yang **berpatroli terlihat** dan enemy **ambush** yang muncul mendadak saat Milo mendekat.
  - Enemy bergerak halus ke kiri dan kanan secara acak dengan deteksi tepi platform (`HasGroundAhead()`) serta `SnapToPlatform()` agar selalu menapak rapi di atas platform.
- **Mekanik Kuis**:
  - Menyentuh enemy membuka `EnemyEncounterPanel` dengan 1 soal acak (Fisher-Yates shuffle pada `QuizQuestionBank`) dan 2 pilihan jawaban (`A` dan `B`) yang ukuran tombolnya menyesuaikan panjang teks (`FitButtonToText`).
  - **Jawaban Benar**: Enemy dikalahkan, tampil `FeedbackText` + `ExplanationText`, dan *streak* bertambah. Setiap **3x jawaban benar berurutan**, Milo mendapat **+1 Coffee** (`CoffeeInventory`).
  - **Jawaban Salah**: HP Milo berkurang (`wrongAnswerDamage = 20`) dan tampil penjelasan jawaban yang benar.

### Item, Checkpoint, & Kondisi Game Over
- **Flashdisk Key (`0/3`)**: Tersimpan persisten di memory (`DontDestroyOnLoad`) maupun di `PlayerPrefs` per Save Slot melalui `GameProgress` + `KeyManager`. Pemain juga dapat kembali ke level sebelumnya lewat `ReturnPortal` jika ada Key yang terlewat.
- **Water Bottle**: Berfungsi sebagai **Checkpoint** terpadu (`PlayerRespawnSystem`) untuk `FallDetector`, `fallThreshold`, maupun `Lava` (menyentuh `Lava` memberi penalti `-10 HP` sebelum respawn ke checkpoint).
- **Coffee**: Item penyembuh untuk memulihkan HP Milo melalui tombol Coffee di HUD.
- **Efek Visual Collectible (`PickupParticleEffect.cs`)**: Seluruh Key dan Water Bottle dilengkapi efek *shine halo* berdenyut dan partikel kilau (*sparkle*).
- **Game Over (`HP = 0`)**: Ketika `PlayerHealth.CurrentHealth <= 0`, event `OnDeath` memicu `GameOverMenuController` secara otomatis di semua level (membekukan waktu, menutup quiz, dan menampilkan menu **RESTART GAME** dari Level 1, **RETRY LEVEL**, atau **MAIN MENU**).

---

## 5. Fitur UI & HUD

- **HUD Kiri Atas**: Avatar Milo, Health Bar, dan angka `HP / 100`.
- **HUD Kiri Bawah**:
  - **Coffee UI**: Menampilkan jumlah Coffee dan tombol pakai.
  - **Key Counter (`KeyCounterUI`)**: Diposisikan tepat di atas Coffee UI (`KEY 0 / 3`).
- **HUD Tengah Atas**: Tombol **Pause Menu** (`|| MENU`).
- **HUD Kanan Atas (`MinimapController.cs`)**: Minimap *real-time* menggunakan kamera ortografis dan `RenderTexture` yang mengikuti posisi Milo beserta label tema level (`LVL 1 • KESEHATAN TUBUH`, dst.), dilengkapi titik penanda posisi/arah **Key** (emas) dan **Portal** (hijau), serta otomatis sembunyi saat modal (Quiz/Pause/Game Over) aktif.
- **Konsistensi Tema UI**: `IntroStory`, `PauseMenu`, dan `GameOver` menggunakan bingkai panel kayu berdaun (*9-slice* `wooden_parchment_panel.png`) serta tombol kayu berdaun & buah oranye yang serasi dengan `MainMenu` dan `HowToPlayPanel`.

---

## 6. Bank Soal Edukasi (`Assets/Scripts/Quiz/QuestionBanks/`)

Total terdapat **90 soal** (masing-masing 30 soal per level, dengan distribusi kunci jawaban `A` dan `B` seimbang 15:15 beserta penjelasannya):
- `Level1Questions.asset` — **30 soal** *Kesehatan Tubuh & Fisik*
- `Level2Questions.asset` — **30 soal** *Kesehatan Mental & Emosi*
- `Level3Questions.asset` — **30 soal** *Kesehatan Lingkungan, Digital & P3K*

---

## 7. Ringkasan Arsitektur Script & Aset Pengembangan

### Script Utama (`Assets/Scripts/`)
- **Core**: `GameProgress.cs` (Save Slot 1 & 2, HP, Coffee), `CameraFollow.cs`, `LevelIntroUI.cs`, `HiddenRoomEnding.cs`, `AudioManager.cs`
- **Player**: `PlayerController.cs`, `PlayerHealth.cs`, `PlayerRespawnSystem.cs`, `CoffeeInventory.cs`, `PlayerAttack.cs`, `PlayerThrowLaptop.cs`
- **Enemy**: `EnemyQuizTrigger.cs`, `EnemyBehaviorController.cs`, `EnemyHealth.cs`
- **Quiz**: `QuizManager.cs`, `QuizQuestionBank.cs`
- **Interactables**: `PortalInteraction.cs`, `MovingPlatform.cs`, `KeyCollectible.cs`, `KeyManager.cs`, `WaterBottlePickup.cs`, `PickupParticleEffect.cs`, `KeyFloat.cs`
- **UI**: `MainMenuController.cs`, `IntroStoryController.cs`, `PauseMenuController.cs`, `GameOverMenuController.cs`, `GameOverButtons.cs`, `KeyCounterUI.cs`, `MinimapController.cs`, `PixelUIHelper.cs`
- **Editor Tests**: `SaveSystemTests.cs` (`Tools -> Run Save System Tests` untuk Save Slot, persistensi Key, 3x30 QuestionBanks, dan `PlayerHealth.OnDeath`)

### Aset UI Custom (`Assets/Resources/UI/`)
- `Common/wooden_parchment_panel.png` (panel bingkai kayu & daun 9-slice)
- `Intro/btn_skip.png`, `Intro/btn_next.png`, `Intro/btn_start.png`
- `GameOver/btn_restart_game.png`, `GameOver/btn_retry_level.png`
- `PauseButtons/` (`btn_menu.png`, `btn_resume.png`, `btn_save_game.png`, `btn_save_menu.png`, `btn_exit_menu.png`, `btn_back.png`)
