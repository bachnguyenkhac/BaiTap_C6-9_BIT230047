# Dungeon Adventure

Game 2D top-down dungeon crawler làm bằng Unity 6 và C#, chạy trên Windows và Android. Đây là bài tập cuối kì.

## Mở project

1. Cài Unity **6000.6.12f1** qua Unity Hub, kèm module Android Build Support.
2. Trong Unity Hub chọn **Add**, trỏ tới thư mục project.
3. Mở `Assets/_Project/Scenes/Bootstrap.unity` rồi bấm Play. Cũng có thể Play thẳng từ MainMenu hoặc Dungeon_01.

## Điều khiển

| Hành động | Bàn phím | Gamepad, nút cảm ứng |
| --- | --- | --- |
| Di chuyển | WASD, phím mũi tên | Cần trái |
| Tấn công | J, chuột trái | Nút West (X) |
| Chém xoáy | K | Nút North (Y) |
| Health Potion, Mana Potion | 1, 2 | LB, RB |
| Tương tác | E | Nút South (A) |
| Túi đồ | I, Tab | Select |
| Tạm dừng | Esc | Start |

Nhân vật và chiến đấu chưa có ở giai đoạn này, các phím trên mới được khai báo sẵn.

## Cấu trúc

- `Scripts/Core`: kênh sự kiện, trạng thái game.
- `Scripts/Managers`: GameManager, SceneLoader, AudioManager.
- `Scripts/Player`: InputReader.
- `Scripts/UI`: các màn hình.
- `Editor`: công cụ dựng Scene và tự kiểm tra, nằm trong menu **Dungeon Adventure**.
- `Tests`: unit test.

Các hệ thống trao đổi qua kênh sự kiện (ScriptableObject), không dùng Singleton.

## Tiến độ

- [x] Giai đoạn 1: Thiết kế
- [x] Giai đoạn 2: Tạo dự án
- [ ] Giai đoạn 3: Nhân vật
- [ ] Giai đoạn 4: Chiến đấu
- [ ] Giai đoạn 5: AI quái vật
- [ ] Giai đoạn 6: Bản đồ
- [ ] Giai đoạn 7: Vật phẩm
- [ ] Giai đoạn 8: Giao diện
- [ ] Giai đoạn 9: Boss
- [ ] Giai đoạn 10: Lưu và tải
- [ ] Giai đoạn 11: Kiểm thử
- [ ] Giai đoạn 12: Build
