-- Script khởi tạo CSDL DatPhong cho SQL Server LocalDB (60 cơ sở lưu trú tại 6 khu vực, mỗi cơ sở 5-6 phòng)
IF OBJECT_ID('dbo.Reviews', 'U') IS NOT NULL DROP TABLE dbo.Reviews;
IF OBJECT_ID('dbo.BookingDetails', 'U') IS NOT NULL DROP TABLE dbo.BookingDetails;
IF OBJECT_ID('dbo.Bookings', 'U') IS NOT NULL DROP TABLE dbo.Bookings;
IF OBJECT_ID('dbo.HotelImages', 'U') IS NOT NULL DROP TABLE dbo.HotelImages;
IF OBJECT_ID('dbo.HotelAmenities', 'U') IS NOT NULL DROP TABLE dbo.HotelAmenities;
IF OBJECT_ID('dbo.Amenities', 'U') IS NOT NULL DROP TABLE dbo.Amenities;
IF OBJECT_ID('dbo.Rooms', 'U') IS NOT NULL DROP TABLE dbo.Rooms;
IF OBJECT_ID('dbo.RoomTypes', 'U') IS NOT NULL DROP TABLE dbo.RoomTypes;
IF OBJECT_ID('dbo.Hotels', 'U') IS NOT NULL DROP TABLE dbo.Hotels;
IF OBJECT_ID('dbo.Users', 'U') IS NOT NULL DROP TABLE dbo.Users;
GO

CREATE TABLE dbo.Users (
    UserId INT IDENTITY(1,1) PRIMARY KEY,
    Username NVARCHAR(50) NOT NULL UNIQUE,
    FullName NVARCHAR(100) NOT NULL,
    Email NVARCHAR(120) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    PasswordHash NVARCHAR(128) NOT NULL,
    Role NVARCHAR(20) NOT NULL DEFAULT N'Customer',
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.Hotels (
    HotelId INT IDENTITY(1,1) PRIMARY KEY,
    HotelName NVARCHAR(150) NOT NULL,
    Address NVARCHAR(250) NOT NULL,
    Location NVARCHAR(100) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    ContactPhone NVARCHAR(20) NOT NULL,
    ContactEmail NVARCHAR(120) NULL,
    ThumbnailUrl NVARCHAR(255) NULL,
    IsVisible BIT NOT NULL DEFAULT 1,
    IsFeatured BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);

CREATE TABLE dbo.RoomTypes (
    RoomTypeId INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hotels(HotelId),
    RoomTypeName NVARCHAR(120) NOT NULL,
    Capacity INT NOT NULL,
    PricePerNight DECIMAL(18, 0) NOT NULL,
    Description NVARCHAR(500) NULL,
    ImageUrl NVARCHAR(255) NULL
);

CREATE TABLE dbo.Rooms (
    RoomId INT IDENTITY(1,1) PRIMARY KEY,
    RoomTypeId INT NOT NULL FOREIGN KEY REFERENCES dbo.RoomTypes(RoomTypeId),
    RoomCode NVARCHAR(30) NOT NULL,
    Status NVARCHAR(30) NOT NULL DEFAULT N'Available'
);

CREATE TABLE dbo.Amenities (
    AmenityId INT IDENTITY(1,1) PRIMARY KEY,
    AmenityName NVARCHAR(100) NOT NULL,
    IconClass NVARCHAR(50) NULL
);

CREATE TABLE dbo.HotelAmenities (
    HotelId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hotels(HotelId),
    AmenityId INT NOT NULL FOREIGN KEY REFERENCES dbo.Amenities(AmenityId),
    PRIMARY KEY (HotelId, AmenityId)
);

CREATE TABLE dbo.HotelImages (
    ImageId INT IDENTITY(1,1) PRIMARY KEY,
    HotelId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hotels(HotelId),
    ImageUrl NVARCHAR(255) NOT NULL,
    Caption NVARCHAR(150) NULL,
    SortOrder INT NOT NULL DEFAULT 0
);

CREATE TABLE dbo.Bookings (
    BookingId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
    HotelId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hotels(HotelId),
    GuestName NVARCHAR(100) NOT NULL,
    GuestPhone NVARCHAR(20) NOT NULL,
    GuestEmail NVARCHAR(120) NOT NULL,
    CheckInDate DATE NOT NULL,
    CheckOutDate DATE NOT NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE(),
    Status NVARCHAR(50) NOT NULL DEFAULT N'Chờ xác nhận',
    TotalAmount DECIMAL(18, 0) NOT NULL,
    Notes NVARCHAR(500) NULL
);

CREATE TABLE dbo.BookingDetails (
    BookingDetailId INT IDENTITY(1,1) PRIMARY KEY,
    BookingId INT NOT NULL FOREIGN KEY REFERENCES dbo.Bookings(BookingId),
    RoomTypeId INT NOT NULL FOREIGN KEY REFERENCES dbo.RoomTypes(RoomTypeId),
    Quantity INT NOT NULL,
    PricePerNight DECIMAL(18, 0) NOT NULL,
    Nights INT NOT NULL
);

CREATE TABLE dbo.Reviews (
    ReviewId INT IDENTITY(1,1) PRIMARY KEY,
    UserId INT NOT NULL FOREIGN KEY REFERENCES dbo.Users(UserId),
    HotelId INT NOT NULL FOREIGN KEY REFERENCES dbo.Hotels(HotelId),
    BookingId INT NULL FOREIGN KEY REFERENCES dbo.Bookings(BookingId),
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment NVARCHAR(1000) NULL,
    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
);
GO

-- Tài khoản mẫu (Mật khẩu mặc định: 123456)
INSERT INTO dbo.Users (Username, FullName, Email, Phone, PasswordHash, Role) VALUES
(N'admin', N'Quản trị viên Hệ thống', N'admin@datphong.vn', N'0901000001', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Admin'),
(N'khach1', N'Nguyễn Văn An', N'an.nguyen@example.com', N'0912345678', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Customer'),
(N'khach2', N'Trần Thị Bình', N'binh.tran@example.com', N'0987654321', N'8d969eef6ecad3c29a3a629280e686cf0c3f5d5a86aff3ca12020c923adc6c92', N'Customer');

-- Danh mục tiện nghi
INSERT INTO dbo.Amenities (AmenityName, IconClass) VALUES
(N'Wi-Fi miễn phí', N'wifi'),
(N'Bãi đậu xe miễn phí', N'parking'),
(N'Hồ bơi ngoài trời', N'pool'),
(N'Nhà hàng & Ăn sáng', N'restaurant'),
(N'Điều hòa nhiệt độ', N'ac'),
(N'Lễ tân 24/7', N'desk'),
(N'Đưa đón sân bay', N'shuttle'),
(N'Phòng tập Gym', N'gym');

-- Dữ liệu 60 Khách sạn & Nhà nghỉ (6 khu vực x 10 cơ sở)
INSERT INTO dbo.Hotels (HotelName, Address, Location, Description, ContactPhone, ContactEmail, ThumbnailUrl, IsVisible, IsFeatured) VALUES
-- 1. ĐÀ LẠT (10 cơ sở)
(N'Khách sạn Thông Xanh Đà Lạt', N'12 Trần Phú, Phường 3', N'Đà Lạt', N'Khách sạn phong cách gỗ ấm áp giữa đồi thông, gần Hồ Xuân Hương.', N'02633822101', N'info@thongxanhdl.vn', N'Images/hotel-modern-warm.png', 1, 1),
(N'Nhà nghỉ Sương Mai Đà Lạt', N'45 Nguyễn Chí Thanh, Phường 1', N'Đà Lạt', N'Nhà nghỉ hiện đại, ấm cúng ngay trung tâm chợ đêm Đà Lạt.', N'02633822102', N'suongmai@dalatstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Đồi Mơ Boutique', N'88 Hoàng Văn Thụ, Phường 4', N'Đà Lạt', N'Không gian nghỉ dưỡng yên tĩnh, ánh đèn vàng ấm áp và ban công ngắm sương.', N'02633822103', N'doimo@dalathotel.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ An Nhiên Đà Lạt', N'19 Bùi Thị Xuân, Phường 2', N'Đà Lạt', N'Phòng sạch sẽ, nội thất gỗ thông tự nhiên, giá hợp lý cho gia đình.', N'02633822104', N'annhien@dalatstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Hoàng Lan Đà Lạt', N'06 Lê Đại Hành, Phường 1', N'Đà Lạt', N'Khách sạn trung tâm thuận tiện di chuyển, phục vụ bữa sáng nóng hổi.', N'02633822105', N'hoanglan@dalat.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Mây Trắng Đà Lạt', N'102 Phan Đình Phùng, Phường 2', N'Đà Lạt', N'Nhà nghỉ nhỏ xinh với sảnh đón khách ấm áp và chỗ đậu xe rộng rãi.', N'02633822106', N'maytrang@dalatstay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Thung Lũng Hoa', N'34 Phù Đổng Thiên Vương, Phường 8', N'Đà Lạt', N'Thiết kế hiện đại kết hợp sân vườn nhiều hoa, phù hợp nghỉ dưỡng.', N'02633822107', N'thunglunghoa@dl.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Bình Minh Xanh', N'55 Hai Bà Trưng, Phường 6', N'Đà Lạt', N'Nhà nghỉ gia đình thân thiện, đầy đủ nước nóng và Wi-Fi tốc độ cao.', N'02633822108', N'binhminhxanh@dl.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Camellia Đà Lạt', N'15 Ba Tháng Hai, Phường 1', N'Đà Lạt', N'Phòng ốc hiện đại, tông màu kem ấm áp, lễ tân trực 24/7.', N'02633822109', N'camellia@dl.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Cỏ May Đà Lạt', N'72 Yersin, Phường 10', N'Đà Lạt', N'Gần ga Đà Lạt, không gian yên bình, phòng ngủ gọn gàng ấm cúng.', N'02633822110', N'comay@dalatstay.vn', N'Images/guesthouse-cozy.png', 1, 0),

-- 2. PHÚ QUỐC (10 cơ sở)
(N'Biển Xanh Resort Phú Quốc', N'88 Trần Hưng Đạo, Dương Đông', N'Phú Quốc', N'Khu nghỉ dưỡng sát biển với hồ bơi vô cực và ánh nắng hoàng hôn rực rỡ.', N'02973999101', N'booking@bienxanhpq.vn', N'Images/resort-coastal.png', 1, 1),
(N'Nhà nghỉ Ngọc Trai Phú Quốc', N'24 Nguyễn Trung Trực, Dương Đông', N'Phú Quốc', N'Nhà nghỉ hiện đại gần chợ đêm Dương Đông, sạch sẽ và tiện nghi.', N'02973999102', N'ngoctrai@pqstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Hoàng Hôn Đảo Ngọc', N'115 Trần Hưng Đạo, Dương Tơ', N'Phú Quốc', N'Phòng hướng biển ấm áp, có xe đưa đón sân bay miễn phí.', N'02973999103', N'hoanghon@pqhotel.vn', N'Images/resort-coastal.png', 1, 0),
(N'Nhà nghỉ Sóng Biển Phú Quốc', N'40 Hùng Vương, Dương Đông', N'Phú Quốc', N'Cách bãi tắm 3 phút đi bộ, phòng thoáng mát, giá tiết kiệm.', N'02973999104', N'songbien@pqstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn San Hô Boutique', N'66 Đường 30 Tháng 4, Dương Đông', N'Phú Quốc', N'Kiến trúc đương đại ấm cúng, gần khu ẩm thực hải sản.', N'02973999105', N'sanho@pqhotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Gió Biển Phú Quốc', N'18 Lý Thường Kiệt, Dương Đông', N'Phú Quốc', N'Nhà nghỉ gia đình thân thiện, hỗ trợ đặt tour 4 đảo.', N'02973999106', N'giobien@pqstay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Ánh Dương Phú Quốc', N'150 Trần Hưng Đạo, Dương Tơ', N'Phú Quốc', N'Không gian nghỉ dưỡng hiện đại với hồ bơi ngoài trời và quầy bar.', N'02973999107', N'anhduong@pq.vn', N'Images/resort-coastal.png', 1, 0),
(N'Nhà nghỉ Hải Âu Phú Quốc', N'29 Mạc Thiên Tích, Dương Đông', N'Phú Quốc', N'Phòng đôi và phòng gia đình rộng rãi, điều hòa mát lạnh.', N'02973999108', N'haiau@pqstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Sunset Pearl', N'92 Trần Hưng Đạo, Dương Đông', N'Phú Quốc', N'Sảnh tiếp đón sang trọng tông gỗ ấm, phòng ốc tiêu chuẩn 4 sao.', N'02973999109', N'sunsetpearl@pq.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Dừa Xanh Phú Quốc', N'11 Cách Mạng Tháng 8, Dương Đông', N'Phú Quốc', N'Yên tĩnh, gần bến tàu, phù hợp khách công tác và phượt.', N'02973999110', N'duaxanh@pqstay.vn', N'Images/guesthouse-cozy.png', 1, 0),

-- 3. NHA TRANG (10 cơ sở)
(N'Khách sạn Hoàng Hôn Nha Trang', N'24 Trần Phú, Lộc Thọ', N'Nha Trang', N'Tầm nhìn hướng vịnh Nha Trang tuyệt đẹp, chỉ cách bãi biển 50m.', N'02583555101', N'contact@hoanghonnt.vn', N'Images/resort-coastal.png', 1, 1),
(N'Nhà nghỉ Biển Nhớ Nha Trang', N'15 Hùng Vương, Lộc Thọ', N'Nha Trang', N'Nhà nghỉ ấm cúng ngay phố Tây Nha Trang, thuận tiện ăn uống.', N'02583555102', N'biennho@ntstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Vịnh Xanh Nha Trang', N'78 Phạm Văn Đồng, Vĩnh Hải', N'Nha Trang', N'Khách sạn hiện đại ven biển phía Bắc, không gian thoáng đãng.', N'02583555103', N'vinhxanh@nthotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Cát Trắng Nha Trang', N'33 Nguyễn Thiện Thuật, Lộc Thọ', N'Nha Trang', N'Phòng ngủ gọn gàng, ánh sáng ấm áp, giá bình dân.', N'02583555104', N'cattrang@ntstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Diamond Bay City', N'50 Trần Phú, Lộc Thọ', N'Nha Trang', N'Thiết kế tinh tế, có hồ bơi và phòng tập gym hiện đại.', N'02583555105', N'diamond@nthotel.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Hoa Biển Nha Trang', N'12 Biệt Thự, Tân Lập', N'Nha Trang', N'Nhà nghỉ sạch đẹp, cách biển 4 phút đi bộ.', N'02583555106', N'hoabien@ntstay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Thủy Tiên Nha Trang', N'88 Hoàng Hoa Thám, Lộc Thọ', N'Nha Trang', N'Phục vụ chu đáo, phòng gia đình rộng rãi cho 4 người.', N'02583555107', N'thuytien@nt.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Nắng Vàng Nha Trang', N'27 Tuệ Tĩnh, Lộc Thọ', N'Nha Trang', N'Ấm áp như ở nhà, có chỗ gửi xe máy và ô tô miễn phí.', N'02583555108', N'nangvang@ntstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Pearl Sea Nha Trang', N'102 Trần Phú, Vĩnh Nguyên', N'Nha Trang', N'Gần cáp treo Vinpearl, nội thất gỗ sồi hiện đại.', N'02583555109', N'pearlsea@nt.vn', N'Images/resort-coastal.png', 1, 0),
(N'Nhà nghỉ Phương Nam Nha Trang', N'44 Nguyễn Thị Minh Khai, Tân Lập', N'Nha Trang', N'Trung tâm thành phố, di chuyển thuận lợi đến chợ Đầm.', N'02583555110', N'phuongnam@ntstay.vn', N'Images/guesthouse-cozy.png', 1, 0),

-- 4. ĐÀ NẴNG (10 cơ sở)
(N'Sông Hàn Boutique Hotel', N'102 Bạch Đằng, Hải Châu', N'Đà Nẵng', N'Khách sạn boutique ngay bờ sông Hàn, thuận tiện ngắm cầu Rồng.', N'02363777101', N'hello@songhanhotel.vn', N'Images/hotel-city-night.png', 1, 1),
(N'Nhà nghỉ Mỹ Khê Xanh', N'22 Loseby, Sơn Trà', N'Đà Nẵng', N'Nhà nghỉ hiện đại cách biển Mỹ Khê 200m, sạch sẽ, yên tĩnh.', N'02363777102', N'mykhexanh@dnstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Cầu Rồng Đà Nẵng', N'56 Nguyễn Văn Linh, Hải Châu', N'Đà Nẵng', N'Khách sạn trung tâm gần sân bay, phong cách ấm áp hiện đại.', N'02363777103', N'caurong@dnhotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Bình Yên Sơn Trà', N'18 Phạm Văn Đồng, Sơn Trà', N'Đà Nẵng', N'Phòng ốc thoáng mát, có ban công nhỏ và lễ tân 24/7.', N'02363777104', N'binhyen@dnstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Golden Beach Đà Nẵng', N'120 Võ Nguyên Giáp, Ngũ Hành Sơn', N'Đà Nẵng', N'Đối diện bãi biển Mỹ Khê, hồ bơi tầng thượng view biển.', N'02363777105', N'goldenbeach@dn.vn', N'Images/resort-coastal.png', 1, 0),
(N'Nhà nghỉ Hoa Sứ Đà Nẵng', N'35 Phan Châu Trinh, Hải Châu', N'Đà Nẵng', N'Nhà nghỉ trung tâm, tiện đi chợ Hàn và bảo tàng Chăm.', N'02363777106', N'hoasu@dnstay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Sun River Đà Nẵng', N'80 Trần Hưng Đạo, Sơn Trà', N'Đà Nẵng', N'Tầm nhìn thẳng ra sông Hàn lung linh về đêm.', N'02363777107', N'sunriver@dn.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Thanh Bình Đà Nẵng', N'49 Hà Bổng, Sơn Trà', N'Đà Nẵng', N'Giá cả phải chăng, phòng có cửa sổ đón nắng tự nhiên.', N'02363777108', N'thanhbinh@dnstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Hana Boutique', N'14 Lê Duẩn, Hải Châu', N'Đà Nẵng', N'Thiết kế tối giản ấm áp, có nhà hàng phục vụ điểm tâm.', N'02363777109', N'hana@dnhotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Gió Đông Đà Nẵng', N'71 Hồ Nghinh, Sơn Trà', N'Đà Nẵng', N'Gần biển, phù hợp nhóm bạn và gia đình đi nghỉ cuối tuần.', N'02363777110', N'giodong@dnstay.vn', N'Images/guesthouse-cozy.png', 1, 0),

-- 5. HÀ NỘI (10 cơ sở)
(N'Khách sạn Hồ Gươm Boutique', N'28 Hàng Trống, Hoàn Kiếm', N'Hà Nội', N'Vị trí trung tâm bên Hồ Hoàn Kiếm, kiến trúc ấm áp sang trọng.', N'02438222101', N'hoguom@hanoihotel.vn', N'Images/hotel-city-night.png', 1, 1),
(N'Nhà nghỉ Phố Cổ Hà Nội', N'18 Ngõ Hàng Bạc, Hoàn Kiếm', N'Hà Nội', N'Trong lòng Phố Cổ, cách Hồ Gươm 300m, ấm cúng và thân thiện.', N'02438222102', N'phoco@hanoistay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Tràng An Heritage', N'42 Lý Thường Kiệt, Hoàn Kiếm', N'Hà Nội', N'Không gian thanh lịch với nội thất gỗ ấm và dịch vụ chuyên nghiệp.', N'02438222103', N'trangan@hanoihotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Tây Hồ Xanh', N'105 Xuân Diệu, Tây Hồ', N'Hà Nội', N'Gần Hồ Tây lộng gió, không gian yên tĩnh, sạch đẹp.', N'02438222104', N'tayho@hanoistay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Thăng Long Plaza', N'60 Kim Mã, Ba Đình', N'Hà Nội', N'Thuận tiện đi công tác, phòng ốc hiện đại và cách âm tốt.', N'02438222105', N'thanglong@hn.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Hoa Đào Hà Nội', N'25 Cầu Giấy, Cầu Giấy', N'Hà Nội', N'Gần tuyến đường lớn, giá hợp lý cho khách đi công tác ngắn ngày.', N'02438222106', N'hoadao@hanoistay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Hà Thành Cozy', N'14 Hàng Gai, Hoàn Kiếm', N'Hà Nội', N'Thiết kế boutique ấm áp với sảnh đón khách sang trọng.', N'02438222107', N'hathanh@hn.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Mai Anh Hà Nội', N'33 Thái Hà, Đống Đa', N'Hà Nội', N'Nhà nghỉ gia đình gọn gàng, đầy đủ điều hòa 2 chiều.', N'02438222108', N'maianh@hanoistay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Hoàng Thành', N'88 Phan Đình Phùng, Ba Đình', N'Hà Nội', N'Nằm trên con phố rợp bóng cây, không khí yên bình.', N'02438222109', N'hoangthanh@hn.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Sen Vàng Hà Nội', N'19 Trần Duy Hưng, Cầu Giấy', N'Hà Nội', N'Tiện nghi đầy đủ, nhận trả phòng linh hoạt 24/7.', N'02438222110', N'senvang@hanoistay.vn', N'Images/guesthouse-cozy.png', 1, 0),

-- 6. TP. HỒ CHÍ MINH (10 cơ sở)
(N'Khách sạn Sài Gòn Warmth', N'45 Lê Lợi, Quận 1', N'TP. Hồ Chí Minh', N'Khách sạn hiện đại trung tâm Quận 1, gần chợ Bến Thành.', N'02838111101', N'info@sgwarmth.vn', N'Images/hotel-city-night.png', 1, 1),
(N'Nhà nghỉ Thảo Điền Cozy', N'22 Xuân Thủy, TP. Thủ Đức', N'TP. Hồ Chí Minh', N'Nhà nghỉ phong cách hiện đại ấm áp tại khu Thảo Điền yên tĩnh.', N'02838111102', N'thaodien@sgstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Bến Thành Boutique', N'78 Thủ Khoa Huân, Quận 1', N'TP. Hồ Chí Minh', N'Sảnh tiếp tân gỗ ấm sang trọng, phục vụ ăn sáng miễn phí.', N'02838111103', N'benthanh@sghotel.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Phố Tây Bùi Viện', N'112 Đề Thám, Quận 1', N'TP. Hồ Chí Minh', N'Thuận tiện khám phá ẩm thực đêm Sài Gòn, phòng sạch đẹp.', N'02838111104', N'photay@sgstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Tân Sơn Nhất Hub', N'50 Trường Sơn, Tân Bình', N'TP. Hồ Chí Minh', N'Chỉ cách sân bay Tân Sơn Nhất 5 phút, hỗ trợ đưa đón.', N'02838111105', N'tsnhub@sghotel.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Phú Mỹ Hưng', N'34 Nguyễn Văn Linh, Quận 7', N'TP. Hồ Chí Minh', N'Khu đô thị xanh mát, yên tĩnh và có bãi đậu xe rộng.', N'02838111106', N'pmh@sgstay.vn', N'Images/hotel-lobby.png', 1, 0),
(N'Khách sạn Đồng Khởi Central', N'19 Đồng Khởi, Quận 1', N'TP. Hồ Chí Minh', N'Kiến trúc tinh tế, phòng rộng rãi với ánh sáng vàng ấm.', N'02838111107', N'dongkhoi@sg.vn', N'Images/hotel-modern-warm.png', 1, 0),
(N'Nhà nghỉ Gia Định Sài Gòn', N'67 Phan Đăng Lưu, Phú Nhuận', N'TP. Hồ Chí Minh', N'Nhà nghỉ bình dân chất lượng cao, gần trung tâm.', N'02838111108', N'giadinh@sgstay.vn', N'Images/guesthouse-cozy.png', 1, 0),
(N'Khách sạn Landmark View', N'88 Điện Biên Phủ, Bình Thạnh', N'TP. Hồ Chí Minh', N'Tầm nhìn thành phố hiện đại về đêm, có phòng tập gym.', N'02838111109', N'landmarkview@sg.vn', N'Images/hotel-city-night.png', 1, 0),
(N'Nhà nghỉ Hoa Mai Quận 3', N'15 Võ Văn Tần, Quận 3', N'TP. Hồ Chí Minh', N'Con đường rợp bóng cây xanh, phòng ấm cúng giá tốt.', N'02838111110', N'hoamai@sgstay.vn', N'Images/guesthouse-cozy.png', 1, 0);
GO

-- Tự động sinh Loại phòng (3 loại/cơ sở), Phòng (5 hoặc 6 phòng/cơ sở), Tiện nghi và Hình ảnh cho toàn bộ 60 cơ sở
DECLARE @HotelId INT = 1;
DECLARE @MaxHotelId INT = (SELECT MAX(HotelId) FROM dbo.Hotels);
DECLARE @HotelName NVARCHAR(150);
DECLARE @ThumbUrl NVARCHAR(255);
DECLARE @IsNhaNghi BIT;
DECLARE @Rt1 INT, @Rt2 INT, @Rt3 INT;
DECLARE @BasePrice DECIMAL(18,0);

WHILE @HotelId <= @MaxHotelId
BEGIN
    SELECT @HotelName = HotelName, @ThumbUrl = ThumbnailUrl
    FROM dbo.Hotels WHERE HotelId = @HotelId;

    SET @IsNhaNghi = CASE WHEN @HotelName LIKE N'Nhà nghỉ%' THEN 1 ELSE 0 END;
    SET @BasePrice = CASE WHEN @IsNhaNghi = 1 THEN 350000 + ((@HotelId % 4) * 30000) ELSE 680000 + ((@HotelId % 5) * 60000) END;

    -- 3 loại phòng cho mỗi cơ sở
    IF @IsNhaNghi = 1
    BEGIN
        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Đơn Tiêu Chuẩn', 2, @BasePrice, N'1 giường đôi ấm áp, điều hòa, Wi-Fi tốc độ cao.', N'Images/room-standard.png');
        SET @Rt1 = SCOPE_IDENTITY();

        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Đôi Thoáng Mát', 2, @BasePrice + 150000, N'Cửa sổ rộng đón sáng tự nhiên, nội thất gỗ hiện đại.', N'Images/room-deluxe.png');
        SET @Rt2 = SCOPE_IDENTITY();

        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Nhóm 4 Người', 4, @BasePrice + 320000, N'2 giường đôi lớn rộng rãi, phù hợp gia đình hoặc nhóm bạn.', N'Images/room-suite.png');
        SET @Rt3 = SCOPE_IDENTITY();
    END
    ELSE
    BEGIN
        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Standard Hiện Đại', 2, @BasePrice, N'Giường Queen êm ái, ánh sáng dịu nhẹ, đầy đủ tiện nghi.', N'Images/room-standard.png');
        SET @Rt1 = SCOPE_IDENTITY();

        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Deluxe Ban Công', 2, @BasePrice + 350000, N'Không gian rộng 32m2, góc thư giãn ấm áp, kèm bữa sáng.', N'Images/room-deluxe.png');
        SET @Rt2 = SCOPE_IDENTITY();

        INSERT INTO dbo.RoomTypes (HotelId, RoomTypeName, Capacity, PricePerNight, Description, ImageUrl)
        VALUES (@HotelId, N'Phòng Gia Đình Suite', 4, @BasePrice + 850000, N'2 giường lớn cùng phòng khách riêng, tầm nhìn thoáng đẹp.', N'Images/room-suite.png');
        SET @Rt3 = SCOPE_IDENTITY();
    END

    -- Mỗi cơ sở có từ 5 đến 6 phòng (cơ sở lẻ 5 phòng, cơ sở chẵn 6 phòng)
    INSERT INTO dbo.Rooms (RoomTypeId, RoomCode, Status) VALUES
    (@Rt1, N'101', N'Available'),
    (@Rt1, N'102', N'Available'),
    (@Rt2, N'201', N'Available'),
    (@Rt2, N'202', N'Available'),
    (@Rt3, N'301', N'Available');

    IF (@HotelId % 2 = 0)
    BEGIN
        INSERT INTO dbo.Rooms (RoomTypeId, RoomCode, Status) VALUES (@Rt3, N'302', N'Available');
    END

    -- Gán tiện nghi
    INSERT INTO dbo.HotelAmenities (HotelId, AmenityId) VALUES (@HotelId, 1), (@HotelId, 5), (@HotelId, 6);
    IF @IsNhaNghi = 0
    BEGIN
        INSERT INTO dbo.HotelAmenities (HotelId, AmenityId) VALUES (@HotelId, 2), (@HotelId, 4);
        IF (@HotelId % 3 = 0) INSERT INTO dbo.HotelAmenities (HotelId, AmenityId) VALUES (@HotelId, 3), (@HotelId, 7);
    END

    -- Gán bộ sưu tập hình ảnh
    INSERT INTO dbo.HotelImages (HotelId, ImageUrl, Caption, SortOrder) VALUES
    (@HotelId, @ThumbUrl, N'Không gian bên ngoài cơ sở', 1),
    (@HotelId, N'Images/hotel-lobby.png', N'Sảnh lễ tân hiện đại, ấm áp', 2),
    (@HotelId, N'Images/room-deluxe.png', N'Phòng nghỉ tiện nghi, ánh sáng dịu', 3);

    SET @HotelId = @HotelId + 1;
END
GO

-- Dữ liệu mẫu Bookings & Reviews
INSERT INTO dbo.Bookings (UserId, HotelId, GuestName, GuestPhone, GuestEmail, CheckInDate, CheckOutDate, CreatedAt, Status, TotalAmount, Notes) VALUES
(2, 1, N'Nguyễn Văn An', N'0912345678', N'an.nguyen@example.com', DATEADD(DAY, -10, CAST(GETDATE() AS DATE)), DATEADD(DAY, -8, CAST(GETDATE() AS DATE)), DATEADD(DAY, -15, GETDATE()), N'Đã trả phòng', 2180000, N'Nhận phòng buổi chiều'),
(2, 11, N'Nguyễn Văn An', N'0912345678', N'an.nguyen@example.com', DATEADD(DAY, 5, CAST(GETDATE() AS DATE)), DATEADD(DAY, 7, CAST(GETDATE() AS DATE)), DATEADD(DAY, -1, GETDATE()), N'Chờ xác nhận', 1480000, N'Cần phòng tầng cao'),
(3, 21, N'Trần Thị Bình', N'0987654321', N'binh.tran@example.com', DATEADD(DAY, 3, CAST(GETDATE() AS DATE)), DATEADD(DAY, 6, CAST(GETDATE() AS DATE)), DATEADD(DAY, -2, GETDATE()), N'Đã xác nhận', 3270000, N'Đặt phòng cho gia đình');

INSERT INTO dbo.BookingDetails (BookingId, RoomTypeId, Quantity, PricePerNight, Nights) VALUES
(1, 2, 1, 1090000, 2),
(2, 31, 1, 740000, 2),
(3, 62, 1, 1090000, 3);

INSERT INTO dbo.Reviews (UserId, HotelId, BookingId, Rating, Comment, CreatedAt) VALUES
(2, 1, 1, 5, N'Không gian rất ấm áp, hiện đại, nhân viên thân thiện. Sẽ quay lại!', DATEADD(DAY, -7, GETDATE())),
(3, 21, NULL, 5, N'Phòng sạch sẽ, ánh sáng đẹp, gần biển rất tiện đi lại.', DATEADD(DAY, -5, GETDATE()));
GO
