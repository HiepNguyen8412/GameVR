# 🛸 SECTOR 7: QUARANTINE (PROJECT: OVERLOAD)
### 3D Sci-Fi Escape Room in Unity (One-Room Hub + The Airlock Trap)

> **Engine & Architecture:** **Unity 6000.6.7f1 / 2022+ LTS** — **Built-in Render Pipeline** (`Zero External Dependencies`), Legacy Input (`activeInputHandler: 0`), **PC FPS + decoupled `VRInteractionBridge`**.

---

## 📖 1. Giới thiệu Cốt Truyện & Vòng Lặp Bẫy (The Trap)
**Sector 7: Quarantine** là dự án game Escape Room 3D khoa học viễn tưởng lấy bối cảnh tại cơ sở nghiên cứu Lõi Năng Lượng Lượng Tử của tập đoàn Meridian Corp.

Người chơi vào vai **Kỹ thuật viên Trưởng**, tỉnh dậy sau sự cố và được AI điều hành **A.R.I.A** hướng dẫn hoàn thành 3 điều kiện khẩn cấp để mở cánh cửa thép chịu lực (Blast Door):
1. **Cấp điện khẩn cấp:** Cắm pin năng lượng vào máy phát phụ -> Mở Chốt 1.
2. **Làm mát lõi:** Xoay gương quang học để chuyển hướng tia laser vào bộ làm mát -> Mở Chốt 2.
3. **Xác thực nhân sự:** Quẹt thẻ từ, nhập mã PIN tại Terminal -> Mở Chốt 3.

### ⚠️ Cú lừa hai tầng (The Airlock Trap):
- Tại Terminal, người chơi phát hiện hồ sơ đã bị điền sẵn tên mình là **thủ phạm phá hoại cố ý** từ trước khi sự cố xảy ra.
- AI A.R.I.A **không ác ý** mà chỉ trung thành tuân theo dữ liệu đã bị ban lãnh đạo chỉnh sửa.
- Cánh cửa thép mở ra dẫn vào **Buồng Khử Áp (Decompression Chamber)**. Khi người chơi bước vào, cửa lập tức sập xuống sau lưng và **Protocol Purge** kích hoạt (xả khí độc tiêu hủy người chơi).
- Người chơi phải nhanh chóng cạy mở **Cửa Bảo Trì Khẩn Cấp (Emergency Maintenance Hatch)** ở góc buồng dựa trên gợi ý gián tiếp của A.R.I.A để thoát ra hành lang kỹ thuật.

---

## 🎮 2. Điều khiển & Hỗ trợ PC FPS / VR (Controls & Input)
Dự án sử dụng **Legacy Input Manager** (`activeInputHandler: 0` trong `ProjectSettings/ProjectSettings.asset`) với hệ thống điều khiển **PC FPS** kết hợp cầu nối **`VRInteractionBridge`** tách rời (decoupled):

### Chế độ PC First-Person (`FirstPersonController` + `PlayerInteractor` + `PhysicsGrabber`):
* **W, A, S, D:** Di chuyển nhân vật.
* **Chuột:** Nhìn xung quanh (Mouse Look).
* **[E]:** Tương tác chính:
  - Cầm / Nhặt Lõi Pin Năng Lượng.
  - Cắm Pin vào ổ máy phát phụ.
  - Xoay gương phản xạ laser 45 độ.
  - Nhặt thẻ từ an ninh.
  - Quẹt thẻ / Mở bàn phím Terminal nhập PIN `942` (gõ phím số `0-9` / Numpad, `Enter` xác nhận, `Backspace` xóa, `Esc` đóng).
  - Nghe băng ghi âm của Giám đốc.
  - **Cạy mở Cửa Bảo Trì Khẩn Cấp** (bấm 3 lần liên tiếp trong lúc Protocol Purge đang đếm ngược).
* **Chuột Trái [LMB]:** Ném nhẹ vật thể đang cầm trên tay.
* **[H]:** Bật / tắt bảng gợi ý nhiệm vụ (Technician Guide) trên HUD.
* **[R]:** Khởi động lại màn chơi nhanh.

### Chế độ VR tách rời (`VRInteractionBridge`):
* `VRInteractionBridge` được gắn độc lập trên `Player_FirstPersonRig` và tự kiểm tra trạng thái XR (`XRSettings.isDeviceActive` khi bật `ENABLE_VR` / `UNITY_XR`), không tạo ràng buộc cứng (Zero External Dependencies) khi chạy thuần trên PC.
* Khi thiết bị XR hoạt động, người chơi có thể dùng tia tay cầm (`rightControllerPoint`) với nút **Trigger (`Fire1` / `JoystickButton0`)** để tương tác và **Grip (`Fire2` / `JoystickButton1`)** để thả vật thể đang giữ.

---

## 🚀 3. Hướng dẫn cài đặt và chạy thử trong Unity

### Bước 1: Mở dự án trong Unity
1. Mở **Unity Hub**.
2. Chọn **Add** > Trỏ tới thư mục **`c:\Users\strea\OneDrive\Desktop\GameVR`**.
3. Mở dự án bằng **Unity 6000.6.7f1** (hoặc **Unity 2022+ LTS**) sử dụng **Built-in Render Pipeline** (không cần cài thêm package ngoài).

### Bước 2: Mở Scene chính hoặc tạo lại tài nguyên & màn chơi
1. Mở Scene chính tại **`Assets/Scenes/Sector7_Quarantine.unity`** (hoặc tạo/cập nhật bố cục prototype bằng menu Editor).
2. *(Tùy chọn Editor Tools)* Trên thanh Menu Unity:
   - **`Sector 7` > `Bake All Game Assets (Models, Audio, Textures, Materials)`** (`Sector7AssetBaker`): Tái tạo bộ tài nguyên `.wav`, `.png`, `.obj`, `.mat`.
   - **`Sector 7` > `Generate One-Room Hub Prototype`** (`Sector7LevelBuilder`): Tự động khởi tạo toàn bộ màn chơi trong Scene hiện tại:
     - Phòng thí nghiệm chính (`Floor`, `Walls`, `Ceiling`, `Zone_Center_QuantumCore`).
     - **Zone A:** Cửa Blast Door 2 cánh trượt, 3 chốt thủy lực, 3 đèn LED đổi màu đỏ/xanh.
     - **Zone B:** Máy phát điện phụ, ổ cắm Socket, Lõi Pin nhặt được.
     - **Zone C:** Bộ làm mát, nguồn phát tia Laser quang học, 2 bệ gương xoay 45°.
     - **Zone D:** Bàn làm việc, Thẻ từ Kỹ thuật viên trưởng, Băng ghi âm của Giám đốc, Máy tính Terminal.
     - **Zone E:** Buồng khử áp (`DecompressionChamber`), Cửa sập phía sau lưng, Cửa bảo trì khẩn cấp (`EmergencyHatch`), và Hành lang thoát hiểm (`EscapeTrigger`).
     - Hệ thống `Player_FirstPersonRig` (PC FPS + `VRInteractionBridge`), `Sector7_HUD_System`, `Tension_Atmosphere_Controller` và `[GameManager_System]` (`Sector7GameManager` + `AIAssistant`).
3. Thư mục **`Assets/Prefabs/`** lưu trữ các Prefab tái sử dụng của màn chơi (đạo cụ, trạm câu đố, cấu kiện buồng khử áp và player rig).

### Bước 3: Bấm nút Play ▶️
- Mở `Assets/Scenes/Sector7_Quarantine.unity` và bấm **Play** để trải nghiệm trọn vẹn chuỗi 5 giai đoạn: Cấp điện -> Làm mát -> Nhập PIN `942` -> Bước vào buồng khử áp -> Bẫy Protocol Purge -> Cạy cửa bảo trì thoát hiểm!

---

## 🧩 4. Cấu trúc dự án & mã nguồn (Project & Source Architecture)
```
GameVR/
├── .vsconfig
├── README.md
├── Packages/
│   ├── manifest.json                 // Chỉ dùng built-in modules + ugui/IDE (Zero External Dependencies)
│   └── packages-lock.json
├── ProjectSettings/                  // Unity 6000.6.7f1, Built-in RP, activeInputHandler: 0 (Legacy Input)
└── Assets/
    ├── Audio/                        // 13 file SFX .wav (kết hợp Sector7AudioSynthesizer fallback)
    ├── Editor/                       // 2 Editor scripts
    │   ├── Sector7AssetBaker.cs      // Tool bake âm thanh WAV, texture PNG, model OBJ, material PBR
    │   └── Sector7LevelBuilder.cs    // Tool tạo 1-click toàn bộ màn chơi + buồng khử áp
    ├── Materials/                    // 14 vật liệu .mat (Built-in Standard / Unlit / Emissive)
    ├── Models/                       // 16 mô hình 3D .obj
    ├── Prefabs/                      // Thư mục chứa các Prefab tái sử dụng của Sector 7
    ├── Scenes/
    │   └── Sector7_Quarantine.unity  // Scene chính của Sector 7: Quarantine
    ├── Textures/                     // 18 texture (9 .png + 9 .tga)
    └── Scripts/                      // 22 runtime C# scripts
        ├── Core/
        │   ├── Sector7GameManager.cs     // Quản lý 5 Phase cốt truyện, sự kiện Purge & Escape
        │   ├── Sector7AudioSynthesizer.cs// Bộ tổng hợp âm thanh thủ tục fallback khi thiếu clip
        │   ├── BlastDoorController.cs    // Cơ khí 3 chốt thủy lực, hoạt ảnh trượt mở cửa, đèn LED
        │   ├── DecompressionChamber.cs   // Logic bẫy buồng khử áp, đếm ngược 45s, phun sương
        │   ├── EmergencyHatch.cs         // Cửa bảo trì cạy mở vật lý (3 lần bấm [E])
        │   ├── EscapeTrigger.cs          // Vùng thoát hiểm cuối, fade to black, credits
        │   ├── TensionSystem.cs          // Tăng áp lực môi trường (đèn, khói, còi, rung camera)
        │   └── AIAssistant.cs            // Giọng dẫn lạnh lùng của AI A.R.I.A + phụ đề
        ├── Interaction/
        │   ├── IInteractable.cs          // Interface tương tác chuẩn (PC / VR ready)
        │   ├── PlayerInteractor.cs       // Raycast góc nhìn thứ nhất quét IInteractable
        │   ├── PhysicsGrabber.cs         // Nhặt, giữ và ném vật thể vật lý
        │   └── VRInteractionBridge.cs    // Cầu nối tương tác VR tách rời (decoupled XR bridge)
        ├── Puzzles/
        │   ├── Power/
        │   │   ├── PowerCell.cs          // Lõi Pin Năng Lượng
        │   │   └── PowerSocket.cs        // Ổ cắm pin tự snap và kích hoạt điện
        │   ├── Cooling/
        │   │   ├── LaserEmitter.cs       // Nguồn phát tia Laser quang học phản xạ
        │   │   ├── LaserReflector.cs     // Bệ gương xoay 45 độ chuyển hướng tia
        │   │   └── LaserReceiver.cs      // Cảm biến làm mát kích hoạt xả khí nitơ lỏng
        │   └── Terminal/
        │       ├── SecurityTerminal.cs   // Máy tính bảo mật, nhập PIN 942, in biên bản đổ tội
        │       ├── KeycardItem.cs        // Thẻ từ an ninh
        │       └── AudioLogPlayer.cs     // Băng ghi âm phơi bày âm mưu ban quản trị
        ├── Player/
        │   └── FirstPersonController.cs  // Di chuyển, xoay góc nhìn, nhấp nhô camera
        └── UI/
            └── Sector7HUD.cs             // Quản lý tâm ngắm, gợi ý [E], phụ đề, guide [H], restart [R]
```
