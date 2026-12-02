[README.md](https://github.com/user-attachments/files/35758713/README.md)
# 🌲 Forest Ranger

Game hành động 2D nhìn từ trên xuống, làm bằng **Unity 6** (URP 2D). Người chơi vào vai một kiểm lâm trong khu rừng: di chuyển trên đường mòn, đánh quái, nhặt vàng và bình máu, qua màn, lưu/tải game và đưa điểm số lên bảng xếp hạng online.

> Repo: `MyFirstProject` · Tên sản phẩm trong Unity: **Forest Ranger** · Nhóm phát triển: **D2DStudio**

---

## Mục lục

- [Tính năng](#tính-năng)
- [Điều khiển](#điều-khiển)
- [Luật chơi](#luật-chơi)
- [Yêu cầu](#yêu-cầu)
- [Cài đặt và chạy](#cài-đặt-và-chạy)
- [Bảng xếp hạng (REST API)](#bảng-xếp-hạng-rest-api)
- [Cấu trúc thư mục](#cấu-trúc-thư-mục)
- [Các script chính](#các-script-chính)
- [Tài nguyên bên thứ ba](#tài-nguyên-bên-thứ-ba)

---

## Tính năng

- 3 scene: **Main Menu**, **Màn 1** (`GameScene`), **Màn 2** (`Level2Scene`); chạm cổng thoát (`LevelExit`) để sang màn tiếp theo.
- Di chuyển trên bản đồ **Tilemap**, chỉ đi được trên ô đường mòn (`PathWalkability`), camera bám theo người chơi.
- Chiến đấu cận chiến: đánh vòng tròn quanh người chơi, kẻ địch bị đẩy lùi (knockback) khi trúng đòn.
- 3 loại kẻ địch (Normal, Fast, Tank) với AI nhiều trạng thái: Idle, Patrol, Chase, Attack. Kẻ địch tự hồi sinh sau khi bị hạ.
- Hệ thống **inventory** (tối đa 5 loại vật phẩm), bình máu nhỏ và lớn, đồng xu Đồng/Bạc/Vàng.
- **Lưu / Tải game** ra file JSON, có nút Continue và Delete Save ở menu chính.
- **Tạm dừng** game, màn hình Game Over, **High Score** trong phiên chơi.
- **Bảng xếp hạng online**: gửi điểm khi Game Over và hiển thị top 5 qua REST API.

## Điều khiển

| Phím | Chức năng |
| --- | --- |
| `W` `A` `S` `D` hoặc phím mũi tên | Di chuyển |
| `Space` | Tấn công |
| `H` | Dùng bình máu nhỏ (+25 HP) |
| `J` | Dùng bình máu lớn (+50 HP) |
| `Esc` | Tạm dừng / tiếp tục |
| `P` | Cộng 10 điểm (phím thử nghiệm khi phát triển) |

## Luật chơi

**Người chơi**

- Máu tối đa 100. Hết máu là Game Over.
- Đòn đánh gây 20 sát thương, hồi chiêu 0,5 giây, tầm đánh 1 đơn vị.
- Máu, điểm, vàng và vật phẩm được giữ nguyên khi chuyển màn (`GameSession`).

**Kẻ địch** (mỗi con có 50 máu, bị hạ sau 3 đòn)

| Loại | Tốc độ | Sát thương | Hồi chiêu | Điểm thưởng |
| --- | --- | --- | --- | --- |
| Normal | 2 | 10 | 1 giây | 100 |
| Fast | 4 | 5 | 0,7 giây | 150 |
| Tank | 2 | 25 | 2 giây | 300 |

**Đồng xu**

| Loại | Điểm |
| --- | --- |
| Bronze Coin | 1 |
| Silver Coin | 5 |
| Gold Coin | 10 |

**Inventory**: tối đa 5 loại vật phẩm khác nhau. Nhặt thêm vật phẩm đã có thì cộng dồn số lượng; hết chỗ thì không nhặt được loại mới.

## Yêu cầu

- **Unity Editor `6000.3.26f1`** (Unity 6.3), cài qua [Unity Hub](https://unity.com/download).
- Các package chính (tự cài khi mở project): Universal Render Pipeline 17.3.0, 2D Feature Set 2.0.2, Input System 1.20.0, TextMeshPro (uGUI 2.0.0).
- (Tuỳ chọn) Một **backend REST API** chạy ở `http://localhost:9999` để dùng bảng xếp hạng. Backend **không nằm trong repo này**.

## Cài đặt và chạy

```bash
git clone https://github.com/minhloctran99/MyFirstProject.git
```

1. Mở **Unity Hub** → **Add** → chọn thư mục `MyFirstProject`.
2. Mở bằng đúng phiên bản `6000.3.26f1`. Lần đầu Unity sẽ import asset và tải package nên mất vài phút.
3. Mở scene `Assets/Scenes/MainMenuScene.unity`.
4. Nhấn **Play** để chơi thử.

**Build game**: vào **File → Build Profiles**, các scene đã được xếp sẵn theo thứ tự `MainMenuScene` → `GameScene` → `Level2Scene`, chọn nền tảng rồi nhấn **Build**.

**Nơi lưu game**: file `Savegame.json` nằm trong `Application.persistentDataPath` của máy đang chạy. Lưu ý: file save cũng lưu tên scene, nên cần đúng tên scene đã khai báo trong Build Settings.

## Bảng xếp hạng (REST API)

Game giao tiếp với backend qua `NetworkManager` (địa chỉ gốc mặc định `http://localhost:9999/api`, đổi được trong Inspector ở trường `Api Base Url`).

| Method | Endpoint | Mô tả |
| --- | --- | --- |
| `POST` | `/api/scores` | Gửi điểm khi Game Over |
| `GET` | `/api/leaderboard` | Lấy bảng xếp hạng (game hiển thị top 5) |

**Gửi điểm**

```json
{
  "playerName": "Warrior",
  "score": 3200
}
```

**Phản hồi mong đợi của `GET /api/leaderboard`**

```json
{
  "players": [
    { "playerName": "Warrior", "score": 3200 }
  ]
}
```

Ghi chú:

- Tên người chơi gửi lên backend là **tên của GameObject Player** trong scene.
- Nếu backend không chạy, game vẫn chơi bình thường; bảng xếp hạng chỉ hiện thông báo `Unable to load leaderboard.`
- Thư mục [`postman/`](postman) chứa collection Postman để thử nhanh hai endpoint trên.

## Cấu trúc thư mục

```text
MyFirstProject
├── Assets
│   ├── Animations/Player/Clips   # Animation clip của người chơi
│   ├── Palettes/Forest           # Tile Palette
│   ├── Prefabs                   # NormalEnemy, FastEnemy, TankEnemy, LeaderboardRow
│   ├── Scenes                    # MainMenuScene, GameScene, Level2Scene
│   ├── Scripts                   # Toàn bộ mã nguồn C#
│   │   ├── Camera                # CameraFollow
│   │   ├── data                  # Model và UI bảng xếp hạng
│   │   ├── map                   # PathWalkability
│   │   └── network               # NetworkManager (REST API)
│   ├── Settings                  # Cấu hình URP 2D
│   ├── Sprites                   # Player, Enemy, Environment, Potion, Icon
│   ├── Tiles/Forest              # Tile của bản đồ rừng
│   └── InputSystem_Actions.inputactions
├── Packages                      # manifest.json
├── ProjectSettings               # Cấu hình Unity
└── postman                       # Collection Postman cho API
```

## Các script chính

| Nhóm | Script | Vai trò |
| --- | --- | --- |
| Người chơi | `PlayerMovement`, `PlayerCombat`, `PlayerHealth`, `PlayerInventory`, `PlayerItemUse`, `PlayerInteraction` | Di chuyển, tấn công, máu, túi đồ, dùng bình máu, nhặt đồ và xu |
| Kẻ địch | `EnemyAI`, `Enemy Movement`, `EnemyCombat`, `EnemyHealth`, `EnemySpawner` | AI, di chuyển, gây sát thương, nhận sát thương, hồi sinh |
| Điều phối game | `GameManager`, `GameSession`, `PersistentGameManager`, `GameScore`, `LevelExit` | Pause, Game Over, giữ dữ liệu qua các màn, điểm số, qua màn |
| Lưu trữ | `SaveSystem`, `SaveLoadUI`, `SaveData`, `WorldItemManager` | Ghi/đọc `Savegame.json`, khôi phục vật phẩm trên bản đồ |
| Mạng | `NetworkManager`, `LeaderboardUI` | Gọi REST API, hiển thị bảng xếp hạng |
| Giao diện | `MainMenu`, `HealthBarUI`, `ScoreUI`, `CoinCounterUI`, `InventoryUI`, `HighScoreUI` | Menu và HUD |

## Tài nguyên bên thứ ba

Project dùng một số asset có sẵn, vui lòng xem điều khoản sử dụng của từng gói trước khi phát hành:

- **2D Medieval Weapon Pack** (`Assets/FlexUnit/2DMedievalWeaponPack`), xem thêm `Readme.pdf` trong thư mục.
- **Free General RPG Icons** (`Assets/Pegasus Studios`).
- **TextMesh Pro** (font Liberation Sans, giấy phép OFL).

## Tác giả

Phát triển bởi **minhloctran99** (D2DStudio).
