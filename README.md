# Roll a Ball — 3D Modelling

Game 3D berbasis [tutorial Roll-a-Ball Unity](https://learn.unity.com/course/roll-a-ball). Pemain menggerakkan bola untuk mengumpulkan 12 pickup sambil menghindari musuh yang mengejar menggunakan NavMesh.

## Tampilan game

**Arena dan pickup pertama**

![Arena Roll a Ball dengan pickup kuning dan musuh merah](screenshots/01-arena.png)

**Bola bergerak di arena**

![Bola bergerak di arena dengan kamera pengikut](screenshots/02-pergerakan.png)

## Menjalankan proyek

1. Clone repositori ini atau unduh sebagai ZIP, lalu buka foldernya melalui **Unity Hub → Add project from disk**.
2. Gunakan **Unity 6000.6.0f1**. Tunggu Package Manager menyelesaikan instalasi paket saat proyek pertama kali dibuka.
3. Buka `Assets/Scenes/RollABall.unity`, lalu tekan **Play**. Scene juga sudah terdaftar di Build Settings.
4. Gunakan **WASD** atau **tombol panah** untuk menggerakkan bola. Kontrol juga menyediakan binding untuk **left stick gamepad**.
5. Setelah menang atau kalah, hentikan dan mulai lagi Play mode untuk memainkan ronde baru.

## Cara bermain dan modifikasi

- Kumpulkan pickup **kuning** terlebih dahulu. Setelah diambil, pickup berikutnya menjadi kuning.
- Pickup abu-abu belum dapat diambil sampai tiba urutannya. Kumpulkan seluruh 12 pickup untuk menang.
- Hindari musuh merah. Jika musuh menyentuh bola, permainan berakhir dengan pesan kalah.
- Kubus rintangan dinamis dapat didorong; tembok dan ramp membentuk arena.

**Modifikasi di luar tutorial:** pickup berurutan dengan penanda warna untuk target aktif. Aturan ini mengubah rute yang harus dipilih pemain, bukan menambah restart, lompatan, speed boost, audio, atau perubahan arena prosedural.

## Penerapan tutorial

| Bagian | Penerapan di proyek |
| --- | --- |
| Gerakan | `Rigidbody`, gaya fisika di `FixedUpdate`, dan Player Input dengan Unity Input System. |
| Kamera | Kamera mengikuti bola dengan offset tetap. |
| Arena | Lantai, dinding, rintangan statis, ramp, dan kotak dinamis dengan prefab. |
| Pickup | Prefab kubus berputar dengan collider trigger dan penghitung 12 objek. |
| Antarmuka | Canvas dan TextMeshPro menampilkan jumlah pickup, petunjuk, serta pesan menang/kalah. |
| Musuh | AI Navigation, NavMeshSurface, NavMeshAgent, dan rintangan dinamis yang dapat mengubah navigasi. |
| Build | Scene `RollABall` terdaftar di pengaturan build; build Linux diuji secara lokal. |

## Struktur proyek

- `Assets/Scenes/` — scene dan data NavMesh.
- `Assets/Scripts/` — kontrol pemain, kamera, pickup, aturan permainan, musuh, dan pemeriksaan runtime.
- `Assets/Prefabs/` — prefab pickup dan rintangan dinamis.
- `Assets/Materials/` — material arena dan objek.
- `Packages/` — dependensi Unity, termasuk Input System dan AI Navigation.
- `ProjectSettings/` — versi editor, input aktif, scene build, dan pengaturan proyek.

`.gitignore` mengikuti template Unity; folder lokal `Library/`, `Temp/`, dan `Logs/` tidak disertakan dalam repositori.
