# Scene xem trước vật phẩm Unity

Team dựng một scene xem trước bộ **Giỏ nông sản** gồm 7 vật phẩm. Nhóm trưởng kiêm Playable Ads Developer phụ trách tích hợp scene. **Mốc chốt bản nội bộ đề xuất là 10:00 ngày 27/11/2026. Hạn nộp chính thức là 11:00 cùng ngày.** [Tổng quan đề bài và thang điểm](overall.md)

## Danh sách vật phẩm

| Thứ tự | Tên trong game | Model gốc từ Hole3D | Ưu tiên tích hợp |
| --- | --- | --- | --- |
| 1 | Strawberry | `Strawberry_Whole_Top.asset` | Chọn mặc định |
| 2 | Banana | `Banana_Mini_Bunch.fbx` | Đợt 1 |
| 3 | Dragon Fruit | `Dragonfruit.asset` | Đợt 1 |
| 4 | Starfruit | `Starfruit.asset` | Đợt 1 |
| 5 | Eggplant | `Eggplant.fbx` | Đợt 1 |
| 6 | Pineapple | `Pineapple_Ripe.fbx` | Đợt 2 |
| 7 | Pumpkin | `Pumpkin_01.fbx` → `Pumpkin_01_Smoothed.asset` | Đợt 2 |

Model, texture và font **Baloo Chettan 2 Bold** lấy từ project **Hole3D**. Icon được render từ prefab preview đã gắn texture nguồn và shader `Garden Preview/Toon`. Giao diện và nội dung trong game dùng tiếng Anh. [Yêu cầu về asset](requirement.md)

Bản Collection dùng nền, header, khung xem, bục, nút và thẻ từ bộ UI do artist bàn giao trong `Assets/game-assets/Art/UI`. Scene đặt model 3D lên trên bục và lấy đúng tên, mô tả cùng icon từ ItemCatalog.

Âm thanh bàn giao nằm trong `Assets/game-assets/Sfx`. `SFX_Item.ogg` phát khi chọn vật phẩm, `SFX_spinWheel.ogg` phát theo quãng kéo xoay và `bg music final.ogg` lặp xuyên suốt hai màn hình.

## Cấu trúc Unity và Git

| Đường dẫn | Nội dung |
| --- | --- |
| `Assets/Game/Scenes` | Scene `Main.unity` mở trực tiếp bằng Play |
| `Assets/Game/Data` | `ItemCatalog.asset` và thứ tự vật phẩm. Strawberry ở index 0 |
| `Assets/Game/Runtime`, `Editor` | Script chạy game và công cụ tạo nội dung trong Editor |
| `Assets/Game/Input`, `Settings` | Input Actions và cấu hình render |
| `Assets/game-assets/Art` | Model, texture, material, shader, icon, font, âm thanh và sprite UI |
| `Assets/game-assets/Prefabs` | Prefab model và prefab ô UI dùng trong scene |
| `Assets/Editor/Template` | Tài liệu và asset hướng dẫn đi kèm template Unity |

`Assets/game-assets` là submodule SSH của `lnd-assets`. Khi làm trên máy khác, chạy `git submodule update --init --recursive` trước khi mở Unity. Khi bàn giao thay đổi asset, commit và đưa commit của submodule lên remote trước, rồi cập nhật con trỏ submodule trong repo project. Luôn giữ file `.meta` đi cùng asset.

## Các quyết định ghi vào recap họp

- [ ] Ghi Hole3D làm nguồn model và texture, cùng đường dẫn shader toon dùng trong scene.
- [ ] Điền người phụ trách từng dòng trong bảng phân công. Ghi rõ ai kiêm nhiệm nếu thiếu vai.
- [ ] Chốt link repo private, đường dẫn scene tích hợp và thư mục bàn giao prefab, icon, dữ liệu, VFX/SFX.
- [ ] Chốt luồng Đóng/Quay lại. Nếu có CTA, nối vào cơ chế sẵn có trong project. Chốt tỉ lệ kiểm tra thứ hai và công cụ quay Game View.
- [ ] Lưu ảnh và recap của ít nhất một buổi họp. Ghi người giữ link Drive, Link Output và phụ trách nộp bài.

## Phân công và đầu ra

| Vai trò | Người phụ trách | Branch gợi ý | Đầu ra bàn giao |
| --- | --- | --- | --- |
| 3D Artist | Điền tên | `feature/3d-preview` | Prefab từng món, material toon, tâm xoay và tỉ lệ đồng đều. Kiểm tra bố cục model trong vùng preview. |
| 2D Artist | Điền tên | `feature/item-icons` | Icon từ chính model tương ứng, sprite UI cho ô/nút/nền và file nguồn. |
| Graphic Designer | Điền tên | `feature/ui-layout` | Prefab UI có Scroll View và Grid Layout, trạng thái thường/được chọn, vùng an toàn và ảnh Game View ở hai tỉ lệ. |
| Playable Ads Developer | Nhóm trưởng | `feature/scene-logic` | Dữ liệu vật phẩm, logic chọn và cập nhật UI/model, cuộn, xoay, Reset, Đóng/Quay lại, CTA nếu áp dụng và scene tích hợp. |
| VFX / Animation / SFX | Điền tên | `feature/vfx-sfx` | Hiệu ứng khi chọn ô và chuyển model, animation và âm thanh phản hồi. Kiểm tra khi đổi món liên tục. |
| Video Editor | Điền tên | `feature/video` nếu có cấu hình hoặc hướng dẫn trong repo | Quay Game View từ bản đã merge. Lưu video thành phẩm trên Drive. |

Mỗi vật phẩm bàn giao cùng **ID, tên hiển thị, mô tả ngắn, prefab preview và icon**. Ghi thêm đường dẫn material/toon shader và SFX/VFX dùng trong bảng đối chiếu của README. Playable nối các mục qua cấu hình để thêm hoặc thay vật phẩm mà không sửa luồng UI.

## Thứ tự làm và tích hợp

1. **Dựng luồng chọn vật phẩm.** Playable tạo danh sách dữ liệu, ô mẫu và vùng preview bằng dữ liệu tạm để có thể làm song song với art. Graphic Designer và người làm hiệu ứng bàn giao qua prefab riêng.
2. **Chạy thử Strawberry trong Unity.** 3D bàn giao prefab toon trước để 2D tạo icon. Playable nối prefab và icon vào UI, kiểm tra chọn mặc định, tên, mô tả, kéo xoay và Reset. Dùng kết quả làm mẫu cho sáu món còn lại.
3. **Tích hợp đủ 5 món đầu, rồi thêm dứa và bí ngô bằng cấu hình.** Nhóm trưởng chỉnh sửa scene tích hợp. Các thành viên bàn giao qua prefab, script hoặc asset riêng. Các phần việc vào nhánh chính qua PR có mô tả, ảnh hoặc video nếu liên quan giao diện và ít nhất một người khác review. Commit đủ `.meta`, dùng `.gitignore` Unity và loại `Library`, `Temp`, `Obj` khỏi repo. Kiểm tra lại reference sau khi merge. [Quy định Git của đề](overall.md)
4. **Nghiệm thu trên nhánh chính, rồi quay và chuẩn bị gói nộp.** Nhóm trưởng kiểm tra checklist dưới đây. Video Editor quay bản đã nghiệm thu và tải lên Drive.

## Checklist nghiệm thu và nộp bài

- [ ] Scene mở được trên nhánh chính, đủ prefab và reference. Mục tiêu team là 7 món, mức tối thiểu của đề là 5.
- [ ] Dâu tây được chọn khi mở. Grid cuộn tới ô cuối, các ô hiển thị trọn vẹn trong vùng nhìn. Chọn một ô cập nhật đúng model, tên, mô tả và trạng thái.
- [ ] Kéo xoay, Reset và Đóng/Quay lại hoạt động. Model toon giữ tỉ lệ, khung hình và tâm xoay nhất quán. Chọn nhanh không làm chồng model, hiệu ứng hoặc âm thanh, hiệu ứng không che vật phẩm.
- [ ] Có ảnh Game View 9:16 và ít nhất một tỉ lệ khác. Chữ và nút nằm trong vùng an toàn.
- [ ] Video quay trực tiếp Game View, **MP4, 1080 × 1920, 30 fps, 15–30 giây**. Video thể hiện mở scene, cuộn, chọn ít nhất 3 món, xoay model và phản hồi VFX/SFX.
- [ ] README có đường dẫn scene/prefab, bảng đối chiếu asset, bảng vai–người–branch, hướng dẫn mở scene, thay vật phẩm, quay lại video và thông tin về phụ thuộc hoặc lỗi còn tồn tại.
- [ ] Drive có video, ảnh Game View, README và ảnh cùng recap họp. Link repo và commit hoặc tag chốt bài khớp form nộp.
- [ ] Cấp quyền cả Git và Drive cho `Hiendtt@sonat.vn` và `Chiendm@sonat.vn`, rồi gắn folder Drive vào Link Output trước **11:00 ngày 27/11/2026**. [Quy định nộp bài](overall.md)
