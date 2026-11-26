BTVN BUỔI 2 | UNITY CƠ BẢN CHO ART & CREATIVE					
Bài tập nhóm: Tạo 1 Scene xem trước vật phẩm (Game Puzzle) trong Unity					
					
THÔNG TIN CHUNG					
Hình thức	Mỗi team cùng dựng 1 scene Unity hoàn chỉnh. Mỗi thành viên phụ trách phần việc đúng vị trí của mình theo phân vai bên dưới				
Mục tiêu	"• Thực hành flow: lấy asset có sẵn trong project → dựng scene → bàn giao qua Git đúng quy chuẩn
• Phối hợp nhiều vai trò trên cùng 1 project mà không conflict"				
Tổng điểm	100 điểm/team = CHUYÊN MÔN (80 điểm) + HỌP TEAM – MINH CHỨNG (20 điểm). Điểm được cộng vào Leaderboard.				
Đề bài chi tiết	📄 Yêu cầu đầu ra – Scene xem trước vật phẩm (đọc kỹ trước khi làm)				
Hạn nộp	⏰ 11h00 - 27/11/2026 – Gắn foler vào Link Ouput - Quá hạn nộp team bị trừ 20 điểm				
Người chấm	"Phần A – Chuyên môn (80đ): Trainer anh ChienDM
Phần B – Họp team (20đ)"				
					
ĐỀ BÀI | SCENE XEM TRƯỚC VẬT PHẨM					
Scene cần có	"• Scroll View chứa tối thiểu 5 ô vật phẩm, dùng Grid Layout, căn đều, khoảng cách nhất quán, không bị cắt khi cuộn
• Vùng xem model 3D + tên, mô tả vật phẩm
• Mỗi ô có icon và trạng thái thường / được chọn"				
Tương tác	"• Mở scene → vật phẩm đầu tiên được chọn sẵn
• Chọn ô khác → model 3D, tên, mô tả, trạng thái chọn cập nhật đồng bộ
• Kéo để xoay model, có nút Reset về góc mặc định, có nút Đóng/Quay lại theo luồng hiện có của game
• Có VFX, animation, SFX phản hồi khi chọn"				
Hình ảnh & asset	"• Dùng tối thiểu 5 model CÓ SẴN trong project, material dùng toon shader, phong cách thống nhất với game puzzle
• Icon 2D tạo từ chính model được chọn
• Tận dụng sprite, font, texture, audio, hiệu ứng có sẵn. Thiếu asset/shader → ghi rõ phụ thuộc trước khi nhập asset mới
• Project nguồn: [TÊN PROJECT / NƠI LẤY ASSET]"				
Bố cục	"• Ưu tiên tỉ lệ dọc 9:16 (playable ad), chữ/nút nằm trong vùng an toàn
• Kiểm tra thêm ít nhất 1 tỉ lệ màn hình khác
• Nếu có nút CTA phải gọi đúng cơ chế đã có trong project, không đặt CTA giả"				
					
PHÂN VAI					
Vai trò	Đầu ra cần bàn giao			Branch gợi ý	
3D Artist	5 model; prefab/cấu hình preview thống nhất tỉ lệ, tâm xoay, ánh sáng; material toon đã gán và kiểm tra trong scene			feature/3d-preview	
2D Artist	5 icon khớp model; thành phần UI cho ô vật phẩm, nút, nền; file nguồn + file dùng trong Unity đặt đúng thư mục đã thống nhất			"feature/item-icons
(team có 2 người 2D: thêm feature/ui-elements)"	
Graphic Designer	Bố cục hoàn chỉnh trong Unity: căn chỉnh, khoảng cách, cỡ chữ, trạng thái chọn, vùng an toàn; ảnh chụp Game View 9:16 + 1 tỉ lệ khác			"feature/ui-layout
(team có 2 GD: tách theo phần việc, VD feature/ui-states)"	
Playable Ads Developer	Logic: tạo danh sách, chọn vật phẩm, đồng bộ icon/thông tin/model, xoay & reset, cuộn, đóng/quay lại, CTA (nếu có). Dữ liệu cấu hình được để thay vật phẩm không cần sửa UI. Chọn liên tiếp không sinh model/hiệu ứng chồng			feature/scene-logic	
VFX / Animation / SFX	Hiệu ứng ngắn khi chọn ô & chuyển model; âm thanh phản hồi, âm lượng đồng đều; chọn liên tục không chồng hiệu ứng/âm thanh, không che vật phẩm			feature/vfx-sfx	
Video Editor	1 video quay Game View trực tiếp trong Unity: mở scene, cuộn, chọn ≥3 vật phẩm, xoay model, VFX/SFX. MP4, 1080×1920, 30 fps, 15–30 giây. Không dùng UI giả lập. Dùng Unity Recorder nếu project đã có; nếu chưa, thống nhất công cụ quay trong Unity trước khi ghi hình.			feature/video	
Team thiếu vai	Team tự phân thành viên nhận vai còn thiếu trong ghi chú buổi họp				
					
GIT & PHỐI HỢP – LUẬT CHUNG					
Khởi tạo repo	Repo private, 1 remote dùng chung cho team. Có .gitignore chuẩn Unity, commit đủ file .meta, dùng Git LFS cho asset nhị phân lớn khi cần. Không commit Library, Temp, Obj, file cục bộ. Không tự ý xóa hoặc tạo lại file .meta.				
Branch	Mỗi người làm trên branch riêng theo phần việc; 2 người cùng vai thì tách branch theo phần việc nhỏ. KHÔNG commit trực tiếp lên nhánh chính. Đồng bộ branch với nhánh chính thường xuyên.				
Scene tích hợp	Thống nhất trước người phụ trách scene, prefab, thư mục asset. Chỉ 1 người sửa scene tích hợp tại 1 thời điểm; phần việc khác bàn giao qua prefab/script/asset riêng				
Pull Request	Mỗi phần việc merge qua PR có mô tả + ảnh/video minh họa (nếu liên quan UI). Ít nhất 1 thành viên khác review trước khi merge. Người tạo PR tự xử lý conflict và kiểm tra lại scene, prefab, .meta sau khi merge (không để thiếu reference).				
Video	Lưu video trên Drive, KHÔNG đưa vào Git. Branch feature/video chỉ chứa cấu hình Recorder (nếu có) và phần hướng dẫn quay lại video trong README.				
					
NỘP BÀI					
1. Git Repository	"• Source Unity hoàn chỉnh, scene tích hợp trên nhánh chính, không còn conflict
• Lịch sử branch/commit/PR thể hiện phần việc của từng người"				
2. Folder Google Drive	"• Video demo (MP4, 1080×1920, 30 fps, 15–30s)
• Screenshots Game View 9:16 + ít nhất 1 tỉ lệ khác
• 01 README bàn giao: đường dẫn scene/prefab; bảng đối chiếu asset (≥5 vật phẩm: tên vật phẩm, model/prefab, material/toon shader, icon, SFX/VFX); bảng phân vai: vai – người – branch; hướng dẫn mở scene, thay vật phẩm, quay lại video; phụ thuộc/lỗi còn tồn tại
• Họp team: Ảnh chụp các buổi họp team (online/offline) + Recap meeting note nội dung mỗi buổi - Ít nhất 1 buổi họp team trong tuần làm BTVN"				
Lưu ý	"• Share quyền Drive + Git cho Hiendtt@sonat.vn và Chiendm@sonat.vn TRƯỚC khi nộp
• Nộp muộn trừ 20 điểm"				
					
TIÊU CHÍ CHẤM ĐIỂM					
Tiêu chí	Chấm dựa trên	Điểm tối đa	Mức điểm	0 điểm khi	
A. CHUYÊN MÔN (80 ĐIỂM)					
1. Scene & chức năng	"• Scene mở được, không thiếu reference; ≥5 ô có icon + model tương ứng
• Grid cuộn được, không cắt ô; mở scene tự chọn vật phẩm đầu tiên
• Chọn ô → model, tên, mô tả, trạng thái UI đồng bộ
• Kéo xoay + Reset + Đóng/Quay lại hoạt động
• Chọn nhanh liên tục không sinh model trùng/chồng; thay vật phẩm bằng dữ liệu, không sửa UI"	20	"• 18–20: đủ tất cả, chạy ổn định
• 10–17: chạy được, thiếu 1–2 chức năng hoặc sinh model chồng khi chọn nhanh
• 1–9: chỉ chạy được một phần"	Scene không mở được trong project, hoặc tính năng chỉ là UI giả lập	
2. Model, material & icon	"• ≥5 model có sẵn trong project; tâm xoay, tỉ lệ, góc camera chuẩn – không xuyên nền, không bị cắt
• Material toon đúng phong cách puzzle, giữ màu chủ đạo dễ nhận diện
• Icon 2D tạo từ chính model, khớp model, rõ ở kích thước ô thật"	20	"• 18–20: đủ 5+ vật phẩm, đồng đều, đẹp
• 10–17: lệch tỉ lệ/icon chưa khớp ở 1–2 vật phẩm
• 1–9: dưới 5 vật phẩm hoặc không dùng toon shader"	Không có model/icon nào đạt yêu cầu	
3. Bố cục UI	"• Căn chỉnh, khoảng cách, cỡ chữ, trạng thái thường/được chọn rõ ràng
• Nội dung quan trọng nằm trong vùng an toàn
• Screenshot 9:16 + ≥1 tỉ lệ khác, không tràn bố cục"	10	"• 9–10: đạt cả 9:16 và tỉ lệ phụ
• 5–8: 9:16 đạt nhưng tràn/lệch ở tỉ lệ phụ, hoặc chỉ nộp screenshot 9:16
• 1–4: 9:16 bị tràn/lệch, hoặc bố cục rời rạc, chưa thống nhất"	Không có screenshot Game View	
4. VFX / Animation / SFX	"• Hiệu ứng ngắn khi chọn ô và chuyển model
• SFX phản hồi thao tác, âm lượng đồng đều
• Chọn liên tiếp không chồng hiệu ứng/âm thanh quá mức, không che vật phẩm"	10	"• 9–10: đủ VFX + anim + SFX, xử lý tốt chọn liên tiếp
• 5–8: thiếu 1 loại hoặc bị chồng khi chọn nhanh
• 1–4: có nhưng sơ sài"	Không có hiệu ứng/âm thanh nào	
5. Git & phối hợp	"• Gitignore Unity, đủ .meta, không commit Library/Temp/Obj
• Mỗi người 1 branch theo phần việc (2 người cùng vai tách branch), merge qua PR có mô tả + ≥1 review
• Nhánh chính chứa scene hoàn chỉnh, không conflict; commit/tag chốt bài khớp form"	10	"• 9–10: đủ branch + PR có mô tả + review; .gitignore chuẩn, đủ .meta, không commit Library/Temp/Obj
• 5–8: có branch nhưng PR thiếu mô tả/review, hoặc commit Library/Temp/Obj, thiếu .meta
• 1–4: phần lớn commit thẳng nhánh chính"	Không có repo hoặc trainer không truy cập được	
6. Video & gói bàn giao	"• Video (5đ): đúng định dạng, quay Game View trong Unity, thể hiện mở scene, cuộn, chọn ≥3 vật phẩm, xoay, VFX/SFX
• README (5đ): đường dẫn scene/prefab, bảng đối chiếu, hướng dẫn mở scene/thay vật phẩm/quay video, phụ thuộc còn tồn tại"	10	• Mỗi phần 5đ: đủ ý = 5, thiếu 1–2 ý = 3, sơ sài = 1	Phần video = 0 nếu không quay từ Unity hoặc dùng UI giả lập	