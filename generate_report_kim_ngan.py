# -*- coding: utf-8 -*-
"""
Script to generate standard university internship report in docx format.
Student: Lê Ngọc Kim Ngân (Frontend Developer)
Team: Trương Bảo Duy (Backend) & Lê Ngọc Kim Ngân (Frontend)
Project: InvoiceManager (Bắt đầu từ 05/10/2026)
Organization: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN (GNN SOFTWARE CO., LTD)
"""
import os
import docx
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

def set_cell_background(cell, fill_hex):
    tcPr = cell._tc.get_or_add_tcPr()
    tcPr.append(parse_xml(f'<w:shd {nsdecls("w")} w:fill="{fill_hex}"/>'))

def set_cell_margins(cell, top=100, bottom=100, left=150, right=150):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = OxmlElement('w:tcMar')
    for m, val in [('top', top), ('bottom', bottom), ('left', left), ('right', right)]:
        node = OxmlElement(f'w:{m}')
        node.set(qn('w:w'), str(val))
        node.set(qn('w:type'), 'dxa')
        tcMar.append(node)
    tcPr.append(tcMar)

def set_table_borders(table, color="D3D3D3"):
    tblPr = table._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        f'  <w:top w:val="single" w:sz="6" w:space="0" w:color="{color}"/>'
        f'  <w:bottom w:val="single" w:sz="6" w:space="0" w:color="{color}"/>'
        f'  <w:insideH w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'  <w:insideV w:val="none"/>'
        f'  <w:left w:val="none"/>'
        f'  <w:right w:val="none"/>'
        f'</w:tblBorders>'
    )
    tblPr.append(borders)

def build_internship_report(output_path):
    doc = Document()

    # Page Margins: Top 2cm, Bottom 2cm, Left 3cm, Right 2cm
    for section in doc.sections:
        section.top_margin = Inches(0.79)     # 2.0 cm
        section.bottom_margin = Inches(0.79)  # 2.0 cm
        section.left_margin = Inches(1.18)    # 3.0 cm
        section.right_margin = Inches(0.79)   # 2.0 cm

    # Default Normal Style
    style_normal = doc.styles['Normal']
    font = style_normal.font
    font.name = 'Times New Roman'
    font.size = Pt(13)
    font.color.rgb = RGBColor(0, 0, 0)
    style_normal.paragraph_format.line_spacing = 1.25
    style_normal.paragraph_format.space_after = Pt(6)

    # -------------------------------------------------------------
    # TRANG BÌA
    # -------------------------------------------------------------
    cover_p1 = doc.add_paragraph()
    cover_p1.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r = cover_p1.add_run("BỘ GIÁO DỤC VÀ ĐÀO TẠO / TRƯỜNG ĐẠI HỌC\nKHOA CÔNG NGHỆ THÔNG TIN\n***")
    r.font.size = Pt(13)
    r.font.bold = True
    r.font.color.rgb = RGBColor(0, 32, 96)

    doc.add_paragraph().paragraph_format.space_after = Pt(25)

    p_report = doc.add_paragraph()
    p_report.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_rep = p_report.add_run("BÁO CÁO THỰC TẬP TỐT NGHIỆP\n")
    r_rep.font.size = Pt(22)
    r_rep.font.bold = True
    r_rep.font.color.rgb = RGBColor(192, 0, 0)

    p_org = doc.add_paragraph()
    p_org.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_org = p_org.add_run("ĐƠN VỊ THỰC TẬP:\nCÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN\n(GNN SOFTWARE CO., LTD)\n")
    r_org.font.size = Pt(14)
    r_org.font.bold = True
    r_org.font.color.rgb = RGBColor(0, 32, 96)

    p_topic = doc.add_paragraph()
    p_topic.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_top_lbl = p_topic.add_run("ĐỀ TÀI THỰC HIỆN:\n")
    r_top_lbl.font.size = Pt(13)
    r_top_lbl.font.bold = True
    
    r_top = p_topic.add_run("PHÁT TRIỂN GIAO DIỆN VÀ TRẢI NGHIỆM NGƯỜI DÙNG (FRONTEND UI/UX) TRÊN HỆ THỐNG QUẢN LÝ & TRA CỨU HÓA ĐƠN ĐIỆN TỬ DOANH NGHIỆP (INVOICEMANAGER)")
    r_top.font.size = Pt(14)
    r_top.font.bold = True
    r_top.font.color.rgb = RGBColor(0, 70, 140)

    doc.add_paragraph().paragraph_format.space_after = Pt(35)

    p_info = doc.add_paragraph()
    p_info.paragraph_format.left_indent = Inches(0.9)
    p_info.paragraph_format.line_spacing = 1.3
    p_info.paragraph_format.space_after = Pt(4)

    r_info = p_info.add_run(
        "Sinh viên thực hiện:   LÊ NGỌC KIM NGÂN (Frontend Developer)\n"
        "Thành viên dự án:      Trương Bảo Duy (Backend) - Lê Ngọc Kim Ngân (Frontend)\n"
        "Chuyên ngành:          Kỹ thuật Phần mềm / Công nghệ Thông tin\n"
        "Đơn vị thực tập:        CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN\n"
        "Mã số thuế doanh nghiệp: 0314094922\n"
        "Người hướng dẫn tại DN: Trưởng bộ phận Kỹ thuật / Giám đốc\n"
        "Giảng viên hướng dẫn:  Giảng viên Khoa CNTT\n"
        "Thời gian thực hiện:   Bắt đầu từ 05/10/2026 đến tháng 11/2026\n"
    )
    r_info.font.size = Pt(12.5)

    doc.add_paragraph().paragraph_format.space_after = Pt(40)

    p_loc = doc.add_paragraph()
    p_loc.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_loc = p_loc.add_run("TP. HỒ CHÍ MINH, NĂM 2026")
    r_loc.font.size = Pt(12)
    r_loc.font.bold = True

    doc.add_page_break()

    # -------------------------------------------------------------
    # LỜI CẢM ƠN
    # -------------------------------------------------------------
    h_thanks = doc.add_paragraph()
    h_thanks.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_th = h_thanks.add_run("LỜI CẢM ƠN")
    r_th.font.size = Pt(16)
    r_th.font.bold = True
    r_th.font.color.rgb = RGBColor(0, 32, 96)

    p_th1 = doc.add_paragraph()
    p_th1.paragraph_format.first_line_indent = Inches(0.5)
    p_th1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th1.add_run(
        "Lời đầu tiên, em xin gửi lời cảm ơn chân thành và sâu sắc nhất đến Ban Giám đốc cùng toàn thể các anh/chị kỹ sư, "
        "lập trình viên tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (GNN Software Co., Ltd) đã tin tưởng tiếp nhận, tạo môi trường "
        "làm việc chuyên nghiệp và nhiệt tình hướng dẫn em trong suốt thời gian thực tập tốt nghiệp vừa qua."
    )

    p_th2 = doc.add_paragraph()
    p_th2.paragraph_format.first_line_indent = Inches(0.5)
    p_th2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th2.add_run(
        "Em xin bày tỏ lòng biết ơn sâu sắc đến Cán bộ hướng dẫn tại GNN Software. Nhờ sự tận tình chỉ bảo, chia sẻ kinh nghiệm thực chiến "
        "về thiết kế trải nghiệm người dùng (UX), chuẩn hóa giao diện tương tác (UI) cho khối phần mềm tài chính kế toán, tư duy phối hợp "
        "giữa Frontend và Backend trong dự án InvoiceManager mà em đã tích lũy được nhiều bài học quý báu, nhanh chóng làm chủ các công nghệ web hiện đại."
    )

    p_th3 = doc.add_paragraph()
    p_th3.paragraph_format.first_line_indent = Inches(0.5)
    p_th3.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th3.add_run(
        "Đồng thời, em cũng xin chân thành cảm ơn bạn Trương Bảo Duy – thành viên phụ trách Backend trong dự án, đã luôn phối hợp nhịp nhàng, "
        "hỗ trợ xây dựng các API truyền nhận dữ liệu chuẩn xác để em hoàn thành xuất sắc các màn hình làm việc của hệ thống. "
        "Em cũng xin gửi lời tri ân đến quý thầy cô Khoa Công nghệ Thông tin đã tận tâm truyền đạt nền tảng kiến thức vững chắc trong suốt những năm tháng trên giảng đường."
    )

    p_th_sign = doc.add_paragraph()
    p_th_sign.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    r_sign = p_th_sign.add_run("Sinh viên thực hiện\nLê Ngọc Kim Ngân")
    r_sign.font.bold = True
    r_sign.font.italic = True

    doc.add_page_break()

    # -------------------------------------------------------------
    # LỜI MỞ ĐẦU
    # -------------------------------------------------------------
    h_intro = doc.add_paragraph()
    h_intro.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_in = h_intro.add_run("LỜI MỞ ĐẦU")
    r_in.font.size = Pt(16)
    r_in.font.bold = True
    r_in.font.color.rgb = RGBColor(0, 32, 96)

    intro_paras = [
        "Hiện nay, chuyển đổi số quốc gia trong lĩnh vực tài chính, kế toán và quản trị doanh nghiệp đang diễn ra vô cùng mạnh mẽ. "
        "Kể từ khi Nghị định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC có hiệu lực, 100% doanh nghiệp và hộ kinh doanh tại Việt Nam "
        "đã chuyển sang sử dụng Hóa đơn điện tử (HĐĐT) thay thế hoàn toàn hóa đơn giấy. Hàng triệu hóa đơn phát sinh mỗi ngày đặt ra bài toán "
        "cấp thiết về việc quản lý tập trung, tra cứu nhanh, kiểm tra tính hợp pháp và trích xuất dữ liệu kế toán một cách trực quan, chính xác.",

        "Xuất phát từ nhu cầu thực tiễn đó, tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN, nhóm sinh viên gồm Trương Bảo Duy (phụ trách Backend) "
        "và Lê Ngọc Kim Ngân (phụ trách Frontend) đã thực hiện dự án: 'InvoiceManager — Quản lý, tra cứu, đối soát và đồng bộ hóa đơn điện tử "
        "chuẩn Nghị định 123/2020/NĐ-CP & Thông tư 78/2021/TT-BTC' bắt đầu triển khai từ ngày 05/10/2026.",

        "Là sinh viên đảm nhận vai trò Frontend Developer trong dự án, em chịu trách nhiệm chính về: Thiết kế toàn bộ giao diện tương tác người dùng "
        "(MVC Razor Views, HTML5/CSS3/JS, Bootstrap 5), Bảng điều khiển tài chính (Dashboard) với các biểu đồ trực quan Chart.js, Offcanvas Filter Drawer "
        "bộ lọc thông minh trên thiết bị di động, Thanh điều hướng Header chuyển đổi nhanh Multi-Tenant đa công ty, Giao diện quản lý tài khoản thuế "
        "và trang Import cào dữ liệu Cổng Thuế, Hệ thống tiếp nhận phản hồi người dùng (Feedback UI/UX) và kiểm thử luồng người dùng (User Testing).",

        "Báo cáo này tổng kết toàn bộ quá trình tìm hiểu công nghệ, phương pháp thiết kế giao diện, kết quả xây dựng các màn hình tác nghiệp "
        "và những kinh nghiệm thực tế đã tích lũy được trong đợt thực tập tại GNN Software."
    ]

    for p_text in intro_paras:
        p = doc.add_paragraph()
        p.paragraph_format.first_line_indent = Inches(0.5)
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p.add_run(p_text)

    doc.add_page_break()

    # -------------------------------------------------------------
    # CHƯƠNG 1
    # -------------------------------------------------------------
    h_c1 = doc.add_paragraph()
    r_c1 = h_c1.add_run("CHƯƠNG 1: TỔNG QUAN VỀ CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN")
    r_c1.font.size = Pt(15)
    r_c1.font.bold = True
    r_c1.font.color.rgb = RGBColor(0, 32, 96)

    # 1. Thông tin về đơn vị thực tập
    h_1_1 = doc.add_paragraph()
    r_1_1 = h_1_1.add_run("1. Thông tin về đơn vị thực tập")
    r_1_1.font.size = Pt(14)
    r_1_1.font.bold = True
    r_1_1.font.color.rgb = RGBColor(0, 70, 140)

    p_c1_1 = doc.add_paragraph()
    p_c1_1.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_1.add_run(
        "Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (tên giao dịch quốc tế: GNN SOLUTIONS TECHNOLOGY SOFTWARE COMPANY LIMITED, "
        "tên viết tắt: GNN SOFTWARE CO., LTD) là một doanh nghiệp công nghệ thông tin chuyên nghiệp, thành lập ngày 03/11/2016 tại TP. Hồ Chí Minh. "
        "Công ty chuyên sâu trong việc cung cấp các giải pháp phần mềm quản trị doanh nghiệp, phần mềm kế toán - hóa đơn số và chuyển đổi số quy trình quản lý."
    )

    p_c1_info = doc.add_paragraph()
    p_c1_info.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_info.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_info.add_run(
        "Thông tin pháp lý chính thức của doanh nghiệp:\n"
        "• Tên đầy đủ: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN\n"
        "• Tên quốc tế: GNN SOLUTIONS TECHNOLOGY SOFTWARE COMPANY LIMITED (GNN SOFTWARE CO., LTD)\n"
        "• Mã số thuế (MST): 0314094922\n"
        "• Ngày cấp giấy phép: 03/11/2016\n"
        "• Đại diện theo pháp luật: Bà Nguyễn Thị Hằng (Giám đốc)\n"
        "• Trạng thái hoạt động: Đang hoạt động, tuân thủ đầy đủ nghĩa vụ thuế\n"
        "• Lĩnh vực cốt lõi: Xuất bản và sản xuất phần mềm quản lý (Mã ngành: 5820); Lập trình máy vi tính (Mã ngành: 6201); "
        "Tư vấn quản trị hệ thống CNTT (Mã ngành: 6202); Xử lý dữ liệu và dịch vụ lưu trữ đám mây (Mã ngành: 6311)."
    )

    # 2. Trụ sở làm việc của Công ty
    h_1_2 = doc.add_paragraph()
    r_1_2 = h_1_2.add_run("2. Trụ sở làm việc của Công ty")
    r_1_2.font.size = Pt(14)
    r_1_2.font.bold = True
    r_1_2.font.color.rgb = RGBColor(0, 70, 140)

    p_c1_4 = doc.add_paragraph()
    p_c1_4.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_4.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_4.add_run(
        "Trụ sở làm việc chính của GNN Software đặt tại:\n"
        "• Địa chỉ: Số 2/2 Phùng Văn Cung, Phường Cầu Kiệu (trước đây thuộc Phường 7), Quận Phú Nhuận, Thành phố Hồ Chí Minh.\n"
        "• Cơ sở vật chất: Không gian làm việc văn phòng hiện đại, hệ thống máy tính cấu hình cao kết nối mạng nội bộ tốc độ cao, "
        "hệ thống máy chủ thử nghiệm (Staging Server) độc lập, tạo môi trường thuận lợi để sinh viên thực tập phát triển, kiểm thử giao diện "
        "và trao đổi chuyên môn cùng các lập trình viên giàu kinh nghiệm."
    )

    doc.add_page_break()

    # -------------------------------------------------------------
    # CHƯƠNG 2
    # -------------------------------------------------------------
    h_c2 = doc.add_paragraph()
    r_c2 = h_c2.add_run("CHƯƠNG 2: NỘI DUNG THỰC TẬP")
    r_c2.font.size = Pt(15)
    r_c2.font.bold = True
    r_c2.font.color.rgb = RGBColor(0, 32, 96)

    # 1. Thông tin về vị trí tham gia thực tập
    h_2_1 = doc.add_paragraph()
    r_2_1 = h_2_1.add_run("1. Thông tin về vị trí tham gia thực tập")
    r_2_1.font.size = Pt(14)
    r_2_1.font.bold = True
    r_2_1.font.color.rgb = RGBColor(0, 70, 140)

    # 1.1 Vị trí thực tập
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("1.1. Vị trí thực tập")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_pos = doc.add_paragraph()
    p_pos.paragraph_format.first_line_indent = Inches(0.5)
    p_pos.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_pos.add_run(
        "• Vị trí đảm nhiệm: Thực tập sinh Phát triển Giao diện Người dùng (Frontend UI/UX Developer Intern).\n"
        "• Thành viên thực hiện dự án InvoiceManager:\n"
        "  1. Trương Bảo Duy: Phụ trách Backend (C# ASP.NET Core 8, EF Core, Database SQL Server/PostgreSQL/SQLite, XML Parser QĐ 1450, QuestPDF, ClosedXML Smart Pro, Hangfire, Docker, Cloudflare Tunnel).\n"
        "  2. Lê Ngọc Kim Ngân: Phụ trách Frontend (Giao diện MVC Razor Views, HTML/CSS/JS, Bootstrap 5, Dashboard tài chính, Biểu đồ Chart.js, Offcanvas Filter Drawer, Giao diện chuyển đổi nhanh Multi-Tenant trên Header, UI quản lý tài khoản thuế & trang Import, UI/UX Feedback & Quản trị người dùng, kiểm thử luồng người dùng).\n"
        "• Bộ phận trực thuộc: Phòng Kỹ thuật & Phát triển Phần mềm – GNN Software."
    )

    # 1.2 Đặc điểm yêu cầu
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("1.2. Đặc điểm yêu cầu")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_req = doc.add_paragraph()
    p_req.paragraph_format.first_line_indent = Inches(0.5)
    p_req.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_req.add_run(
        "Đối với vị trí Frontend Developer trong dự án tài chính - kế toán đòi hỏi các tiêu chuẩn:\n"
        "1. Thành thạo kỹ thuật cắt giao diện Responsive: HTML5, CSS3, JavaScript (ES6+), Bootstrap 5, Flexbox, CSS Grid và xử lý Media Queries.\n"
        "2. Am hiểu kiến trúc Razor Views và tương tác API: Hiểu cách render dữ liệu từ ASP.NET Core ViewModel, AJAX, Fetch API và xử lý dữ liệu JSON bất đồng bộ.\n"
        "3. Kỹ năng trực quan hóa dữ liệu (Data Visualization): Sử dụng thành thạo thư viện biểu đồ Chart.js để thể hiện sinh động các chỉ số doanh thu, thuế GTGT, cơ cấu thuế suất.\n"
        "4. Tư duy thiết kế UX thân thiện: Tối ưu hành trình người dùng cho nhân viên kế toán (giảm thiểu click chuột, bố cục phím tắt, lọc thông minh, thông báo trạng thái tức thời).\n"
        "5. Kỹ năng kiểm thử luồng người dùng (UAT): Đảm bảo giao diện không bị tràn chữ, vỡ layout trên mọi kích thước màn hình từ Desktop (1920px), Laptop (1366px) đến Tablet và Mobile."
    )

    # 1.3 Cơ cấu tổ chức
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("1.3. Cơ cấu tổ chức")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_org = doc.add_paragraph()
    p_org.paragraph_format.first_line_indent = Inches(0.5)
    p_org.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_org.add_run(
        "Mô hình phối hợp công việc tại GNN Software được phân chia theo cặp Frontend - Backend ăn ý:\n"
        "• Ban Giám đốc & Technical Lead: Định hướng tính năng, phê duyệt thiết kế mẫu giao diện (Wireframe/Mockup) và giám sát tiến độ theo tuần.\n"
        "• Bạn Trương Bảo Duy (Backend): Cung cấp các Controller Endpoints, Data Models, xử lý nghiệp vụ bóc tách XML, mã hóa dữ liệu và dịch vụ xuất file.\n"
        "• Sinh viên Lê Ngọc Kim Ngân (Frontend): Hiện thực hóa toàn bộ giao diện người dùng, tích hợp các API từ Backend, hoàn thiện đồ họa biểu đồ, tối ưu hóa trải nghiệm thao tác và kiểm thử giao diện."
    )

    # 2. Công việc thực tập
    h_2_2 = doc.add_paragraph()
    r_2_2 = h_2_2.add_run("2. Công việc thực tập")
    r_2_2.font.size = Pt(14)
    r_2_2.font.bold = True
    r_2_2.font.color.rgb = RGBColor(0, 70, 140)

    # 2.1 Tìm hiểu ReactJS
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.1. Tìm hiểu ReactJS")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_react1 = doc.add_paragraph()
    p_react1.paragraph_format.first_line_indent = Inches(0.5)
    p_react1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_react1.add_run(
        "Để đáp ứng định hướng phát triển các giao diện tương tác thời gian thực tại công ty, sinh viên đã nghiên cứu sâu về thư viện ReactJS. "
        "Những kiến thức nền tảng đã tiếp cận bao gồm:\n"
        "• Cơ chế Virtual DOM (DOM ảo) & Thuật toán đối chiếu (Diffing): Giúp ứng dụng chỉ cập nhật những node giao diện thực sự có biến đổi trạng thái "
        "(state), loại bỏ hoàn toàn hiện tượng render lại toàn trang, rất phù hợp khi hiển thị bảng tra cứu chứa hàng nghìn dòng hóa đơn.\n"
        "• Tư duy phân rã Component: Tổ chức giao diện thành các khối độc lập (Header, FilterBox, TableList, MetricCard, PreviewModal), "
        "tăng tối đa khả năng tái sử dụng mã nguồn và dễ bảo trì.\n"
        "• Quản lý trạng thái với React Hooks: Nắm vững và thực hành `useState`, `useEffect` trong việc gọi API không đồng bộ, `useContext` để chia sẻ "
        "trạng thái công ty đang chọn trên toàn hệ thống.\n"
        "• Tương quan giữa ReactJS và ASP.NET MVC Razor: Nhận biết rõ ưu điểm của mô hình Server-Side Rendering (Razor) trong việc bảo mật, SEO và tích hợp "
        "nhanh với backend C#, kết hợp với tính năng dynamic của Client-Side JavaScript (AJAX/Fetch) để tạo ra trải nghiệm người dùng mượt mà nhất."
    )

    # 2.2 ASP.NET Web API
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.2. ASP.NET Web API")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_api1 = doc.add_paragraph()
    p_api1.paragraph_format.first_line_indent = Inches(0.5)
    p_api1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_api1.add_run(
        "Nhằm phối hợp hiệu quả với bạn phụ trách Backend (Trương Bảo Duy), sinh viên đã tìm hiểu kỹ về cơ chế hoạt động của ASP.NET Core Web API:\n"
        "• Mô hình truyền nhận dữ liệu RESTful API: Sử dụng các phương thức HTTP (GET, POST, PUT, DELETE), cấu trúc URL chuẩn và định dạng dữ liệu JSON.\n"
        "• Xử lý Model Binding & Data Validation: Hiểu cách Backend tiếp nhận các tham số lọc (InvoiceFilterViewModel) từ Frontend để gửi dữ liệu phù hợp.\n"
        "• Bảo mật và chống tấn công CSRF: Cơ chế truyền Anti-Forgery Token trong phần Headers của các yêu cầu AJAX (`RequestVerificationToken`) "
        "giúp bảo vệ an toàn cho các tác vụ thay đổi dữ liệu như tạo công ty, chuyển đổi công ty hoặc gửi phản hồi."
    )

    # 2.3 Nhiệm vụ được giao trong đề tài
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.3. Nhiệm vụ được giao trong đề tài (Phân công chi tiết cho Lê Ngọc Kim Ngân)")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_duty_intro = doc.add_paragraph()
    p_duty_intro.paragraph_format.first_line_indent = Inches(0.5)
    p_duty_intro.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_duty_intro.add_run(
        "Căn cứ vào bảng phân công chi tiết dự án InvoiceManager (bắt đầu từ 05/10/2026), sinh viên Lê Ngọc Kim Ngân đảm nhận 100% "
        "khối lượng công việc Frontend với các nhiệm vụ trọng tâm sau:"
    )

    ngan_duties = [
        ("Xây dựng toàn bộ hệ thống Giao diện MVC Razor Views & HTML/CSS/JS/Bootstrap 5: ",
         "Thiết kế kiến trúc Layout tổng thể (`_Layout.cshtml`), cấu trúc điều hướng chuyên nghiệp theo chuẩn Nghị định 123/2020/NĐ-CP & Thông tư 78/2021/TT-BTC. "
         "Ứng dụng Bootstrap 5 kết hợp hệ thống màu thương hiệu hiện đại (#1d4ed8 / #1e3a8a), tối ưu hóa trải nghiệm người dùng, đảm bảo hiển thị sắc nét "
         "trên mọi độ phân giải màn hình."),

        ("Thiết kế Bảng điều khiển tài chính (Dashboard) & Biểu đồ Chart.js: ",
         "Xây dựng khối 5 thẻ chỉ số tài chính (Financial Metric Cards) hiển thị tức thì: Tổng số hóa đơn, Số hóa đơn có mã CQT / không có mã CQT, "
         "Tổng tiền chưa thuế, Tiền thuế GTGT và Thẻ nổi bật (Hero Card) Tổng tiền thanh toán. "
         "Tích hợp thư viện Chart.js để vẽ các biểu đồ động: Biểu đồ cột so sánh tiền hàng & tiền thuế theo tháng; Biểu đồ tròn cơ cấu thuế suất (0%, 5%, 8%, 10%); "
         "bảng xếp hạng Top nhà cung cấp/khách hàng lớn nhất."),

        ("Thiết kế Offcanvas Filter Drawer thông minh: ",
         "Xây dựng ngăn kéo bộ lọc di động (Offcanvas Drawer) trượt mượt mà trên màn hình điện thoại và máy tính bảng, cho phép kế toán lọc linh hoạt "
         "theo khoảng ngày, trạng thái rủi ro, trạng thái đối soát mà không làm vỡ bố cục giao diện bảng dữ liệu chính."),

        ("Phát triển Giao diện chuyển đổi nhanh Multi-Tenant trên thanh Header: ",
         "Xây dựng Menu Dropdown chọn công ty ở góc phải trên cùng màn hình. Tích hợp ô tìm kiếm tức thì theo tên công ty hoặc mã số thuế, "
         "đánh dấu công ty đang kích hoạt bằng nền xanh (#dbeafe) và chữ xanh đậm (#1d4ed8). Modal 'Thêm công ty / Hộ kinh doanh mới' hỗ trợ 2 tab linh hoạt "
         "và tự động điền thông tin doanh nghiệp khi nhập MST."),

        ("Thiết kế UI Quản lý tài khoản thuế & Trung tâm Import: ",
         "Thiết kế giao diện trung tâm Nhập & Đồng bộ hóa đơn (Import Center): Hỗ trợ tab lấy dữ liệu từ Cổng Thuế và tab tải lên tệp XML/ZIP/Excel. "
         "Tích hợp tính năng cào thông tin doanh nghiệp tức thời (1-Click Crawl) hiển thị thẻ xem trước (Preview Card) trực quan."),

        ("Xây dựng UI/UX Feedback & Quản trị người dùng: ",
         "Thiết kế Modal gửi báo lỗi/yêu cầu tính năng (`_FeedbackModal`) thân thiện. Thiết kế giao diện phân quyền rành mạch giữa tài khoản Admin công ty "
         "(ẩn nút thêm công ty, chỉ hiển thị đúng công ty của mình) và tài khoản Kế toán (hiển thị đầy đủ quyền quản lý đa công ty)."),

        ("Kiểm thử luồng người dùng (User Testing & UAT): ",
         "Thực hiện kiểm thử tương thích đa trình duyệt (Chrome, Edge, Firefox), kiểm thử Responsive trên nhiều độ phân giải, "
         "tối ưu hóa tốc độ tải trang và đảm bảo quy trình thao tác của nhân viên kế toán đạt độ thuận tiện cao nhất.")
    ]

    for title, desc in ngan_duties:
        p_d = doc.add_paragraph()
        p_d.paragraph_format.first_line_indent = Inches(0.5)
        p_d.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        r_dt = p_d.add_run("• " + title)
        r_dt.font.bold = True
        p_d.add_run(desc)

    # 2.4 Giao diện các màn hình làm việc
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.4. Giao diện các màn hình làm việc (Chi tiết các màn hình do Kim Ngân thiết kế)")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_screens_intro = doc.add_paragraph()
    p_screens_intro.paragraph_format.first_line_indent = Inches(0.5)
    p_screens_intro.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_screens_intro.add_run(
        "Dưới đây là chi tiết các màn hình làm việc chính do sinh viên Lê Ngọc Kim Ngân trực tiếp thiết kế và triển khai:"
    )

    screens = [
        ("Màn hình Đăng nhập (Login Screen): ", 
         "Thiết kế nền gradient tối trang nhã (Dark Slate to Deep Blue). Bố cục tập trung vào form đăng nhập an toàn, "
         "cung cấp tùy chọn 'Ghi nhớ đăng nhập 30 ngày', huy hiệu bảo mật chuẩn CQT và các nút đăng nhập nhanh tài khoản mẫu. "
         "Giao diện đã được tinh gọn loại bỏ các mục chọn công ty bên ngoài để đảm bảo tính bảo mật dữ liệu doanh nghiệp."),

        ("Thanh Header & Dropdown Chuyển Đổi Nhanh Multi-Tenant: ", 
         "Nằm cố định ở góc phải thanh điều hướng Header. Hiển thị tên công ty đang kích hoạt kèm icon người dùng. "
         "Khi nhấp mở dropdown, có thanh tìm kiếm nhanh tức thì, danh sách công ty đã lưu được đánh dấu trực quan, "
         "và nút '+ Thêm công ty / Hộ kinh doanh' ở dưới cùng (chỉ hiển thị cho tài khoản Kế toán)."),

        ("Modal Thêm Công Ty / Hộ Kinh Doanh Mới Chuẩn FDI: ", 
         "Thiết kế 2 nút tab chuyển đổi: 'Công ty / Doanh nghiệp' và 'Hộ kinh doanh'. Bố cục 6 ô nhập liệu đối xứng (MST, Tên gợi nhớ, "
         "Tên kế toán, Tên công ty, Tên giám đốc, Địa chỉ) kèm tính năng tự động tra cứu dữ liệu Cổng Thuế và 2 khối liên kết tài khoản HĐĐT / eTax."),

        ("Bảng Điều Khiển Tài Chính (Dashboard Screen) với Chart.js: ", 
         "Bao gồm cụm 5 thẻ chỉ số tài chính (Tổng HĐ, HĐ có mã/không mã, Chưa thuế, Thuế, Tổng thanh toán). "
         "Tích hợp 2 biểu đồ Chart.js: Biểu đồ cột kép so sánh doanh thu và thuế theo tháng; Biểu đồ Donut phân tích cơ cấu thuế suất (0%, 5%, 8%, 10%), "
         "giúp ban lãnh đạo và kế toán trưởng nắm bắt ngay bức tranh tài chính."),

        ("Màn hình Quản Lý & Tra Cứu Hóa Đơn (Invoice Management Screen): ", 
         "Giao diện làm việc trọng tâm của kế toán: Tab chuyển đổi Hóa đơn Mua vào / Bán ra, bộ lọc thời gian tiện dụng, ô tìm kiếm toàn diện "
         "và bảng hiển thị chi tiết hóa đơn. Các hóa đơn có rủi ro được gắn huy hiệu màu vàng/đỏ cảnh báo tức thời."),

        ("Ngăn Kéo Bộ Lọc Di Động (Offcanvas Filter Drawer): ", 
         "Trên các thiết bị màn hình nhỏ, bộ lọc được thu gọn thành nút bấm mở ngăn kéo trượt (Offcanvas) từ cạnh màn hình, "
         "giúp người dùng lọc đầy đủ các tiêu chí mà bảng dữ liệu không bị thu hẹp diện tích."),

        ("Cửa Sổ Modal Xem Trước Hóa Đơn PDF (PDF Preview Modal): ", 
         "Cửa sổ xem trước bản thể hiện hóa đơn điện tử sắc nét, đầy đủ hoa văn, thông tin 2 bên, bảng hàng hóa, chữ ký số. "
         "Tích hợp thanh công cụ: In trực tiếp ra máy in văn phòng, Tải PDF gốc, Tải file XML gốc và xem chi tiết."),

        ("Giao Diện Trung Tâm Import & Cào Dữ Liệu Thuế: ", 
         "Thiết kế 2 tab rõ ràng: Đồng bộ trực tiếp từ Cổng Thuế và Tải lên tệp XML/ZIP/Excel. "
         "Tích hợp ô cào thông tin MST 1-click có hiển thị thẻ xem trước (Preview Card) trực quan trước khi lưu vào hệ thống."),

        ("Modal Tiếp Nhận Phản Hồi (Feedback Modal) & Phân Quyền: ", 
         "Giao diện tiếp nhận báo lỗi/góp ý từ người dùng gửi trực tiếp về hệ thống kèm chụp trạng thái. "
         "Giao diện tự động thích ứng theo vai trò: Admin công ty chỉ nhìn thấy công ty của mình, Kế toán nhìn thấy toàn bộ công ty.")
    ]

    for title, desc in screens:
        p_s = doc.add_paragraph()
        p_s.paragraph_format.first_line_indent = Inches(0.5)
        p_s.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        r_st = p_s.add_run("• " + title)
        r_st.font.bold = True
        p_s.add_run(desc)

    doc.add_page_break()

    # -------------------------------------------------------------
    # CHƯƠNG 3
    # -------------------------------------------------------------
    h_c3 = doc.add_paragraph()
    r_c3 = h_c3.add_run("CHƯƠNG 3: KẾT LUẬN")
    r_c3.font.size = Pt(15)
    r_c3.font.bold = True
    r_c3.font.color.rgb = RGBColor(0, 32, 96)

    # 1. Những thuận lợi và khó khăn
    h_3_1 = doc.add_paragraph()
    r_3_1 = h_3_1.add_run("1. Những thuận lợi và khó khăn trong công việc")
    r_3_1.font.size = Pt(14)
    r_3_1.font.bold = True
    r_3_1.font.color.rgb = RGBColor(0, 70, 140)

    # 1.1 Thuận lợi
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("1.1. Thuận lợi")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_adv = doc.add_paragraph()
    p_adv.paragraph_format.first_line_indent = Inches(0.5)
    p_adv.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_adv.add_run(
        "Trong suốt quá trình thực tập tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN, sinh viên đã có được nhiều điều kiện thuận lợi:\n"
        "• Được sự chỉ dẫn nhiệt tình, tạo điều kiện tối đa của Ban Giám đốc và các anh/chị kỹ sư giàu kinh nghiệm tại công ty.\n"
        "• Có sự phối hợp ăn ý, hỗ trợ kỹ thuật kịp thời từ bạn Trương Bảo Duy (phụ trách Backend), giúp việc kết nối dữ liệu API diễn ra thông suốt.\n"
        "• Thư viện giao diện Bootstrap 5 và Chart.js có tài liệu đầy đủ, dễ tùy biến và hỗ trợ tốt cho việc xây dựng giao diện hiện đại.\n"
        "• Môi trường làm việc tại GNN Software thực tế, năng động, giúp sinh viên hiểu rõ quy trình làm phần mềm cho khách hàng doanh nghiệp."
    )

    # 1.2 Khó khăn
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("1.2. Khó khăn")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_diff = doc.add_paragraph()
    p_diff.paragraph_format.first_line_indent = Inches(0.5)
    p_diff.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_diff.add_run(
        "Bên cạnh thuận lợi, sinh viên cũng đối mặt với một số thử thách trong vai trò Frontend Developer:\n"
        "• Dữ liệu hóa đơn có nhiều trường thông tin phức tạp (tên hàng dài, số tiền lớn, nhiều mức thuế suất), đòi hỏi thiết kế bảng biểu "
        "phải căn chỉnh khéo léo để không bị vỡ layout trên các màn hình có độ phân giải hạn chế.\n"
        "• Việc tối ưu hiệu năng hiển thị danh sách hóa đơn lớn kết hợp các hiệu ứng động của Chart.js đòi hỏi phải tối ưu mã JavaScript "
        "để tránh gây giật lag trình duyệt.\n"
        "• Phải nghiên cứu kỹ quy chuẩn giao diện phần mềm kế toán để thiết kế trải nghiệm người dùng (UX) vừa hiện đại vừa thân thuộc với thói quen của kế toán viên."
    )

    # 2. Kết quả đạt được và hướng phát triển
    h_3_2 = doc.add_paragraph()
    r_3_2 = h_3_2.add_run("2. Kết quả đạt được và hướng phát triển")
    r_3_2.font.size = Pt(14)
    r_3_2.font.bold = True
    r_3_2.font.color.rgb = RGBColor(0, 70, 140)

    p_res1 = doc.add_paragraph()
    p_res1.paragraph_format.first_line_indent = Inches(0.5)
    p_res1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_res1.add_run(
        "2.1. Kết quả đạt được:\n"
        "Sau thời gian nỗ lực thực tập và hoàn thành nhiệm vụ được giao trong dự án InvoiceManager (từ 05/10/2026):\n"
        "1. Hoàn thiện 100% hệ thống giao diện Frontend gồm: MVC Razor Views, Dashboard tài chính với Chart.js, Offcanvas Filter Drawer, "
        "Dropdown chuyển đổi nhanh Multi-Tenant trên Header, UI quản lý tài khoản thuế & trang Import, và UI/UX Feedback.\n"
        "2. Đảm bảo giao diện đạt chuẩn Responsive, tương thích mượt mà trên Desktop, Laptop, Tablet và Smartphone.\n"
        "3. Phối hợp nhịp nhàng với Backend hoàn thiện cơ chế phân quyền bảo mật: Admin công ty chỉ xem đúng công ty của mình, Kế toán quản lý toàn diện đa công ty.\n"
        "4. Bản thân sinh viên nâng cao vượt bậc kỹ năng lập trình Frontend thực chiến, tư duy thiết kế UI/UX và tác phong làm việc chuyên nghiệp."
    )

    p_res2 = doc.add_paragraph()
    p_res2.paragraph_format.first_line_indent = Inches(0.5)
    p_res2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_res2.add_run(
        "2.2. Hướng phát triển của đề tài:\n"
        "• Nâng cấp giao diện hỗ trợ chế độ Dark Mode (Giao diện tối) giúp bảo vệ mắt cho kế toán khi làm việc ban đêm.\n"
        "• Bổ sung tính năng tùy biến vị trí các biểu đồ trên Dashboard (Drag & Drop Dashboard Widgets) theo nhu cầu cá nhân hóa của người dùng.\n"
        "• Tích hợp tính năng phím tắt thông minh (Hotkeys) giúp nhân viên kế toán duyệt và chuyển hóa đơn siêu tốc không cần dùng chuột."
    )

    doc.add_page_break()

    # -------------------------------------------------------------
    # TÀI LIỆU THAM KHẢO
    # -------------------------------------------------------------
    h_ref = doc.add_paragraph()
    h_ref.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_ref = h_ref.add_run("TÀI LIỆU THAM KHẢO")
    r_ref.font.size = Pt(16)
    r_ref.font.bold = True
    r_ref.font.color.rgb = RGBColor(0, 32, 96)

    references = [
        "Chính phủ nước Cộng hòa Xã hội Chủ nghĩa Việt Nam (2020), Nghị định số 123/2020/NĐ-CP Quy định về hóa đơn, chứng từ.",
        "Bộ Tài chính (2021), Thông tư số 78/2021/TT-BTC Hướng dẫn thực hiện một số điều của Luật Quản lý thuế, Nghị định số 123/2020/NĐ-CP.",
        "Bootstrap Core Team (2024), Bootstrap 5 Documentation & Responsive Grid System, getbootstrap.com.",
        "Chart.js Community (2024), Chart.js – Simple yet flexible JavaScript charting library for designers & developers, chartjs.org.",
        "Microsoft Corporation (2024), ASP.NET Core MVC & Razor Views Documentation, Microsoft Learn.",
        "Meta Platforms, Inc. (2024), React Documentation – The library for web and native user interfaces, React.dev.",
        "Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (2026), Tài liệu phân công dự án InvoiceManager và quy chuẩn thiết kế UI/UX nội bộ, GNN Software."
    ]

    for idx, ref in enumerate(references, 1):
        p_r = doc.add_paragraph()
        p_r.paragraph_format.first_line_indent = Inches(0.5)
        p_r.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p_r.add_run(f"[{idx}] {ref}")

    # Save document
    doc.save(output_path)
    print(f"Report successfully generated at: {output_path}")

if __name__ == "__main__":
    out_dir = r"d:\Itern\QuanLyFile"
    out_file = os.path.join(out_dir, "Bao_Cao_Thuc_Tap_Le_Ngoc_Kim_Ngan_Frontend.docx")
    build_internship_report(out_file)
