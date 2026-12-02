# 🌲 Forest Ranger

**Forest Ranger** là tựa game hành động 2D góc nhìn từ trên xuống (top-down) được phát triển bằng **Unity 6 (URP 2D)**. Người chơi sẽ hóa thân thành một người kiểm lâm bảo vệ khu rừng: di chuyển theo các đường mòn, chiến đấu cận chiến với quái vật, thu thập tiền xu và bình máu, vượt qua các màn chơi, lưu/tải tiến trình và ghi danh lên bảng xếp hạng trực tuyến.

## 📑 Mục lục

- [Tính năng nổi bật](#-tính-năng-nổi-bật)
- [Điều khiển](#-điều-khiển)
- [Cơ chế & Luật chơi](#-cơ-chế--luật-chơi)
- [Tải & Chơi game (Releases)](#-tải--chơi-game-releases)
- [Yêu cầu hệ thống (Dành cho lập trình viên)](#-yêu-cầu-hệ-thống-dành-cho-lập-trình-viên)
- [Cài đặt & Chạy từ mã nguồn](#-cài-đặt--chạy-từ-mã-nguồn)
- [Bảng xếp hạng (REST API)](#-bảng-xếp-hạng-rest-api)
- [Cấu trúc thư mục](#-cấu-trúc-thư-mục)
- [Các script chính](#-các-script-chính)
- [Tài nguyên bên thứ ba](#-tài-nguyên-bên-thứ-ba)
- [Tác giả](#-tác-giả)

## ✨ Tính năng nổi bật

- **Hệ thống màn chơi:** Gồm 3 scene chính — **Main Menu** (`MainMenuScene`), **Màn 1** (`GameScene`), và **Màn 2** (`Level2Scene`). Người chơi chạm vào cổng thoát (`LevelExit`) để chuyển màn.
- **Bản đồ & Di chuyển:** Xây dựng trên **Tilemap**, giới hạn di chuyển theo các ô đường mòn (`PathWalkability`) kết hợp camera tự động bám theo nhân vật.
- **Chiến đấu cận chiến:** Tấn công diện rộng xung quanh nhân vật kèm hiệu ứng đẩy lùi (*knockback*) khi kẻ địch trúng đòn.
- **AI Kẻ địch đa dạng:** 3 loại quái vật (*Normal, Fast, Tank*) với máy trạng thái gồm `Idle`, `Patrol`, `Chase`, `Attack` và cơ chế tự hồi sinh sau khi bị tiêu diệt.
- **Túi đồ & Vật phẩm:** Hệ thống **Inventory** chứa tối đa 5 loại vật phẩm, hỗ trợ bình máu (nhỏ/lớn) và 3 loại tiền xu (Đồng/Bạc/Vàng).
- **Lưu & Tải game:** Lưu tiến trình ra file JSON, tích hợp sẵn nút **Continue** và **Delete Save** ngay tại Menu chính.
- **UI & Quản lý phiên chơi:** Hỗ trợ tạm dừng (Pause), màn hình Game Over và lưu **High Score** trong phiên chơi.
- **Bảng xếp hạng Online:** Tự động gửi điểm khi Game Over và hiển thị **Top 5** người chơi cao điểm nhất thông qua REST API.

## 🎮 Điều khiển

| Phím | Chức năng |
| --- | --- |
| `W` `A` `S` `D` hoặc `↑` `↓` `←` `→` | Di chuyển nhân vật |
| `Space` | Tấn công cận chiến |
| `H` | Dùng bình máu nhỏ (`+25 HP`) |
| `J` | Dùng bình máu lớn (`+50 HP`) |
| `Esc` | Tạm dừng / Tiếp tục game |
| `P` | *(Debug)* Cộng nhanh 10 điểm để thử nghiệm |

## ⚔️ Cơ chế & Luật chơi

### Người chơi

- **Máu tối đa:** 100 HP (về 0 sẽ Game Over).
- **Tấn công:** Gây **20 sát thương**, hồi chiêu **0.5 giây**, tầm đánh **1 đơn vị**.
- **Chuyển màn:** Máu, điểm số, tiền xu và vật phẩm trong túi đồ được giữ nguyên xuyên suốt các màn chơi thông qua `GameSession`.

### Kẻ địch

Tất cả kẻ địch đều có **50 HP** (bị hạ sau 3 đòn đánh):

| Loại kẻ địch | Tốc độ | Sát thương | Hồi chiêu | Điểm thưởng |
| --- | --- | --- | --- | --- |
| **Normal** | 2 | 10 | 1.0 giây | 100 |
| **Fast** | 4 | 5 | 0.7 giây | 150 |
| **Tank** | 2 | 25 | 2.0 giây | 300 |

### Tiền xu & Túi đồ

- **Giá trị xu:** Bronze Coin (`1 điểm`) · Silver Coin (`5 điểm`) · Gold Coin (`10 điểm`).
- **Inventory:** Chứa tối đa **5 loại** vật phẩm khác nhau. Nhặt vật phẩm đã có sẽ tự động cộng dồn số lượng; khi đầy 5 ô sẽ không thể nhặt thêm loại mới.

## 📦 Tải & Chơi game (Releases)

Nếu bạn chỉ muốn chơi game ngay mà không cần cài đặt Unity:

1. Truy cập trang **[Releases](https://github.com/minhloctran99/MyFirstProject/releases)** của repository.
2. Ở phiên bản mới nhất, tải về file nén `.zip` phù hợp với hệ điều hành của bạn (ví dụ: `ForestRanger-Windows.zip`).
3. Giải nén toàn bộ thư mục ra máy tính *(không chạy trực tiếp bên trong file `.zip`)*.
4. Mở file **`Forest Ranger.exe`** để bắt đầu chơi.

> [!NOTE]
> Nếu Windows Defender SmartScreen hiện cảnh báo khi mở lần đầu (do file chưa ký chứng chỉ số), hãy nhấn **More info** → **Run anyway** để chạy game.

## 💻 Yêu cầu hệ thống (Dành cho lập trình viên)

- **Unity Editor:** Phiên bản **`6000.3.26f1`** (Unity 6.3), cài đặt qua [Unity Hub](https://unity.com/download).
- **Packages chính** *(tự động cài đặt khi mở project)*:
  - Universal Render Pipeline `17.3.0`
  - 2D Feature Set `2.0.2`
  - Input System `1.20.0`
  - TextMeshPro (`uGUI 2.0.0`)
- **Backend *(Tùy chọn)*:** Một server REST API chạy tại `http://localhost:9999` để sử dụng tính năng bảng xếp hạng. *(Mã nguồn backend không nằm trong repository này).*

## 🚀 Cài đặt & Chạy từ mã nguồn

### 1. Clone repository

```bash
git clone https://github.com/minhloctran99/MyFirstProject.git
```

### 2. Mở trong Unity

1. Mở **Unity Hub** → chọn **Add** → trỏ đến thư mục `MyFirstProject`.
2. Mở dự án bằng đúng phiên bản **`6000.3.26f1`** *(lần đầu mở sẽ mất vài phút để Unity import asset và tải package)*.
3. Trong cửa sổ Project, mở scene `Assets/Scenes/MainMenuScene.unity`.
4. Nhấn nút **Play** để bắt đầu trải nghiệm.

### 3. Build game

Vào **File → Build Profiles**. Các scene đã được cấu hình sẵn theo đúng thứ tự:
`MainMenuScene` → `GameScene` → `Level2Scene`. Chọn nền tảng đích và nhấn **Build**.

> [!NOTE]
> **Vị trí file lưu game:** File `Savegame.json` được lưu tại `Application.persistentDataPath` trên máy tính của bạn. Vì file save có lưu tên scene hiện tại, hãy đảm bảo không đổi tên các scene đã khai báo trong Build Settings.

## 🌐 Bảng xếp hạng (REST API)

Game giao tiếp với server thông qua `NetworkManager`. Địa chỉ gốc mặc định là `http://localhost:9999/api` (có thể thay đổi trong Inspector tại trường `Api Base Url`).

| Method | Endpoint | Mô tả |
| --- | --- | --- |
| `POST` | `/api/scores` | Gửi điểm số lên server khi Game Over |
| `GET` | `/api/leaderboard` | Lấy danh sách điểm cao (game hiển thị Top 5) |

**Request gửi điểm (`POST /api/scores`):**

```json
{
  "playerName": "Warrior",
  "score": 3200
}
```

**Response mong đợi (`GET /api/leaderboard`):**

```json
{
  "players": [
    { "playerName": "Warrior", "score": 3200 }
  ]
}
```

> [!TIP]
> - Tên người chơi gửi lên API được lấy theo **tên của GameObject Player** trong scene.
> - Nếu không chạy backend, game vẫn hoạt động hoàn toàn bình thường; khu vực bảng xếp hạng chỉ hiển thị thông báo `Unable to load leaderboard.`
> - Bạn có thể dùng collection trong thư mục [`postman/`](postman) để kiểm thử nhanh 2 endpoint trên.

## 📁 Cấu trúc thư mục

```text
MyFirstProject/
├── Assets/
│   ├── Animations/Player/Clips/   # Animation clips của nhân vật
│   ├── Palettes/Forest/           # Tile Palette bản đồ rừng
│   ├── Prefabs/                   # NormalEnemy, FastEnemy, TankEnemy, LeaderboardRow
│   ├── Scenes/                    # MainMenuScene, GameScene, Level2Scene
│   ├── Scripts/                   # Toàn bộ mã nguồn C#
│   │   ├── Camera/                # CameraFollow
│   │   ├── data/                  # Model dữ liệu & UI bảng xếp hạng
│   │   ├── map/                   # PathWalkability
│   │   └── network/               # NetworkManager (REST API)
│   ├── Settings/                  # Cấu hình URP 2D
│   ├── Sprites/                   # Player, Enemy, Environment, Potion, Icon
│   ├── Tiles/Forest/              # Tile của bản đồ rừng
│   └── InputSystem_Actions.inputactions
├── Packages/                      # manifest.json
├── ProjectSettings/               # Cấu hình dự án Unity
└── postman/                       # Collection Postman cho REST API
```

## 🧩 Các script chính

| Nhóm | Script | Vai trò chính |
| --- | --- | --- |
| **Người chơi** | `PlayerMovement`, `PlayerCombat`, `PlayerHealth`, `PlayerInventory`, `PlayerItemUse`, `PlayerInteraction` | Di chuyển, tấn công, quản lý máu, túi đồ, dùng bình máu, nhặt xu/vật phẩm |
| **Kẻ địch** | `EnemyAI`, `Enemy Movement`, `EnemyCombat`, `EnemyHealth`, `EnemySpawner` | AI đa trạng thái, di chuyển, gây/nhận sát thương, hồi sinh |
| **Điều phối** | `GameManager`, `GameSession`, `PersistentGameManager`, `GameScore`, `LevelExit` | Pause, Game Over, giữ dữ liệu qua màn, tính điểm, chuyển màn |
| **Lưu trữ** | `SaveSystem`, `SaveLoadUI`, `SaveData`, `WorldItemManager` | Đọc/ghi `Savegame.json`, khôi phục trạng thái vật phẩm trên bản đồ |
| **Mạng** | `NetworkManager`, `LeaderboardUI` | Giao tiếp REST API, hiển thị bảng xếp hạng |
| **Giao diện** | `MainMenu`, `HealthBarUI`, `ScoreUI`, `CoinCounterUI`, `InventoryUI`, `HighScoreUI` | Hệ thống Menu và HUD trong game |

## 🎨 Tài nguyên bên thứ ba

Dự án có sử dụng một số asset từ bên thứ ba (vui lòng kiểm tra giấy phép tương ứng trước khi phát hành thương mại):

- **2D Medieval Weapon Pack** (`Assets/FlexUnit/2DMedievalWeaponPack`) — xem chi tiết tại `Readme.pdf` trong thư mục.
- **Free General RPG Icons** (`Assets/Pegasus Studios`).
- **TextMesh Pro** — sử dụng font Liberation Sans (giấy phép OFL).

## 👤 Tác giả

Phát triển bởi **minhloctran99** — Nhóm **D2DStudio**.
