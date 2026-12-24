# -*- coding: utf-8 -*-
"""
Script to generate presentation slides (.pptx) based on Nguyen Tat Thanh University (NTTU) template.
Student: LÊ NGỌC KIM NGÂN - MSSV: 2311559031 - Khóa: 2023-2027
GVHD: ThS. LÝ QUANG VINH
Đơn vị TT: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN (GNN SOFTWARE CO., LTD)
Đề tài: PHÁT TRIỂN GIAO DIỆN VÀ TRẢI NGHIỆM NGƯỜI DÙNG (FRONTEND UI/UX) TRÊN HỆ THỐNG QUẢN LÝ HÓA ĐƠN ĐIỆN TỬ (INVOICEMANAGER)
"""
import os
from pptx import Presentation
from pptx.util import Inches, Pt
from pptx.dml.color import RGBColor
from pptx.enum.text import PP_ALIGN
from pptx.enum.shapes import MSO_SHAPE

def create_slide_deck(output_path):
    prs = Presentation()
    prs.slide_width = Inches(13.333)
    prs.slide_height = Inches(7.5)
    blank_layout = prs.slide_layouts[6]

    # Colors
    c_navy = RGBColor(0, 32, 96)       # #002060
    c_blue = RGBColor(29, 78, 216)     # #1d4ed8
    c_dark = RGBColor(30, 41, 59)      # #1e293b
    c_light_blue = RGBColor(239, 246, 255) # #eff6ff
    c_accent = RGBColor(220, 38, 38)   # #dc2626
    c_white = RGBColor(255, 255, 255)
    c_gray = RGBColor(100, 116, 139)
    c_gold = RGBColor(217, 119, 6)

    def add_header(slide, title_text, section_num=""):
        header_box = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), Inches(13.333), Inches(1.15))
        header_box.fill.solid()
        header_box.fill.fore_color.rgb = c_navy
        header_box.line.color.rgb = c_navy

        badge = slide.shapes.add_textbox(Inches(0.8), Inches(0.12), Inches(11.5), Inches(0.3))
        tf_b = badge.text_frame
        p_b = tf_b.paragraphs[0]
        p_b.text = "ĐẠI HỌC NGUYỄN TẤT THÀNH (NTTU) • KHOA CÔNG NGHỆ THÔNG TIN"
        p_b.font.size = Pt(11)
        p_b.font.bold = True
        p_b.font.color.rgb = RGBColor(200, 220, 255)

        tb = slide.shapes.add_textbox(Inches(0.8), Inches(0.42), Inches(11.5), Inches(0.6))
        tf = tb.text_frame
        p = tf.paragraphs[0]
        if section_num:
            r_num = p.add_run()
            r_num.text = section_num + " "
            r_num.font.bold = True
            r_num.font.color.rgb = RGBColor(255, 215, 0)
        r_txt = p.add_run()
        r_txt.text = title_text
        r_txt.font.bold = True
        r_txt.font.color.rgb = c_white
        p.font.size = Pt(22)

        line = slide.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(1.15), Inches(13.333), Inches(0.06))
        line.fill.solid()
        line.fill.fore_color.rgb = c_gold
        line.line.color.rgb = c_gold

    def add_footer(slide, slide_num=""):
        tb = slide.shapes.add_textbox(Inches(0.8), Inches(7.05), Inches(11.733), Inches(0.35))
        tf = tb.text_frame
        p = tf.paragraphs[0]
        p.text = f"SVTH: Lê Ngọc Kim Ngân • MSSV: 2311559031 • Báo cáo Thực tập Tốt nghiệp NTTU                                        {slide_num}"
        p.font.size = Pt(10)
        p.font.color.rgb = c_gray

    # ==============================================================
    # SLIDE 1: TRANG BÌA
    # ==============================================================
    slide1 = prs.slides.add_slide(blank_layout)
    
    top_bar = slide1.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), Inches(13.333), Inches(1.6))
    top_bar.fill.solid()
    top_bar.fill.fore_color.rgb = c_navy
    top_bar.line.color.rgb = c_navy

    tb_univ = slide1.shapes.add_textbox(Inches(0.8), Inches(0.2), Inches(11.733), Inches(1.2))
    tf_u = tb_univ.text_frame
    p1 = tf_u.paragraphs[0]
    p1.text = "TRƯỜNG ĐẠI HỌC NGUYỄN TẤT THÀNH (NTTU)"
    p1.font.size = Pt(20)
    p1.font.bold = True
    p1.font.color.rgb = c_white
    p1.alignment = PP_ALIGN.CENTER

    p2 = tf_u.add_paragraph()
    p2.text = "KHOA CÔNG NGHỆ THÔNG TIN • CHƯƠNG TRÌNH ĐÀO TẠO CHUẨN UPM 5 SAO PLUS"
    p2.font.size = Pt(13)
    p2.font.bold = True
    p2.font.color.rgb = RGBColor(255, 215, 0)
    p2.alignment = PP_ALIGN.CENTER

    title_card = slide1.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(1.2), Inches(1.95), Inches(10.933), Inches(2.35))
    title_card.fill.solid()
    title_card.fill.fore_color.rgb = c_light_blue
    title_card.line.color.rgb = c_blue
    title_card.line.width = Pt(1.5)

    tb_title = slide1.shapes.add_textbox(Inches(1.4), Inches(2.05), Inches(10.533), Inches(2.15))
    tf_t = tb_title.text_frame
    tf_t.word_wrap = True

    pt_rep = tf_t.paragraphs[0]
    pt_rep.text = "BÁO CÁO THỰC TẬP TỐT NGHIỆP"
    pt_rep.font.size = Pt(17)
    pt_rep.font.bold = True
    pt_rep.font.color.rgb = c_accent
    pt_rep.alignment = PP_ALIGN.CENTER

    pt_top = tf_t.add_paragraph()
    pt_top.text = "PHÁT TRIỂN GIAO DIỆN VÀ TRẢI NGHIỆM NGƯỜI DÙNG (FRONTEND UI/UX)\nTRÊN HỆ THỐNG QUẢN LÝ HÓA ĐƠN ĐIỆN TỬ (INVOICEMANAGER)"
    pt_top.font.size = Pt(18)
    pt_top.font.bold = True
    pt_top.font.color.rgb = c_navy
    pt_top.alignment = PP_ALIGN.CENTER

    info_card = slide1.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(2.0), Inches(4.55), Inches(9.333), Inches(2.35))
    info_card.fill.solid()
    info_card.fill.fore_color.rgb = c_white
    info_card.line.color.rgb = RGBColor(226, 232, 240)
    info_card.line.width = Pt(1)

    tb_info = slide1.shapes.add_textbox(Inches(2.3), Inches(4.65), Inches(8.733), Inches(2.15))
    tf_i = tb_info.text_frame
    tf_i.word_wrap = True

    rows = [
        ("Sinh viên thực hiện:", "LÊ NGỌC KIM NGÂN", True),
        ("Mã số sinh viên (MSSV):", "2311559031", True),
        ("Khóa học / Lớp:", "Khóa 2023 - 2027", False),
        ("Đơn vị thực tập:", "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN (GNN SOFTWARE)", True),
        ("Giảng viên hướng dẫn:", "ThS. LÝ QUANG VINH", True)
    ]
    for idx, (lbl, val, is_bld) in enumerate(rows):
        p_row = tf_i.paragraphs[0] if idx == 0 else tf_i.add_paragraph()
        r1 = p_row.add_run()
        r1.text = f"• {lbl:<25} "
        r1.font.size = Pt(13)
        r1.font.bold = False
        r1.font.color.rgb = c_dark

        r2 = p_row.add_run()
        r2.text = val
        r2.font.size = Pt(13.5)
        r2.font.bold = is_bld
        r2.font.color.rgb = c_blue if is_bld else c_dark

    # ==============================================================
    # SLIDE 2: NỘI DUNG (MỤC LỤC)
    # ==============================================================
    slide2 = prs.slides.add_slide(blank_layout)
    add_header(slide2, "NỘI DUNG")
    add_footer(slide2, "Slide 2")

    sections = [
        ("1", "Giới thiệu đơn vị thực tập", "Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (GNN Software Co., Ltd)."),
        ("2", "Nội dung thực tập", "Nhật ký phân công dự án InvoiceManager (từ 05/10/2026), nhiệm vụ Frontend của Kim Ngân."),
        ("3", "Kết quả thực tập", "Các nội dung và thành tích cụ thể đã hoàn thành được tại doanh nghiệp."),
        ("4", "Thực nghiệm", "Demo các màn hình: Header Multi-Tenant, Dashboard Chart.js, Quản lý hóa đơn, Xem PDF, Import."),
        ("5", "Kết luận và hướng phát triển", "Tóm tắt kết quả, thuận lợi, khó khăn và định hướng nâng cấp hệ thống."),
        ("6", "Tài liệu tham khảo", "Các văn bản pháp lý thuế và tài liệu công nghệ được trích dẫn.")
    ]

    for idx, (num, title, desc) in enumerate(sections):
        col = idx % 2
        row = idx // 2
        x = Inches(1.0 + col * 5.8)
        y = Inches(1.5 + row * 1.75)

        card = slide2.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, x, y, Inches(5.5), Inches(1.55))
        card.fill.solid()
        card.fill.fore_color.rgb = c_light_blue
        card.line.color.rgb = RGBColor(186, 230, 253)

        num_circ = slide2.shapes.add_shape(MSO_SHAPE.OVAL, x + Inches(0.2), y + Inches(0.2), Inches(0.6), Inches(0.6))
        num_circ.fill.solid()
        num_circ.fill.fore_color.rgb = c_blue
        num_circ.line.color.rgb = c_blue
        p_c = num_circ.text_frame.paragraphs[0]
        p_c.text = num
        p_c.font.bold = True
        p_c.font.size = Pt(14)
        p_c.font.color.rgb = c_white
        p_c.alignment = PP_ALIGN.CENTER

        tb = slide2.shapes.add_textbox(x + Inches(0.95), y + Inches(0.12), Inches(4.35), Inches(1.3))
        tf = tb.text_frame
        tf.word_wrap = True
        p_t = tf.paragraphs[0]
        p_t.text = title
        p_t.font.bold = True
        p_t.font.size = Pt(14)
        p_t.font.color.rgb = c_navy

        p_d = tf.add_paragraph()
        p_d.text = desc
        p_d.font.size = Pt(11)
        p_d.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 3: 1. GIỚI THIỆU ĐƠN VỊ THỰC TẬP
    # ==============================================================
    slide3 = prs.slides.add_slide(blank_layout)
    add_header(slide3, "GIỚI THIỆU ĐƠN VỊ THỰC TẬP", "1.")
    add_footer(slide3, "Slide 3")

    # Left card
    card_l = slide3.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.5), Inches(5.6), Inches(5.2))
    card_l.fill.solid()
    card_l.fill.fore_color.rgb = c_white
    card_l.line.color.rgb = RGBColor(203, 213, 225)

    tb_l = slide3.shapes.add_textbox(Inches(1.0), Inches(1.7), Inches(5.2), Inches(4.8))
    tf_l = tb_l.text_frame
    tf_l.word_wrap = True
    p = tf_l.paragraphs[0]
    p.text = "THÔNG TIN DOANH NGHIỆP"
    p.font.bold = True
    p.font.size = Pt(15)
    p.font.color.rgb = c_navy

    infos = [
        ("Tên công ty:", "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN"),
        ("Tên quốc tế:", "GNN SOLUTIONS TECHNOLOGY SOFTWARE CO., LTD"),
        ("Tên viết tắt:", "GNN SOFTWARE CO., LTD"),
        ("Mã số thuế:", "0314094922"),
        ("Ngày thành lập:", "03/11/2016 (Hơn 8 năm hoạt động)"),
        ("Đại diện pháp luật:", "Bà Nguyễn Thị Hằng (Giám đốc)"),
        ("Địa chỉ trụ sở:", "Số 2/2 Phùng Văn Cung, Phường Cầu Kiệu (Phường 7), Quận Phú Nhuận, TP. Hồ Chí Minh")
    ]
    for lbl, val in infos:
        p_i = tf_l.add_paragraph()
        r1 = p_i.add_run()
        r1.text = f"• {lbl} "
        r1.font.bold = True
        r1.font.size = Pt(12)
        r1.font.color.rgb = c_dark
        r2 = p_i.add_run()
        r2.text = val
        r2.font.bold = ("thuế" in lbl or "GNN" in val)
        r2.font.size = Pt(12)
        r2.font.color.rgb = c_blue if ("thuế" in lbl or "GNN" in val) else c_dark

    # Right card
    card_r = slide3.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.8), Inches(1.5), Inches(5.7), Inches(5.2))
    card_r.fill.solid()
    card_r.fill.fore_color.rgb = c_light_blue
    card_r.line.color.rgb = RGBColor(186, 230, 253)

    tb_r = slide3.shapes.add_textbox(Inches(7.0), Inches(1.7), Inches(5.3), Inches(4.8))
    tf_r = tb_r.text_frame
    tf_r.word_wrap = True
    p = tf_r.paragraphs[0]
    p.text = "LĨNH VỰC CHUYÊN MÔN HOẠT ĐỘNG"
    p.font.bold = True
    p.font.size = Pt(15)
    p.font.color.rgb = c_navy

    fields = [
        ("Sản xuất & Xuất bản phần mềm (Mã 5820):", "Phát triển phần mềm quản trị doanh nghiệp (ERP, CRM), phần mềm kế toán và giải pháp khai thác dữ liệu hóa đơn điện tử thông minh."),
        ("Lập trình máy tính theo yêu cầu (Mã 6201):", "Xây dựng các ứng dụng Web đa tầng hiệu năng cao trên nền tảng C# .NET Core, React, Vue, SQL Server."),
        ("Tư vấn hệ thống CNTT (Mã 6202):", "Tư vấn kiến trúc phần mềm, bảo mật dữ liệu, tích hợp hệ sinh thái phần mềm kế toán và chuyển đổi số."),
        ("Xử lý dữ liệu & Lưu trữ (Mã 6311):", "Phát triển các công cụ tự động cào dữ liệu (Crawling), bóc tách XML theo chuẩn Tổng cục Thuế và lưu trữ an toàn.")
    ]
    for tit, desc in fields:
        p_f = tf_r.add_paragraph()
        r1 = p_f.add_run()
        r1.text = f"✔ {tit}\n"
        r1.font.bold = True
        r1.font.size = Pt(12)
        r1.font.color.rgb = c_blue
        r2 = p_f.add_run()
        r2.text = f"   {desc}"
        r2.font.size = Pt(11)
        r2.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 4: 2. NỘI DUNG THỰC TẬP (NHẬT KÝ & PHÂN CÔNG DỰ ÁN)
    # ==============================================================
    slide4 = prs.slides.add_slide(blank_layout)
    add_header(slide4, "NỘI DUNG THỰC TẬP (NHẬT KÝ & PHÂN CÔNG)", "2.")
    add_footer(slide4, "Slide 4")

    proj_bar = slide4.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.4), Inches(11.733), Inches(1.05))
    proj_bar.fill.solid()
    proj_bar.fill.fore_color.rgb = c_navy
    proj_bar.line.color.rgb = c_navy

    tb_pb = slide4.shapes.add_textbox(Inches(1.0), Inches(1.45), Inches(11.333), Inches(0.95))
    tf_pb = tb_pb.text_frame
    p_pb1 = tf_pb.paragraphs[0]
    p_pb1.text = "DỰ ÁN: PHẦN MỀM QUẢN LÝ & TRA CỨU HÓA ĐƠN ĐIỆN TỬ DOANH NGHIỆP (INVOICEMANAGER)"
    p_pb1.font.bold = True
    p_pb1.font.size = Pt(14)
    p_pb1.font.color.rgb = RGBColor(255, 215, 0)

    p_pb2 = tf_pb.add_paragraph()
    p_pb2.text = "Bắt đầu từ: 05/10/2026 • Chuẩn tuân thủ: Nghị định 123/2020/NĐ-CP & Thông tư 78/2021/TT-BTC Tổng cục Thuế"
    p_pb2.font.size = Pt(11.5)
    p_pb2.font.color.rgb = c_white

    # Team Duy
    c_duy = slide4.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(2.65), Inches(4.5), Inches(4.2))
    c_duy.fill.solid()
    c_duy.fill.fore_color.rgb = c_white
    c_duy.line.color.rgb = RGBColor(203, 213, 225)

    tb_duy = slide4.shapes.add_textbox(Inches(1.0), Inches(2.8), Inches(4.1), Inches(3.9))
    tf_d = tb_duy.text_frame
    tf_d.word_wrap = True
    p_dh = tf_d.paragraphs[0]
    p_dh.text = "1. Trương Bảo Duy (Backend)"
    p_dh.font.bold = True
    p_dh.font.size = Pt(14)
    p_dh.font.color.rgb = c_navy

    duy_items = [
        "C# ASP.NET Core 8 Web API & EF Core",
        "Cơ sở dữ liệu (SQL Server, PostgreSQL, SQLite)",
        "Bộ phân tích cú pháp XML Parser (QĐ 1450)",
        "Dịch vụ QuestPDF & ClosedXML (Mẫu Smart Pro)",
        "Headless Chrome Agent (Puppeteer vượt F5 WAF)",
        "Tác vụ nền Hangfire, Docker, Cloudflare Tunnel"
    ]
    for it in duy_items:
        p_di = tf_d.add_paragraph()
        p_di.text = f"• {it}"
        p_di.font.size = Pt(11)
        p_di.font.color.rgb = c_gray

    # Team Ngan
    c_ngan = slide4.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(5.6), Inches(2.65), Inches(6.933), Inches(4.2))
    c_ngan.fill.solid()
    c_ngan.fill.fore_color.rgb = c_light_blue
    c_ngan.line.color.rgb = c_blue
    c_ngan.line.width = Pt(2)

    tb_ngan = slide4.shapes.add_textbox(Inches(5.8), Inches(2.8), Inches(6.533), Inches(3.9))
    tf_n = tb_ngan.text_frame
    tf_n.word_wrap = True
    p_nh = tf_n.paragraphs[0]
    p_nh.text = "2. Lê Ngọc Kim Ngân (Frontend - PHÂN CÔNG CHÍNH)"
    p_nh.font.bold = True
    p_nh.font.size = Pt(14)
    p_nh.font.color.rgb = c_accent

    ngan_items = [
        ("Giao diện MVC Razor Views & HTML5/CSS3/Bootstrap 5:", "Toàn bộ hệ thống giao diện người dùng hiện đại, sắc nét, đạt chuẩn Responsive."),
        ("Dashboard tài chính & Biểu đồ Chart.js:", "5 Thẻ chỉ số tài chính tức thời, biểu đồ so sánh tiền hàng & tiền thuế theo tháng, biểu đồ cơ cấu thuế suất."),
        ("Giao diện chuyển đổi nhanh Multi-Tenant trên Header:", "Menu Dropdown tìm kiếm tức thì công ty, highlight công ty active, modal thêm công ty chuẩn FDI."),
        ("Offcanvas Filter Drawer thông minh:", "Ngăn kéo bộ lọc di động trượt mượt mà trên thiết bị màn hình nhỏ mà không làm hẹp bảng dữ liệu."),
        ("UI Quản lý tài khoản thuế & Trung tâm Import:", "Giao diện cào dữ liệu MST 1-click có Preview Card và 2 tab lấy dữ liệu API Thuế / File XML."),
        ("UI/UX Feedback & Quản trị người dùng:", "Modal báo lỗi/góp ý, phân quyền giao diện nghiêm ngặt (Admin công ty chỉ xem cty mình, Kế toán xem tất cả).")
    ]
    for tit, dsc in ngan_items:
        p_ni = tf_n.add_paragraph()
        r1 = p_ni.add_run()
        r1.text = f"✔ {tit} "
        r1.font.bold = True
        r1.font.size = Pt(11)
        r1.font.color.rgb = c_blue
        r2 = p_ni.add_run()
        r2.text = dsc
        r2.font.size = Pt(10.5)
        r2.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 5: 3. KẾT QUẢ THỰC TẬP
    # ==============================================================
    slide5 = prs.slides.add_slide(blank_layout)
    add_header(slide5, "KẾT QUẢ THỰC TẬP ĐẠT ĐƯỢC", "3.")
    add_footer(slide5, "Slide 5")

    results = [
        ("Hoàn thành 100% Khối lượng Giao diện", "Hiện thực hóa toàn bộ các màn hình làm việc từ bản vẽ UI/UX sang mã nguồn MVC Razor Views, CSS và JavaScript chuẩn mực.", "100% Tiến độ"),
        ("Tối ưu hóa Trải nghiệm Người dùng (UX)", "Giảm hơn 70% số thao tác click chuột khi chuyển đổi giữa các công ty; kế toán chỉ cần chọn công ty 1 lần, hệ thống tự động ghi nhớ vĩnh viễn.", "-70% Thao tác"),
        ("Trực quan hóa Dữ liệu với Chart.js", "Trực quan hóa tức thì biến động doanh thu, tiền thuế GTGT và phân bổ thuế suất giúp lãnh đạo nắm bắt bức tranh tài chính trong 3 giây.", "3 Giây Nắm bắt"),
        ("Thiết kế Responsive Đa Nền tảng Hoàn hảo", "Giao diện co giãn mượt mà trên Desktop (1920x1080), Laptop (1366x768), Tablet và Mobile nhờ kỹ thuật Offcanvas Drawer.", "100% Thiết bị"),
        ("Cơ chế Phân quyền Giao diện Nghiêm ngặt", "Giao diện tự động thích ứng bảo mật: Tài khoản Admin công ty chỉ xem công ty của mình; Kế toán quản lý toàn diện đa công ty.", "Bảo mật UX"),
        ("Nâng cao Kỹ năng Thực chiến Doanh nghiệp", "Nắm vững quy trình làm việc Agile/Scrum, phối hợp ăn ý giữa Frontend - Backend, làm chủ công nghệ Bootstrap 5 và Chart.js.", "Năng lực")
    ]

    for idx, (title, desc, badge) in enumerate(results):
        col = idx % 3
        row = idx // 3
        x = Inches(0.8 + col * 3.95)
        y = Inches(1.5 + row * 2.6)

        box = slide5.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, x, y, Inches(3.75), Inches(2.4))
        box.fill.solid()
        box.fill.fore_color.rgb = c_white
        box.line.color.rgb = RGBColor(226, 232, 240)
        box.line.width = Pt(1.5)

        bdg = slide5.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, x + Inches(0.2), y + Inches(0.2), Inches(1.7), Inches(0.4))
        bdg.fill.solid()
        bdg.fill.fore_color.rgb = c_light_blue
        bdg.line.color.rgb = c_blue
        p_bg = bdg.text_frame.paragraphs[0]
        p_bg.text = badge
        p_bg.font.bold = True
        p_bg.font.size = Pt(11)
        p_bg.font.color.rgb = c_blue
        p_bg.alignment = PP_ALIGN.CENTER

        tb = slide5.shapes.add_textbox(x + Inches(0.2), y + Inches(0.7), Inches(3.35), Inches(1.6))
        tf = tb.text_frame
        tf.word_wrap = True
        p_t = tf.paragraphs[0]
        p_t.text = title
        p_t.font.bold = True
        p_t.font.size = Pt(13)
        p_t.font.color.rgb = c_navy

        p_d = tf.add_paragraph()
        p_d.text = desc
        p_d.font.size = Pt(10.5)
        p_d.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 6: 4. THỰC NGHIỆM (DEMO GIAO DIỆN HỆ THỐNG - PHẦN 1)
    # ==============================================================
    slide6 = prs.slides.add_slide(blank_layout)
    add_header(slide6, "THỰC NGHIỆM: DEMO GIAO DIỆN HỆ THỐNG (PHẦN 1)", "4.")
    add_footer(slide6, "Slide 6")

    card1 = slide6.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.5), Inches(5.6), Inches(5.2))
    card1.fill.solid()
    card1.fill.fore_color.rgb = c_white
    card1.line.color.rgb = c_blue
    card1.line.width = Pt(1.5)

    tb1 = slide6.shapes.add_textbox(Inches(1.0), Inches(1.65), Inches(5.2), Inches(4.8))
    tf1 = tb1.text_frame
    tf1.word_wrap = True
    p1 = tf1.paragraphs[0]
    p1.text = "A. Giao diện Header Multi-Tenant & Modal Thêm Công ty"
    p1.font.bold = True
    p1.font.size = Pt(14)
    p1.font.color.rgb = c_navy

    h_points = [
        ("Thanh điều hướng Header:", "Hiển thị công ty đang kích hoạt kèm icon người dùng. Khi nhấp mở dropdown, có thanh tìm kiếm nhanh tức thì, danh sách công ty đã lưu được highlight màu xanh (#dbeafe)."),
        ("Nút '+ Thêm công ty / Hộ kinh doanh':", "Đặt ở cuối dropdown, chỉ hiển thị cho tài khoản Kế toán; tự động ẩn với tài khoản Admin công ty."),
        ("Modal thêm công ty chuẩn FDI:", "2 tab chuyển đổi: 'Công ty / Doanh nghiệp' & 'Hộ kinh doanh'."),
        ("Bố cục 6 ô nhập liệu đối xứng:", "Mã số thuế (*), Tên gợi nhớ (*), Tên kế toán, Tên công ty, Tên giám đốc, Địa chỉ."),
        ("Tự động tra cứu MST:", "Chỉ cần nhập MST, hệ thống tự động cào tên công ty và địa chỉ chính thức từ Cổng Thuế."),
        ("2 Khối kết nối tài khoản mã hóa:", "Tài khoản HĐĐT (gdt.gov.vn) & Tài khoản Thuế điện tử (eTax).")
    ]
    for tit, dsc in h_points:
        p = tf1.add_paragraph()
        r1 = p.add_run()
        r1.text = f"• {tit} "
        r1.font.bold = True
        r1.font.size = Pt(11)
        r1.font.color.rgb = c_blue
        r2 = p.add_run()
        r2.text = dsc
        r2.font.size = Pt(10.5)
        r2.font.color.rgb = c_dark

    card2 = slide6.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.8), Inches(1.5), Inches(5.7), Inches(5.2))
    card2.fill.solid()
    card2.fill.fore_color.rgb = c_white
    card2.line.color.rgb = c_blue
    card2.line.width = Pt(1.5)

    tb2 = slide6.shapes.add_textbox(Inches(7.0), Inches(1.65), Inches(5.3), Inches(4.8))
    tf2 = tb2.text_frame
    tf2.word_wrap = True
    p2 = tf2.paragraphs[0]
    p2.text = "B. Bảng Điều Khiển Tài Chính (Dashboard) với Chart.js"
    p2.font.bold = True
    p2.font.size = Pt(14)
    p2.font.color.rgb = c_navy

    d_points = [
        ("Khối 5 Thẻ Chỉ số Tài chính (Metric Cards):", "\n  1. Tổng số lượng hóa đơn trong kỳ lọc\n  2. Số lượng HĐ có mã CQT và không có mã CQT\n  3. Tổng tiền hàng chưa thuế\n  4. Tổng tiền thuế GTGT\n  5. Thẻ Hero Card nổi bật: Tổng tiền thanh toán đã gồm thuế."),
        ("Biểu đồ Cột kép (Bar Chart) Chart.js:", "So sánh trực quan biến động Doanh thu tiền hàng và Tiền thuế GTGT theo từng tháng trong năm tài chính."),
        ("Biểu đồ Donut (Doughnut Chart):", "Phân tích cơ cấu tỷ trọng các mức thuế suất (Không chịu thuế, 0%, 5%, 8%, 10%)."),
        ("Bảng Xếp hạng Top Đối tác:", "Danh sách 10 nhà cung cấp và khách hàng có giá trị giao dịch lớn nhất kèm tình trạng rủi ro.")
    ]
    for tit, dsc in d_points:
        p = tf2.add_paragraph()
        r1 = p.add_run()
        r1.text = f"• {tit}"
        r1.font.bold = True
        r1.font.size = Pt(11)
        r1.font.color.rgb = c_blue
        r2 = p.add_run()
        r2.text = dsc
        r2.font.size = Pt(10.5)
        r2.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 7: 4. THỰC NGHIỆM (DEMO GIAO DIỆN HỆ THỐNG - PHẦN 2)
    # ==============================================================
    slide7 = prs.slides.add_slide(blank_layout)
    add_header(slide7, "THỰC NGHIỆM: DEMO GIAO DIỆN HỆ THỐNG (PHẦN 2)", "4.")
    add_footer(slide7, "Slide 7")

    col_w = Inches(3.75)
    
    c1 = slide7.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.5), col_w, Inches(5.2))
    c1.fill.solid()
    c1.fill.fore_color.rgb = c_white
    c1.line.color.rgb = RGBColor(203, 213, 225)
    tb_c1 = slide7.shapes.add_textbox(Inches(0.95), Inches(1.65), Inches(3.45), Inches(4.8))
    tf_c1 = tb_c1.text_frame
    tf_c1.word_wrap = True
    p = tf_c1.paragraphs[0]
    p.text = "Tra Cứu HĐ & Offcanvas"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    items1 = [
        "Smart Filter Bar: Tab Mua vào / Bán ra, lọc nhanh Hôm nay, Tháng này, Tháng trước, Quý này.",
        "Ô tìm kiếm đa năng: Tìm theo MST, tên người bán/mua hoặc số hóa đơn tức thời.",
        "Offcanvas Filter Drawer: Trên di động, bộ lọc thu gọn vào ngăn kéo trượt mượt mà.",
        "Huy hiệu rủi ro: Cảnh báo đổi màu rõ ràng (Đã hủy, Đã thay thế, Rủi ro chênh lệch tiền)."
    ]
    for it in items1:
        p_i = tf_c1.add_paragraph()
        p_i.text = f"✔ {it}"
        p_i.font.size = Pt(10.5)
        p_i.font.color.rgb = c_dark

    c2 = slide7.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(4.8), Inches(1.5), col_w, Inches(5.2))
    c2.fill.solid()
    c2.fill.fore_color.rgb = c_light_blue
    c2.line.color.rgb = c_blue
    c2.line.width = Pt(1.5)
    tb_c2 = slide7.shapes.add_textbox(Inches(4.95), Inches(1.65), Inches(3.45), Inches(4.8))
    tf_c2 = tb_c2.text_frame
    tf_c2.word_wrap = True
    p = tf_c2.paragraphs[0]
    p.text = "Modal Xem Trước PDF"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    items2 = [
        "Bản thể hiện HĐĐT chuẩn CQT: Khung viền hoa văn sắc nét, thông tin bên bán/mua, bảng chi tiết sản phẩm.",
        "Tổng tiền thanh toán: Thể hiện chính xác bằng số và bằng chữ kèm dấu chữ ký số hợp lệ.",
        "Công cụ trực tiếp: Nút In ấn (Print) kết nối máy in văn phòng không cần tải về máy.",
        "Tải tệp đa định dạng: Tải PDF gốc, Tải file XML gốc hoặc Tải hàng loạt file nén ZIP."
    ]
    for it in items2:
        p_i = tf_c2.add_paragraph()
        p_i.text = f"✔ {it}"
        p_i.font.size = Pt(10.5)
        p_i.font.color.rgb = c_dark

    c3 = slide7.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(8.8), Inches(1.5), col_w, Inches(5.2))
    c3.fill.solid()
    c3.fill.fore_color.rgb = c_white
    c3.line.color.rgb = RGBColor(203, 213, 225)
    tb_c3 = slide7.shapes.add_textbox(Inches(8.95), Inches(1.65), Inches(3.45), Inches(4.8))
    tf_c3 = tb_c3.text_frame
    tf_c3.word_wrap = True
    p = tf_c3.paragraphs[0]
    p.text = "Trung Tâm Import & Feedback"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    items3 = [
        "2 Tab Import: Lấy trực tiếp từ API Cổng Thuế hoặc Tải lên file XML/ZIP/Excel.",
        "Cào thông tin MST 1-click: Nhập MST, hiển thị ngay Preview Card xác nhận trước khi lưu.",
        "Modal Feedback: Form tiếp nhận báo lỗi/góp ý từ người dùng kèm phân loại và chụp trạng thái.",
        "Phân quyền UX: Admin công ty chỉ xem cty mình, Kế toán xem và quản lý tất cả."
    ]
    for it in items3:
        p_i = tf_c3.add_paragraph()
        p_i.text = f"✔ {it}"
        p_i.font.size = Pt(10.5)
        p_i.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 8: 5. KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN
    # ==============================================================
    slide8 = prs.slides.add_slide(blank_layout)
    add_header(slide8, "KẾT LUẬN VÀ HƯỚNG PHÁT TRIỂN", "5.")
    add_footer(slide8, "Slide 8")

    c_r1 = slide8.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.5), Inches(5.6), Inches(2.6))
    c_r1.fill.solid()
    c_r1.fill.fore_color.rgb = c_white
    c_r1.line.color.rgb = c_blue
    tb_r1 = slide8.shapes.add_textbox(Inches(1.0), Inches(1.6), Inches(5.2), Inches(2.3))
    tf_r1 = tb_r1.text_frame
    tf_r1.word_wrap = True
    p = tf_r1.paragraphs[0]
    p.text = "KẾT QUẢ ĐẠT ĐƯỢC"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    r_items = [
        "Hoàn thành xuất sắc 100% nhiệm vụ Frontend trong dự án InvoiceManager.",
        "Giao diện hiện đại, chuyên nghiệp, đạt chuẩn Responsive trên mọi thiết bị.",
        "Phối hợp ăn ý với bạn phụ trách Backend (Trương Bảo Duy), tích hợp API mượt mà."
    ]
    for it in r_items:
        p_i = tf_r1.add_paragraph()
        p_i.text = f"✔ {it}"
        p_i.font.size = Pt(10.5)
        p_i.font.color.rgb = c_dark

    c_r2 = slide8.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(6.8), Inches(1.5), Inches(5.7), Inches(2.6))
    c_r2.fill.solid()
    c_r2.fill.fore_color.rgb = c_white
    c_r2.line.color.rgb = c_blue
    tb_r2 = slide8.shapes.add_textbox(Inches(7.0), Inches(1.6), Inches(5.3), Inches(2.3))
    tf_r2 = tb_r2.text_frame
    tf_r2.word_wrap = True
    p = tf_r2.paragraphs[0]
    p.text = "THUẬN LỢI & KHÓ KHĂN"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    adv_diff = [
        "Thuận lợi: Được GNN Software và ThS. Lý Quang Vinh hỗ trợ tận tình; công nghệ Bootstrap 5 & Chart.js phong phú.",
        "Khó khăn: Nghiệp vụ hóa đơn điện tử và thuế GTGT phức tạp; xử lý hiển thị bảng dữ liệu lớn mà không bị lag."
    ]
    for it in adv_diff:
        p_i = tf_r2.add_paragraph()
        p_i.text = f"• {it}"
        p_i.font.size = Pt(10.5)
        p_i.font.color.rgb = c_dark

    c_r3 = slide8.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(4.35), Inches(11.733), Inches(2.35))
    c_r3.fill.solid()
    c_r3.fill.fore_color.rgb = c_light_blue
    c_r3.line.color.rgb = c_blue
    c_r3.line.width = Pt(1.5)
    tb_r3 = slide8.shapes.add_textbox(Inches(1.0), Inches(4.45), Inches(11.333), Inches(2.1))
    tf_r3 = tb_r3.text_frame
    tf_r3.word_wrap = True
    p = tf_r3.paragraphs[0]
    p.text = "HƯỚNG PHÁT TRIỂN TIẾP THEO"
    p.font.bold = True
    p.font.size = Pt(13.5)
    p.font.color.rgb = c_navy
    futures = [
        ("Nâng cấp giao diện Dark Mode (Chế độ tối):", "Bảo vệ thị giác cho nhân viên kế toán khi phải làm việc và kiểm tra chứng từ vào ban đêm."),
        ("Tùy biến Dashboard (Drag & Drop Widgets):", "Cho phép người dùng kéo thả, sắp xếp lại vị trí các biểu đồ theo thói quen cá nhân."),
        ("Bổ sung hệ thống phím tắt thông minh (Hotkeys):", "Hỗ trợ kế toán duyệt và chuyển hóa đơn siêu tốc không cần dùng chuột."),
        ("Ứng dụng AI/OCR:", "Hỗ trợ nhận diện và bóc tách thông tin từ ảnh chụp hóa đơn giấy hoặc hóa đơn scan.")
    ]
    for tit, dsc in futures:
        p_f = tf_r3.add_paragraph()
        r1 = p_f.add_run()
        r1.text = f"★ {tit} "
        r1.font.bold = True
        r1.font.size = Pt(11)
        r1.font.color.rgb = c_blue
        r2 = p_f.add_run()
        r2.text = dsc
        r2.font.size = Pt(10.5)
        r2.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 9: 6. TÀI LIỆU THAM KHẢO
    # ==============================================================
    slide9 = prs.slides.add_slide(blank_layout)
    add_header(slide9, "TÀI LIỆU THAM KHẢO", "6.")
    add_footer(slide9, "Slide 9")

    card_ref = slide9.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(0.8), Inches(1.5), Inches(11.733), Inches(5.2))
    card_ref.fill.solid()
    card_ref.fill.fore_color.rgb = c_white
    card_ref.line.color.rgb = RGBColor(203, 213, 225)

    tb_ref = slide9.shapes.add_textbox(Inches(1.1), Inches(1.7), Inches(11.133), Inches(4.8))
    tf_ref = tb_ref.text_frame
    tf_ref.word_wrap = True

    p = tf_ref.paragraphs[0]
    p.text = "DANH MỤC CÁC TÀI LIỆU THAM KHẢO CHÍNH"
    p.font.bold = True
    p.font.size = Pt(15)
    p.font.color.rgb = c_navy

    refs = [
        "[1] Chính phủ nước Cộng hòa Xã hội Chủ nghĩa Việt Nam (2020), Nghị định số 123/2020/NĐ-CP Quy định về hóa đơn, chứng từ.",
        "[2] Bộ Tài chính (2021), Thông tư số 78/2021/TT-BTC Hướng dẫn thực hiện một số điều của Luật Quản lý thuế, Nghị định số 123/2020/NĐ-CP.",
        "[3] Tổng cục Thuế (2021), Quyết định số 1450/QĐ-TCT Quy định về thành phần chứa dữ liệu nghiệp vụ hóa đơn điện tử và phương thức truyền nhận.",
        "[4] Bootstrap Core Team (2024), Bootstrap 5 Documentation & Responsive Grid System, getbootstrap.com.",
        "[5] Chart.js Community (2024), Chart.js – Simple yet flexible JavaScript charting library for designers & developers, chartjs.org.",
        "[6] Microsoft Corporation (2024), ASP.NET Core MVC & Razor Views Documentation, Microsoft Learn.",
        "[7] Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (2026), Tài liệu phân công dự án InvoiceManager và quy chuẩn thiết kế UI/UX nội bộ, GNN Software."
    ]
    for it in refs:
        p_r = tf_ref.add_paragraph()
        p_r.text = it
        p_r.font.size = Pt(12)
        p_r.font.color.rgb = c_dark

    # ==============================================================
    # SLIDE 10: XIN CẢM ƠN (THANK YOU!)
    # ==============================================================
    slide10 = prs.slides.add_slide(blank_layout)

    bg_box = slide10.shapes.add_shape(MSO_SHAPE.RECTANGLE, Inches(0), Inches(0), Inches(13.333), Inches(7.5))
    bg_box.fill.solid()
    bg_box.fill.fore_color.rgb = c_navy
    bg_box.line.color.rgb = c_navy

    th_card = slide10.shapes.add_shape(MSO_SHAPE.ROUNDED_RECTANGLE, Inches(2.2), Inches(1.3), Inches(8.933), Inches(4.9))
    th_card.fill.solid()
    th_card.fill.fore_color.rgb = c_white
    th_card.line.color.rgb = c_gold
    th_card.line.width = Pt(2.5)

    tb_th = slide10.shapes.add_textbox(Inches(2.5), Inches(1.6), Inches(8.333), Inches(4.3))
    tf_th = tb_th.text_frame
    tf_th.word_wrap = True

    p = tf_th.paragraphs[0]
    p.text = "XIN CHÂN THÀNH CẢM ƠN!"
    p.font.bold = True
    p.font.size = Pt(32)
    p.font.color.rgb = c_accent
    p.alignment = PP_ALIGN.CENTER

    p2 = tf_th.add_paragraph()
    p2.text = "Cảm ơn Quý Thầy Cô trong Hội đồng chấm Thực tập tốt nghiệp\nCảm ơn GVHD ThS. LÝ QUANG VINH & CÔNG TY GNN SOFTWARE\nđã lắng nghe bài báo cáo!"
    p2.font.size = Pt(15)
    p2.font.bold = True
    p2.font.color.rgb = c_navy
    p2.alignment = PP_ALIGN.CENTER

    p3 = tf_th.add_paragraph()
    p3.text = "— Q&A —\nEm rất mong nhận được những câu hỏi và ý kiến đóng góp quý báu từ Quý Thầy Cô!"
    p3.font.size = Pt(14)
    p3.font.italic = True
    p3.font.color.rgb = c_gold
    p3.alignment = PP_ALIGN.CENTER

    p4 = tf_th.add_paragraph()
    p4.text = "Sinh viên thực hiện: LÊ NGỌC KIM NGÂN • MSSV: 2311559031 • Khóa 2023 - 2027"
    p4.font.size = Pt(12)
    p4.font.bold = True
    p4.font.color.rgb = c_gray
    p4.alignment = PP_ALIGN.CENTER

    prs.save(output_path)
    print(f"Presentation successfully generated at: {output_path}")

if __name__ == "__main__":
    out_dir = r"d:\Itern\QuanLyFile"
    out_file = os.path.join(out_dir, "Slide_Bao_Cao_Thuc_Tap_Le_Ngoc_Kim_Ngan_NTTU.pptx")
    create_slide_deck(out_file)
