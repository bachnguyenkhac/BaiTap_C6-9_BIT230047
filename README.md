# Dungeon Adventure – Bài tập Lập trình Game (Chương 6–9)

## Thông tin nhóm

- **Thành viên:**
  - Trần Vinh Trí – BIT230407
  - Bùi Việt Anh – BIT230496
  - Nguyễn Khắc Tuấn Bách – BIT230047
- **Lớp:** 23IT5
- **Repository:** https://github.com/bachnguyenkhac/BaiTap_C6-9_BIT230047
- **Video thuyết minh:** https://www.youtube.com/watch?v=8ZoNfGxZJ2s

## Giới thiệu

Game 2D top-down dungeon crawler làm bằng Unity 6 và C#, chạy trên Windows và Android. Đây là bài tập lớn cuối kì của nhóm.

## Mở project

1. Cài Unity **6000.6.12f1** qua Unity Hub, kèm module Android Build Support.
2. Trong Unity Hub chọn **Add**, trỏ tới thư mục project.
3. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi bấm Play. Cũng có thể Play thẳng từ MainMenu hoặc Dungeon_01.

## Điều khiển

| Hành động | Bàn phím | Gamepad, nút cảm ứng |
| --- | --- | --- |
| Di chuyển | WASD, phím mũi tên | Cần trái |
| Tấn công | J, chuột trái | Nút West (X) |
| Chém xoáy | Q | Nút North (Y) |
| Health Potion, Mana Potion | 1, 2 | LB, RB |
| Tương tác | E | Nút South (A) |
| Túi đồ | I, Tab | Select |
| Tạm dừng | Esc | Start |

## Nội dung game

- 3 tầng hầm ngục, 4 loại quái (Slime, Goblin, Skeleton, Mage) và Boss Chúa Ngục có 2 giai đoạn.
- Đánh thường, kỹ năng Chém xoáy, lên cấp, trang bị, nâng cấp bằng vàng ở bàn thờ.
- Rương, chìa khóa, cửa khóa, bẫy gai, bẫy tên, tinh thể lưu game.
- Game tự lưu khi vào màn mới và khi dùng tinh thể lưu. File lưu là `save.json` trong `Application.persistentDataPath`.

## Cấu trúc (`Assets/_Project`)

- `Scripts/Core`: kênh sự kiện, bể đối tượng, cài đặt.
- `Scripts/Player`, `Enemy`, `Combat`, `Items`, `Inventory`: gameplay.
- `Scripts/Managers`, `SaveSystem`, `UI`: luồng game, lưu và tải, giao diện.
- `ScriptableObjects`: toàn bộ chỉ số cân bằng.
- `Editor`: công cụ dựng nội dung, bot chơi thử và build, trong menu **Dungeon Adventure**.
- `Tests`: unit test.

Các hệ thống trao đổi qua kênh sự kiện (ScriptableObject), không dùng Singleton.

## Các phần đã thực hiện theo đề bài

- **Sprites & Animations:** sprite renderer, sprite sheet và các clip hoạt ảnh cho Player, quái và Boss; Animator Controller có tham số và chuyển trạng thái.
- **UI:** HUD hiển thị máu, mana, cấp độ, vàng, vật phẩm và thời gian hồi kỹ năng; menu, túi đồ, bảng tạm dừng và các nút bấm.
- **Prefabs:** Prefab cho nhân vật, quái, đạn, vật phẩm, hiệu ứng và UI; quái được sinh ra bằng `Instantiate` từ Prefab.
- **Lưu trữ:** `PlayerPrefs` cho cài đặt người chơi; `SaveData` kết hợp `JsonUtility` và file `save.json` trong `Application.persistentDataPath` để lưu/tải tiến trình.

## Công cụ trong menu Dungeon Adventure

- **Test > Unit tests and full playthrough**: chạy unit test rồi cho bot chơi từ đầu đến khi thắng. Kết quả ở `Logs/DungeonAdventure/playthrough.txt`.
- **Test > Wall collisions**: đẩy nhân vật vào mọi mặt tường và vật cản ở cả ba màn, cho quái lao và bắn đạn vào tường. Kết quả ở `Logs/DungeonAdventure/walls.txt`.
- **Test > Touch controls**: dùng ngón tay ảo chạm thử joystick và mọi nút cảm ứng ở tỉ lệ màn hình 20:9. Kết quả ở `Logs/DungeonAdventure/touch.txt`.
- **Build Windows**, **Build Android APK**: xuất bản vào thư mục `Builds`.
- **Rebuild all content**: dựng lại Prefab, dữ liệu và Scene từ code. Lệnh này **ghi đè chỉnh sửa tay** trong các Prefab và Scene đó.

## Cài bản Android

File `Builds/Android/DungeonAdventure.apk` cần Android 8.0 trở lên, máy 64-bit (ARM64). Trên trình giả lập, kéo file APK thả vào cửa sổ giả lập để cài.

## Hình và âm thanh

Hình pixel và âm thanh do nhóm tự tạo bằng code, không lấy từ nguồn ngoài. Xem `CREDITS.md`.
