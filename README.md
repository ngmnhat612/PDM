# PDM (Project Document Management)

Ứng dụng desktop quản lý tài liệu và dự án, xây dựng bằng **C# (.NET Framework)** theo mô hình 3 lớp (DAL – BLL – GUI).

> **Trạng thái:** Dự án đang trong quá trình phát triển (hoàn thành khoảng 30–40% chức năng dự kiến). Các module nền tảng (đăng nhập, quản lý loại tài liệu, giai đoạn dự án) đã hoạt động; các tính năng nâng cao (quản lý người dùng, báo cáo thống kê) đang được tiếp tục xây dựng.

## Tính năng hiện có

- Đăng nhập hệ thống, xử lý lỗi đăng nhập
- Quản lý loại tài liệu (Document Type)
- Quản lý giai đoạn dự án (Project Phase)
- Quản lý tài liệu bổ sung (Supplement)

## Kiến trúc

Dự án được tổ chức theo mô hình phân lớp:

```
PDM/
├── DAL/          # Data Access Layer — thao tác trực tiếp với database
├── BLL/          # Business Logic Layer — xử lý nghiệp vụ
├── DTO/          # Data Transfer Object — đối tượng truyền dữ liệu giữa các lớp
├── GUI/          # Giao diện người dùng (WinForms)
├── Helper/       # Các hàm hỗ trợ dùng chung
├── PDM.sln
└── README.md
```

## Công nghệ sử dụng

| Thành phần | Công nghệ |
|---|---|
| Ngôn ngữ | C# |
| Framework | .NET Framework |
| IDE | Visual Studio |
| Giao diện | Windows Forms |
| Kiến trúc | 3 lớp (DAL – BLL – GUI) |

## Hướng dẫn cài đặt và chạy thử

### Yêu cầu
- Visual Studio (khuyến nghị bản mới nhất)
- .NET Framework

### Các bước thực hiện

1. Clone dự án
   ```bash
   git clone https://github.com/ngmnhat612/PDM.git
   ```
2. Mở file `PDM.sln` bằng Visual Studio
3. Build solution (Ctrl+Shift+B)
4. Chạy project (F5)

## Demo

### Đăng nhập
![Đăng nhập](docs/screenshots/login.png)

### Giao diện chính & Thông báo
| Dashboard | Thông báo phê duyệt |
|---|---|
| ![Dashboard](docs/screenshots/dashboard.png) | ![Thông báo](docs/screenshots/notifications.png) |

### Quản lý dự án
| Thêm dự án | Danh sách dự án |
|---|---|
| ![Form thêm dự án](docs/screenshots/project-form.png) | ![Danh sách dự án](docs/screenshots/project-list.png) |

### Bộ lọc danh sách dự án
![Bộ lọc](docs/screenshots/project-filter.png)

## Định hướng phát triển tiếp theo

- Hoàn thiện chức năng quản lý người dùng và phân quyền
- Tích hợp báo cáo, thống kê tài liệu theo dự án
- Cải thiện giao diện người dùng
- Viết unit test cho các lớp nghiệp vụ (BLL)

## Thành viên thực hiện

| Họ và tên | Vai trò |
|---|---|
| Nguyễn Minh Nhật | Trưởng nhóm |
| Trần Thanh Thúy | Thành viên |
| Nguyễn Đăng Gia Huy | Thành viên |

## About

Dự án được phát triển trong quá trình học tập tại trường, nhằm thực hành thiết kế ứng dụng desktop theo mô hình phân lớp (DAL – BLL – GUI) với C# và .NET Framework.
