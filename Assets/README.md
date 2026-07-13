# GeniGlobal

GeniGlobal là một game Unity 3D theo thể loại Platformer. Dự án được xây dựng để thể hiện các kiến thức Unity cơ bản gồm điều khiển nhân vật, collider / trigger, UI Canvas, và lưu tiến trình level.

## Mục Tiêu Đáp Ứng

- Điều khiển nhân vật bằng `Rigidbody`.
- Có thể mở rộng sang `Character Controller` hoặc `Transform` nếu cần demo thêm.
- Sử dụng `Collider` và `Trigger` cho map, trap, portal và vùng đích.
- Thiết kế UI bằng `Canvas`.
- Có hỗ trợ PC browser và mobile browser.
- Có lưu tiến trình level hiện tại.
- Có áp dụng Git cơ bản trong quá trình phát triển.

## Tổng Quan Game

Đây là một trò chơi 3D Platformer với các level liên tiếp. Người chơi di chuyển trên trục XZ, nhảy qua chướng ngại vật, đến đích để hoàn thành màn và tự động load level tiếp theo.

## Điều Khiển Nhân Vật

### PC / Browser

- `W`, `A`, `S`, `D` hoặc `Arrow Keys`: di chuyển nhân vật trên trục XZ.
- `Space`: nhảy.

### Mobile Browser

- `Joystick`: di chuyển nhân vật.
- `Button Jump`: nhảy.
- Hai nút này tự động ẩn / hiện theo nền tảng PC hoặc mobile.

## Map Và Gameplay

- Map có chiều rộng khoảng 3 đơn vị và chiều dài thay đổi theo từng level.
- Người chơi bắt đầu tại vị trí xuất phát của level.
- Điểm đích nằm ở cuối map.
- Có chướng ngại vật rơi tự động.
- Có moving obstacle.
- Có thể bổ sung thêm trap hoặc cơ chế sáng tạo khác để tăng điểm đánh giá.
- Khi đến đích, level hiện tại sẽ hoàn thành và tự động chuyển sang level tiếp theo.

## Level Và Lưu Tiến Trình

- Dự án hỗ trợ nhiều hơn 1 level.
- Tiến trình level hiện tại được lưu lại để người chơi có thể quay lại đúng màn đang chơi.
- Hệ thống chọn level và mở khóa level tiếp theo được quản lý qua `GameManager` và dữ liệu level.

## Cách Chạy Project

1. Mở project bằng Unity Editor.
2. Mở scene `Assets/Scenes/Home Scene.unity` để vào màn hình chính.
3. Chọn level từ menu hoặc mở trực tiếp `Assets/Scenes/Level 1.unity` để test.
4. Bấm Play để chạy.

## Cấu Trúc Chính

- `Assets/Scenes/`: scene của game.
- `Assets/00_Scripts/`: logic chính.
- `Assets/00_Scripts/Input/`: xử lý keyboard và mobile input.
- `Assets/00_Scripts/PlayerController/`: điều khiển nhân vật.
- `Assets/00_Scripts/Levels/`: tạo và quản lý danh sách level.
- `Assets/00_Scripts/UI/`: UI home, win/lose, chọn màn.
- `Assets/02_Prefabs/`: prefab cho player, UI, platform và các object khác.
- `Assets/Resources/Levels/`: dữ liệu level và tiến trình.

## Ghi Chú Kỹ Thuật

- `InputManager` tự phát hiện nền tảng và bật input phù hợp.
- `PlayerController` dùng `Rigidbody` để di chuyển và nhảy.
- `TrapBase` và `Portal` là các điểm vào cho cơ chế trap / trigger.
- `HomeUI` dùng để quay về Home Scene từ các màn khác.

