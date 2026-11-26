YÊU CẦU ĐẦU RA
Scene xem trước vật phẩm – game puzzle
Phiên bản: 1.0  |  Ngày: 16/11/2026

1. Mục tiêu và phạm vi
Tạo một scene Unity cho phép người chơi duyệt và xem trước tối thiểu 5 vật phẩm. Scene có danh sách icon dạng Grid Layout trong Scroll View, vùng xem model 3D, thông tin vật phẩm và phản hồi bằng chuyển động, VFX, SFX. Phong cách hình ảnh thống nhất với game puzzle hiện tại, sử dụng asset sẵn có trong project và material dùng toon shader.
Bản bàn giao gồm scene hoạt động trong Unity, các prefab/asset/cấu hình cần thiết, tài liệu đối chiếu asset, repository Git theo quy trình nhóm và một video quay trực tiếp từ scene trong Unity.

2. Yêu cầu trải nghiệm và bố cục
• Scroll View chứa tối thiểu 5 ô vật phẩm. Các ô dùng Grid Layout, căn đều, khoảng cách nhất quán, không bị cắt khi cuộn.
• Mỗi ô thể hiện icon vật phẩm và trạng thái thường/được chọn. Có thể bổ sung tên hoặc trạng thái khóa nếu dữ liệu game hiện tại hỗ trợ.
• Vật phẩm đầu tiên được chọn khi mở scene. Khi chọn ô khác, model 3D, tên, mô tả và trạng thái chọn cập nhật đồng bộ.
• Người dùng có thể kéo để xoay model 3D và dùng nút reset để trở về góc mặc định. Có nút đóng hoặc quay lại theo luồng hiện có của game.
• Bố cục ưu tiên tỉ lệ dọc 9:16 cho playable ad. Chữ, nút và nội dung quan trọng nằm trong vùng an toàn; kiểm tra thêm ít nhất một tỉ lệ màn hình khác.
• Nếu scene được dùng làm playable ad, nút CTA phải gọi đúng cơ chế đã có trong project. Không đặt CTA giả chỉ để phục vụ video.

3. Yêu cầu hình ảnh và asset
• Chọn tối thiểu 5 model có sẵn trong project. Lập bảng đối chiếu cho từng vật phẩm: tên, model/prefab, material, toon shader, icon và SFX/VFX sử dụng.
• Chuẩn hóa tâm xoay, tỉ lệ, vị trí và góc camera để mọi model nằm gọn trong vùng preview, không xuyên nền và không bị cắt.
• Thiết lập material toon phù hợp phong cách puzzle; giữ hình dáng và màu chủ đạo của từng vật phẩm dễ nhận diện.
• Tạo icon 2D từ chính các model được chọn. Icon phải khớp model 3D và rõ hình ở kích thước ô hiển thị thực tế.
• Tận dụng sprite, font, texture, audio và hiệu ứng hiện có. Nếu thiếu toon shader hoặc asset bắt buộc, ghi rõ phụ thuộc còn thiếu trước khi thay thế hoặc nhập asset mới.

4. Đầu ra theo vai trò
3D Artist
Danh sách ít nhất 5 model; prefab/cấu hình preview có tỉ lệ, tâm xoay và ánh sáng thống nhất; material toon đã gán và được kiểm tra trực quan trong scene.
2D Artist
Ít nhất 5 icon tương ứng với model; thành phần UI cần thiết cho ô vật phẩm, nút và nền; file nguồn và file dùng trong Unity được đặt trong thư mục đã thống nhất.
Graphic Designer
Bố cục hoàn chỉnh trong Unity gồm hệ thống căn chỉnh, khoảng cách, cỡ chữ, trạng thái chọn và vùng an toàn. Bàn giao ảnh chụp Game View ở tỉ lệ 9:16 và một tỉ lệ kiểm tra bổ sung.
Playable Ads Developer
Logic khởi tạo danh sách, chọn vật phẩm, đồng bộ icon/thông tin/model, xoay và reset model, cuộn, đóng/quay lại và CTA (nếu áp dụng). Dữ liệu được cấu hình để thay vật phẩm mà không phải sửa luồng UI. Chọn liên tiếp không tạo model hoặc hiệu ứng chồng ngoài ý muốn.
VFX / Animation / SFX
Hiệu ứng ngắn khi chọn ô và chuyển model; âm thanh phản hồi thao tác với âm lượng nhất quán. Xử lý lựa chọn liên tiếp để animation và âm thanh không chồng quá mức hoặc che khuất vật phẩm.
Video Editor
Một video quay Game View của scene chạy trong Unity, thể hiện mở scene, cuộn danh sách, chọn ít nhất 3 vật phẩm, xoay model và hiệu ứng/âm thanh. Định dạng đề xuất: MP4, 1080 × 1920, 30 fps, dài 15–30 giây. Dùng Unity Recorder nếu project đã có; nếu chưa có, thống nhất công cụ quay trong Unity trước khi ghi hình. Video không dùng UI giả lập thay cho tính năng chưa hoàn thiện.

5. Git và phối hợp tránh conflict
• Khởi tạo Git repository nếu project chưa có và kết nối remote dùng chung. Bàn giao địa chỉ repository. Thiết lập .gitignore phù hợp Unity; commit đầy đủ file .meta; dùng Git LFS cho asset nhị phân lớn khi cần.
• Mỗi thành viên làm trên branch riêng theo phần việc, ví dụ feature/3d-preview, feature/item-icons, feature/ui-layout, feature/scene-logic, feature/vfx-sfx và feature/video. Không commit trực tiếp lên nhánh chính.
• Trước khi làm, thống nhất người phụ trách từng scene, prefab và thư mục asset. Chỉ một người chỉnh sửa scene tích hợp tại một thời điểm; các phần việc khác được bàn giao qua prefab, script và asset riêng.
• Mỗi phần việc tích hợp bằng Pull Request có mô tả thay đổi và ảnh/video minh họa khi liên quan tới giao diện. Ít nhất một thành viên khác review trước khi merge.
• Đồng bộ branch thường xuyên. Người tạo PR xử lý conflict và kiểm tra file scene, prefab, .meta sau khi merge. Không tự ý xóa hoặc tạo lại .meta; không commit Library, Temp, Obj hoặc file cục bộ do máy tạo ra.
• Thống nhất nơi lưu video thành phẩm. Chỉ đưa video vào Git khi cách quản lý dung lượng đã được nhóm chấp thuận.

6. Tiêu chí nghiệm thu
• Scene mở được trong project và không có reference thiếu; tối thiểu 5 ô có icon và model 3D tương ứng.
• Grid cuộn được, chọn đúng vật phẩm và cập nhật đồng bộ model, thông tin, trạng thái UI; xoay/reset hoạt động.
• Material toon hiển thị đúng; model không bị cắt; bố cục không tràn ở các kích thước màn hình đã thống nhất.
• VFX, animation và SFX phản hồi đầy đủ, không lỗi khi chọn nhanh nhiều vật phẩm.
• Repository có lịch sử commit theo phần việc, PR/branch thể hiện quá trình tích hợp; nhánh chính chứa scene hoàn chỉnh và không còn conflict chưa xử lý.
• Có một video quay trực tiếp từ Unity thể hiện các chức năng đã nghiệm thu.

7. Gói bàn giao
Bàn giao đường dẫn scene và prefab trong project; bảng đối chiếu asset; hướng dẫn ngắn để mở scene, thay vật phẩm và quay lại video; ảnh chụp bố cục; link repository; link hoặc file video thành phẩm. Mọi phụ thuộc hoặc giới hạn còn lại phải được ghi rõ tại thời điểm bàn giao.

