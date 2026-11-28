# Koi Thé MVC

Ứng dụng website KOI Thé xây dựng bằng ASP.NET Core MVC, Razor Views, Entity Framework Core và PostgreSQL. Dự án gồm website công khai, trang quản trị nội dung, quản lý đồ uống, chi nhánh và đơn hàng.

## Yêu cầu

- .NET 10 SDK
- Docker và Docker Compose
- PostgreSQL 17 (có thể chạy bằng Docker Compose)

## Cách chạy

Mở **Terminal** tại thư mục gốc của project, tức thư mục chứa `Koi.sln`, `Koi.Web.csproj` và `compose.yaml`. Chạy các lệnh sau trong chính thư mục đó:

1. Khởi động PostgreSQL và tạo database mới:

   ```bash
   docker compose up -d --wait
   docker compose exec postgres createdb -U koi koi_new
   ```

2. Khôi phục package và chạy ứng dụng:

   ```bash
   dotnet run
   ```

Để tải ảnh mới lên Cloudinary khi phát triển, điền `Cloudinary__CloudName`, `Cloudinary__ApiKey` và `Cloudinary__ApiSecret` vào `.env` ở thư mục gốc theo mẫu `.env.example`. Dùng một dòng `KEY=value` cho mỗi giá trị và khởi động lại ứng dụng sau khi sửa file.

Có thể dùng user secrets để cấu hình Cloudinary. Giá trị từ user secrets hoặc biến môi trường được ưu tiên hơn `.env`.

```bash
dotnet user-secrets set "Cloudinary:CloudName" "<cloud-name>"
dotnet user-secrets set "Cloudinary:ApiKey" "<api-key>"
dotnet user-secrets set "Cloudinary:ApiSecret" "<api-secret>"
```

Trong môi trường triển khai, có thể dùng các biến môi trường `Cloudinary__CloudName`, `Cloudinary__ApiKey` và `Cloudinary__ApiSecret`. Ảnh đã lưu trước đó vẫn sử dụng đường dẫn hiện có; các file trong `wwwroot/uploads` cần được giữ lại.

Các biểu mẫu quản trị yêu cầu JavaScript để tải ảnh trực tiếp từ trình duyệt lên Cloudinary. Server cấp chữ ký. Khi tải ảnh thành công, trình duyệt gửi URL HTTPS do Cloudinary trả về để server lưu. Ảnh đã tải lên nhưng biểu mẫu không được lưu có thể còn trong Cloudinary và cần được dọn dẹp khi phù hợp.

Mở trình duyệt tại `http://localhost:5118`; trang quản trị nằm tại `http://localhost:5118/Admin`.

Đăng nhập quản trị bằng `admin@koi.local` / `KoiDev@2026!`.


## Nội dung tĩnh

Chỉnh sửa chi nhánh, khu vực, tin tức, thực đơn và đồ uống nổi bật trong
`Components/Home/Data/PublicContent.json`, rồi build lại ứng dụng. Giữ nguyên
GUID của chi nhánh, khu vực và bài viết khi cập nhật nội dung để các liên kết
và bộ lọc đơn hàng cũ tiếp tục hoạt động. Các bảng nội dung cũ được giữ trong
PostgreSQL. Nội dung đã chỉnh qua quản trị có thể được đối chiếu với các bảng
này khi chuyển sang file tĩnh.
