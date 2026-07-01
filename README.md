# HỆ THỐNG QUẢN LÝ KHÁCH SẠN (HOTEL MANAGEMENT SYSTEM)
# KIẾN TRÚC MICROSERVICES & API GATEWAY (.NET 9 & MYSQL)
================================================================================

Chào mừng bạn đến với tài liệu hướng dẫn và vận hành Hệ thống Quản lý Khách sạn.
Dự án áp dụng Clean Architecture kết hợp mô hình Client/Server (Microservices),
điều phối tập trung qua API Gateway (YARP), kết nối cơ sở dữ liệu MySQL và 
hỗ trợ quản lý phân quyền chi tiết (RBAC).

--------------------------------------------------------------------------------
1. MÔ TẢ CÁC THÀNH PHẦN HỆ THỐNG
--------------------------------------------------------------------------------
* Web App (Frontend): Giao diện chính viết bằng ASP.NET Core MVC.
* API Gateway (YARP): Cổng điều phối tập trung, kiểm tra phân quyền (RBAC) 
                      và chuyển tiếp các request tới microservice tương ứng.
* SSO / Auth API: Dịch vụ xử lý đăng nhập, quản lý Lễ tân (Employee) 
                  và Khách hàng (Customer).
* Search & Booking API: Dịch vụ tìm kiếm phòng trống, hiển thị thông tin phòng 
                        và xử lý Checkout phòng.
* Report API: Dịch vụ trích xuất thống kê doanh thu.

--------------------------------------------------------------------------------
2. DANH SÁCH CÁC ĐƯỜNG DẪN DỊCH VỤ (URL)
--------------------------------------------------------------------------------
Đường dẫn chính để truy cập giao diện Web App:
>> http://localhost:5136/User/Home

Bảng thông tin chi tiết các Endpoint hệ thống:
+-------------------+------------------------+------------------------+-------------------------------+
| Thành phần        | Đường dẫn HTTPS        | Đường dẫn HTTP         | Mô tả chi tiết                |
+-------------------+------------------------+------------------------+-------------------------------+
| Web App (MVC)     | https://localhost:7262 | http://localhost:5136  | Giao diện người dùng chính    |
| API Gateway (YARP)| https://localhost:7061 | http://localhost:5109  | Cổng chung truy cập tất cả API|
| Auth API          | https://localhost:7121 | http://localhost:5206  | Dịch vụ Xác thực & Người dùng |
| Booking API       | https://localhost:7212 | http://localhost:5191  | Dịch vụ Phòng & Đặt phòng    |
| Report API        | https://localhost:7048 | http://localhost:5099  | Dịch vụ Báo cáo doanh thu     |
+-------------------+------------------------+------------------------+-------------------------------+

--------------------------------------------------------------------------------
3. HƯỚNG DẪN KHỞI CHẠY BẰNG DOCKER
--------------------------------------------------------------------------------
Hệ thống đã được đóng gói hoàn chỉnh bằng Docker Compose. Cơ sở dữ liệu và cấu 
trúc các bảng sẽ được tự động khởi tạo trên container MySQL.

Bước 1: Yêu cầu chuẩn bị
  - Đã cài đặt Docker Desktop trên máy tính và đang ở trạng thái chạy (Running).

Bước 2: Khởi chạy dự án
  - Mở terminal (CMD/PowerShell hoặc Bash) tại thư mục gốc chứa file 'docker-compose.yml'.
  - Chạy câu lệnh duy nhất sau:
    $ docker compose up --build
  * Lưu ý: Quá trình build lần đầu tiên sẽ mất khoảng 1-3 phút để tải các thư viện .NET 9.

Bước 3: Kiểm tra & Dừng hệ thống
  - Khi log ghi nhận hệ thống chạy thành công, bạn có thể thực hiện kiểm thử trên Postman
    hoặc truy cập trực tiếp địa chỉ trình duyệt Web App.
  - Để dừng các container, nhấn 'Ctrl + C' trên terminal hoặc chạy lệnh:
    $ docker compose down

--------------------------------------------------------------------------------
4. HƯỚNG DẪN SỬ DỤNG POSTMAN ĐỂ KIỂM THỬ PHÂN QUYỀN (GATEWAY - RBAC)
--------------------------------------------------------------------------------
Dự án cung cấp sẵn file Postman Collection: [HotelManagement_PostmanCollection.json].

Bước 1: Import Collection
  1. Mở Postman / Bruno -> Click nút 'Import'.
  2. Chọn kéo thả file 'HotelManagement_PostmanCollection.json' vào.
  3. Sau khi import, toàn bộ request đều được cấu hình qua API Gateway (cổng 5109) 
     và tự động đồng bộ mã xác thực qua biến TOKEN.

Bước 2: Tạo dữ liệu mẫu (Seed Data)
  1. Vào thư mục 'Auth API' -> Chạy request 'Login (Admin)' để lấy Token có quyền Admin 
     (Token tự động lưu vào biến môi trường 'TOKEN').
  2. Vào thư mục 'Booking API (Rooms)' -> Chạy request 'Seed Data (admin only)' 
     để khởi tạo danh sách phòng trống và dữ liệu mẫu.

Bước 3: Quy trình Test Phân quyền (Role-Based Access Control)
  Hệ thống cung cấp sẵn 3 tài khoản đăng nhập tương ứng với 3 vai trò:
  - Admin (Username: admin)       : Toàn quyền hệ thống (Phòng, Báo cáo, Nhân viên).
  - Receptionist (Username: le tan): Quyền xem phòng, checkout và quản lý khách hàng.
  - Customer (Username: khach hang): Quyền tìm kiếm xem phòng công khai.

  * Kịch bản 1: Kiểm tra quyền Admin (Quản lý Nhân viên / Báo cáo)
    1. Gửi request 'Login (Admin)' trong thư mục 'Auth API'.
    2. Gọi request 'Get Employees (admin only)' hoặc 'Get Revenue Report (admin only)'.
    => Kết quả: Trả về thành công (200 OK) vì tài khoản hiện tại hợp lệ.

  * Kịch bản 2: Kiểm tra chặn quyền (Lễ tân gọi API Admin)
    1. Gửi request 'Login (Receptionist)' trong thư mục 'Auth API'. Token mới ghi đè biến TOKEN.
    2. Gọi lại request 'Get Employees (admin only)'.
    => Kết quả: Trả về lỗi (403 Forbidden) do Gateway chủ động chặn vì không đúng quyền.

  * Kịch bản 3: Kiểm tra quyền của Lễ tân (Quản lý Khách hàng / Checkout)
    1. Đảm bảo bạn đang sử dụng Token của 'Receptionist'.
    2. Gửi request 'Get Customers (staff only)' hoặc 'Checkout Room (staff only)'.
    => Kết quả: Trả về thành công (200 OK).

  * Kịch bản 4: Gọi API công khai (Public API)
    1. Bạn có thể gọi trực tiếp các API như 'Search Rooms (public)' hoặc 'Get Room By Id (public)'.
    => Kết quả: Không cần đính kèm Token, hệ thống vẫn trả về dữ liệu thành công (200 OK).

--------------------------------------------------------------------------------
5. CÁC DESIGN PATTERNS ĐÃ ÁP DỤNG TRONG DỰ ÁN
--------------------------------------------------------------------------------
1. Singleton Pattern (Creational)
   - Vị trí: HotelConfigurationManager.cs (Thư mục 2. Infrastructure)
   - Chi tiết: Quản lý cấu hình toàn cục (Tên khách sạn, VAT, giờ Check-in) bằng constructor 
     private và cơ chế Thread-safe Double-Check Locking, đảm bảo tính duy nhất.

2. Factory Method Pattern (Creational)
   - Vị trí: RoomFactory.cs (Thư mục 1. Core)
   - Chi tiết: Phương thức 'CreateRoom' nhận tham số loại phòng (standard, deluxe, vip) 
     và sử dụng switch expression để tự động khởi tạo đối tượng phòng tương ứng, 
     giúp tách biệt logic khởi tạo khỏi lớp Client.

3. Facade Pattern (Structural)
   - Vị trí: CheckOutFacade.cs (Thư mục 1. Core)
   - Chi tiết: Gom quy trình Checkout phức tạp gồm nhiều bước (Lấy thông tin -> Cập nhật State 
     -> Lưu DB -> Tính tiền hóa đơn kèm VAT -> Lưu hóa đơn) vào một hàm duy nhất 'ProcessCheckOut()'.

4. Composite Pattern (Structural)
   - Vị trí: CompositeService.cs (Domain) & ReportsController.cs (Presentation)
   - Chi tiết: Đồng nhất hóa các dịch vụ đơn lẻ (SingleService - Spa, Buffet) và các gói 
     combo lồng nhau (ServiceBundle) thông qua interface chung 'IHotelService' có hàm 'GetTotalPrice()'.

5. State Pattern (Behavioral)
   - Vị trí: Thư mục Thần phần trạng thái /Entities/States/ (Available, Occupied, Cleaning)
   - Chi tiết: Thực thể 'Room.cs' ủy thác (delegate) các hành vi đặt phòng/check-in/checkout 
     cho đối tượng trạng thái hiện tại. Tự động ném ngoại lệ nếu hành động không hợp lệ với trạng thái phòng.

6. Iterator Pattern (Behavioral)
   - Vị trí: RoomIterator.cs (Domain) & RoomsController.cs (Presentation)
   - Chi tiết: Định nghĩa bộ duyệt 'IRoomIterator' (HasNext, Next) và các trình duyệt cụ thể 
     (AvailableRoomIterator, FilteredRoomIterator) giúp duyệt qua bộ sưu tập phòng mà không 
     làm lộ cấu trúc lưu trữ nội bộ.
