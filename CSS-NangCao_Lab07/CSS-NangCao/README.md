# Chương 5: Advanced CSS – Layout (Lab 07)

## 1. Thông tin sinh viên
- **Họ và tên:** Đinh Thị Mỹ Duyên
- **Mã số sinh viên:** [Nhập MSSV của bạn]
- **Lớp học phần:** Phát triển ứng dụng Thương mại điện tử – UEH
- **GitHub Repository:** `https://github.com/[username-cua-ban]/[ten-repo]`
- **GitHub Pages:** `https://[username-cua-ban].github.io/[ten-repo]/CSS-NangCao/`

## 2. Mục tiêu thực hiện Lab 07
- Kiểm soát cách hiển thị của các phần tử trong luồng tài liệu (Document Flow) với thuộc tính `display`.
- Thực hành định vị phần tử bằng `relative`, `absolute` và kiểm soát thứ tự xếp lớp bằng `z-index`.
- Sử dụng `float` và `clear` để bố trí nội dung và xây dựng bố cục 2 cột, 3 cột.
- Thiết kế giao diện Responsive bằng `viewport` và `media queries` cho màn hình Desktop và Mobile.
- Tạo hiệu ứng tương tác trực quan với CSS3 `transforms`, `transitions`, `filters` và `animations`.
- Ứng dụng hệ thống lưới 12 cột (Grid System) và các thành phần giao diện có sẵn của Bootstrap.

## 3. Cấu trúc thư mục
```text
CSS-NangCao/
├── index.html                          # Trang chủ giới thiệu cá nhân & điều hướng các bài Lab
├── README.md                           # Tài liệu mô tả cấu trúc và hướng dẫn truy cập
└── Lab07/
    ├── bootstrap/                      # Thư viện Bootstrap CSS/JS/Fonts
    ├── images/                         # Tài nguyên hình ảnh phục vụ bài thực hành
    ├── lab07-exercise01.html / .css    # Exercise 7.1: Document Flow
    ├── lab07-exercise02.html / .css    # Exercise 7.2: Relative Positioning
    ├── lab07-exercise03.html / .css    # Exercise 7.3: Absolute Positioning
    ├── lab07-exercise04.html / .css    # Exercise 7.4: Stacking Using Z-Index
    ├── lab07-exercise05.html / .css    # Exercise 7.5: Floating Elements
    ├── lab07-exercise06.html / .css    # Exercise 7.6: Floating in a Container
    ├── lab07-exercise07.html / .css    # Exercise 7.7: Floating Multiple Items
    ├── lab07-exercise08.html / .css    # Exercise 7.8: Floating and Clearing
    ├── lab07-exercise09.html / .css    # Exercise 7.9: Using Positioning (Overlay)
    ├── lab07-exercise10.html / .css    # Exercise 7.10: Two-Column Layout
    ├── lab07-exercise11.html / .css    # Exercise 7.11: Three-Column Layout
    ├── lab07-exercise12.html           # Exercise 7.12 & 7.13: Media Queries & Viewport
    ├── lab07-exercise12-desktop.css    # Stylesheet cho màn hình >= 481px
    ├── lab07-exercise12-mobile.css     # Stylesheet cho màn hình <= 480px
    ├── lab07-exercise14.html / .css    # Exercise 7.14: CSS3 Transforms
    ├── lab07-exercise15.html / .css    # Exercise 7.15: CSS3 Transitions
    ├── lab07-exercise16.html / .css    # Exercise 7.16: More Transitions
    ├── lab07-exercise17.html / .css    # Exercise 7.17: CSS3 Filters
    ├── lab07-exercise18.html / .css    # Exercise 7.18: CSS3 Animations
    └── lab07-exercise19.html           # Exercise 7.19: Using Bootstrap Grid System
```

## 4. Mô tả nội dung các nhóm Exercise
1. **Nhóm 7.1 – 7.4 (Document Flow, Positioning & Z-Index):** Thay đổi hiển thị inline/block, định vị tương đối/tuyệt đối và xếp chồng phần tử cha/con.
2. **Nhóm 7.5 – 7.9 (Float, Clear & Overlay Positioning):** Bố trí phần tử trôi, ngắt dòng float và ghép nhãn/banner đè lên hình ảnh.
3. **Nhóm 7.10 – 7.13 (Multi-Column & Responsive Design):** Dàn trang 2–3 cột, cấu hình viewport và tách stylesheet desktop/mobile theo độ rộng màn hình (Exercise 7.13 tích hợp trực tiếp trên bộ file Exercise 7.12).
4. **Nhóm 7.14 – 7.18 (CSS3 Effects):** Thực hành xoay/nghiêng/tịnh tiến/thu phóng (`transform`), chuyển cảnh mượt (`transition`), bộ lọc màu ảnh (`filter`) và chuyển động đa khung hình (`@keyframes`).
5. **Nhóm 7.19 (Bootstrap Grid System):** Xây dựng giao diện hoàn chỉnh với Navbar, Panel, List-group, Jumbotron và hệ thống lưới 12 cột lồng nhau.

## 5. Hướng dẫn truy cập
- Mở trực tiếp trang chủ qua GitHub Pages: `https://[username-cua-ban].github.io/[ten-repo]/CSS-NangCao/`
- Từ trang chủ `index.html`, nhấn vào từng nút liên kết Exercise tương ứng để kiểm tra kết quả hiển thị trên trình duyệt.
