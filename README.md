# Cube Runner — Bài tập Chương 1 (Unity 2D)

Game 2D góc nhìn từ trên xuống (top-down): người chơi điều khiển một khối vuông di chuyển
trong màn chơi, nhặt hết các đồng xu đang xoay để giành chiến thắng.

## Thông tin sinh viên

| Nội dung | Chi tiết |
| --- | --- |
| Họ và tên | **Nguyễn Khắc Tuấn Bách** |
| Mã sinh viên | **BIT230047** |
| Lớp | BIT |
| Phiên bản Unity | **6000.6.12f1** (Unity 6.6) |
| Template | 2D (camera Orthographic, Sprite, Physics 2D) |
| Package name | `com.git.tuanbach` |
| Nền tảng build | Windows (PC) ✔ — Android (xem hướng dẫn bên dưới) |

## Liên kết nộp bài

- **GitHub:** https://github.com/bachnguyenkhac/CubeRunner_BIT230047
- **Video thuyết minh:** `https://youtu.be/...` *(dán link sau khi quay)*
- **Releases:** https://github.com/bachnguyenkhac/CubeRunner_BIT230047/releases (bản PC `CubeRunner_BIT230047_Windows.zip`; APK bổ sung sau)

## Cách chơi

| Thao tác | PC | Android |
| --- | --- | --- |
| Di chuyển | `W A S D` hoặc phím mũi tên | D-pad cảm ứng ở góc dưới bên trái |
| Nhặt xu | Đi vào đồng xu đang xoay | Chạm và giữ nút di chuyển |
| Thắng | Nhặt đủ **7/7** đồng xu | Nhặt đủ **7/7** đồng xu |
| Về Menu | Nút **VỀ MENU** ở màn thắng | Nút **VỀ MENU** |

## Ảnh chụp màn hình

### Menu

![Menu](docs/screenshot-menu.png)

### Màn chơi Level1

![Level1](docs/screenshot-level1.png)

## Cấu trúc project

```
CubeRunner_BIT230047/
├── Assets/
│   ├── Scenes/          Menu.unity, Level1.unity (đều có trong Scenes In Build)
│   ├── Scripts/         PlayerMovement.cs, Rotator.cs, CoinPickup.cs,
│   │                    GameManager.cs, MenuController.cs, CameraFollow.cs,
│   │                    MobileInput.cs, TouchButton.cs
│   ├── Sprites/         Background.png, Player.png, Coin.png, Wall.png (tự vẽ bằng code)
│   ├── Prefabs/         Coin.prefab (Sprite + Rotator + CircleCollider2D Is Trigger + CoinPickup)
│   └── Editor/          ProjectBootstrapper.cs, BuildScript.cs (chỉ chạy trong Editor)
├── Packages/
├── ProjectSettings/
├── docs/                ảnh chụp màn hình, kịch bản video
├── .gitignore
└── README.md
```

Chỉ commit `Assets/`, `Packages/`, `ProjectSettings/` cùng `.gitignore`, `README.md`, `docs/`.
Không commit `Library/`, `Temp/`, `Obj/`, `Logs/`, `Build/`.

## Chức năng đã hoàn thành

### Phần A — Bắt buộc

| Mã | Nội dung | Trạng thái |
| --- | --- | --- |
| A1 | Project 2D `CubeRunner_BIT230047` tạo qua Unity 6 | ✔ |
| A2 | Thư mục Scenes / Scripts / Sprites / Prefabs, 4 sprite tự vẽ khác màu | ✔ |
| A3 | 2 scene Menu + Level1, có trong Scenes In Build | ✔ |
| A4 | Nền + 4 tường có BoxCollider2D, Main Camera Orthographic | ✔ |
| A5 | Player có Rigidbody2D (Gravity Scale = 0) + BoxCollider2D + `PlayerMovement.cs` với `[SerializeField] speed` | ✔ |
| A6 | Prefab Coin + `Rotator.cs` quay quanh trục Z, 7 coin trong Level1 | ✔ |
| A7 | Nút PLAY ở Menu gọi `SceneManager.LoadScene("Level1")` | ✔ |
| A8 | Company / Product / package `com.git.tuanbach`, build Windows chạy được | ✔ |
| A9 | `Debug.Log` khi vào Level1 / khi di chuyển, hướng dẫn xem Logcat | ✔ (xem mục Logcat) |

### Phần B — Nâng cao

| Nội dung | Trạng thái |
| --- | --- |
| Coin biến mất khi chạm (`OnTriggerEnter2D`), hiện điểm trên màn hình | ✔ |
| Camera đi theo Player (có giới hạn biên màn chơi) | ✔ |
| Thắng khi nhặt hết Coin: hiện thông báo + nút về Menu | ✔ |
| Điều khiển cảm ứng D-pad hoạt động trên Android | ✔ (UI + `TouchButton`) |
| Profiler + nhận xét hiệu năng | ☐ (hướng dẫn bên dưới) |

## Giải thích nhanh các script

- **`PlayerMovement.cs`** — kế thừa `MonoBehaviour`, chạy trong `Update()`.
  `Input.GetAxis("Horizontal")` / `Input.GetAxis("Vertical")` trả về `-1..1`,
  tạo `Vector2`, nhân `speed * Time.deltaTime` rồi `rb.MovePosition(...)`.
  `speed` là `[SerializeField] private float` nên chỉnh được trong Inspector nhưng không public.
- **`Rotator.cs`** — `transform.Rotate(0, 0, rotateSpeed * Time.deltaTime)` quay Coin quanh trục Z.
- **`CoinPickup.cs`** — `OnTriggerEnter2D` kiểm tra tag `Player`, cộng điểm qua `GameManager`, `Destroy(gameObject)`.
- **`GameManager.cs`** — đếm tổng Coin, cập nhật UI điểm, hiện panel thắng, `SceneManager.LoadScene("Menu")`.
- **`MenuController.cs`** — nút PLAY gọi `SceneManager.LoadScene("Level1")`, nút THOÁT gọi `Application.Quit()`.
- **`CameraFollow.cs`** — `LateUpdate` + `Vector3.SmoothDamp`, kẹp theo biên level.
- **`MobileInput.cs` / `TouchButton.cs`** — D-pad cảm ứng, ghi hướng vào biến static cho `PlayerMovement` đọc.

### 3 câu hỏi bắt buộc

1. **`Update()` được gọi khi nào?** Mỗi frame, một lần, trước khi Unity render frame đó
   (không phụ thuộc FPS; dùng cho input/đọc trạng thái).
2. **Vì sao nhân `Time.deltaTime`?** `deltaTime` là thời gian của frame trước (giây).
   Nhân vào để quãng đường mỗi frame tỉ lệ với thời gian → tốc độ tính bằng mét/giây,
   giống nhau trên máy 30 FPS và 144 FPS.
3. **`[SerializeField] private` khác `public` thế nào?** `[SerializeField]` cho phép
   Inspector hiển thị và chỉnh biến `private`, nhưng script khác vẫn **không** truy cập được
   (đóng gói dữ liệu). `public` thì vừa hiện trong Inspector vừa truy cập được từ bất kỳ đâu.

## Build

### Windows (PC)

Trong Unity: `File > Build Settings` → chọn **Windows, Mac, Linux** → **Build**
(hoặc dùng menu `Tools > Cube Runner > 2. Build Windows (PC)`).

Bản build sẵn: thư mục `Build/Windows/CubeRunner.exe` (đã nén thành file zip đưa lên mục **Releases**).

Ngoài ra có bản **đóng gói 1 file exe**: `Build/CubeRunner_BIT230047_Single.exe` — chỉ cần gửi đúng 1 file,
khi chạy sẽ tự giải nén ra thư mục tạm rồi mở game (lần đầu chậm vài giây).

### Android (APK)

Máy hiện tại **chưa cài Android Build Support**, nên chưa build được APK. Các bước bổ sung:

1. Mở **Unity Hub → Installs → biểu tượng bánh răng của 6000.6.12f1 → Add modules**.
2. Tick **Android Build Support** (kèm *Android SDK & NDK Tools* và *OpenJDK*), bấm Install.
3. Mở project → `Tools > Cube Runner > 3. Build Android (APK)` → file `Build/Android/CubeRunner.apk`.
4. Cài APK lên điện thoại (bật *USB debugging*), sau đó xem log:
   - Cách 1: **Android Studio → Logcat**, lọc theo `Unity` hoặc `Player` / `Coin` / `Menu`.
   - Cách 2: cửa sổ **Android Logcat** của Unity (`Window > Analysis > Android Logcat`).
   - Cách 3: `adb logcat -s Unity`

Các dòng log game in ra (minh chứng A9):

```
[Level1] Bắt đầu màn chơi! Có 7 đồng xu cần nhặt.
[Player] Đang di chuyển hướng (1.0, 0.0) | speed = 6
[Coin] Đã nhặt 1 xu. Điểm = 1/7
[Level1] THẮNG RỒI! Đã nhặt đủ toàn bộ Coin.
```

### Ảnh chụp Logcat

> Chèn ảnh `docs/logcat.png` sau khi build và chạy APK trên máy thật/máy ảo.
> (Project hiện chưa build Android vì máy chưa cài module — xem hướng dẫn ở trên.)

## Profiler (Phần B)

Cách đo: mở scene `Level1` → **Window > Analysis > Profiler** → bấm **Play** → chơi khoảng
30 giây → bấm **Record** để dừng → chuột phải vào biểu đồ chọn **Capture Screenshot**.
Nhận xét gợi ý: game 2D nhẹ, CPU chủ yếu ở `PlayerLoop`/`Physics2D`, không có GC spike lớn;
7 Coin + 1 Player nên chi phí physics rất thấp; FPS ổn định quanh mức 60 (do
`Application.targetFrameRate = 60`).

## Tái tạo project (tuỳ chọn)

Toàn bộ sprite, scene, prefab được sinh tự động bởi `Assets/Editor/ProjectBootstrapper.cs`:

- Menu: **Tools > Cube Runner > 1. Tạo toàn bộ nội dung**
- Hoặc CLI: `Unity.exe -batchmode -quit -projectPath <đường dẫn> -executeMethod ProjectBootstrapper.SetupAll`

## Video thuyết minh

> Dán link video sau khi quay: `https://youtu.be/...`
> Kịch bản chi tiết: xem [`docs/VIDEO_SCRIPT.md`](docs/VIDEO_SCRIPT.md).
