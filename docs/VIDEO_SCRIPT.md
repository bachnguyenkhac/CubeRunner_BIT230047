# Kịch bản video thuyết minh (5–15 phút)

> Mục tiêu: giải thích **What** (khái niệm là gì) + **How** (dùng thế nào trong chính project)
> cho 5 nhóm nội dung, mỗi nhóm 2 điểm. Video phải có **giọng nói thật của bạn**, quay màn hình
> tối thiểu 720p, chữ code đọc được.
>
> Mẹo: mở sẵn 4 thứ trước khi quay: Unity (scene Level1), VS Code (2 script), thư mục Build,
> và điện thoại/giả lập Android. Thu bằng OBS, chỉ quay vùng cửa sổ Unity cho chữ to.

---

## 0:00 – 0:40 | Giới thiệu

- "Xin chào thầy/cô, em là **Nguyễn Khắc Tuấn Bách**, MSSV **BIT230047**, lớp BIT."
- "Bài tập Chương 1 em làm game **Cube Runner** bằng **Unity 6000.6.12f1** (Unity 6.6), template 2D."
- "Game có 2 scene: Menu và Level1. Em build bản Windows và bản Android."
- Nói rõ: "Trong video em sẽ đi theo 5 phần: giao diện Editor, cấu trúc project, giải thích code,
  demo, và build."

## 0:40 – 2:40 | 5 cửa sổ chính của Editor

Mở Unity, chỉ từng cửa sổ (dùng chuột khoanh vùng):

1. **Scene** — "Đây là nơi dựng màn chơi: em kéo thả, di chuyển, xoay, scale object.
   Chế độ 2D nên nhìn theo trục XY."
2. **Game** — "Đây là góc nhìn của Main Camera, tức là những gì người chơi thấy khi bấm Play."
3. **Hierarchy** — "Danh sách mọi GameObject trong scene hiện tại: Main Camera, Background,
   4 bức tường, Player, Coins, Canvas, GameManager, EventSystem."
4. **Project** — "Toàn bộ file trong thư mục Assets: Scenes, Scripts, Sprites, Prefabs."
5. **Inspector** — "Thuộc tính của object đang chọn: Transform, Sprite Renderer, Rigidbody 2D,
   Box Collider 2D, và các script."

Nói thêm: "Scene view và Game view khác nhau: Scene là nơi làm việc, Game là kết quả."

## 2:40 – 4:20 | Cấu trúc dự án: Asset, Scene, GameObject, Component, Prefab

Mở thư mục `Assets` trong Project:

- "**Asset** là file trong project: ảnh Player.png, script PlayerMovement.cs, scene Level1.unity,
  prefab Coin.prefab. Em tự vẽ 4 sprite Background / Player / Coin / Wall bằng code, không tải ngoài."
- "**Scene** là một màn chơi: Menu.unity và Level1.unity. Cả hai đã được thêm vào
  File > Build Settings > Scenes In Build."
- "**GameObject** là object trong scene, ví dụ Player. GameObject bản thân nó là cái hộp rỗng."
- "**Component** là các mảnh gắn vào GameObject để nó có chức năng:
  Transform (vị trí), Sprite Renderer (hiển thị ảnh), Rigidbody 2D (vật lý), Box Collider 2D (va chạm),
  script PlayerMovement."

Chọn Player trong Hierarchy, chỉ Inspector:

- **Transform**: Position (0, -2, 0), Rotation 0, Scale (1,1,1) — "em dùng Transform để đặt Player."
- **Sprite Renderer**: sprite Player, Sorting Order 10 — "quyết định ảnh và lớp vẽ."
- **Rigidbody 2D**: **Gravity Scale = 0**, Freeze Rotation Z — "để Player không rơi xuống và không bị lăn."
- **Box Collider 2D**: size 0.8 x 0.8 — "để va chạm với tường và Coin."
- Nhấn mạnh: "**Prefab** là mẫu GameObject lưu trong thư mục Prefabs. Em có Coin.prefab,
  sửa prefab là tất cả 7 coin trong Level1 cập nhật theo."

## 4:20 – 8:00 | Giải thích code (phần quan trọng nhất)

Mở `Assets/Scripts/PlayerMovement.cs`, đọc từ trên xuống:

1. `public class PlayerMovement : MonoBehaviour`
   - "**MonoBehaviour** là lớp cơ sở của mọi script gắn được vào GameObject trong Unity.
     Kế thừa nó thì Unity mới gọi được Awake, Start, Update…"
2. `[SerializeField] private float speed = 6f;`
   - Trả lời câu hỏi 3: "`[SerializeField]` bảo Inspector hiển thị biến **private** này để chỉnh.
     Khác `public`: `public` vừa hiện trong Inspector vừa cho script khác sửa trực tiếp;
     `[SerializeField] private` chỉ Inspector sửa được, bên ngoài không truy cập → an toàn hơn."
3. `void Awake() { rb = GetComponent<Rigidbody2D>(); }`
   - "Awake chạy một lần khi object được tạo, trước Start. Em cache Rigidbody2D để không gọi
     GetComponent mỗi frame."
4. `void Update()`
   - Trả lời câu hỏi 1: "**Update() được gọi mỗi frame**, một lần, ngay trước khi render.
     Vì vậy đọc input trong Update là hợp lý."
5. `float horizontal = Input.GetAxis("Horizontal");`
   - "`Input.GetAxis` trả về số từ -1 đến 1, có nội suy mượt. Horizontal là A/D hoặc ←/→;
     Vertical là W/S hoặc ↑/↓. Các trục này khai báo trong Project Settings > Input Manager."
6. `moveInput = new Vector2(horizontal, vertical);`
   - "Tạo Vector2 hướng đi. Nếu bấm nút cảm ứng thì lấy hướng từ MobileInput."
7. `if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();`
   - "Chuẩn hoá để đi chéo (1,1) không nhanh hơn đi thẳng."
8. `Vector2 movement = moveInput * speed * Time.deltaTime;`
   - Trả lời câu hỏi 2: "**Time.deltaTime** là thời gian của frame trước, tính bằng giây.
     Nhân vào để quãng đường mỗi frame tỉ lệ với thời gian → tốc độ là mét/giây, không phụ thuộc FPS.
     Nếu không nhân, máy 144 FPS sẽ đi nhanh gấp 2,4 lần máy 60 FPS."
9. `rb.MovePosition(rb.position + movement);`
   - "Di chuyển Rigidbody2D (không phải transform) để vẫn va chạm được với 4 bức tường."
10. `Debug.Log($"[Player] Đang di chuyển hướng {moveInput} | speed = {speed}");`
    - "Log minh chứng cho yêu cầu A9, xem trong Console/Logcat."

Mở `Assets/Scripts/Rotator.cs`:

- "`transform.Rotate(0f, 0f, rotateSpeed * Time.deltaTime)` xoay quanh **trục Z** — đúng với game 2D
  nhìn từ trên xuống. `rotateSpeed = 180` độ/giây nên một vòng mất 2 giây. Coin có lỗ hình thoi
  nên nhìn rõ nó đang xoay."

Mở `Assets/Scripts/MenuController.cs`:

- "`SceneManager.LoadScene("Level1")` chuyển scene theo **tên scene**, nên scene phải có trong
  Scenes In Build. Đây là cách nối nút PLAY với màn chơi."

Mở nhanh `CoinPickup.cs` + `GameManager.cs`:

- "Coin có **CircleCollider2D Is Trigger**. Khi Player (tag Player, có Rigidbody2D) đi vào,
  Unity gọi `OnTriggerEnter2D`, em cộng điểm, gọi `Destroy(gameObject)` để coin biến mất.
  Đủ 7 coin thì hiện panel thắng."

## 8:00 – 9:30 | Demo trong Editor + đổi speed

1. Mở scene `Level1`, bấm **Play**.
2. Di chuyển bằng WASD, nhặt vài coin → chỉ số điểm tăng.
3. Dừng Play, chọn Player, kéo **Speed** từ 6 lên 12, bấm Play lại → "Player đi nhanh gấp đôi,
   chứng minh `[SerializeField]` cho phép chỉnh trong Inspector mà không sửa code."
4. (Tuỳ chọn) Chỉ vào Console: "Các dòng `[Level1] Bắt đầu…`, `[Player] Đang di chuyển…` xuất hiện."

## 9:30 – 11:30 | Build: Player Settings, package name, PC + Android

1. `Edit > Project Settings > Player`:
   - Chỉ **Company Name**: Nguyen Khac Tuan Bach.
   - **Product Name**: Cube Runner.
   - Mở **Other Settings** → chỉ **Package Name**: `com.git.tuanbach` (áp dụng cho cả Windows và Android).
   - Nói: "Package name là định danh duy nhất của app, dạng `com.git.<tên>` theo yêu cầu."
2. `File > Build Settings`: chỉ 2 scene Menu + Level1, chọn **Windows, Mac, Linux**, bấm **Build**.
3. Mở thư mục build, chạy `CubeRunner.exe`, chơi thử → "Đây là bản PC đã build."
4. Android: nói rõ đã bật **Android Build Support** trong Unity Hub, chọn **Android** → **Build**
   ra `CubeRunner.apk`, cài lên điện thoại, quay màn hình điện thoại chơi bằng D-pad cảm ứng.
5. Logcat: mở Android Studio → Logcat, lọc `Unity`, chỉ cho thấy các dòng log của game
   (bắt đầu Level1, di chuyển, nhặt coin).

> Nếu chưa kịp build Android: quay phần cài module Android + build APK, và nói rõ
> "phần Logcat em trình bày trong README kèm ảnh chụp". Đừng bỏ qua hoàn toàn mục 5 (2 điểm).

## 11:30 – 13:00 | Phần nâng cao + kết thúc

- Nhặt coin → điểm tăng, coin biến mất.
- Đi ra góc màn chơi → Camera đi theo Player nhưng dừng ở biên.
- Nhặt đủ 7 coin → hiện "BẠN ĐÃ THẮNG!", bấm **VỀ MENU** → quay lại Menu.
- Profiler: `Window > Analysis > Profiler`, bấm Play 30 giây, chỉ FPS ổn định ~60,
  CPU thấp, không GC spike; nói nhận xét ngắn.
- Kết: "Em đã hoàn thành đủ phần A, phần B… Cảm ơn thầy/cô."

---

## Checklist trước khi nộp

- [ ] Video ≥ 720p, có giọng nói thật, dài 5–15 phút.
- [ ] Đã nói đủ 3 câu: Update khi nào / vì sao deltaTime / SerializeField vs public.
- [ ] Đã chỉ 5 cửa sổ + 4 khái niệm Asset–Scene–GameObject–Component + Prefab.
- [ ] Đã chỉ Transform, Sprite Renderer, Rigidbody 2D, Collider 2D trên Player.
- [ ] Đã chỉ Player Settings + package name `com.git.tuanbach` + chạy bản build.
- [ ] Đã chứng minh Logcat (hoặc nêu rõ cách xem + ảnh trong README).
- [ ] Repo Public, GitHub + video mở được bằng tab ẩn danh.
- [ ] .exe (zip) + .apk nằm trong **Releases**, không commit vào code.
