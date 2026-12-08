# Hướng dẫn nộp bài (làm nốt các bước còn lại)

Project đã có: code, 2 scene, prefab, build PC, ảnh chụp, README, kịch bản video,
repo git với 6 commit. Các việc dưới đây bạn tự làm vì cần tài khoản GitHub / điện thoại / giọng nói.

---

## 1. Đẩy code lên GitHub (Public)

```powershell
cd "C:\Users\tuanb\OneDrive\Desktop\CubeRunner_BIT230047"
git remote add origin https://github.com/<username>/CubeRunner_BIT230047.git
git push -u origin main
```

- Tạo repo trên GitHub: **New repository** → tên `CubeRunner_BIT230047` → **Public** → **không** tick
  "Add a README/.gitignore" (vì đã có sẵn) → Create.
- Kiểm tra: mở link bằng **tab ẩn danh**. Phải thấy `Assets/`, `Packages/`, `ProjectSettings/`,
  `README.md` và **không** thấy `Library/`, `Temp/`, `Build/`.

## 2. Tạo Release chứa file cài đặt

1. Vào repo GitHub → **Releases** → **Draft a new release**.
2. Tag: `v1.0.0`, tiêu đề: `Cube Runner v1.0.0`.
3. Upload:
   - `Build/CubeRunner_BIT230047_Windows.zip` (34 MB, đã nén sẵn — giải nén rồi chạy `CubeRunner.exe`).
   - `CubeRunner.apk` (sau khi build Android — xem mục 4).
4. **Publish release**.

> Không commit file .exe/.apk/.zip vào code. `.gitignore` đã chặn `Build/`, `*.zip`, `*.apk`.

## 3. Cài Android Build Support và build APK

1. **Unity Hub → Installs → ⚙ của 6000.6.12f1 → Add modules**.
2. Tick:
   - **Android Build Support**
   - **Android SDK & NDK Tools**
   - **OpenJDK**
3. Install (khoảng 2–4 GB), đợi xong.
4. Mở project → menu **Tools > Cube Runner > 3. Build Android (APK)**.
   File ra: `Build/Android/CubeRunner.apk`.
5. Cài lên điện thoại: bật *USB debugging* → `adb install -r Build\Android\CubeRunner.apk`,
   hoặc copy file .apk sang máy và mở.

## 4. Chụp ảnh Logcat (bắt buộc cho A9)

Cách nhanh nhất — dùng **Android Studio**:

```powershell
adb devices                 # thấy serial điện thoại
adb logcat -c               # xoá log cũ
# mở game trên điện thoại, chơi vài giây
adb logcat -s Unity         # chỉ hiện log của Unity
```

Chụp màn hình cửa sổ Logcat, lưu thành `docs/logcat.png`, rồi:

- Thêm vào README ngay dưới mục **Ảnh chụp Logcat** (thay dòng trích dẫn):

```markdown
![Logcat](docs/logcat.png)
```

Log của game sẽ có dạng:

```
[Level1] Bắt đầu màn chơi! Có 7 đồng xu cần nhặt.
[Player] Đang di chuyển hướng (1.0, 0.0) | speed = 6
[Coin] Đã nhặt 1 xu. Điểm = 1/7
[Level1] THẮNG RỒI! Đã nhặt đủ toàn bộ Coin.
```

*(Có thể dùng cửa sổ **Window > Analysis > Android Logcat** trong Unity — package
`com.unity.mobile.android-logcat` đã cài sẵn trong project.)*

## 5. Quay video thuyết minh

- Công cụ: **OBS Studio** (miễn phí) → Settings:
  - Video: Base/Output 1920×1080, FPS 30.
  - Audio: chọn micro thật, bật track mic.
  - Nguồn: **Window Capture** cửa sổ Unity (để chữ code to, rõ).
- Kịch bản từng phút: [`VIDEO_SCRIPT.md`](VIDEO_SCRIPT.md).
- Nhớ nói **3 câu hỏi bắt buộc**: Update khi nào / vì sao `Time.deltaTime` /
  `[SerializeField] private` khác `public`.
- Xuất MP4, nghe lại kiểm tra âm thanh, rồi upload **YouTube (Public hoặc Unlisted)**.

## 6. Điền link và kiểm tra

1. Dán link video vào README (mục **Liên kết nộp bài**) và mục **Video thuyết minh**.
2. Commit + push:
   ```powershell
   git add README.md docs
   git commit -m "Cập nhật link video và ảnh Logcat"
   git push
   ```
3. Mở cả 2 link bằng **tab ẩn danh** (không đăng nhập) để chắc chắn giảng viên xem được.
4. Nộp trên EduX:
   ```
   GitHub: https://github.com/<username>/CubeRunner_BIT230047
   Video thuyết minh: https://youtu.be/...
   ```

## Checklist cuối

- [ ] Repo Public, mở ẩn danh OK.
- [ ] ≥ 5 commit (hiện có 6–7 commit, thông điệp rõ ràng).
- [ ] Không có `Library/`, `Temp/`, `Build/`, `Logs/` trong repo.
- [ ] Release có file zip bản PC (+ APK nếu build được).
- [ ] README đủ: họ tên, MSSV, lớp, phiên bản Unity, cách chơi, ảnh game, ảnh Logcat, link video.
- [ ] Video 5–15 phút, ≥720p, giọng nói thật, giải thích code từng phần.
- [ ] Đã chứng minh package name `com.git.tuanbach` trong Player Settings.
