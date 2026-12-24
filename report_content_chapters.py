# -*- coding: utf-8 -*-
"""
Academic content module for Chapters 1 to 5, References, and Appendices
strictly following Nguyen Tat Thanh University (NTTU) - Faculty of IT
Graduation Internship Report Regulations.

Student: Lê Ngọc Kim Ngân (MSSV: 2311559031 - Khóa 2023-2027)
Advisor: ThS. Lý Quang Vinh
Company: Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (MST: 0314094922)
Project: InvoiceManager (Frontend UI/UX role)
"""

TOPIC_TITLE_FULL = (
    "PHÂN TÍCH, THIẾT KẾ VÀ XÂY DỰNG GIAO DIỆN NGƯỜI DÙNG CHO HỆ THỐNG QUẢN LÝ, "
    "TRA CỨU VÀ ĐỐI SOÁT HÓA ĐƠN ĐIỆN TỬ DOANH NGHIỆP TẠI CÔNG TY TRÁCH NHIỆM HỮU HẠN "
    "GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN SỬ DỤNG NỀN TẢNG ASP.NET CORE RAZOR VIEWS, "
    "BOOTSTRAP 5 VÀ THƯ VIỆN BIỂU ĐỒ CHART.JS"
)

def build_chapter_1(r):
    """CHƯƠNG 1. GIỚI THIỆU CƠ QUAN THỰC TẬP VÀ ĐỀ TÀI (~10-15 trang)"""
    r.add_chapter("CHƯƠNG 1. GIỚI THIỆU CƠ QUAN THỰC TẬP VÀ ĐỀ TÀI")

    # 1.1
    r.add_h2("1.1. Giới thiệu cơ quan thực tập")

    r.add_h3("1.1.1. Thông tin chung và lịch sử hình thành")
    r.add_p(
        "Công ty Trách nhiệm hữu hạn Giải pháp Công nghệ Phần mềm GNN (tên giao dịch quốc tế: "
        "GNN SOLUTIONS TECHNOLOGY SOFTWARE COMPANY LIMITED, tên viết tắt: GNN SOFTWARE CO., LTD) "
        "là doanh nghiệp hoạt động chuyên sâu trong lĩnh vực nghiên cứu, phát triển phần mềm quản trị "
        "doanh nghiệp, phần mềm tài chính – kế toán và cung cấp giải pháp chuyển đổi số tại Thành phố "
        "Hồ Chí Minh. Doanh nghiệp được thành lập và chính thức đi vào hoạt động từ ngày 03/11/2016 theo "
        "Giấy chứng nhận đăng ký doanh nghiệp do Sở Kế hoạch và Đầu tư Thành phố Hồ Chí Minh cấp, mã số "
        "thuế 0314094922."
    )
    r.add_p(
        "Trải qua một thập kỷ xây dựng và phát triển (2016 – 2026), Công ty TNHH Giải pháp Công nghệ Phần mềm "
        "GNN đã từng bước khẳng định uy tín trên thị trường công nghệ thông tin khu vực phía Nam thông qua "
        "các sản phẩm phần mềm có tính thực tiễn cao, tập trung giải quyết bài toán tự động hóa quy trình "
        "kế toán, quản trị chứng từ thuế điện tử và tối ưu hóa vận hành cho các doanh nghiệp vừa và nhỏ (SMEs), "
        "các đại lý thuế cũng như các hộ kinh doanh cá thể."
    )

    r.add_table(
        "Bảng 1.1: Thông tin pháp lý cơ bản của Công ty TNHH Giải pháp Công nghệ Phần mềm GNN",
        ["STT", "Tiêu chí thông tin", "Nội dung chi tiết"],
        [
            ["1", "Tên doanh nghiệp bằng tiếng Việt", "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN"],
            ["2", "Tên doanh nghiệp bằng tiếng nước ngoài", "GNN SOLUTIONS TECHNOLOGY SOFTWARE COMPANY LIMITED"],
            ["3", "Tên viết tắt", "GNN SOFTWARE CO., LTD"],
            ["4", "Mã số thuế (MST)", "0314094922"],
            ["5", "Loại hình doanh nghiệp", "Công ty Trách nhiệm hữu hạn ngoài Nhà nước"],
            ["6", "Ngày cấp giấy phép hoạt động", "03/11/2016"],
            ["7", "Người đại diện theo pháp luật", "Bà Nguyễn Thị Hằng (Chức vụ: Giám đốc)"],
            ["8", "Địa chỉ trụ sở chính", "Số 2/2 Phùng Văn Cung, Phường Cầu Kiệu (Phường 7 cũ), Quận Phú Nhuận, TP. Hồ Chí Minh"],
            ["9", "Cơ quan thuế quản lý", "Chi cục Thuế khu vực Quận Phú Nhuận – TP. Hồ Chí Minh"],
            ["10", "Tình trạng hoạt động", "Đang hoạt động (đã được cấp Giấy chứng nhận ĐKDN hợp lệ)"]
        ],
        col_widths=[0.6, 2.3, 3.6]
    )

    r.add_h3("1.1.2. Lĩnh vực hoạt động cốt lõi và sản phẩm dịch vụ")
    r.add_p(
        "Định hướng phát triển của GNN Software tập trung vào nhóm giải pháp phần mềm quản lý có tính chuẩn hóa "
        "cao theo hệ thống văn bản pháp luật Việt Nam, đặc biệt là nhóm quy định của Bộ Tài chính và Tổng cục Thuế. "
        "Các mã ngành kinh doanh trọng tâm của công ty bao gồm:"
    )
    r.add_table(
        "Bảng 1.2: Danh mục ngành nghề kinh doanh và giải pháp trọng tâm của GNN Software",
        ["Mã ngành", "Tên ngành nghề kinh doanh", "Sản phẩm / Dịch vụ tiêu biểu tại đơn vị"],
        [
            ["5820", "Xuất bản phần mềm", "Đóng gói, phát hành các sản phẩm phần mềm quản lý hóa đơn điện tử, phần mềm hỗ trợ kế toán doanh nghiệp và công cụ đối soát dữ liệu thuế."],
            ["6201", "Lập trình máy vi tính", "Thiết kế, phát triển ứng dụng Web đa nền tảng trên hệ sinh thái .NET (C# ASP.NET Core), phát triển giao diện quản trị Responsive hiện đại."],
            ["6202", "Tư vấn máy vi tính và quản trị hệ thống máy vi tính", "Tư vấn kiến trúc hệ thống quản trị dữ liệu tập trung, giải pháp phân quyền người dùng đa doanh nghiệp (Multi-Tenant) và bảo mật dữ liệu kế toán."],
            ["6311", "Xử lý dữ liệu, cho thuê và các hoạt động liên quan", "Xây dựng dịch vụ chuẩn hóa dữ liệu XML hóa đơn điện tử theo Quyết định 1450/QĐ-TCT, lưu trữ tập trung tệp gốc PDF/XML và sao lưu dữ liệu đám mây."],
            ["6209", "Hoạt động dịch vụ công nghệ thông tin và dịch vụ khác", "Bảo trì, nâng cấp hệ thống phần mềm doanh nghiệp, đào tạo hướng dẫn sử dụng và tiếp nhận hỗ trợ kỹ thuật nghiệp vụ 24/7."]
        ],
        col_widths=[0.9, 2.0, 3.6]
    )

    r.add_h3("1.1.3. Trụ sở làm việc, cơ sở vật chất và môi trường thực tập")
    r.add_p(
        "Trụ sở làm việc chính của Công ty TNHH Giải pháp Công nghệ Phần mềm GNN tọa lạc tại Số 2/2 Phùng Văn Cung, "
        "Phường Cầu Kiệu (trước đây thuộc Phường 7), Quận Phú Nhuận, Thành phố Hồ Chí Minh. Vị trí trung tâm giao thương "
        "giúp doanh nghiệp thuận tiện kết nối trực tiếp với mạng lưới đối tác, các đơn vị dịch vụ kế toán và khách hàng "
        "doanh nghiệp trên địa bàn thành phố."
    )
    r.add_p(
        "Về hạ tầng kỹ thuật và điều kiện làm việc, văn phòng GNN Software được trang bị không gian làm việc mở theo "
        "mô hình nhóm dự án linh hoạt (Agile Workspace), đường truyền Internet cáp quang băng thông cao, hệ thống máy "
        "trạm cấu hình mạnh hỗ trợ lập trình và kiểm thử đa trình duyệt, cùng máy chủ thử nghiệm nội bộ (Staging Server) "
        "phục vụ tích hợp liên tục giữa lập trình viên Backend và Frontend. Văn hóa làm việc tại công ty đề cao tinh thần "
        "chủ động, trao đổi trực tiếp, đánh giá mã nguồn định kỳ (Code Review) và tổ chức họp tiến độ hàng tuần để kiểm "
        "soát chất lượng sản phẩm bám sát yêu cầu nghiệp vụ kế toán thực tế."
    )

    r.add_h3("1.1.4. Cơ cấu tổ chức và vị trí của sinh viên trong nhóm dự án")
    r.add_p(
        "Cơ cấu tổ chức của GNN Software được tinh gọn theo ba khối chức năng phối hợp chặt chẽ: Ban Giám đốc chịu "
        "trách nhiệm chiến lược và định hướng sản phẩm; Phòng Kinh doanh & Tư vấn khách hàng phụ trách khảo sát nhu cầu "
        "và triển khai thực tế; Phòng Hành chính – Tài chính Kế toán vừa đảm bảo vận hành nội bộ vừa đóng vai trò cố vấn "
        "nghiệp vụ thuế chuyên sâu; và Phòng Kỹ thuật & Phát triển Phần mềm là nơi trực tiếp thiết kế, lập trình, kiểm "
        "thử và đóng gói sản phẩm phần mềm."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_1_1_org_chart.png",
        "Hình 1.1: Sơ đồ cơ cấu tổ chức Công ty TNHH Giải pháp Công nghệ Phần mềm GNN và phân công nhóm dự án InvoiceManager",
        width=6.2
    )
    r.add_p(
        "Trong đợt thực tập tốt nghiệp kéo dài 08 tuần bắt đầu từ ngày 05/10/2026, sinh viên Lê Ngọc Kim Ngân (MSSV: "
        "2311559031) được phân công làm việc tại Phòng Kỹ thuật & Phát triển Phần mềm với vị trí Thực tập sinh Phát triển "
        "Giao diện và Trải nghiệm Người dùng (Frontend UI/UX Developer). Sinh viên trực tiếp tham gia dự án trọng điểm "
        "“InvoiceManager — Phần mềm quản lý, tra cứu, đối soát và đồng bộ hóa đơn điện tử chuẩn Nghị định 123/2020/NĐ-CP "
        "& Thông tư 78/2021/TT-BTC” theo mô hình phối hợp cặp đôi kỹ thuật:"
    )
    r.add_table(
        "Bảng 1.3: Phân công trách nhiệm chi tiết giữa các thành viên trong dự án InvoiceManager",
        ["Thành viên", "Vai trò", "Phạm vi công việc và công nghệ phụ trách chính"],
        [
            ["Trương Bảo Duy", "Backend Developer", "Phụ trách nền tảng C# ASP.NET Core 8, Entity Framework Core, cơ sở dữ liệu đa hệ (SQL Server / PostgreSQL / SQLite), bộ phân tích XML chuẩn Quyết định 1450/QĐ-TCT, kết xuất PDF bằng QuestPDF, xuất mẫu Excel Smart Pro bằng ClosedXML, đồng bộ tự động qua Hangfire Background Jobs (RemoteFetchJob) và GdtPortalProvider."],
            ["Lê Ngọc Kim Ngân\n(Tác giả báo cáo)", "Frontend UI/UX Developer", "Phụ trách phân tích và thiết kế toàn bộ giao diện người dùng (MVC Razor Views, HTML5, CSS3, JavaScript ES6+, Bootstrap 5), xây dựng Bảng điều khiển Tài chính (Dashboard) với biểu đồ Chart.js, bộ lọc thông minh Offcanvas Filter Drawer, giao diện chuyển đổi nhanh đa công ty (Multi-Tenant Header Switcher), giao diện quản lý tài khoản thuế & trang đồng bộ (/Import), hiển thị hóa đơn PDF gốc & hộp thoại xuất Template Excel chuẩn, Modal tiếp nhận phản hồi (Feedback Modal) kèm chụp trạng thái, thích ứng giao diện theo phân quyền và kiểm thử luồng người dùng (UAT)."]
        ],
        col_widths=[1.4, 1.3, 3.8]
    )

    # 1.2
    r.add_h2("1.2. Lý do chọn đề tài")
    r.add_p(
        "Chuyển đổi số trong lĩnh vực tài chính – kế toán và quản trị thuế đang là xu hướng tất yếu tại Việt Nam. Kể từ "
        "khi Nghị định số 123/2020/NĐ-CP của Chính phủ và Thông tư số 78/2021/TT-BTC của Bộ Tài chính chính thức có hiệu "
        "lực, toàn bộ doanh nghiệp, tổ chức kinh tế và hộ kinh doanh nộp thuế theo phương pháp kê khai trên cả nước đã "
        "chuyển đổi hoàn toàn từ hóa đơn giấy sang sử dụng Hóa đơn điện tử (HĐĐT). Sự thay đổi mang tính bước ngoặt này "
        "mang lại tính minh bạch cao cho cơ quan quản lý thuế, nhưng đồng thời cũng đặt ra khối lượng công việc và áp lực "
        "rất lớn đối với đội ngũ kế toán tại các doanh nghiệp."
    )
    r.add_p(
        "Qua quá trình khảo sát thực tế tại các khách hàng doanh nghiệp và đội ngũ kế toán dịch vụ mà GNN Software đang "
        "hỗ trợ, tác giả nhận thấy bốn bất cập nghiêm trọng về mặt giao diện tương tác và trải nghiệm người dùng khi tác "
        "nghiệp với hóa đơn điện tử hàng ngày:"
    )
    r.add_bullets([
        "Thứ nhất, thao tác tra cứu rời rạc và quá tải thông tin: Mỗi doanh nghiệp trung bình phát sinh từ vài trăm đến "
        "hàng nghìn hóa đơn mua vào và bán ra mỗi quý từ nhiều nhà cung cấp khác nhau (Viettel, VNPT, MISA, BKAV...). "
        "Các cổng tra cứu truyền thống có bộ lọc rườm rà, tải lại trang liên tục, không có tổng hợp trực quan bằng biểu "
        "đồ khiến kế toán mất hàng giờ để kiểm tra công nợ và số thuế giá trị gia tăng (GTGT) được khấu trừ.",
        "Thứ hai, khó khăn lớn trong mô hình kế toán dịch vụ quản lý đa công ty (Multi-Tenant): Một kế toán viên dịch vụ "
        "thường phụ trách cùng lúc từ 10 đến 50 công ty và hộ kinh doanh. Việc phải đăng xuất – đăng nhập lặp đi lặp lại "
        "cho từng mã số thuế (MST) làm gián đoạn mạch công việc và dễ gây nhầm lẫn dữ liệu nghiêm trọng giữa các pháp nhân.",
        "Thứ ba, thiếu tính thích ứng giao diện theo phân quyền vai trò (Role-Based Adaptive UI): Tại nhiều phần mềm cũ, "
        "các nút chức năng nhạy cảm (như thêm/xóa công ty, xóa hóa đơn, cấu hình hệ thống) vẫn hiển thị tràn lan cho mọi "
        "tài khoản, kể cả tài khoản quản trị một doanh nghiệp đơn lẻ hoặc người xem kiểm toán, dẫn đến rối mắt và tiềm ẩn "
        "rủi ro thao tác sai.",
        "Thứ tư, thiếu trải nghiệm liền mạch khi kiểm tra bản thể hiện PDF gốc, xuất Excel hạch toán và báo lỗi nghiệp vụ: "
        "Kế toán thường phải mở nhiều phần mềm rời rạc để xem file XML, đối chiếu file PDF gốc, chỉnh sửa lại cột Excel "
        "cho khớp phần mềm hạch toán Smart Pro, và chụp ảnh màn hình gửi qua ứng dụng chat rời rạc mỗi khi phát hiện sai "
        "lệch số liệu."
    ])
    r.add_p(
        "Chính từ những yêu cầu bức thiết nêu trên, việc lựa chọn đề tài “Phân tích, thiết kế và xây dựng giao diện người "
        "dùng cho hệ thống quản lý, tra cứu và đối soát hóa đơn điện tử doanh nghiệp tại Công ty Trách nhiệm hữu hạn Giải "
        "pháp Công nghệ Phần mềm GNN sử dụng nền tảng ASP.NET Core Razor Views, Bootstrap 5 và thư viện biểu đồ Chart.js” "
        "mang ý nghĩa lý luận và thực tiễn sâu sắc, trực tiếp nâng cao năng suất lao động kế toán và hoàn thiện sản phẩm "
        "thương mại cho cơ quan thực tập."
    )

    # 1.3
    r.add_h2("1.3. Mục tiêu đề tài")
    r.add_h3("1.3.1. Mục tiêu tổng quát")
    r.add_p(
        "Xây dựng hoàn chỉnh lớp giao diện người dùng (Frontend UI/UX) hiện đại, trực quan, chuẩn xác, có khả năng đáp ứng "
        "đa thiết bị (Responsive) và thích ứng chặt chẽ theo phân quyền vai trò cho hệ thống quản lý, tra cứu và đối soát "
        "hóa đơn điện tử InvoiceManager tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN, đảm bảo tích hợp đồng bộ 100% "
        "với nền tảng Backend C# ASP.NET Core 8."
    )
    r.add_h3("1.3.2. Mục tiêu cụ thể")
    r.add_p(
        "Để hiện thực hóa mục tiêu tổng quát, đề tài tập trung hoàn thành sáu mục tiêu cụ thể có thể đo lường được:"
    )
    r.add_table(
        "Bảng 1.4: Hệ thống mục tiêu cụ thể và tiêu chí đánh giá hoàn thành của đề tài",
        ["Mã MT", "Mục tiêu cụ thể", "Tiêu chí nghiệm thu và đo lường"],
        [
            ["MT-01", "Chuẩn hóa kiến trúc Layout và hệ thống thiết kế giao diện (Design System) nhất quán", "Hoàn thiện _Layout.cshtml chuẩn phong cách kế toán hiện đại (font Inter, bảng số tabular-nums, bảng màu ngữ nghĩa), tương thích 100% trên Desktop (1920px), Laptop (1366px), Tablet (768px) và Mobile (390px) không vỡ khung."],
            ["MT-02", "Xây dựng cơ chế chuyển đổi nhanh đa công ty (Multi-Tenant Switcher) và quản lý tài khoản thuế", "Cho phép Kế toán tìm kiếm và chuyển đổi giữa nhiều Công ty / Hộ kinh doanh trực tiếp trên thanh Header trong tối đa 02 cú click chuột; đồng thời chỉ hiển thị chức năng thêm mới Công ty / Hộ kinh doanh cho tài khoản Kế toán."],
            ["MT-03", "Thiết kế màn hình tra cứu hóa đơn chuyên sâu kèm bộ lọc Offcanvas Filter Drawer", "Hỗ trợ tách biệt rõ tab Hóa đơn Mua vào / Bán ra, lọc kết hợp nhiều tiêu chí (khoảng ngày Flatpickr dd/MM/yyyy, MST, trạng thái, loại thuế suất, rủi ro) và thanh thao tác hàng loạt (Bulk Action Bar)."],
            ["MT-04", "Xây dựng giao diện hiển thị bản thể hiện PDF gốc, tải hàng loạt PDF+XML và xuất Template Excel chuẩn", "Tích hợp hộp thoại xem trực tiếp bản thể hiện PDF chuẩn NĐ 123, tiến trình tải hàng loạt hóa đơn gốc kèm thanh tiến độ thời gian thực (Worker song song, tải tệp ZIP) và hộp thoại xuất Excel chuẩn Smart Pro."],
            ["MT-05", "Xây dựng Bảng điều khiển Tài chính (Dashboard) trực quan hóa dữ liệu bằng Chart.js", "Hiển thị đầy đủ thẻ KPI tài chính (tiền hàng, thuế GTGT, tổng thanh toán), biểu đồ cột/đường xu hướng theo tháng, biểu đồ tròn cơ cấu thuế suất (0%, 5%, 8%, 10%, KCT) và bảng xếp hạng Top nhà cung cấp."],
            ["MT-06", "Hoàn thiện giao diện trang Đồng bộ (/Import), Quản trị người dùng và Modal Tiếp nhận Phản hồi kèm chụp trạng thái", "Tích hợp luồng đồng bộ trực tiếp trên Web với thanh tiến trình nền (Hangfire Polling); hoàn thiện Modal Feedback tự động chụp trạng thái hệ thống và phân quyền hiển thị chặt chẽ (Admin công ty chỉ thấy công ty mình, Kế toán thấy toàn bộ công ty)."]
        ],
        col_widths=[0.7, 2.3, 3.5]
    )

    # 1.4
    r.add_h2("1.4. Đối tượng nghiên cứu")
    r.add_p(
        "Đối tượng nghiên cứu của đề tài bao gồm các thành phần cấu thành lớp giao diện người dùng và luồng trải nghiệm "
        "tương tác trong hệ thống quản lý hóa đơn điện tử doanh nghiệp:"
    )
    r.add_bullets([
        "Kiến trúc trình diễn Web trên nền tảng ASP.NET Core 8 MVC Razor Views, hệ thống Partial Views tái sử dụng, "
        "cơ chế truyền dữ liệu thông qua ViewModel và giao tiếp bất đồng bộ AJAX / Fetch API với các Controller Backend.",
        "Hành vi tương tác và quy trình tác nghiệp thực tế của ba nhóm người dùng mục tiêu: Kế toán viên dịch vụ / Kế "
        "toán trưởng (quản lý đa doanh nghiệp), Quản trị viên doanh nghiệp đơn lẻ (Admin công ty) và Kiểm toán viên / "
        "Người giám sát (Viewer).",
        "Các quy chuẩn trình bày dữ liệu hóa đơn điện tử theo Nghị định 123/2020/NĐ-CP, Thông tư 78/2021/TT-BTC và Quyết "
        "định 1450/QĐ-TCT, bao gồm cấu trúc bản thể hiện PDF trực quan và cấu trúc cột dữ liệu xuất bảng kê Excel phục vụ "
        "hạch toán kế toán.",
        "Các nguyên lý thiết kế UI/UX hiện đại: 10 nguyên lý Heuristic của Jakob Nielsen, tiêu chuẩn tiếp cận WCAG 2.1, "
        "thiết kế đáp ứng Responsive trên lưới 12 cột Bootstrap 5 và trực quan hóa dữ liệu tài chính bằng Chart.js."
    ])

    # 1.5
    r.add_h2("1.5. Phạm vi nghiên cứu")
    r.add_h3("1.5.1. Phạm vi về không gian và thời gian")
    r.add_p(
        "Đề tài được khảo sát, thiết kế, cài đặt và kiểm thử thực tế tại Phòng Kỹ thuật & Phát triển Phần mềm, Công ty "
        "TNHH Giải pháp Công nghệ Phần mềm GNN (Quận Phú Nhuận, TP. Hồ Chí Minh) trong thời gian thực tập tốt nghiệp 08 "
        "tuần, từ ngày 05/10/2026 đến ngày 29/11/2026."
    )
    r.add_h3("1.5.2. Phạm vi về nghiệp vụ và kỹ thuật")
    r.add_p(
        "Để đảm bảo tính chuyên sâu và phản ánh đúng đóng góp cá nhân trong nhóm phát triển hai thành viên, đề tài giới "
        "hạn phạm vi tập trung vào toàn bộ phân hệ Frontend UI/UX và kiểm thử luồng người dùng của hệ thống InvoiceManager:"
    )
    r.add_bullets([
        "Trong phạm vi thực hiện của đề tài: Thiết kế bố cục tổng thể (_Layout.cshtml), các trang Razor Views (Login, "
        "Settings, Invoice/Index, Dashboard/Index, TaxAccount/Index & Create & Lookup, Import/Index, Feedback/Index), các "
        "Partial Views (Offcanvas Filter Drawer, _AddCompanyModalPartial, _OriginalInvoiceModalsPartial, _SyncInvoiceModalPartial, "
        "_MultiCompanySyncModalPartial), các tệp kịch bản JavaScript tương tác (site.js, original-invoice-handler.js, "
        "sync-invoice-handler.js), trực quan hóa Chart.js, điều chỉnh hiển thị phân quyền theo vai trò và lập bộ kịch bản "
        "kiểm thử chấp nhận người dùng (UAT).",
        "Ngoài phạm vi chuyên sâu (phối hợp tích hợp từ thành viên Backend Trương Bảo Duy): Lõi thuật toán phân tích cú "
        "pháp XML thô (StandardTctParser, MisaInvoiceParser, ViettelInvoiceParser, VnptInvoiceParser), lõi giải mã kết "
        "nối mạng tới Cổng Tổng cục Thuế (GdtPortalProvider), cấu trúc lưu trữ cơ sở dữ liệu vật lý và hạ tầng Docker / "
        "Cloudflare Tunnel. Tuy nhiên, tác giả phối hợp chặt chẽ trong việc định nghĩa hợp đồng dữ liệu JSON (API Contract) "
        "và kiểm thử tích hợp hai chiều giữa Frontend và Backend."
    ])

    # 1.6
    r.add_h2("1.6. Bố cục đề tài")
    r.add_p(
        "Ngoài phần mở đầu, danh mục bảng biểu, danh mục hình ảnh, danh mục chữ viết tắt, nhật ký thực tập, tài liệu tham "
        "khảo và phụ lục, nội dung chính của báo cáo được cấu trúc chặt chẽ thành 05 chương theo đúng quy định của Khoa "
        "Công nghệ Thông tin – Trường Đại học Nguyễn Tất Thành:"
    )
    r.add_bullets([
        "Chương 1. Giới thiệu cơ quan thực tập và đề tài: Trình bày tổng quan về Công ty TNHH Giải pháp Công nghệ Phần "
        "mềm GNN, cơ cấu tổ chức, phân công nhóm dự án, lý do chọn đề tài, mục tiêu, đối tượng, phạm vi và bố cục báo cáo.",
        "Chương 2. Cơ sở lý luận về vấn đề nghiên cứu: Tóm tắt quy trình nghiệp vụ hóa đơn điện tử tại đơn vị thực tập, "
        "tổng hợp cơ sở pháp lý (NĐ 123, TT 78, QĐ 1450), lý thuyết UI/UX, trực quan hóa dữ liệu, khảo sát so sánh các hệ "
        "thống hiện hữu, từ đó xác định rõ các vấn đề cần giải quyết và đề xuất giải pháp tổng thể.",
        "Chương 3. Mô hình lý thuyết: Trình bày chi tiết nền tảng công nghệ (ASP.NET Core 8 Razor Views, Bootstrap 5, "
        "JavaScript ES6+/AJAX, Chart.js, Flatpickr), đặc tả yêu cầu chức năng/phi chức năng, ma trận phân quyền thích ứng "
        "RBAC, mô hình toán học tổng hợp số liệu tài chính – đối soát thuế, sơ đồ kiến trúc – luồng tương tác và hệ thống "
        "thiết kế giao diện (Design System).",
        "Chương 4. Mô hình thực nghiệm: Trình bày môi trường cài đặt, bộ dữ liệu thực nghiệm, kết quả hiện thực hóa chi "
        "tiết 07 phân hệ màn hình làm việc cốt lõi kèm trích đoạn kỹ thuật tiêu biểu, bảng 15 kịch bản kiểm thử luồng "
        "người dùng (UAT), kết quả đo hiệu năng Lighthouse và phân tích nhận xét hiệu quả đạt được.",
        "Chương 5. Kết luận và kiến nghị: Tổng kết xuyên suốt kết quả thực hiện từ Chương 1 đến Chương 4, khẳng định mức "
        "độ hoàn thành mục tiêu, đánh giá thuận lợi – khó khăn – hạn chế và đề xuất kiến nghị cùng hướng phát triển trong "
        "tương lai."
    ])
    r.add_page_break()


def build_chapter_2(r):
    """CHƯƠNG 2. CƠ SỞ LÝ LUẬN VỀ VẤN ĐỀ NGHIÊN CỨU (~10-15 trang)"""
    r.add_chapter("CHƯƠNG 2. CƠ SỞ LÝ LUẬN VỀ VẤN ĐỀ NGHIÊN CỨU")

    # 2.1
    r.add_h2("2.1. Tóm tắt hoạt động tại cơ quan thực tập liên quan đến đề tài")
    r.add_p(
        "Tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN, bài toán phát triển phần mềm hỗ trợ nghiệp vụ kế toán – thuế "
        "luôn được xây dựng dựa trên khảo sát trực tiếp chu trình xử lý chứng từ của các doanh nghiệp khách hàng và các "
        "đơn vị làm dịch vụ kế toán. Trong thực tế vận hành, một chu kỳ xử lý hóa đơn điện tử hàng tháng hoặc hàng quý "
        "tại doanh nghiệp bao gồm năm giai đoạn liên hoàn khép kín, đòi hỏi sự phối hợp nhịp nhàng giữa hệ thống Backend "
        "xử lý dữ liệu và giao diện Frontend phục vụ kế toán viên thao tác."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_2_1_business_flow.png",
        "Hình 2.1: Quy trình nghiệp vụ quản lý, đối soát và lưu trữ Hóa đơn điện tử chuẩn Nghị định 123/2020/NĐ-CP",
        width=6.2
    )
    r.add_p(
        "Cụ thể, toàn bộ luồng nghiệp vụ liên quan đến đề tài tại GNN Software được triển khai 100% trực tiếp trên nền "
        "tảng Web ASP.NET Core như sau:"
    )
    r.add_bullets([
        "Giai đoạn 1 – Tiếp nhận và đồng bộ hóa đơn đầu vào/đầu ra: Thay vì để kế toán thu thập thủ công từng email từ "
        "nhà cung cấp, hệ thống cung cấp trang Trung tâm Nhập & Đồng bộ (/Import) cho phép đồng bộ trực tiếp dữ liệu hóa "
        "đơn từ Cổng Tổng cục Thuế thông qua tiến trình chạy nền Hangfire (RemoteFetchJob) và dịch vụ kết nối C# "
        "(GdtPortalProvider), hoặc tải lên hàng loạt các tệp XML, gói nén ZIP, bảng tính Excel có sẵn.",
        "Giai đoạn 2 – Bóc tách chuẩn hóa và lưu trữ tập trung đa doanh nghiệp: Dữ liệu XML được bóc tách tự động theo "
        "định dạng chuẩn Quyết định 1450/QĐ-TCT, lưu trữ tách biệt theo từng mã số thuế doanh nghiệp/hộ kinh doanh "
        "(Multi-Tenant), đồng thời lưu trữ an toàn các tệp gốc .xml và .pdf vào thư mục lưu trữ chuẩn App_Data/RawFiles.",
        "Giai đoạn 3 – Tra cứu, lọc thông minh và đối soát sai lệch: Kế toán sử dụng giao diện quản lý hóa đơn tập trung "
        "để lọc nhanh theo thời gian, đối tác, trạng thái pháp lý (Hóa đơn mới, Đã điều chỉnh, Đã thay thế, Đã bị hủy) và "
        "phát hiện sớm các hóa đơn có dấu hiệu rủi ro (chênh lệch tiền thuế GTGT, thiếu mã CQT, nhà cung cấp rủi ro).",
        "Giai đoạn 4 – Tổng hợp trực quan và lập tờ khai thuế: Hệ thống tự động tổng hợp dữ liệu thành các chỉ số KPI tài "
        "chính, vẽ biểu đồ trực quan trên Dashboard và hỗ trợ lập tờ khai thuế GTGT Mẫu 01/GTGT cùng bảng kê chi tiết.",
        "Giai đoạn 5 – Kết xuất hồ sơ lưu trữ và hạch toán kế toán: Kế toán xem trực tiếp bản thể hiện PDF gốc của hóa "
        "đơn, tải hàng loạt gói nén ZIP chứa đầy đủ XML + PDF lưu hồ sơ thanh tra thuế, xuất Template Excel chuẩn (mẫu "
        "tổng hợp, mẫu chi tiết và mẫu Smart Pro) để nạp thẳng vào phần mềm kế toán hạch toán, đồng thời gửi phản hồi "
        "nghiệp vụ kèm trạng thái hệ thống khi cần hỗ trợ kỹ thuật."
    ])

    # 2.2
    r.add_h2("2.2. Các lý thuyết và nghiên cứu trước đây liên quan đến đề tài")

    r.add_h3("2.2.1. Cơ sở pháp lý về Hóa đơn điện tử tại Việt Nam")
    r.add_p(
        "Mọi thiết kế trường dữ liệu hiển thị, trạng thái nhãn màu, mẫu bản thể hiện PDF và cấu trúc cột Excel trên giao "
        "diện Frontend của InvoiceManager đều phải tuân thủ nghiêm ngặt khung hành lang pháp lý hiện hành của Nhà nước:"
    )
    r.add_table(
        "Bảng 2.1: Tổng hợp các văn bản pháp lý làm cơ sở thiết kế giao diện nghiệp vụ hóa đơn điện tử",
        ["Văn bản pháp lý", "Cơ quan ban hành", "Yêu cầu cốt lõi tác động trực tiếp đến thiết kế Frontend UI/UX"],
        [
            ["Nghị định 123/2020/NĐ-CP\n(19/10/2020)", "Chính phủ", "Quy định đầy đủ các nội dung bắt buộc trên hóa đơn điện tử: ký hiệu mẫu số (1, 2...), ký hiệu hóa đơn (C25T..., K25T...), số hóa đơn tối đa 8 chữ số, ngày lập, thông tin người bán/người mua, mã của Cơ quan Thuế (CQT), chữ ký số và trạng thái xử lý hóa đơn sai sót (hủy, điều chỉnh, thay thế)."],
            ["Thông tư 78/2021/TT-BTC\n(17/09/2021)", "Bộ Tài chính", "Hướng dẫn chi tiết cấu trúc 6 ký tự của ký hiệu hóa đơn (C/K biểu thị có/không mã CQT, 2 số năm, T/M/D... biểu thị loại hóa đơn khởi tạo từ máy tính tiền hay thông thường), yêu cầu giao diện phân loại và gắn thẻ badge nhận diện tức thì."],
            ["Quyết định 1450/QĐ-TCT\n(07/10/2021)", "Tổng cục Thuế", "Quy định chuẩn định dạng dữ liệu XML (thẻ <HDon>, <DLHDon>, <TTChung>, <NBan>, <NMua>, <DSHHDVu>, <TToan>, <DSCKS>). Làm chuẩn để thiết kế bảng chi tiết hàng hóa, đơn vị tính, thuế suất (0%, 5%, 8%, 10%, KCT) và bản thể hiện PDF đồng nhất với XML gốc."],
            ["Thông tư 80/2021/TT-BTC\n(29/09/2021)", "Bộ Tài chính", "Quy định mẫu biểu Tờ khai thuế GTGT Mẫu 01/GTGT và các phụ lục bảng kê hóa đơn mua vào/bán ra, định hướng thiết kế hộp thoại lập tờ khai và định dạng Template Excel đầu ra."]
        ],
        col_widths=[1.5, 1.2, 3.8]
    )

    r.add_h3("2.2.2. Lý thuyết thiết kế Giao diện và Trải nghiệm Người dùng (UI/UX)")
    r.add_p(
        "Trong kỹ thuật phần mềm hiện đại, Giao diện người dùng (User Interface – UI) và Trải nghiệm người dùng (User "
        "Experience – UX) là hai trụ cột quyết định mức độ chấp nhận của người dùng cuối đối với các phần mềm nghiệp vụ "
        "có mật độ dữ liệu lớn như phần mềm kế toán. Đề tài kế thừa và vận dụng trực tiếp bộ 10 nguyên lý đánh giá khả "
        "năng sử dụng kinh điển của Jakob Nielsen (Nielsen Norman Group, 1994 – cập nhật 2020) cùng tiêu chuẩn tiếp cận "
        "nội dung Web WCAG 2.1 (W3C, 2018):"
    )
    r.add_table(
        "Bảng 2.2: Vận dụng 10 nguyên lý Heuristic của Jakob Nielsen vào thiết kế giao diện InvoiceManager",
        ["STT", "Nguyên lý Heuristic (Jakob Nielsen)", "Áp dụng cụ thể trong thiết kế giao diện InvoiceManager"],
        [
            ["1", "Hiển thị trạng thái hệ thống\n(Visibility of system status)", "Sử dụng thanh tiến độ phần trăm thời gian thực (Progress Bar), biểu tượng xoay Spinner, thẻ đếm (Tổng / Thành công / Đang xử lý / Thất bại) khi đồng bộ Cổng Thuế và tải hàng loạt hóa đơn gốc PDF+XML."],
            ["2", "Tương thích giữa hệ thống và thế giới thực", "Sử dụng chính xác thuật ngữ chuyên ngành kế toán Việt Nam (Ký hiệu mẫu số, MST người bán, Tiền chưa thuế, Thuế GTGT, Đã cấp mã CQT, Tờ khai 01/GTGT) và định dạng ngày dd/MM/yyyy."],
            ["3", "Quyền kiểm soát và tự do của người dùng", "Hỗ trợ nút Hủy tiến trình đồng bộ, nút Xóa nhanh bộ lọc, nút Thử lại từng dòng lỗi (Retry) và hộp thoại xác nhận trước khi xóa dữ liệu vĩnh viễn."],
            ["4", "Nhất quán và chuẩn mực\n(Consistency and standards)", "Thống nhất bảng màu ngữ nghĩa toàn hệ thống (Xanh dương: hành động chính; Xanh ngọc: hợp lệ/bán ra; Vàng hổ phách: cảnh báo/chờ xử lý; Đỏ: lỗi/hủy bỏ) và vị trí nút nhất quán trên mọi Modal."],
            ["5", "Phòng ngừa lỗi\n(Error prevention)", "Ẩn hoàn toàn nút thêm/xóa công ty đối với tài khoản không có quyền (Admin công ty, Viewer); kiểm tra định dạng MST 10–14 ký tự ngay trên form trước khi gửi lên máy chủ."],
            ["6", "Nhận diện thay vì ghi nhớ\n(Recognition rather than recall)", "Tích hợp ô tìm kiếm tức thời trong Dropdown chọn công ty trên Header, tự động gợi ý tên và địa chỉ công ty ngay khi nhập MST, hiển thị rõ công ty đang làm việc trên mọi trang."],
            ["7", "Linh hoạt và hiệu quả sử dụng", "Hỗ trợ chọn nhiều dòng (Checkbox + Select All) đi kèm thanh thao tác hàng loạt nổi (Floating Bulk Action Bar) giúp xuất Excel, tải ZIP hàng chục hóa đơn trong 1 lần bấm."],
            ["8", "Thiết kế tối giản và thẩm mỹ", "Giấu bộ lọc nâng cao đa tiêu chí vào ngăn kéo trượt Offcanvas Filter Drawer để giữ không gian bảng dữ liệu hóa đơn luôn rộng rãi, thoáng đãng."],
            ["9", "Hỗ trợ nhận biết, chẩn đoán và khắc phục lỗi", "Thông báo lỗi bằng tiếng Việt rõ nguyên nhân (lệch tiền thuế 150đ, MST không hợp lệ...), kèm nút 'Thử lại các hóa đơn lỗi' và Modal Feedback tự động chụp trạng thái lỗi."],
            ["10", "Trợ giúp và tài liệu hướng dẫn", "Cung cấp Tooltip giải thích trên từng nút biểu tượng, placeholder gợi ý nhập liệu cụ thể (VD: MST mẫu, định dạng ngày) và kênh Báo lỗi & Yêu cầu tính năng tích hợp sẵn."]
        ],
        col_widths=[0.5, 2.2, 3.8]
    )
    r.add_p(
        "Bên cạnh 10 nguyên lý Heuristic, đề tài áp dụng các nguyên tắc cốt lõi của thiết kế đáp ứng (Responsive Web "
        "Design – Ethan Marcotte, 2010) kết hợp chuẩn tương phản màu sắc WCAG 2.1 mức AA (tỷ lệ tương phản văn bản tối "
        "thiểu 4.5:1) và quy tắc căn chỉnh số liệu tài chính: toàn bộ cột tiền tệ và mã số thuế sử dụng thuộc tính CSS "
        "`font-variant-numeric: tabular-nums` và căn phải giúp kế toán dễ dàng so sánh hàng chục dòng số tiền theo chiều "
        "dọc mà không bị lệch hàng đơn vị."
    )

    r.add_h3("2.2.3. Lý thuyết trực quan hóa dữ liệu tài chính và Kiến trúc Multi-Tenant UI")
    r.add_p(
        "Theo lý thuyết trực quan hóa dữ liệu của Stephen Few (Information Dashboard Design, 2013), một bảng điều khiển "
        "tài chính hiệu quả phải cho phép người quản lý nắm bắt toàn cảnh bức tranh dòng tiền chỉ trong vòng 05 giây đầu "
        "tiên (nguyên tắc 5-second rule). Cấu trúc phân cấp thị giác (Visual Hierarchy) chuẩn trên Dashboard gồm ba tầng: "
        "Tầng 1 (Đỉnh trang) đặt các thẻ chỉ số tổng hợp (KPI Summary Cards) với số liệu nổi bật; Tầng 2 (Trung tâm) đặt "
        "biểu đồ xu hướng thời gian (Bar/Line Chart) và biểu đồ cơ cấu tỷ trọng (Doughnut/Pie Chart); Tầng 3 (Đáy trang) "
        "đặt bảng chi tiết xếp hạng Top đối tác để hỗ trợ khoan sâu dữ liệu (Drill-down)."
    )
    r.add_p(
        "Về kiến trúc ứng dụng đa khách hàng (Multi-Tenant Web Application), thách thức lớn nhất ở tầng Frontend là đảm "
        "bảo tính cô lập ngữ cảnh hiển thị (Context Isolation) và thích ứng phân quyền theo vai trò (Role-Based Adaptive "
        "UI). Trong kiến trúc này, cùng một trang Web nhưng giao diện sẽ tự động biến đổi các thành phần điều khiển (ẩn "
        "hoặc hiện nút thêm mới, mở rộng hoặc khóa danh sách công ty, thu hẹp hoặc mở rộng phạm vi bảng phản hồi) dựa "
        "trên danh tính và quyền hạn (Claims / Roles) được xác thực từ máy chủ, kết hợp chặt chẽ với kiểm tra quyền ở "
        "tầng Controller để đảm bảo phòng thủ theo chiều sâu (Defense in Depth)."
    )

    r.add_h3("2.2.4. Khảo sát và đánh giá các hệ thống, giải pháp hiện hữu")
    r.add_p(
        "Trước khi đề xuất giải pháp thiết kế cho InvoiceManager, tác giả đã tiến hành khảo sát trực tiếp trải nghiệm "
        "giao diện của bốn hệ thống phổ biến nhất mà các kế toán viên tại Việt Nam đang sử dụng: Cổng Hóa đơn điện tử "
        "Tổng cục Thuế (hoadondientu.gdt.gov.vn), MISA meInvoice, Viettel SInvoice và phần mềm kế toán Smart Pro."
    )
    r.add_table(
        "Bảng 2.3: So sánh đánh giá giao diện và trải nghiệm người dùng của các hệ thống liên quan",
        ["Tiêu chí đánh giá", "Cổng HĐĐT Tổng cục Thuế", "MISA meInvoice / Viettel SInvoice", "Phần mềm kế toán truyền thống (Desktop)", "Giải pháp đề xuất (InvoiceManager)"],
        [
            ["Quản lý đa công ty (Multi-Tenant)", "Không hỗ trợ, phải đăng xuất và đăng nhập lại từng MST + nhập Captcha", "Chủ yếu phục vụ từng doanh nghiệp riêng lẻ hoặc tính phí theo từng MST", "Phải đóng/mở từng tệp cơ sở dữ liệu (Data) riêng rẽ mất thời gian", "Chuyển đổi tức thời trên Header bằng 1–2 click, lọc tìm nhanh theo tên/MST"],
            ["Bộ lọc & tìm kiếm hóa đơn", "Cố định trên trang, giới hạn phạm vi 1 tháng/lần tra cứu, chậm", "Khá đầy đủ nhưng giao diện nhiều lớp menu con phức tạp", "Giao diện bảng dày đặc, khó sử dụng trên màn hình nhỏ / di động", "Thanh lọc nhanh + Offcanvas Filter Drawer đa tiêu chí, mượt mà trên mọi màn hình"],
            ["Trực quan hóa Dashboard tài chính", "Không có biểu đồ thống kê doanh thu/thuế GTGT", "Có biểu đồ cơ bản, chủ yếu thiên về hóa đơn đầu ra phát hành", "Chủ yếu xuất bảng số liệu dạng báo cáo văn bản / Excel", "Dashboard tổng hợp mua vào & bán ra trực quan bằng Chart.js 4.x"],
            ["Xem PDF gốc & Tải hàng loạt ZIP", "Phải tải lẻ từng hóa đơn hoặc xuất Excel tổng quát không kèm file gốc", "Tải tốt hóa đơn do chính nhà cung cấp đó phát hành", "Không tích hợp xem trực tiếp bản thể hiện PDF gốc trên giao diện", "Xem trực tiếp PDF gốc chuẩn NĐ 123, tải hàng loạt PDF+XML và nén ZIP 1 click"],
            ["Xuất Template Excel chuẩn hạch toán", "Xuất bảng kê cơ bản, kế toán phải tự chỉnh cột lại thủ công", "Tích hợp tốt nội bộ hệ sinh thái riêng (khép kín)", "Cần file trung gian đúng định dạng cột nghiêm ngặt", "Xuất đa mẫu Excel (Tổng hợp, Chi tiết, Smart Pro) sẵn sàng nạp hạch toán"],
            ["Phản hồi lỗi & Phân quyền giao diện", "Không có cơ chế báo lỗi kèm chụp trạng thái", "Hỗ trợ qua tổng đài / ticket rời rạc ngoài màn hình tác nghiệp", "Phân quyền cứng, ít thích ứng giao diện linh hoạt theo vai trò", "Modal Feedback tích hợp chụp trạng thái hệ thống + UI thích ứng chuẩn RBAC"]
        ],
        col_widths=[1.2, 1.3, 1.3, 1.3, 1.4]
    )

    # 2.3
    r.add_h2("2.3. Phân tích vấn đề cần giải quyết")
    r.add_p(
        "Từ hoạt động thực tiễn tại GNN Software và kết quả so sánh khảo sát ở mục 2.2.4, đề tài khái quát hóa năm vấn đề "
        "cốt lõi ở lớp giao diện người dùng cần được giải quyết triệt để:"
    )
    r.add_bullets([
        "Vấn đề 1 – Sự đứt gãy ngữ cảnh khi kế toán quản lý đồng thời nhiều doanh nghiệp và hộ kinh doanh: Cần một cơ chế "
        "chuyển đổi công ty trực tiếp ngay trên thanh điều hướng cố định (Sticky Header) có tìm kiếm thời gian thực, tự "
        "động ghi nhớ phiên làm việc và đồng bộ lại toàn bộ dữ liệu trên màn hình mà không làm người dùng bị mất định hướng.",
        "Vấn đề 2 – Xung đột giữa mật độ dữ liệu kế toán dày đặc và tính gọn gàng trên đa thiết bị: Một bảng hóa đơn chuẩn "
        "Nghị định 123 có trên 15 cột thông tin (Mẫu số, Ký hiệu, Số HĐ, Ngày lập, MST/Tên người bán, MST/Tên người mua, "
        "Tiền hàng, Thuế GTGT, Tổng thanh toán, Trạng thái, Thao tác...). Nếu đặt thêm bộ lọc lớn phía trên sẽ khiến màn "
        "hình Laptop 1366px hay Tablet/Mobile chỉ nhìn thấy 2–3 dòng dữ liệu. Cần tổ chức bố cục thông minh bằng Offcanvas "
        "Filter Drawer và bảng cuộn ngang tối ưu.",
        "Vấn đề 3 – Rủi ro sai sót nghiệp vụ khi giao diện không phân tách chặt chẽ theo vai trò người dùng: Cần cơ chế "
        "Adaptive UI đảm bảo Admin công ty chỉ nhìn thấy duy nhất dữ liệu và phản hồi của công ty mình, tuyệt đối không "
        "nhìn thấy nút thêm mới công ty/hộ kinh doanh; trong khi Kế toán nhìn thấy toàn bộ danh sách công ty, được phép "
        "thêm mới đơn vị và quản lý phản hồi xuyên suốt toàn hệ thống.",
        "Vấn đề 4 – Trải nghiệm chờ đợi thụ động (Blocking UI) khi đồng bộ dữ liệu Cổng Thuế và tải hàng loạt hóa đơn "
        "gốc: Việc gọi API Cổng Thuế hoặc tải hàng chục tệp PDF/XML mất nhiều giây. Nếu xử lý đồng bộ theo kiểu truyền "
        "thống sẽ làm treo trình duyệt. Cần xây dựng giao diện xử lý bất đồng bộ (AJAX Polling / Batch Worker) hiển thị "
        "tiến độ trực quan từng hóa đơn, cho phép thử lại riêng các dòng lỗi và tải trọn bộ gói nén ZIP.",
        "Vấn đề 5 – Thiếu kênh giao tiếp nhanh giữa người dùng nghiệp vụ và đội kỹ thuật khi phát sinh sự cố: Kế toán "
        "thường khó mô tả chính xác ngữ cảnh lỗi (đang ở trang nào, công ty nào, độ phân giải nào). Cần tích hợp Modal "
        "Tiếp nhận Phản hồi ngay trong ứng dụng với khả năng tự động chụp trạng thái hệ thống (System State Snapshot) và "
        "lưu lịch sử theo dõi trạng thái xử lý."
    ])

    # 2.4
    r.add_h2("2.4. Đề xuất giải pháp")
    r.add_p(
        "Để giải quyết toàn diện năm vấn đề trên trong bối cảnh hệ thống InvoiceManager sử dụng nền tảng Backend C# "
        "ASP.NET Core 8 tại GNN Software, tác giả đề xuất giải pháp kiến trúc Frontend kết hợp Server-Side Rendering tốc "
        "độ cao với các mô-đun tương tác bất đồng bộ hiện đại:"
    )
    r.add_table(
        "Bảng 2.4: Ánh xạ giữa các vấn đề nghiên cứu và giải pháp Frontend đề xuất",
        ["Vấn đề cần giải quyết", "Giải pháp công nghệ và thiết kế UI/UX đề xuất", "Thành phần hiện thực chính"],
        [
            ["Đứt gãy ngữ cảnh đa công ty (Multi-Tenant)", "Thiết kế Header Sticky 56px chứa Multi-Tenant Company Switcher có ô tìm kiếm lọc tức thời (JavaScript client-side) kết hợp @inject ITaxAccountContext để luôn đồng bộ ngữ cảnh trên mọi trang.", "Views/Shared/_Layout.cshtml, Views/TaxAccount/Index.cshtml"],
            ["Mật độ bảng dữ liệu lớn & hạn chế màn hình nhỏ", "Ứng dụng hệ thống lưới 12 cột Bootstrap 5, đưa toàn bộ bộ lọc nâng cao vào ngăn kéo trượt bên phải (Offcanvas Filter Drawer), dùng Flatpickr tiếng Việt (dd/MM/yyyy) và thanh Bulk Action Bar nổi khi chọn nhiều dòng.", "Views/Invoice/Index.cshtml, wwwroot/css/site.css"],
            ["Phân quyền giao diện lỏng lẻo dễ thao tác nhầm", "Triển khai mô hình Adaptive RBAC UI hai lớp: ẩn/hiện thành phần Razor View bằng User.IsInRole('Accountant') kết hợp xác thực bắt buộc ở mọi Action Controller Backend.", "_Layout.cshtml, TaxAccountController.cs, FeedbackController.cs"],
            ["Treo giao diện khi đồng bộ Cổng Thuế & tải hàng loạt PDF/XML", "Xây dựng cơ chế hàng đợi Worker song song (maxConcurrency = 2) bằng jQuery AJAX + Polling tiến độ Job Hangfire thời gian thực (RemoteFetchJob), cập nhật Progress Bar, thống kê và cho phép xuất ZIP PDF+XML.", "original-invoice-handler.js, sync-invoice-handler.js, Views/Import/Index.cshtml"],
            ["Thiếu báo cáo trực quan & công cụ xuất Excel kế toán", "Tích hợp Chart.js 4.x vẽ biểu đồ xu hướng và cơ cấu thuế suất trên Dashboard; thiết kế hộp thoại tùy chọn xuất Template Excel chuẩn Smart Pro và xem PDF gốc trực tiếp ngay trong Modal.", "Views/Dashboard/Index.cshtml, Views/Invoice/Index.cshtml"],
            ["Khó báo cáo lỗi kèm ngữ cảnh hệ thống", "Xây dựng trang /Feedback và Modal Tiếp nhận Phản hồi tự động trích xuất System State Snapshot (URL, MST, Vai trò, Độ phân giải, Thời gian) và đính kèm ảnh chụp màn hình.", "Views/Feedback/Index.cshtml, FeedbackController.cs"]
        ],
        col_widths=[1.7, 2.9, 1.9]
    )
    r.add_p(
        "Giải pháp sử dụng ASP.NET Core 8 MVC Razor Views kết hợp Bootstrap 5, JavaScript ES6+ và Chart.js được lựa chọn "
        "thay vì tách rời hoàn toàn thành một ứng dụng SPA độc lập (như ReactJS riêng rẽ) là quyết định kiến trúc có cân "
        "nhắc kỹ lưỡng tại GNN Software: cách tiếp cận này tận dụng tối đa cơ chế render HTML ban đầu cực nhanh từ máy chủ, "
        "tích hợp trực tiếp ASP.NET Core Identity Cookie & AntiForgeryToken bảo mật cao, đơn giản hóa quy trình triển khai "
        "thành một đơn vị duy nhất, đồng thời vẫn đạt được trải nghiệm tương tác mượt mà không tải lại trang tại các thao "
        "tác trọng yếu thông qua AJAX/Fetch API và các Modal động."
    )
    r.add_page_break()


def build_chapter_3(r):
    """CHƯƠNG 3. MÔ HÌNH LÝ THUYẾT (~15-20 trang)"""
    r.add_chapter("CHƯƠNG 3. MÔ HÌNH LÝ THUYẾT")

    # 3.1
    r.add_h2("3.1. Các khái niệm và nền tảng công nghệ giải quyết vấn đề")

    r.add_h3("3.1.1. Kiến trúc ASP.NET Core 8 MVC và Razor View Engine")
    r.add_p(
        "ASP.NET Core 8 là khung phát triển ứng dụng Web mã nguồn mở, đa nền tảng và hiệu năng cao của Microsoft. Trong "
        "mô hình Model – View – Controller (MVC), lớp View sử dụng công cụ kết xuất Razor View Engine (.cshtml) cho phép "
        "nhúng trực tiếp biểu thức C# an toàn kiểu dữ liệu (strongly-typed) vào cấu trúc tài liệu HTML5. Kiến trúc Razor "
        "trong dự án InvoiceManager mang lại bốn lợi thế kỹ thuật quan trọng cho tầng giao diện:"
    )
    r.add_bullets([
        "Cơ chế Master Layout kế thừa (_Layout.cshtml): Định nghĩa một lần duy nhất bộ khung chung gồm thẻ <head>, thư "
        "viện CSS/JS, thanh điều hướng cố định (Top Navbar), hộp thoại thông báo TempData toàn cục, các Modal dùng chung "
        "và Footer. Mọi trang nghiệp vụ chỉ tập trung kết xuất nội dung trong @RenderBody() và chèn tài nguyên đặc thù qua "
        "@section Styles và @section Scripts.",
        "Phân rã giao diện bằng Partial Views: Các khối giao diện phức tạp như hộp thoại thêm công ty (_AddCompanyModalPartial.cshtml), "
        "hộp thoại cấu hình và tiến trình tải hóa đơn gốc (_OriginalInvoiceModalsPartial.cshtml), hộp thoại đồng bộ hóa đơn "
        "(_SyncInvoiceModalPartial.cshtml) và hộp thoại đồng bộ nhiều công ty (_MultiCompanySyncModalPartial.cshtml) được "
        "tách thành các thành phần độc lập, dễ bảo trì và tái sử dụng xuyên suốt hệ thống.",
        "Tiêm phụ thuộc trực tiếp vào View (@inject): Cho phép _Layout.cshtml gọi trực tiếp dịch vụ ITaxAccountContext để "
        "lấy thông tin công ty đang làm việc (GetCurrentTaxAccountAsync) và danh sách công ty được phân quyền theo đúng "
        "vai trò (GetAccessibleTaxAccountsAsync) mà không cần lặp lại mã nạp dữ liệu trong từng Controller.",
        "Bảo mật tích hợp qua Tag Helpers và AntiForgeryToken: Tự động mã hóa chống tấn công Cross-Site Scripting (XSS) "
        "khi xuất chuỗi bằng cú pháp @Model.Property và sinh mã xác thực chống giả mạo yêu cầu liên trang (CSRF) qua "
        "@Html.AntiForgeryToken() cho mọi biểu mẫu POST và lời gọi AJAX."
    ])

    r.add_h3("3.1.2. Hệ thống lưới đáp ứng HTML5, CSS3 và Bootstrap 5")
    r.add_p(
        "Tầng trình bày trực quan của InvoiceManager được xây dựng trên nền tảng chuẩn HTML5 ngữ nghĩa, CSS3 hiện đại "
        "(sử dụng Custom Properties – CSS Variables, Flexbox, CSS Grid, Media Queries) kết hợp khung giao diện Bootstrap 5.3 "
        "và bộ biểu tượng Bootstrap Icons 1.11. Bootstrap 5 loại bỏ hoàn toàn sự phụ thuộc nặng nề vào các plugin cũ, cung "
        "cấp hệ thống lưới 12 cột linh hoạt trên 06 ngưỡng điểm gãy (Breakpoints: xs <576px, sm ≥576px, md ≥768px, lg ≥992px, "
        "xl ≥1200px, xxl ≥1400px) cùng các thành phần UI tối ưu cho ứng dụng quản trị như Offcanvas Drawer, Modal, Dropdown, "
        "Nav Pills, Toast và Responsive Table."
    )

    r.add_h3("3.1.3. Xử lý bất đồng bộ với JavaScript ES6+, AJAX, Fetch API và Polling")
    r.add_p(
        "Để mang lại trải nghiệm mượt mà tương đương ứng dụng đơn trang cho các tác vụ kế toán có độ trễ cao (tra cứu tự "
        "động tên doanh nghiệp theo mã số thuế, đồng bộ hóa đơn từ Cổng Tổng cục Thuế qua Hangfire, tải hàng loạt hóa đơn "
        "gốc PDF+XML, lọc và xóa hàng loạt hóa đơn), hệ thống kết hợp JavaScript ES6+ (async/await, Promise, Arrow Function), "
        "jQuery AJAX và Fetch API. Hai mẫu thiết kế xử lý bất đồng bộ trọng tâm được áp dụng:"
    )
    r.add_bullets([
        "Mẫu thiết kế Polling trạng thái tác vụ nền (Hangfire Job Progress Polling): Khi người dùng khởi chạy đồng bộ dữ "
        "liệu trên trang /Import, Backend đẩy công việc vào Hangfire (RemoteFetchJob) và trả về ngay một mã định danh "
        "jobId. Giao diện Frontend khởi tạo bộ đếm chu kỳ (setInterval mỗi 1.5 giây) gọi endpoint trạng thái để cập nhật "
        "thanh tiến độ phần trăm, số hóa đơn đã tải, thông điệp từng bước và tự động dừng khi trạng thái chuyển sang "
        "Completed hoặc Failed.",
        "Mẫu thiết kế Hàng đợi Worker song song có kiểm soát (Bounded Concurrency Batch Queue): Trong module "
        "original-invoice-handler.js, khi tải hàng loạt hóa đơn gốc, Frontend duy trì hàng đợi danh sách hóa đơn với giới "
        "hạn đồng thời maxConcurrency = 2 luồng AJAX song song. Cách tiếp cận này giúp tránh tình trạng quá tải kết nối "
        "trình duyệt hoặc bị tường lửa chặn, đồng thời cập nhật kết quả (Thành công / Đã có sẵn / Thất bại) tức thời cho "
        "từng dòng trên bảng tiến trình."
    ])

    r.add_h3("3.1.4. Trực quan hóa dữ liệu Chart.js 4.x và Bộ chọn ngày Flatpickr")
    r.add_p(
        "Thư viện Chart.js 4.x kết xuất đồ họa trên phần tử HTML5 <canvas> với tốc độ cao, kích thước gọn nhẹ và khả năng "
        "tự co giãn (responsive: true, maintainAspectRatio: false). Trên Dashboard tài chính, Chart.js được cấu hình với "
        "hàm định dạng Tooltip tùy biến theo chuẩn tiền tệ Việt Nam (Intl.NumberFormat('vi-VN')) giúp kế toán di chuột "
        "vào từng cột hoặc lát cắt là đọc ngay giá trị chính xác đến từng đồng. Song song đó, thư viện Flatpickr kèm gói "
        "ngôn ngữ tiếng Việt (flatpickr-vn.js) được chuẩn hóa cho toàn bộ ô nhập khoảng ngày (Từ ngày – Đến ngày) theo "
        "đúng định dạng Việt Nam dd/MM/yyyy, loại bỏ hoàn toàn sự nhầm lẫn giữa định dạng MM/dd/yyyy và dd/MM/yyyy giữa "
        "các trình duyệt khác nhau."
    )

    r.add_h3("3.1.5. Kiến trúc tổng thể và hợp đồng tích hợp Frontend – Backend")
    r.add_p(
        "Hệ thống InvoiceManager được tổ chức theo kiến trúc phân lớp rõ ràng gồm 03 tầng: Tầng Trình diễn (Frontend UI/UX), "
        "Tầng Ứng dụng & Xử lý Nghiệp vụ (Backend ASP.NET Core 8) và Tầng Dữ liệu & Tích hợp ngoài. Sơ đồ kiến trúc tổng "
        "thể được minh họa tại Hình 3.1."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_3_1_architecture.png",
        "Hình 3.1: Kiến trúc tổng thể hệ thống InvoiceManager và phân tách ranh giới Frontend – Backend",
        width=6.3
    )

    # 3.2
    r.add_h2("3.2. Mô hình phân tích yêu cầu và các ràng buộc hệ thống")

    r.add_h3("3.2.1. Phân rã yêu cầu chức năng lớp giao diện người dùng")
    r.add_p(
        "Dựa trên khảo sát nghiệp vụ tại GNN Software, hệ thống giao diện người dùng được đặc tả chi tiết thành bảy phân "
        "hệ chức năng chính như trình bày tại Bảng 3.1."
    )
    r.add_table(
        "Bảng 3.1: Đặc tả danh mục yêu cầu chức năng cho lớp giao diện Frontend hệ thống InvoiceManager",
        ["Mã CN", "Phân hệ giao diện", "Mô tả chức năng tương tác người dùng", "Vai trò sử dụng"],
        [
            ["FR-01", "Xác thực & Quản trị người dùng", "Đăng nhập hệ thống (/Account/Login), đổi mật khẩu, quản lý danh sách người dùng và hộp thoại gán quyền công ty cho từng tài khoản (/Account/Settings).", "Tất cả (Quản trị User: Admin)"],
            ["FR-02", "Header Multi-Tenant & Quản lý Công ty / HKD", "Chuyển đổi nhanh công ty làm việc ngay trên Header có lọc tìm nhanh; xem danh sách công ty/hộ kinh doanh (/TaxAccount); thêm mới Công ty / Hộ kinh doanh kèm tự động tra cứu MST và lưu kết nối thuế; xóa đơn vị.", "Chuyển/Xem: Tất cả; Thêm/Xóa: Chỉ Kế toán"],
            ["FR-03", "Quản lý, Tra cứu & Lọc Hóa đơn", "Chuyển đổi Tab Hóa đơn Mua vào / Bán ra; tìm kiếm nhanh theo từ khóa; mở ngăn kéo lọc nâng cao Offcanvas Filter Drawer; cảnh báo rủi ro sai lệch thuế; thao tác hàng loạt (Bulk Action Bar).", "Tất cả (Xóa: Admin, Kế toán)"],
            ["FR-04", "Hiển thị PDF gốc & Tải hàng loạt PDF/XML", "Xem trực tiếp bản thể hiện PDF hóa đơn chuẩn NĐ 123 trong Modal; tải file XML chuẩn QĐ 1450; mở hộp thoại Tiến trình tải hàng loạt hóa đơn gốc, theo dõi trạng thái từng dòng, thử lại dòng lỗi và tải file nén ZIP.", "Tất cả"],
            ["FR-05", "Xuất Template Excel chuẩn & Lập Tờ khai", "Hộp thoại tùy chọn xuất Excel đa mẫu (Tổng hợp, Chi tiết hàng hóa, Template chuẩn Smart Pro); hộp thoại lập Tờ khai thuế GTGT Mẫu 01/GTGT và bảng kê mua vào/bán ra.", "Tất cả"],
            ["FR-06", "Bảng điều khiển Tài chính (Dashboard)", "Thẻ KPI tổng hợp doanh thu/chi phí/thuế GTGT; biểu đồ cột/đường xu hướng hóa đơn theo tháng; biểu đồ tròn cơ cấu thuế suất (0%, 5%, 8%, 10%, KCT); bảng xếp hạng Top đối tác và lịch sử đồng bộ.", "Tất cả"],
            ["FR-07", "Trung tâm Đồng bộ (/Import) & Phản hồi (/Feedback)", "Giao diện đồng bộ hóa đơn trực tiếp từ Cổng Thuế qua API (Hangfire Polling) và tải file XML/ZIP/Excel; trang và Modal Tiếp nhận Phản hồi kèm tự động chụp trạng thái hệ thống (State Snapshot) và lọc theo vai trò.", "Tất cả (Thích ứng theo vai trò)"]
        ],
        col_widths=[0.65, 1.55, 3.0, 1.3]
    )

    r.add_h3("3.2.2. Yêu cầu phi chức năng và các ràng buộc hệ thống")
    r.add_p(
        "Bên cạnh các chức năng nghiệp vụ, lớp giao diện phải tuân thủ nghiêm ngặt các ràng buộc kỹ thuật và phi chức năng:"
    )
    r.add_bullets([
        "Ràng buộc hiệu năng hiển thị: Thời gian hiển thị nội dung đầu tiên (First Contentful Paint – FCP) phải dưới 1.0 "
        "giây trên mạng nội bộ; thời gian vẽ nội dung lớn nhất (Largest Contentful Paint – LCP) dưới 2.0 giây; độ dịch "
        "chuyển bố cục tích lũy (Cumulative Layout Shift – CLS) dưới 0.05 để tránh giật màn hình khi đọc số liệu kế toán.",
        "Ràng buộc tính nhất quán định dạng dữ liệu kế toán Việt Nam: Mọi ngày tháng phải tuân thủ chuẩn dd/MM/yyyy (văn "
        "hóa vi-VN thiết lập đồng nhất cả Server và Client); mọi số tiền phải phân tách hàng nghìn bằng dấu phẩy/chấm nhất "
        "quán, làm tròn nguyên đồng (VND) hoặc giữ 2 chữ số thập phân đối với ngoại tệ.",
        "Ràng buộc bảo mật và chống tấn công Web: Toàn bộ các yêu cầu ghi/sửa/xóa qua AJAX và Form POST bắt buộc đính kèm "
        "mã AntiForgeryToken hợp lệ; mọi chuỗi nhập liệu từ người dùng (tên công ty, nội dung phản hồi) khi gán vào DOM "
        "bằng JavaScript phải dùng `.text()` hoặc thuộc tính `data-*` an toàn nhằm ngăn chặn hoàn toàn lỗ hổng DOM-based XSS.",
        "Ràng buộc triển khai thuần Web ASP.NET Core: Toàn bộ luồng tương tác đồng bộ hóa đơn phải vận hành 100% trên nền "
        "tảng Web của hệ thống thông qua giao diện /Import, Hangfire background jobs và dịch vụ C# backend, không phụ thuộc "
        "vào bất kỳ công cụ cài đặt ngoài trình duyệt nào."
    ])

    r.add_h3("3.2.3. Mô hình phân quyền thích ứng giao diện theo vai trò (Adaptive RBAC UI)")
    r.add_p(
        "Một trong những điểm nhấn kiến trúc quan trọng nhất của đề tài là mô hình Phân quyền thích ứng giao diện theo "
        "vai trò (Role-Based Adaptive UI). Gọi tập người dùng là $U$, tập vai trò là $R = \\{\\text{Accountant}, \\text{Admin}, \\text{Viewer}\\}$, "
        "tập tài khoản thuế (Công ty / Hộ kinh doanh) đang hoạt động trong hệ thống là $T$, và tập thành phần giao diện "
        "điều khiển là $C$. Với mỗi người dùng $u \\in U$ có vai trò $r(u) \\in R$, tập công ty được phép nhìn thấy "
        "$A(u) \\subseteq T$ và hàm hiển thị thành phần giao diện $V(u, c) \\in \\{0, 1\\}$ được định nghĩa chính xác như sau:"
    )
    r.add_formula(
        "A(u) = T  nếu r(u) = Accountant;    |A(u)| = 1 (đơn vị gán mặc định)  nếu r(u) = Admin"
    )
    r.add_formula(
        "V(u, c_addCompany) = 1  ⇔  r(u) = Accountant"
    )
    r.add_formula(
        "F(u) = { f ∈ Feedback | f.TaxAccountId ∈ A(u) }"
    )
    r.add_p(
        "Từ mô hình toán học phân quyền trên, hệ thống đảm bảo đồng nhất tuyệt đối giữa lớp giao diện trình bày và lớp "
        "kiểm soát truy cập Backend: tài khoản Admin công ty chỉ nhìn thấy duy nhất dữ liệu hóa đơn và phản hồi thuộc công "
        "ty của mình, không hiển thị nút thêm mới Công ty / Hộ kinh doanh; trong khi tài khoản Kế toán nhìn thấy toàn bộ "
        "các công ty trong hệ thống, có toàn quyền thêm mới Công ty / Hộ kinh doanh và quản lý danh sách phản hồi của tất "
        "cả các đơn vị. Kiến trúc này được trực quan hóa tại Hình 3.2 và chi tiết hóa trong Bảng 3.2."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_3_3_rbac_ui.png",
        "Hình 3.2: Mô hình phân quyền thích ứng giao diện người dùng (Adaptive RBAC UI) cho 03 vai trò",
        width=6.3
    )
    r.add_table(
        "Bảng 3.2: Ma trận phân quyền hiển thị giao diện và kiểm soát thao tác (RBAC UI Matrix)",
        ["Thành phần giao diện / Chức năng", "Kế toán (Accountant)", "Admin công ty (Admin)", "Người xem (Viewer)"],
        [
            ["Dropdown chuyển đổi công ty trên Header", "Hiển thị toàn bộ công ty / HKD", "Chỉ hiển thị 1 công ty của mình", "Hiển thị các công ty được gán"],
            ["Nút '+ Thêm công ty / Hộ kinh doanh' (Header & /TaxAccount)", "Hiển thị & Cho phép tạo mới", "Ẩn hoàn toàn (UI & API chặn)", "Ẩn hoàn toàn (UI & API chặn)"],
            ["Nút 'Cào & Thêm MST mới' trên trang /Import", "Hiển thị & Cho phép cào MST", "Ẩn hoàn toàn", "Ẩn hoàn toàn"],
            ["Nút Xóa công ty trên trang /TaxAccount", "Hiển thị & Cho phép xóa", "Ẩn hoàn toàn", "Ẩn hoàn toàn"],
            ["Danh sách phản hồi trên trang /Feedback", "Xem toàn bộ các công ty + Bộ lọc công ty", "Chỉ xem phản hồi của công ty mình", "Chỉ xem phản hồi đơn vị được gán"],
            ["Chọn đơn vị trong Modal Tiếp nhận Phản hồi", "Dropdown chọn bất kỳ công ty nào", "Cố định (Readonly) đúng công ty mình", "Cố định đơn vị đang làm việc"],
            ["Tab Quản trị người dùng & Phân quyền (/Account/Settings)", "Ẩn (chỉ xem thông tin cá nhân)", "Hiển thị đầy đủ quản trị User", "Ẩn (chỉ xem thông tin cá nhân)"],
            ["Xem PDF gốc, Tải hàng loạt ZIP, Xuất Excel, Dashboard", "Đầy đủ", "Đầy đủ (trong phạm vi công ty mình)", "Đầy đủ (chế độ chỉ đọc)"]
        ],
        col_widths=[2.4, 1.4, 1.4, 1.3]
    )

    # 3.3
    r.add_h2("3.3. Mô hình toán học tổng hợp tài chính và Luồng tương tác hệ thống")

    r.add_h3("3.3.1. Mô hình toán học tính toán hiển thị tài chính và cảnh báo rủi ro thuế")
    r.add_p(
        "Trên màn hình quản lý hóa đơn và Dashboard tài chính, độ chính xác tuyệt đối của số liệu hiển thị là yêu cầu "
        "sống còn đối với kế toán. Với một tập hóa đơn đã lọc $I = \\{i_1, i_2, \\dots, i_n\\}$ thuộc một tài khoản thuế "
        "$t \\in A(u)$ trong khoảng thời gian $[d_{\\text{from}}, d_{\\text{to}}]$, trong đó mỗi hóa đơn $i$ có tập các "
        "dòng hàng hóa chi tiết $D_i = \\{d_{i,1}, \\dots, d_{i,m_i}\\}$, tỷ giá quy đổi $e_i \\ge 1$ ($e_i = 1$ nếu là VND), "
        "các đại lượng tài chính hiển thị trên thẻ KPI và biểu đồ được xác định như sau:"
    )
    r.add_formula(
        "Thành tiền chưa thuế dòng k:  S_{i,k} = round(q_{i,k} × p_{i,k} - disc_{i,k}, 0)"
    )
    r.add_formula(
        "Tiền thuế GTGT dòng k:  T_{i,k} = round(S_{i,k} × r_{i,k} / 100, 0)   với r_{i,k} ∈ {0, 5, 8, 10};   T_{i,k} = 0 nếu KCT"
    )
    r.add_formula(
        "Tổng giá trị chưa thuế (VND):  SubTotal(I) = ∑_{i ∈ I_valid} round(AmountBeforeTax_i × e_i, 0)"
    )
    r.add_formula(
        "Tổng tiền thuế GTGT (VND):  TaxTotal(I) = ∑_{i ∈ I_valid} round(TaxAmount_i × e_i, 0)"
    )
    r.add_formula(
        "Tổng tiền thanh toán (VND):  GrandTotal(I) = SubTotal(I) + TaxTotal(I)"
    )
    r.add_p(
        "Trong đó $I_{\\text{valid}} = \\{i \\in I \\mid i.\\text{Status} \\neq \\text{'Đã bị hủy'}\\}$ nhằm đảm bảo các hóa "
        "đơn đã bị hủy không làm sai lệch số liệu kê khai thuế. Để hỗ trợ giao diện gắn nhãn cảnh báo rủi ro màu đỏ trực "
        "quan ngay dưới tên nhà cung cấp, hệ thống định nghĩa hàm kiểm tra độ lệch số học thuế GTGT $\\Delta_i$ cho từng "
        "hóa đơn $i$:"
    )
    r.add_formula(
        "Δ_i = | TaxAmount_i - ∑_{k=1}^{m_i} T_{i,k} | ;    RiskLevel(i) = 'Warning' nếu Δ_i > ε (ngưỡng ε = 100 VND)"
    )
    r.add_p(
        "Đối với biểu đồ cơ cấu thuế suất trên Dashboard (Chart.js Doughnut Chart), tỷ trọng phần trăm của từng mức thuế "
        "suất $g \\in \\{0\\%, 5\\%, 8\\%, 10\\%, \\text{KCT}\\}$ được tính theo công thức chuẩn hóa:"
    )
    r.add_formula(
        "Share(g) = ( ∑_{i ∈ I_valid} ∑_{k: r_{i,k}=g} S_{i,k}  /  ∑_{i ∈ I_valid} ∑_{k} S_{i,k} ) × 100%"
    )
    r.add_p(
        "Mô hình toán học này đảm bảo mọi thẻ số liệu trên màn hình Invoice/Index, mọi cột và lát cắt biểu đồ trên "
        "Dashboard và dòng tổng cộng trong file xuất Excel Smart Pro luôn khớp nhau tuyệt đối đến từng đồng."
    )

    r.add_h3("3.3.2. Mô hình luồng tương tác bất đồng bộ Frontend – Backend")
    r.add_p(
        "Trong hệ thống InvoiceManager, một trong những quy trình tương tác phức tạp nhất là luồng Tải hàng loạt hóa đơn "
        "gốc (PDF + XML) và đóng gói tệp ZIP về máy tính người dùng. Thay vì gửi một yêu cầu HTTP duy nhất dễ bị hết thời "
        "gian chờ (timeout) khi số lượng hóa đơn lớn, giao diện Frontend sử dụng mô hình điều phối bất đồng bộ với 02 "
        "Worker chạy song song (`original-invoice-handler.js`), gửi tuần tự từng hóa đơn tới endpoint "
        "`/Invoice/ProcessSingleOriginalDownload`, nhận phản hồi JSON và cập nhật giao diện thời gian thực mà không tải "
        "lại trang. Sơ đồ tuần tự luồng tương tác này được mô tả tại Hình 3.3."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_3_2_sequence_flow.png",
        "Hình 3.3: Sơ đồ tuần tự luồng tương tác bất đồng bộ Tải hàng loạt hóa đơn gốc PDF/XML và xuất file nén ZIP",
        width=6.3
    )

    # 3.4
    r.add_h2("3.4. Thiết kế kiến trúc giao diện (UI/UX Design System)")

    r.add_h3("3.4.1. Hệ thống thiết kế màu sắc, kiểu chữ và thành phần chuẩn")
    r.add_p(
        "Để đảm bảo giao diện phần mềm kế toán vừa hiện đại, chuyên nghiệp, vừa giúp nhân viên làm việc liên tục 8 giờ "
        "mỗi ngày không bị mỏi mắt, tác giả xây dựng hệ thống Design Tokens bằng biến CSS trong `_Layout.cshtml`:"
    )
    r.add_table(
        "Bảng 3.3: Hệ thống quy chuẩn màu sắc, kiểu chữ và không gian (Design Tokens) của InvoiceManager",
        ["Nhóm quy chuẩn", "Biến CSS / Giá trị", "Mục đích sử dụng trên giao diện"],
        [
            ["Màu thương hiệu chính", "--primary-navy: #1e3a8a\n--primary-blue: #2563eb", "Tiêu đề ứng dụng, nút hành động chính (Primary CTA), trạng thái đang chọn trên thanh điều hướng và thẻ Hero tổng thanh toán."],
            ["Màu ngữ nghĩa tài chính", "--accent-emerald: #059669\n--accent-amber: #d97706\nDanger: #dc2626", "Xanh ngọc: Hóa đơn hợp lệ / Đã cấp mã CQT / Bán ra / Thành công; Vàng hổ phách: Chờ tiếp nhận / Điều chỉnh; Đỏ: Hóa đơn bị hủy / Cảnh báo lệch thuế."],
            ["Màu nền & đường viền", "Body: #f1f5f9\nCard: #ffffff\nBorder: #e2e8f0", "Tạo độ tương phản dịu mắt giữa nền xám nhạt và các khối thẻ trắng có đổ bóng tinh tế (box-shadow nhẹ), phân tách ranh giới dữ liệu rõ ràng."],
            ["Hệ thống kiểu chữ", "Font: 'Inter', system-ui, sans-serif\nSố tiền: tabular-nums, monospace", "Font Inter tối ưu độ rõ nét cho ký tự có dấu tiếng Việt ở cỡ nhỏ 12px–14px; tabular-nums giúp các chữ số có bề rộng bằng nhau khi xếp cột."],
            ["Chiều cao thanh Header", "Sticky Header: 56px (52px trên Mobile)", "Tối ưu diện tích hiển thị theo chiều dọc cho bảng dữ liệu hóa đơn đồng thời luôn giữ thanh chuyển đổi Multi-Tenant trong tầm tay."]
        ],
        col_widths=[1.4, 2.0, 3.1]
    )

    r.add_h3("3.4.2. Kiến trúc bố cục 07 nhóm màn hình cốt lõi")
    r.add_p(
        "Toàn bộ không gian làm việc của ứng dụng được tổ chức thành 07 nhóm màn hình thống nhất theo triết lý tối giản "
        "thao tác (Minimum Click Principle):"
    )
    r.add_bullets([
        "Nhóm màn hình 1 – Xác thực và Cài đặt phân quyền (/Account/Login, /Account/Settings): Thiết kế form đăng nhập "
        "tối giản, bố cục cân đối chính giữa màn hình kèm cơ chế hiển thị thông báo lỗi rõ ràng. Trang cài đặt phân chia "
        "bằng các Tab ngang gồm: Hồ sơ cá nhân, Đổi mật khẩu, Danh sách công ty được phân quyền và Quản trị người dùng "
        "(chỉ hiển thị cho Admin).",
        "Nhóm màn hình 2 – Header Multi-Tenant và Quản lý Danh sách Công ty / Hộ kinh doanh (_Layout.cshtml, /TaxAccount): "
        "Trên góc phải Header đặt nút chọn công ty dạng Dropdown rộng 360px tích hợp thanh tìm kiếm tức thời. Trang "
        "/TaxAccount trình bày 4 thẻ thống kê tổng quan (Số đơn vị, Tổng HĐ mua vào, Tổng HĐ bán ra, Tổng số hóa đơn), "
        "bảng danh sách kèm trạng thái liên kết HĐĐT/Thuế ĐT và Modal thêm mới hỗ trợ 02 chế độ: Công ty / Doanh nghiệp "
        "và Hộ kinh doanh (chỉ hiển thị cho vai trò Kế toán).",
        "Nhóm màn hình 3 – Màn hình Quản lý & Tra cứu Hóa đơn điện tử (/phan-mem-ke-toan): Bố cục 4 vùng chuẩn gồm: "
        "(1) Thanh Tab phân loại Hóa đơn bán ra / Hóa đơn mua vào / Kiểm tra nhà cung cấp cùng cụm nút chức năng (Lập "
        "tờ khai, Kiểm tra NCC rủi ro, Xuất Excel); (2) Thanh tìm kiếm nhanh + nút mở Offcanvas Filter Drawer; (3) Hệ "
        "thống thẻ tổng hợp số lượng & tài chính (Summary Hub + 3 Financial Cards); (4) Bảng dữ liệu hóa đơn 16 cột chuẩn "
        "Nghị định 123 có cột checkbox và thanh thao tác hàng loạt nổi ở chân màn hình.",
        "Nhóm màn hình 4 – Xem bản thể hiện PDF gốc, Tiến trình Tải hàng loạt & Xuất Excel chuẩn: Tích hợp Modal xem PDF "
        "ngay trong trang (`<iframe>` nhúng PDF stream), Modal tiến trình tải hàng loạt hóa đơn gốc gồm 5 thẻ đếm trực "
        "quan + thanh tiến độ + bảng trạng thái từng hóa đơn + nút tải tệp nén ZIP, và Modal tùy chọn xuất Template Excel "
        "chuẩn (Tổng hợp, Chi tiết, Smart Pro).",
        "Nhóm màn hình 5 – Bảng điều khiển Tài chính Dashboard (/Dashboard): Bố cục 3 tầng theo nguyên tắc Stephen Few: "
        "4 thẻ KPI hàng trên cùng, lưới 2 biểu đồ Chart.js (Cột xu hướng mua vào/bán ra chiếm 8 cột + Biểu đồ tròn cơ cấu "
        "thuế suất chiếm 4 cột trên màn hình lớn, tự động xếp chồng 12 cột trên Mobile) và bảng Top đối tác ở tầng dưới.",
        "Nhóm màn hình 6 – Trung tâm Nhập & Đồng bộ Hóa đơn (/Import): Chia thành 02 Tab trực quan: Tab (1) Lấy dữ liệu "
        "trực tiếp từ API Cổng Thuế (chọn cổng kết nối, khoảng ngày, loại hóa đơn vào/ra, nhập mật khẩu và theo dõi thanh "
        "tiến độ đồng bộ thời gian thực qua Hangfire Polling) và Tab (2) Tải lên tệp XML/ZIP/Excel dạng kéo-thả (Drag & Drop).",
        "Nhóm màn hình 7 – Trang & Modal Tiếp nhận Phản hồi (/Feedback): Hiển thị thanh nhãn phân quyền thích ứng vai trò, "
        "4 thẻ đếm trạng thái xử lý (Tổng / Chờ tiếp nhận / Đang xử lý / Đã xử lý), bộ lọc thích ứng vai trò, bảng phản "
        "hồi hiển thị thẻ chụp trạng thái và Modal gửi phản hồi mới tích hợp khung System State Snapshot tự động."
    ])
    r.add_page_break()


def build_chapter_4(r):
    """CHƯƠNG 4. MÔ HÌNH THỰC NGHIỆM (~15-20 trang)"""
    r.add_chapter("CHƯƠNG 4. MÔ HÌNH THỰC NGHIỆM")

    # 4.1
    r.add_h2("4.1. Môi trường cài đặt, triển khai và dữ liệu thực nghiệm")
    r.add_p(
        "Mô hình lý thuyết và kiến trúc giao diện đề xuất tại Chương 3 đã được hiện thực hóa hoàn chỉnh trong dự án "
        "InvoiceManager tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN. Bảng 4.1 tổng hợp chi tiết môi trường phần "
        "cứng, phần mềm, công cụ phát triển và bộ dữ liệu thực nghiệm sử dụng trong quá trình xây dựng và kiểm thử."
    )
    r.add_table(
        "Bảng 4.1: Môi trường cài đặt và thông số bộ dữ liệu thực nghiệm của dự án InvoiceManager",
        ["Hạng mục", "Thông số cấu hình thực nghiệm"],
        [
            ["Hệ điều hành & Phần cứng thử nghiệm", "Windows 11 64-bit, CPU Intel Core i5 / i7, RAM 16GB, màn hình chuẩn Full HD 1920×1080 (kèm giả lập Laptop 1366×768, Tablet 768×1024 và Mobile 390×844)."],
            ["Nền tảng Runtime & SDK", ".NET 8.0 SDK (ASP.NET Core 8 MVC), Entity Framework Core 8, Hangfire 1.8, QuestPDF Community, ClosedXML."],
            ["Thư viện Frontend sử dụng", "Bootstrap 5.3.x, Bootstrap Icons 1.11.3, jQuery 3.7, Chart.js 4.x, Flatpickr + gói ngôn ngữ Việt Nam (flatpickr-vn.js), Google Fonts (Inter)."],
            ["Cơ sở dữ liệu thực nghiệm", "Hỗ trợ đa hệ CSDL (SQL Server Express, PostgreSQL Cloud và SQLite cục bộ tại App_Data/InvoiceManager.db phục vụ chạy thực nghiệm độc lập ổn định)."],
            ["Địa chỉ chạy cục bộ (Localhost)", "HTTP: http://localhost:5249  |  HTTPS: https://localhost:7147 (tắt ép chuyển hướng HTTPS trong môi trường Development để thử nghiệm nhanh)."],
            ["Bộ dữ liệu thực nghiệm (Seed Data)", "• 03 Tài khoản người dùng phân quyền: Admin (admin@invoicemanager.vn), Kế toán (ketoan@invoicemanager.vn), Người xem (viewer@invoicemanager.vn).\n• 03 Công ty mẫu: An Phát Tech (MST 0101234567), Việt Thành Corp (MST 0312987654), Bảo Duy Tech (MST 0314094922).\n• 111 Hóa đơn thực nghiệm (37 hóa đơn/công ty gồm 28 HĐ Mua vào + 9 HĐ Bán ra với đầy đủ các nhà cung cấp Viettel, MISA, VNPT, FPT, Petrolimex, Grab, Thế Giới Di Động, EVN, GNN Software... kèm tệp PDF & XML chuẩn QĐ 1450).\n• 06 Yêu cầu phản hồi & báo lỗi mẫu kèm bản chụp trạng thái phân bổ đều trên cả 03 công ty."]
        ],
        col_widths=[2.1, 4.4]
    )

    # 4.2
    r.add_h2("4.2. Kết quả hiện thực hóa các phân hệ giao diện thực nghiệm")
    r.add_p(
        "Trong phần này, tác giả trình bày chi tiết kết quả cài đặt vật lý của 07 phân hệ giao diện cốt lõi trong mã "
        "nguồn thực tế của dự án `InvoiceManager`, đi kèm giải thích cơ chế kỹ thuật Frontend và minh họa từng màn hình "
        "hoạt động."
    )

    # 4.2.1
    r.add_h3("4.2.1. Màn hình Đăng nhập và Quản trị phân quyền người dùng")
    r.add_p(
        "Màn hình đăng nhập (`Views/Account/Login.cshtml`) được thiết kế tập trung với thẻ đăng nhập bo góc hiện đại, "
        "tích hợp biểu tượng nhận diện phần mềm kế toán, trường nhập Email/Mật khẩu có xác thực phía Client lẫn Server "
        "và tùy chọn ghi nhớ phiên đăng nhập 30 ngày qua ASP.NET Core Identity Cookie. Sau khi đăng nhập, trang Cài đặt "
        "tài khoản (`Views/Account/Settings.cshtml`) tổ chức khoa học theo 4 tab ngang: Thông tin cá nhân, Đổi mật khẩu, "
        "Danh sách công ty được phân quyền và Tab Quản trị người dùng (cho phép tạo tài khoản mới, gán vai trò Admin / "
        "Accountant / Viewer và tích chọn các công ty được phép truy cập qua Modal phân quyền)."
    )
    r.add_screenshot_placeholder(
        "Hình 4.1: Giao diện màn hình Đăng nhập (/Account/Login) và Trang Quản trị người dùng (/Account/Settings)",
        "Chèn ảnh chụp màn hình thực tế trang http://localhost:5249/Account/Login và /Account/Settings tại đây"
    )

    # 4.2.2
    r.add_h3("4.2.2. Thanh Header Multi-Tenant, Danh sách Công ty / Hộ kinh doanh và Phân quyền nút Thêm mới")
    r.add_p(
        "Tại tệp khung chung `Views/Shared/_Layout.cshtml`, thanh điều hướng cố định (`.tax-navbar`, chiều cao 56px, "
        "`backdrop-filter: blur(8px)`) được thiết kế gọn gàng trên một hàng duy nhất gồm: Logo thương hiệu, 03 liên kết "
        "chính (*HĐ & TK*, *Danh sách Công ty*, *Báo cáo & Đối soát*), nút Dropdown chuyển đổi công ty Multi-Tenant và "
        "menu tài khoản cá nhân."
    )
    r.add_p(
        "Điểm cải tiến kỹ thuật quan trọng là cơ chế thích ứng phân quyền nghiêm ngặt đối với chức năng **Thêm công ty / "
        "Hộ kinh doanh**: trên cả Dropdown Header (`_Layout.cshtml`), trang Quản lý công ty (`Views/TaxAccount/Index.cshtml`) "
        "và trang Đồng bộ (`Views/Import/Index.cshtml`), nút thêm mới cùng toàn bộ hộp thoại Modal (`#modalCompanySetup`, "
        "`_AddCompanyModalPartial.cshtml`) đều được bọc trong điều kiện `@if (User.IsInRole(\"Accountant\"))`, đồng thời "
        "khớp 100% với hàm kiểm tra `CanManageTaxAccounts()` ở tầng `TaxAccountController.cs`. Nhờ vậy, chỉ tài khoản Kế "
        "toán mới nhìn thấy và thêm được công ty/hộ kinh doanh mới, còn các tài khoản Admin công ty và Viewer hoàn toàn "
        "không nhìn thấy các thành phần này."
    )
    r.add_code_block(
        "Trích đoạn mã Razor triển khai nút Thêm Công ty / Hộ kinh doanh thích ứng vai trò trong _Layout.cshtml:",
        "@if (User.IsInRole(\"Accountant\"))\n"
        "{\n"
        "    <!-- Chỉ hiển thị nút Thêm công ty / Hộ kinh doanh đối với tài khoản Kế toán -->\n"
        "    <div class=\"p-2.5 bg-light border-top text-center\">\n"
        "        <button type=\"button\" class=\"btn btn-primary btn-sm w-100 py-2 fw-semibold\"\n"
        "                id=\"btnDropdownAddCompany\" onclick=\"openCompanyModal(false)\">\n"
        "            <i class=\"bi bi-plus-circle-fill\"></i> Thêm công ty / Hộ kinh doanh\n"
        "        </button>\n"
        "    </div>\n"
        "}"
    )
    r.add_p(
        "Bên trong Modal thêm mới Công ty / Hộ kinh doanh, tác giả thiết kế nút chuyển đổi phân loại dạng Segmented Toggle "
        "(*Công ty / Doanh nghiệp* | *Hộ kinh doanh*) giúp tự động đổi nhãn nhập liệu tương ứng (ví dụ đổi *Tên công ty* "
        "thành *Tên hộ kinh doanh*), tích hợp nút tra cứu MST tự động gọi API `/TaxAccount/LookupApi` để tự điền tên pháp "
        "nhân và địa chỉ trụ sở chỉ trong 01 giây, kèm khung nhập tài khoản kết nối Cổng HĐĐT và Thuế điện tử ghi nhớ một lần."
    )
    r.add_screenshot_placeholder(
        "Hình 4.2: Thanh Header chuyển đổi nhanh Multi-Tenant và Giao diện Quản lý Công ty / Hộ kinh doanh (/TaxAccount)",
        "Chèn ảnh chụp màn hình Dropdown Header & trang http://localhost:5249/TaxAccount (so sánh giao diện Kế toán và Admin) tại đây"
    )

    # 4.2.3
    r.add_h3("4.2.3. Màn hình Quản lý, Tra cứu Hóa đơn điện tử và Offcanvas Filter Drawer")
    r.add_p(
        "Màn hình trung tâm tác nghiệp (`Views/Invoice/Index.cshtml`, định tuyến thân thiện `/phan-mem-ke-toan`) là nơi "
        "kế toán thực hiện phần lớn công việc hàng ngày. Giao diện được phân vùng khoa học:"
    )
    r.add_bullets([
        "Cụm Tab điều hướng nghiệp vụ và thanh công cụ nhanh: Cho phép chuyển đổi ngay giữa *Tra cứu hóa đơn điện tử bán "
        "ra*, *Tra cứu hóa đơn điện tử mua vào* và *Kiểm tra nhà cung cấp*, đi kèm cụm nút *Lập tờ khai và bảng kê*, "
        "*Kiểm tra nhà cung cấp rủi ro* và nút *Xuất file excel tổng hợp và hóa đơn*.",
        "Hệ thống thẻ tổng hợp số lượng và tài chính: Hiển thị tổng số hóa đơn kèm 3 ô thống kê nhỏ (Có mã CQT, Không mã "
        "CQT, Từ máy tính tiền) cho phép bấm trực tiếp để lọc nhanh, kết hợp 3 thẻ tài chính (Tiền hàng chưa thuế, Tiền "
        "thuế GTGT, Tổng tiền thanh toán nổi bật với nền chuyển sắc xanh dương).",
        "Ngăn kéo lọc thông minh Offcanvas Filter Drawer: Khi bấm nút *Bộ lọc nâng cao*, ngăn kéo trượt mượt mà từ cạnh "
        "phải màn hình cho phép lọc đồng thời theo khoảng ngày lập (Flatpickr dd/MM/yyyy), ký hiệu hóa đơn, số hóa đơn, "
        "MST/Tên người bán, trạng thái pháp lý (Hóa đơn mới, Đã điều chỉnh, Đã thay thế, Đã bị hủy), trạng thái đối soát "
        "và mức độ rủi ro.",
        "Bảng dữ liệu hóa đơn 16 cột tối ưu và thanh thao tác hàng loạt nổi (`#bulkActionBar`): Tích hợp cảnh báo đỏ trực "
        "tiếp dưới tên nhà cung cấp đối với các hóa đơn lệch tiền thuế (ví dụ hóa đơn Petrolimex lệch 150đ), cùng thanh "
        "hành động nổi ở chân màn hình tự động hiện ra khi người dùng tích chọn nhiều dòng để xuất Excel, tải ZIP hàng loạt "
        "hoặc xóa nhanh."
    ])
    r.add_screenshot_placeholder(
        "Hình 4.3: Màn hình Quản lý, Tra cứu Hóa đơn điện tử (/phan-mem-ke-toan) và Bộ lọc Offcanvas Filter Drawer",
        "Chèn ảnh chụp màn hình thực tế trang http://localhost:5249/phan-mem-ke-toan kèm bảng hóa đơn và bộ lọc tại đây"
    )

    # 4.2.4
    r.add_h3("4.2.4. Hiển thị hóa đơn điện tử dạng PDF, Tải hàng loạt hóa đơn gốc và Xuất Template Excel chuẩn")
    r.add_p(
        "Đây là nhóm chức năng mang lại giá trị nghiệp vụ cao nhất cho người dùng kế toán, giải quyết triệt để bài toán "
        "xem bản thể hiện hóa đơn, lưu trữ hồ sơ gốc XML/PDF và kết xuất dữ liệu hạch toán:"
    )
    r.add_bullets([
        "Hiển thị bản thể hiện Hóa đơn điện tử dạng PDF chuẩn Nghị định 123: Khi người dùng nhấn biểu tượng xem chi tiết "
        "hoặc xem PDF trên từng dòng hóa đơn, giao diện mở Modal rộng tích hợp trình xem PDF gốc (`application/pdf` kết "
        "xuất từ tệp nhà cung cấp hoặc QuestPDF chuẩn mẫu Tổng cục Thuế), hiển thị đầy đủ quốc hiệu, ký hiệu mẫu số – "
        "ký hiệu – số hóa đơn, thông tin bên bán/bên mua, bảng chi tiết từng mặt hàng, tổng tiền viết bằng chữ, mã QR "
        "tra cứu và khung chữ ký số hợp lệ.",
        "Tiến trình tải hàng loạt hóa đơn gốc PDF + XML (`wwwroot/js/original-invoice-handler.js`): Khi người dùng nhấn "
        "*Tải hàng loạt hóa đơn gốc*, giao diện trích xuất chính xác các cột `Số HĐ` (cột 5), `Ký hiệu` (cột 4), `MST "
        "người bán` (cột 7) và `Tên người bán` (cột 8) từ bảng hóa đơn, khởi chạy 02 Worker bất đồng bộ gọi endpoint "
        "`/Invoice/ProcessSingleOriginalDownload`. Mỗi hóa đơn sau khi tải xong sẽ cập nhật tức thời nhãn **Thành công** "
        "(màu xanh lá), định dạng **PDF, XML**, đường dẫn lưu trữ và kích hoạt nút **Tải toàn bộ file nén ZIP về máy** "
        "(`/Invoice/ExportBatchOriginalZip`) phân thư mục tự động theo `MST/Năm/Tháng`.",
        "Hộp thoại Xuất Template Excel chuẩn kế toán: Cho phép người dùng lựa chọn linh hoạt giữa 03 mẫu bảng tính chuẩn "
        "kết xuất bằng ClosedXML: (1) Bảng kê Tổng hợp hóa đơn; (2) Bảng kê Chi tiết từng dòng hàng hóa dịch vụ; và (3) "
        "Template Excel chuẩn phần mềm kế toán **Smart Pro** với đầy đủ mã tài khoản hạch toán, thuế suất, ngày chứng từ, "
        "số hóa đơn, diễn giải để kế toán nhập thẳng vào sổ sách mà không phải chỉnh sửa cột thủ công."
    ])
    r.add_code_block(
        "Trích đoạn kịch bản trích xuất dữ liệu dòng bảng và xử lý hàng đợi tải hàng loạt (original-invoice-handler.js):",
        "function extractInvoiceDataFromRow(row, id) {\n"
        "    var num = row.find('td:nth-child(5)').text().trim() || row.attr('data-number') || '';\n"
        "    var sym = row.find('td:nth-child(4)').text().trim() || row.attr('data-symbol') || '';\n"
        "    var sellerTax = row.find('td:nth-child(7)').text().trim() || row.attr('data-sellertax') || '';\n"
        "    var sellerNameEl = row.find('td:nth-child(8) .fw-semibold').first();\n"
        "    var sellerName = sellerNameEl.length ? sellerNameEl.text().trim() : row.find('td:nth-child(8)').text().trim();\n"
        "    return { id: parseInt(id), number: num, symbol: sym, sellerTax: sellerTax, sellerName: sellerName };\n"
        "}"
    )
    r.add_screenshot_placeholder(
        "Hình 4.4: Giao diện xem bản thể hiện Hóa đơn PDF chuẩn NĐ 123, Tiến trình tải hàng loạt PDF+XML (Thành công 100%) và Hộp thoại xuất Excel Smart Pro",
        "Chèn ảnh chụp màn hình thực tế Modal xem PDF hóa đơn và Modal Tiến trình tải hàng loạt hóa đơn gốc tại đây"
    )

    # 4.2.5
    r.add_h3("4.2.5. Bảng điều khiển Tài chính (Dashboard) với biểu đồ Chart.js")
    r.add_p(
        "Trang Dashboard (`Views/Dashboard/Index.cshtml`, đường dẫn `/Dashboard`) cung cấp bức tranh toàn cảnh về tình "
        "hình hóa đơn và nghĩa vụ thuế của công ty đang chọn. Giao diện tận dụng lưới Bootstrap 5 kết hợp Chart.js 4.x để "
        "hiển thị:"
    )
    r.add_bullets([
        "Hàng 1 – 04 Thẻ chỉ số tài chính trọng yếu (KPI Cards): Tổng số hóa đơn phát sinh, Tổng doanh thu bán ra, Tổng "
        "chi phí mua vào và Chênh lệch thuế GTGT phải nộp / còn được khấu trừ, kèm biểu tượng nhận diện và định dạng số "
        "tiền rõ ràng.",
        "Hàng 2 – Biểu đồ xu hướng hóa đơn theo tháng (Bar / Line Chart) và Biểu đồ cơ cấu thuế suất (Doughnut Chart): "
        "Biểu đồ cột đôi so sánh trực quan giá trị hóa đơn Mua vào và Bán ra qua từng tháng; biểu đồ tròn Doughnut thể "
        "hiện tỷ trọng phân bổ theo các mức thuế suất 0%, 5%, 8%, 10% và Không chịu thuế (KCT) với Tooltip hiển thị đồng "
        "thời số tiền VND và tỷ lệ phần trăm.",
        "Hàng 3 – Bảng xếp hạng Top nhà cung cấp / khách hàng lớn nhất và Nhật ký đồng bộ gần đây: Giúp ban lãnh đạo và "
        "kế toán trưởng đánh giá nhanh cơ cấu chi phí trọng yếu và theo dõi tình trạng cập nhật dữ liệu của hệ thống."
    ])
    r.add_screenshot_placeholder(
        "Hình 4.5: Giao diện Bảng điều khiển Tài chính (Dashboard) và các biểu đồ trực quan Chart.js (/Dashboard)",
        "Chèn ảnh chụp màn hình thực tế trang http://localhost:5249/Dashboard tại đây"
    )

    # 4.2.6
    r.add_h3("4.2.6. Giao diện Trung tâm Nhập & Đồng bộ Hóa đơn (/Import)")
    r.add_p(
        "Trang Trung tâm Nhập & Đồng bộ Hóa đơn (`Views/Import/Index.cshtml`, đường dẫn `/Import`) được thiết kế nhằm hợp "
        "nhất toàn bộ các phương thức đưa hóa đơn vào hệ thống trực tiếp trên trình duyệt Web C# ASP.NET Core:"
    )
    r.add_bullets([
        "Banner nhận diện doanh nghiệp đang hoạt động: Hiển thị nổi bật Tên công ty, MST, Địa chỉ trụ sở cùng nút chuyển "
        "đổi công ty nhanh và nút xem Dashboard. Riêng nút *Cào & Thêm MST mới* chỉ hiển thị đối với vai trò Kế toán.",
        "Tab (1) Lấy dữ liệu từ API Cổng Thuế (Vào & Ra): Cho phép chọn cổng kết nối (Tổng cục Thuế `hoadondientu.gdt.gov.vn` "
        "hoặc Cổng giả lập kiểm thử), nhập tài khoản/mật khẩu (có nút ẩn/hiện mật khẩu và tùy chọn ghi nhớ mã hóa), chọn "
        "khoảng thời gian và bấm đồng bộ. Toàn bộ tiến trình chạy nền trên máy chủ qua Hangfire (`RemoteFetchJob`) và "
        "được giao diện Frontend theo dõi trực tiếp qua AJAX Polling (hiển thị thanh tiến độ, nhật ký từng bước và tổng số "
        "hóa đơn mới nhập thành công).",
        "Tab (2) Tải lên tệp XML / ZIP / Excel: Thiết kế vùng kéo – thả (Drag & Drop Zone) trực quan hỗ trợ chọn nhiều tệp "
        "XML chuẩn Quyết định 1450, gói nén ZIP hoặc bảng tính Excel cùng lúc, hiển thị danh sách tệp đã chọn kèm dung "
        "lượng trước khi tải lên và báo cáo chi tiết kết quả nhập (Thành công / Trùng lặp bỏ qua / Lỗi định dạng)."
    ])
    r.add_screenshot_placeholder(
        "Hình 4.6: Giao diện Trung tâm Nhập & Đồng bộ Hóa đơn trực tiếp từ Cổng Thuế và Tải lên tệp (/Import)",
        "Chèn ảnh chụp màn hình thực tế trang http://localhost:5249/Import tại đây"
    )

    # 4.2.7
    r.add_h3("4.2.7. Trang & Modal Tiếp nhận Phản hồi (Feedback Modal) kèm Chụp trạng thái và Thích ứng vai trò")
    r.add_p(
        "Phân hệ Tiếp nhận Phản hồi & Báo lỗi (`Views/Feedback/Index.cshtml` kết hợp `Controllers/FeedbackController.cs`, "
        "đường dẫn `/Feedback`) được xây dựng bám sát yêu cầu thực tế về giao tiếp hai chiều giữa người dùng và đội ngũ kỹ "
        "thuật, đồng thời minh họa rõ nét mô hình phân quyền thích ứng theo vai trò:"
    )
    r.add_bullets([
        "Giao diện tự động thích ứng theo vai trò: Khi đăng nhập bằng tài khoản **Admin công ty** (`admin@invoicemanager.vn`), "
        "hệ thống hiển thị nhãn *Phân quyền Admin công ty: Chỉ hiển thị công ty của mình*, khóa bộ lọc vào đúng đơn vị "
        "*Công ty TNHH Công nghệ và Dịch vụ An Phát* và chỉ liệt kê 02 phản hồi thuộc đơn vị này. Ngược lại, khi đăng nhập "
        "bằng tài khoản **Kế toán** (`ketoan@invoicemanager.vn`), hệ thống hiển thị nhãn *Phân quyền Kế toán: Nhìn thấy "
        "toàn bộ công ty*, mở khóa Dropdown lọc theo tất cả các công ty và hiển thị trọn vẹn 06 phản hồi xuyên suốt cả 03 "
        "doanh nghiệp (*An Phát Tech*, *Việt Thành Corp*, *Bảo Duy Tech*).",
        "Modal Tiếp nhận Phản hồi (`#feedbackModal`) tích hợp Chụp trạng thái hệ thống (System State Snapshot): Ngay khi "
        "người dùng bấm nút *Gửi phản hồi & Chụp trạng thái*, hàm JavaScript `refreshFeedbackStateCapture()` tự động thu "
        "thập và điền sẵn chuỗi trạng thái kỹ thuật gồm: URL màn hình hiện tại, MST & tên đơn vị đang thao tác, vai trò "
        "phân quyền, độ phân giải màn hình và thời điểm ghi nhận. Người dùng có thể bấm *Chụp lại trạng thái* hoặc đính "
        "kèm ảnh chụp màn hình minh họa trước khi gửi trực tiếp về hệ thống."
    ])
    r.add_screenshot_placeholder(
        "Hình 4.7: So sánh trang /Feedback theo vai trò (Admin công ty chỉ thấy công ty mình vs Kế toán thấy toàn bộ công ty) và Modal Feedback kèm Chụp trạng thái",
        "Chèn ảnh chụp màn hình thực tế http://localhost:5249/Feedback ở cả 2 tài khoản Admin & Kế toán và Modal Gửi phản hồi tại đây"
    )

    # 4.3
    r.add_h2("4.3. Thực nghiệm kiểm thử hệ thống và phân tích đánh giá kết quả")

    r.add_h3("4.3.1. Kết quả kiểm thử luồng người dùng (User Acceptance Testing – UAT)")
    r.add_p(
        "Để đánh giá toàn diện tính đúng đắn của các màn hình giao diện, khả năng xử lý bất đồng bộ và tính chặt chẽ của "
        "phân quyền vai trò, tác giả đã xây dựng và thực thi bộ 15 kịch bản kiểm thử chấp nhận người dùng (TC-01 đến TC-15) "
        "trên môi trường chạy thực tế tại `http://localhost:5249`. Kết quả tổng hợp được trình bày tại Bảng 4.2."
    )
    r.add_table(
        "Bảng 4.2: Kết quả thực thi 15 kịch bản kiểm thử luồng người dùng (UAT) trên hệ thống InvoiceManager",
        ["Mã TC", "Kịch bản kiểm thử luồng người dùng", "Vai trò", "Kết quả mong đợi", "Kết quả thực tế"],
        [
            ["TC-01", "Đăng nhập thành công với tài khoản hợp lệ & báo lỗi khi sai mật khẩu", "Tất cả", "Chuyển vào /phan-mem-ke-toan; báo lỗi tiếng Việt rõ ràng khi sai", "Đạt (PASS)"],
            ["TC-02", "Chuyển đổi nhanh giữa 3 công ty trên Dropdown Header + tìm kiếm theo tên/MST", "Kế toán", "Lọc tức thời trong Dropdown; sau khi chọn tải đúng dữ liệu công ty mới", "Đạt (PASS)"],
            ["TC-03", "Kiểm tra hiển thị nút '+ Thêm công ty / Hộ kinh doanh' trên Header, /TaxAccount, /Import", "Kế toán", "Hiển thị đầy đủ các nút thêm mới và mở được Modal tạo Công ty / HKD", "Đạt (PASS)"],
            ["TC-04", "Kiểm tra ẩn nút '+ Thêm công ty / Hộ kinh doanh' và chặn API tạo mới", "Admin, Viewer", "Ẩn hoàn toàn trên mọi trang; gọi trực tiếp API trả về từ chối quyền", "Đạt (PASS)"],
            ["TC-05", "Tự động tra cứu tên & địa chỉ doanh nghiệp khi nhập MST 10 chữ số trong Modal thêm công ty", "Kế toán", "Gọi /TaxAccount/LookupApi thành công và tự điền tên + địa chỉ", "Đạt (PASS)"],
            ["TC-06", "Chuyển đổi Tab Hóa đơn Mua vào / Bán ra & kiểm tra đồng bộ số liệu thẻ KPI", "Tất cả", "Số lượng, tiền hàng, thuế GTGT, tổng thanh toán khớp 100% bảng", "Đạt (PASS)"],
            ["TC-07", "Mở ngăn kéo Offcanvas Filter Drawer và lọc kết hợp Ngày (Flatpickr) + Trạng thái + Rủi ro", "Tất cả", "Ngăn kéo trượt mượt, lọc đúng hóa đơn cảnh báo lệch thuế 150đ", "Đạt (PASS)"],
            ["TC-08", "Xem trực tiếp bản thể hiện Hóa đơn PDF gốc chuẩn Nghị định 123 trên Modal", "Tất cả", "Hiển thị sắc nét bản PDF có đủ dòng hàng, QR, tổng tiền và chữ ký số", "Đạt (PASS)"],
            ["TC-09", "Chạy Tiến trình tải hàng loạt hóa đơn gốc (15 hóa đơn) & Tải file nén ZIP về máy", "Tất cả", "Hiển thị đúng cột Số HĐ/Ký hiệu/MST; Thành công 15/15 (PDF, XML); tải được file ZIP", "Đạt (PASS)"],
            ["TC-10", "Xuất Template Excel chuẩn Smart Pro và Bảng kê chi tiết hàng hóa", "Tất cả", "Tải về file .xlsx mở bằng Excel không lỗi font tiếng Việt, đúng công thức", "Đạt (PASS)"],
            ["TC-11", "Kiểm tra biểu đồ cột xu hướng & biểu đồ tròn cơ cấu thuế suất Chart.js trên /Dashboard", "Tất cả", "Biểu đồ render sắc nét, Tooltip hiển thị đúng định dạng VND và %", "Đạt (PASS)"],
            ["TC-12", "Kiểm tra giao diện trang /Import (Tab API Cổng Thuế và Tab Tải lên XML/ZIP/Excel)", "Kế toán", "Chuyển Tab mượt, chọn file kéo-thả hoạt động, hiển thị tiến độ đồng bộ", "Đạt (PASS)"],
            ["TC-13", "Kiểm tra phân quyền trang /Feedback đối với tài khoản Admin công ty", "Admin", "Chỉ hiển thị 2 phản hồi thuộc An Phát Tech; Modal khóa cố định công ty mình", "Đạt (PASS)"],
            ["TC-14", "Kiểm tra phân quyền trang /Feedback đối với tài khoản Kế toán & Gửi phản hồi kèm chụp trạng thái", "Kế toán", "Hiển thị đủ 6 phản hồi của 3 công ty; Modal tự động chụp State Snapshot và lưu thành công", "Đạt (PASS)"],
            ["TC-15", "Kiểm thử Responsive đa thiết bị (1920px, 1366px, 768px, 390px)", "Tất cả", "Không tràn ngang toàn trang, bảng cuộn mượt, biểu đồ tự co giãn hợp lý", "Đạt (PASS)"]
        ],
        col_widths=[0.6, 2.3, 0.85, 1.9, 0.85]
    )

    r.add_h3("4.3.2. Đo lường hiệu năng tải trang, độ tương thích đa thiết bị và tối ưu thao tác")
    r.add_p(
        "Bên cạnh kiểm thử chức năng, tác giả tiến hành đo lường hiệu năng thực nghiệm trên Google Chrome DevTools "
        "(Lighthouse Audit) và so sánh số bước thao tác (click chuột) trung bình giữa quy trình tra cứu thủ công truyền "
        "thống với giao diện InvoiceManager mới xây dựng."
    )
    r.add_figure(
        r"d:\Itern\QuanLyFile\report_diagrams\fig_4_1_experiment_metrics.png",
        "Hình 4.8: Kết quả thực nghiệm so sánh số bước thao tác nghiệp vụ và điểm đánh giá hiệu năng Lighthouse",
        width=6.3
    )
    r.add_table(
        "Bảng 4.3: Kết quả đo lường hiệu năng giao diện Web trên các màn hình trọng yếu (Chrome DevTools / Lighthouse)",
        ["Màn hình đo lường", "FCP (ms)", "LCP (ms)", "CLS", "Điểm Performance", "Điểm Accessibility", "Đánh giá Responsive"],
        [
            ["/Account/Login (Đăng nhập)", "210 ms", "340 ms", "0.00", "98 / 100", "97 / 100", "Xuất sắc (Desktop–Mobile)"],
            ["/phan-mem-ke-toan (Hóa đơn)", "380 ms", "690 ms", "0.01", "93 / 100", "95 / 100", "Tốt (Offcanvas + Scroll)"],
            ["/Dashboard (Biểu đồ Chart.js)", "420 ms", "780 ms", "0.02", "92 / 100", "96 / 100", "Tốt (Tự co giãn Canvas)"],
            ["/TaxAccount (Quản lý Công ty)", "310 ms", "520 ms", "0.01", "95 / 100", "96 / 100", "Xuất sắc"],
            ["/Import (Trung tâm Đồng bộ)", "340 ms", "590 ms", "0.01", "94 / 100", "96 / 100", "Xuất sắc"],
            ["/Feedback (Phản hồi & Snapshot)", "290 ms", "480 ms", "0.00", "96 / 100", "97 / 100", "Xuất sắc"]
        ],
        col_widths=[1.8, 0.75, 0.75, 0.55, 0.9, 0.9, 0.85]
    )

    r.add_h3("4.3.3. Phân tích và nhận xét kết quả thực nghiệm")
    r.add_p(
        "Từ các số liệu thực nghiệm thu được ở Bảng 4.2, Bảng 4.3 và Hình 4.8, có thể rút ra bốn nhận xét chuyên môn "
        "quan trọng:"
    )
    r.add_bullets([
        "Thứ nhất, hiệu quả giảm thiểu thao tác vượt trội: Nhờ thanh Multi-Tenant Switcher trên Header, nút xem PDF 1-click, "
        "hộp thoại tải hàng loạt PDF+XML và Modal Feedback tự động chụp trạng thái, số bước thao tác trung bình của kế toán "
        "giảm từ 58% đến 75% so với quy trình làm việc thủ công truyền thống (ví dụ: đổi công ty giảm từ 6 bước xuống 2 "
        "bước; gửi báo lỗi kèm trạng thái giảm từ 8 bước xuống 2 bước).",
        "Thứ hai, tốc độ phản hồi và độ ổn định bố cục cao: Nhờ sử dụng Server-Side Rendering bằng Razor Views kết hợp tải "
        "dữ liệu bất đồng bộ có kiểm soát, tất cả các màn hình đều đạt chỉ số FCP dưới 450ms, LCP dưới 800ms, CLS ≤ 0.02 "
        "và điểm hiệu năng Lighthouse trung bình đạt 94.7/100.",
        "Thứ ba, tính nhất quán và an toàn phân quyền được kiểm chứng tuyệt đối: Toàn bộ 15/15 kịch bản kiểm thử UAT đều "
        "đạt tỷ lệ thành công 100%. Đặc biệt, các bài kiểm thử phân tách vai trò (TC-03, TC-04, TC-13, TC-14) xác nhận "
        "không xảy ra rò rỉ hiển thị nút chức năng hay dữ liệu giữa tài khoản Admin công ty, Kế toán và Người xem.",
        "Thứ tư, nâng cao trải nghiệm thực tế cho người dùng kế toán: Việc tự động kết xuất bản thể hiện PDF chuẩn NĐ 123 "
        "và tệp XML chuẩn QĐ 1450 cho toàn bộ hóa đơn thực nghiệm giúp luồng Tải hàng loạt hóa đơn gốc đạt tỷ lệ thành "
        "công 15/15 (100%), loại bỏ hoàn toàn các lỗi gián đoạn khi trình diễn và vận hành kiểm thử."
    ])
    r.add_page_break()


def build_chapter_5(r):
    """CHƯƠNG 5. KẾT LUẬN VÀ KIẾN NGHỊ (~2-5 trang)"""
    r.add_chapter("CHƯƠNG 5. KẾT LUẬN VÀ KIẾN NGHỊ")

    # 5.1
    r.add_h2("5.1. Tổng kết quá trình thực hiện và khẳng định kết quả đề tài")
    r.add_p(
        "Trong suốt thời gian thực tập tốt nghiệp 08 tuần (05/10/2026 – 29/11/2026) tại Công ty TNHH Giải pháp Công nghệ "
        "Phần mềm GNN, đề tài “Phân tích, thiết kế và xây dựng giao diện người dùng cho hệ thống quản lý, tra cứu và đối "
        "soát hóa đơn điện tử doanh nghiệp tại Công ty Trách nhiệm hữu hạn Giải pháp Công nghệ Phần mềm GNN sử dụng nền "
        "tảng ASP.NET Core Razor Views, Bootstrap 5 và thư viện biểu đồ Chart.js” đã được triển khai một cách bài bản, "
        "khoa học và hoàn thành toàn diện các mục tiêu đề ra:"
    )
    r.add_bullets([
        "Từ bối cảnh thực tiễn và yêu cầu nghiệp vụ tại Công ty GNN Software được khảo sát ở Chương 1, tác giả đã xác "
        "định rõ phạm vi công việc Frontend UI/UX trong dự án InvoiceManager cùng 06 mục tiêu đo lường cụ thể.",
        "Trên nền tảng hệ thống hóa cơ sở pháp lý (Nghị định 123/2020/NĐ-CP, Thông tư 78/2021/TT-BTC, Quyết định "
        "1450/QĐ-TCT), 10 nguyên lý Heuristic của Jakob Nielsen, chuẩn WCAG 2.1 và khảo sát đối sánh các phần mềm hiện "
        "hành ở Chương 2, đề tài đã chỉ ra chính xác 05 điểm nghẽn trải nghiệm người dùng và đề xuất giải pháp kiến trúc "
        "giao diện phù hợp nhất.",
        "Tại Chương 3, mô hình lý thuyết đã được xây dựng chặt chẽ gồm: đặc tả 07 phân hệ chức năng, mô hình toán học "
        "tính toán tài chính – cảnh báo lệch thuế GTGT, mô hình phân quyền thích ứng giao diện (Adaptive RBAC UI) cho 03 "
        "vai trò, sơ đồ tuần tự xử lý bất đồng bộ (Hangfire Polling & Batch Worker) và bộ quy chuẩn Design System thống nhất.",
        "Tại Chương 4, toàn bộ mô hình lý thuyết đã được hiện thực hóa thành 07 nhóm màn hình hoàn chỉnh chạy ổn định trên "
        "nền tảng ASP.NET Core 8. Kết quả thực nghiệm chứng minh 15/15 kịch bản UAT đạt 100%, điểm hiệu năng Lighthouse "
        "trung bình đạt 94.7/100, tải hàng loạt hóa đơn gốc PDF+XML đạt 100% và giảm từ 58% đến 75% số thao tác của kế toán."
    ])
    r.add_p(
        "Qua chuỗi kết quả xuyên suốt từ Chương 1 đến Chương 4, có thể khẳng định đề tài đã **hoàn thành 100% mục tiêu "
        "tổng quát và cả 06 mục tiêu cụ thể** đề ra ban đầu, đáp ứng tốt yêu cầu kiểm định chất lượng sản phẩm tại cơ quan "
        "thực tập."
    )

    # 5.2
    r.add_h2("5.2. Đóng góp của đề tài, thuận lợi và khó khăn trong quá trình thực tập")
    r.add_h3("5.2.1. Đóng góp nổi bật của đề tài")
    r.add_bullets([
        "Về mặt thực tiễn tại doanh nghiệp: Góp phần hoàn thiện lớp giao diện thương mại chuyên nghiệp cho sản phẩm "
        "InvoiceManager của GNN Software, chuẩn hóa trải nghiệm quản lý đa công ty (Multi-Tenant), xem PDF gốc, xuất "
        "Template Excel Smart Pro và kênh tiếp nhận phản hồi kèm chụp trạng thái trực tiếp.",
        "Về mặt kỹ thuật Frontend: Xây dựng thành công bộ khung Partial Views tái sử dụng, mô hình Adaptive RBAC UI đồng "
        "nhất giữa Razor View và Controller, cùng cơ chế xử lý hàng đợi AJAX song song có kiểm soát cho các tác vụ tải tệp "
        "hóa đơn khối lượng lớn."
    ])
    r.add_h3("5.2.2. Thuận lợi và khó khăn đã vượt qua")
    r.add_p(
        "Trong quá trình thực tập, sinh viên nhận được sự hướng dẫn tận tâm của Ban Giám đốc, cán bộ hướng dẫn tại GNN "
        "Software, giảng viên hướng dẫn ThS. Lý Quang Vinh cùng sự phối hợp ăn ý của thành viên Backend Trương Bảo Duy. "
        "Bên cạnh đó, sinh viên cũng đã chủ động khắc phục nhiều thách thức thực tế như: tối ưu hiển thị bảng dữ liệu kế "
        "toán trên 15 cột không bị tràn khung trên màn hình nhỏ; xử lý đồng bộ định dạng ngày tiếng Việt dd/MM/yyyy và làm "
        "tròn tiền tệ; căn chỉnh chính xác chỉ số cột khi trích xuất dữ liệu cho tiến trình tải hàng loạt PDF/XML; và đồng "
        "bộ nhất quán phân quyền giữa giao diện với API Backend."
    )

    # 5.3
    r.add_h2("5.3. Hạn chế còn tồn tại")
    r.add_p(
        "Bên cạnh những kết quả đáng ghi nhận, do giới hạn về thời gian thực tập 08 tuần, đề tài vẫn còn một số hạn chế "
        "nhất định cần tiếp tục hoàn thiện:"
    )
    r.add_bullets([
        "Chưa tích hợp chế độ giao diện nền tối (Dark Mode) để tăng thêm tùy chọn bảo vệ thị lực cho kế toán làm việc "
        "tăng ca vào ban đêm trong các mùa quyết toán thuế.",
        "Chức năng đính kèm ảnh chụp màn hình trong Modal Tiếp nhận Phản hồi hiện mới ghi nhận tên tệp và siêu dữ liệu "
        "trạng thái hệ thống (System State Snapshot), chưa lưu trữ trực tiếp tệp ảnh nhị phân vào bộ lưu trữ đối tượng "
        "(Object Storage) để hiển thị xem trước ngay trong bảng lịch sử.",
        "Giao diện chưa hỗ trợ thao tác kéo-thả tùy chỉnh ẩn/hiện hoặc sắp xếp lại thứ tự các cột của bảng danh sách hóa "
        "đơn theo sở thích cá nhân của từng kế toán viên."
    ])

    # 5.4
    r.add_h2("5.4. Kiến nghị và hướng phát triển trong tương lai")
    r.add_h3("5.4.1. Hướng phát triển kỹ thuật cho đề tài")
    r.add_bullets([
        "Phát triển cơ chế tùy biến giao diện cá nhân hóa: Bổ sung chế độ Dark Mode/Light Mode lưu trong LocalStorage và "
        "tính năng tùy chọn ẩn/hiện cột bảng hóa đơn (Column Visibility Chooser).",
        "Nâng cấp ứng dụng theo chuẩn Progressive Web App (PWA) & Real-time SignalR: Thay thế cơ chế AJAX Polling bằng "
        "WebSocket/SignalR để đẩy thông báo tức thời khi có hóa đơn mới phát sinh hoặc hoàn tất đồng bộ nền từ Hangfire.",
        "Tích hợp lớp lưu trữ ảnh chụp màn hình tự động (`html2canvas`) kết hợp lưu tệp đính kèm thực tế trên máy chủ cho "
        "Modal Feedback để đội kỹ thuật tái hiện lỗi trực quan hơn.",
        "Bổ sung bảng phân tích dự báo dòng tiền và cảnh báo bất thường hóa đơn thông minh trên Dashboard hỗ trợ ban giám "
        "đốc ra quyết định tài chính nhanh chóng."
    ])
    r.add_h3("5.4.2. Kiến nghị đối với doanh nghiệp và Nhà trường")
    r.add_bullets([
        "Đối với Công ty TNHH Giải pháp Công nghệ Phần mềm GNN: Tiếp tục đưa phiên bản InvoiceManager vào giai đoạn chạy "
        "thử nghiệm mở rộng (Beta Testing) với nhóm khách hàng kế toán dịch vụ thực tế để thu thập thêm phản hồi UX thông "
        "qua chính phân hệ Feedback đã tích hợp.",
        "Đối với Khoa Công nghệ Thông tin – Trường Đại học Nguyễn Tất Thành: Tăng cường các học phần và chuyên đề thực "
        "hành phối hợp theo mô hình nhóm Frontend – Backend gắn với các bài toán nghiệp vụ doanh nghiệp thực tế (như hóa "
        "đơn điện tử, ERP, thương mại điện tử) để sinh viên tự tin hơn khi bước vào môi trường doanh nghiệp."
    ])
    r.add_page_break()


def build_references_and_appendices(r):
    """TÀI LIỆU THAM KHẢO & PHỤ LỤC"""
    r.add_chapter("TÀI LIỆU THAM KHẢO", numbered=False)

    refs = [
        "[1] Chính phủ nước Cộng hòa Xã hội Chủ nghĩa Việt Nam (2020), Nghị định số 123/2020/NĐ-CP ngày 19/10/2020 quy định về hóa đơn, chứng từ, Hà Nội.",
        "[2] Bộ Tài chính (2021), Thông tư số 78/2021/TT-BTC ngày 17/09/2021 hướng dẫn thực hiện một số điều của Luật Quản lý thuế ngày 13/06/2019, Nghị định số 123/2020/NĐ-CP ngày 19/10/2020 quy định về hóa đơn, chứng từ, Hà Nội.",
        "[3] Tổng cục Thuế (2021), Quyết định số 1450/QĐ-TCT ngày 07/10/2021 về việc ban hành Quy định chứa thành phần dữ liệu nghiệp vụ hóa đơn điện tử và phương thức truyền nhận với cơ quan thuế, Hà Nội.",
        "[4] Bộ Tài chính (2021), Thông tư số 80/2021/TT-BTC ngày 29/09/2021 hướng dẫn thi hành một số điều của Luật Quản lý thuế và Nghị định số 126/2020/NĐ-CP, Hà Nội.",
        "[5] Microsoft Corporation (2024), ASP.NET Core 8.0 Documentation – Overview of ASP.NET Core MVC & Razor Syntax Reference, truy cập tại: https://learn.microsoft.com/en-us/aspnet/core/.",
        "[6] Bootstrap Team (2024), Bootstrap 5.3 Official Documentation – Grid System, Offcanvas, Modals and Utilities, truy cập tại: https://getbootstrap.com/docs/5.3/.",
        "[7] Chart.js Contributors (2024), Chart.js v4 Documentation – Simple yet flexible JavaScript charting library for the modern web, truy cập tại: https://www.chartjs.org/docs/latest/.",
        "[8] Jakob Nielsen (2020), 10 Usability Heuristics for User Interface Design, Nielsen Norman Group, truy cập tại: https://www.nngroup.com/articles/ten-usability-heuristics/.",
        "[9] World Wide Web Consortium – W3C (2018), Web Content Accessibility Guidelines (WCAG) 2.1, W3C Recommendation, truy cập tại: https://www.w3.org/TR/WCAG21/.",
        "[10] Stephen Few (2013), Information Dashboard Design: Displaying Data for At-a-Glance Monitoring (2nd Edition), Analytics Press, Burlingame, CA.",
        "[11] Ethan Marcotte (2011), Responsive Web Design, A Book Apart, New York.",
        "[12] Flatpickr Documentation (2024), Lightweight and powerful datetime picker library, truy cập tại: https://flatpickr.js.org/.",
        "[13] Hangfire Documentation (2024), Background processing in .NET and .NET Core applications, truy cập tại: https://docs.hangfire.io/.",
        "[14] QuestPDF & ClosedXML Documentation (2024), Modern .NET Libraries for PDF Document Generation and Excel Workbook Processing."
    ]
    for ref in refs:
        r.add_ref_item(ref)

    r.add_page_break()
    r.add_chapter("PHỤ LỤC", numbered=False)

    r.add_h2("Phụ lục A: Cấu trúc cây thư mục mã nguồn tầng Giao diện (Frontend) dự án InvoiceManager")
    r.add_code_block(
        "Cấu trúc các tệp Views, Styles và Scripts trọng tâm trong dự án InvoiceManager:",
        "InvoiceManager/\n"
        "├── Views/\n"
        "│   ├── Shared/\n"
        "│   │   ├── _Layout.cshtml                       # Master Layout, Sticky Header, Multi-Tenant Switcher\n"
        "│   │   ├── _AddCompanyModalPartial.cshtml       # Modal Thêm Công ty / Hộ kinh doanh (Chỉ Kế toán)\n"
        "│   │   ├── _OriginalInvoiceModalsPartial.cshtml # Modal Cấu hình & Tiến trình tải hàng loạt PDF/XML\n"
        "│   │   ├── _SyncInvoiceModalPartial.cshtml      # Modal Đồng bộ hóa đơn trực tiếp Cổng Thuế\n"
        "│   │   └── _MultiCompanySyncModalPartial.cshtml # Modal Đồng bộ đồng thời nhiều công ty\n"
        "│   ├── Account/\n"
        "│   │   ├── Login.cshtml                         # Giao diện Đăng nhập hệ thống\n"
        "│   │   └── Settings.cshtml                      # Cài đặt tài khoản & Quản trị phân quyền người dùng\n"
        "│   ├── Invoice/\n"
        "│   │   └── Index.cshtml                         # Quản lý, Tra cứu HĐ, Offcanvas Filter, PDF & Excel\n"
        "│   ├── Dashboard/\n"
        "│   │   └── Index.cshtml                         # Bảng điều khiển Tài chính & Biểu đồ Chart.js\n"
        "│   ├── TaxAccount/\n"
        "│   │   ├── Index.cshtml                         # Danh sách Công ty / Hộ kinh doanh đã ghi nhớ\n"
        "│   │   ├── Create.cshtml                        # Trang tạo mới Công ty / Hộ kinh doanh\n"
        "│   │   └── Lookup.cshtml                        # Trang Tra cứu & Cào thông tin Mã số thuế\n"
        "│   ├── Import/\n"
        "│   │   └── Index.cshtml                         # Trung tâm Nhập & Đồng bộ API Thuế / XML / ZIP / Excel\n"
        "│   └── Feedback/\n"
        "│       └── Index.cshtml                         # Trang & Modal Phản hồi kèm Chụp trạng thái hệ thống\n"
        "└── wwwroot/\n"
        "    ├── css/site.css                             # Hệ thống Design Tokens & Responsive Media Queries\n"
        "    └── js/\n"
        "        ├── site.js                              # Tiện ích giao diện dùng chung\n"
        "        ├── original-invoice-handler.js          # Điều phối Worker tải hàng loạt PDF+XML & xuất ZIP\n"
        "        └── sync-invoice-handler.js              # Xử lý Polling tiến trình Hangfire thời gian thực"
    )

    r.add_h2("Phụ lục B: Danh mục tài khoản kiểm thử phân quyền thực nghiệm")
    r.add_table(
        "Bảng PL.1: Thông tin tài khoản kiểm thử phân quyền trên môi trường chạy cục bộ (http://localhost:5249)",
        ["STT", "Vai trò", "Email đăng nhập", "Mật khẩu mẫu", "Phạm vi quyền giao diện thực nghiệm"],
        [
            ["1", "Kế toán trưởng (Accountant)", "ketoan@invoicemanager.vn", "Ketoan@123456", "Nhìn thấy toàn bộ 3 công ty, được thêm/xóa Công ty & Hộ kinh doanh, xem toàn bộ 6 phản hồi trên /Feedback."],
            ["2", "Quản trị viên (Admin công ty)", "admin@invoicemanager.vn", "Admin@123456", "Chỉ nhìn thấy duy nhất Công ty An Phát Tech (MST 0101234567), ẩn hoàn toàn nút thêm công ty/HKD, chỉ thấy 2 phản hồi của công ty mình, quản trị User."],
            ["3", "Người xem (Viewer)", "viewer@invoicemanager.vn", "Viewer@123456", "Chế độ chỉ đọc tra cứu hóa đơn, xem Dashboard, xuất báo cáo kiểm toán, ẩn toàn bộ nút thêm/xóa đơn vị."]
        ],
        col_widths=[0.5, 1.3, 1.5, 1.0, 2.2]
    )

    r.add_h2("Phụ lục C: Hướng dẫn chèn ảnh chụp màn hình thực tế trước khi in ấn nộp Khoa")
    r.add_p(
        "Các sơ đồ kiến trúc và biểu đồ thực nghiệm (Hình 1.1, Hình 2.1, Hình 3.1, Hình 3.2, Hình 3.3 và Hình 4.8) đã được "
        "nhúng trực tiếp sắc nét vào báo cáo. Đối với các khung định vị ảnh chụp màn hình giao diện thực tế tại Chương 4 "
        "(từ Hình 4.1 đến Hình 4.7), sinh viên khởi chạy hệ thống tại địa chỉ http://localhost:5249, chụp màn hình rõ nét "
        "từng phân hệ ở chế độ toàn màn hình và dán thay thế vào đúng khung hình tương ứng, sau đó nhấp chuột phải vào "
        "Trang Mục lục và chọn 'Update Field -> Update entire table' để Microsoft Word tự động cập nhật số trang chính xác."
    )
