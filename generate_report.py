# -*- coding: utf-8 -*-
"""
Script to generate standard university internship report in docx format.
Organization: Viện Cơ học và Tin học Ứng dụng (IAMI - VAST)
Topic: Phân tích, thiết kế giao diện người dùng, trang quản trị,
       hiển thị hóa đơn điện tử dạng PDF và Template Excel chuẩn xuất dữ liệu
"""
import os
import docx
from docx import Document
from docx.shared import Inches, Pt, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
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

    # Set page margins: Top 2cm, Bottom 2cm, Left 3cm, Right 2cm (Standard Vietnamese thesis/report)
    sections = doc.sections
    for section in sections:
        section.top_margin = Inches(0.79)     # 2.0 cm
        section.bottom_margin = Inches(0.79)  # 2.0 cm
        section.left_margin = Inches(1.18)    # 3.0 cm
        section.right_margin = Inches(0.79)   # 2.0 cm

    # Base styles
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
    r = cover_p1.add_run("VIỆN HÀN LÂM KHOA HỌC VÀ CÔNG NGHỆ VIỆT NAM\nVIỆN CƠ HỌC VÀ TIN HỌC ỨNG DỤNG\n***")
    r.font.size = Pt(13)
    r.font.bold = True
    r.font.color.rgb = RGBColor(0, 32, 96)

    doc.add_paragraph().paragraph_format.space_after = Pt(40)

    p_report = doc.add_paragraph()
    p_report.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_rep = p_report.add_run("BÁO CÁO THỰC TẬP TỐT NGHIỆP\n")
    r_rep.font.size = Pt(22)
    r_rep.font.bold = True
    r_rep.font.color.rgb = RGBColor(192, 0, 0)

    p_topic = doc.add_paragraph()
    p_topic.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_top_lbl = p_topic.add_run("ĐỀ TÀI:\n")
    r_top_lbl.font.size = Pt(14)
    r_top_lbl.font.bold = True
    
    r_top = p_topic.add_run("NGHIÊN CỨU, THIẾT KẾ GIAO DIỆN VÀ PHÁT TRIỂN HỆ THỐNG QUẢN LÝ HÓA ĐƠN ĐIỆN TỬ, TRANG QUẢN TRỊ, HIỂN THỊ HÓA ĐƠN PDF VÀ XUẤT DỮ LIỆU EXCEL CHUẨN")
    r_top.font.size = Pt(15)
    r_top.font.bold = True
    r_top.font.color.rgb = RGBColor(0, 70, 140)

    doc.add_paragraph().paragraph_format.space_after = Pt(50)

    # Info table on cover
    p_info = doc.add_paragraph()
    p_info.paragraph_format.left_indent = Inches(1.2)
    p_info.paragraph_format.line_spacing = 1.3
    p_info.paragraph_format.space_after = Pt(4)

    r_info = p_info.add_run(
        "Đơn vị thực tập:      Viện Cơ học và Tin học Ứng dụng (IAMI)\n"
        "Chuyên ngành:          Kỹ thuật Phần mềm / Công nghệ Thông tin\n"
        "Cán bộ hướng dẫn:    TS. Nghiên cứu viên / Kỹ sư hướng dẫn tại Viện\n"
        "Sinh viên thực hiện:   Sinh viên Thực tập\n"
        "Thời gian thực tập:     Từ tháng 09/2026 đến tháng 11/2026\n"
    )
    r_info.font.size = Pt(13)

    doc.add_paragraph().paragraph_format.space_after = Pt(60)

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
        "Lời đầu tiên, em xin gửi lời cảm ơn chân thành và sâu sắc nhất đến Ban Lãnh đạo Viện Cơ học và Tin học Ứng dụng "
        "(thuộc Viện Hàn lâm Khoa học và Công nghệ Việt Nam) cùng toàn thể các thầy cô, các anh chị nghiên cứu viên, kỹ sư tại Viện "
        "đã tạo điều kiện thuận lợi, tiếp nhận và hỗ trợ em trong suốt quá trình thực tập tại đơn vị."
    )

    p_th2 = doc.add_paragraph()
    p_th2.paragraph_format.first_line_indent = Inches(0.5)
    p_th2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th2.add_run(
        "Đặc biệt, em xin gửi lời tri ân sâu sắc đến Cán bộ hướng dẫn tại Viện Cơ học và Tin học Ứng dụng, người đã tận tình chỉ bảo, "
        "định hướng phương pháp nghiên cứu khoa học, truyền đạt những kiến thức chuyên môn quý báu về kiến trúc phần mềm, "
        "quy chuẩn quản trị hệ thống dữ liệu lớn và chia sẻ kinh nghiệm thực tiễn để em có thể hoàn thành tốt các công việc được giao."
    )

    p_th3 = doc.add_paragraph()
    p_th3.paragraph_format.first_line_indent = Inches(0.5)
    p_th3.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th3.add_run(
        "Mặc dù đã có nhiều cố gắng trong việc nghiên cứu và xây dựng hệ thống, song do thời gian và kiến thức còn hạn chế nên báo cáo không thể "
        "tránh khỏi những thiếu sót. Em rất mong nhận được những lời nhận xét, góp ý chân thành từ quý thầy cô và các cán bộ hướng dẫn "
        "để đồ án ngày càng hoàn thiện hơn."
    )

    p_th_sign = doc.add_paragraph()
    p_th_sign.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    r_sign = p_th_sign.add_run("Sinh viên thực hiện\n(Ký và ghi rõ họ tên)")
    r_sign.font.italic = True

    doc.add_page_break()

    # -------------------------------------------------------------
    # MỤC LỤC
    # -------------------------------------------------------------
    h_toc = doc.add_paragraph()
    h_toc.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_toc = h_toc.add_run("MỤC LỤC")
    r_toc.font.size = Pt(16)
    r_toc.font.bold = True
    r_toc.font.color.rgb = RGBColor(0, 32, 96)

    toc_items = [
        ("LỜI CẢM ƠN", "2"),
        ("MỤC LỤC", "3"),
        ("DANH MỤC TỪ VIẾT TẮT", "4"),
        ("LỜI MỞ ĐẦU", "5"),
        ("CHƯƠNG 1: TỔNG QUAN VỀ VIỆN CƠ HỌC VÀ TIN HỌC ỨNG DỤNG", "6"),
        ("    1. Thông tin về đơn vị thực tập", "6"),
        ("    2. Trụ sở làm việc của Viện", "7"),
        ("CHƯƠNG 2: NỘI DUNG THỰC TẬP", "8"),
        ("    1. Thông tin về vị trí tham gia thực tập", "8"),
        ("        1.1. Vị trí thực tập", "8"),
        ("        1.2. Đặc điểm yêu cầu", "8"),
        ("        1.3. Cơ cấu tổ chức", "9"),
        ("    2. Công việc thực tập", "10"),
        ("        2.1. Tìm hiểu ReactJS", "10"),
        ("        2.2. ASP.NET Web API", "12"),
        ("        2.3. Nhiệm vụ được giao trong đề tài", "14"),
        ("        2.4. Giao diện các màn hình làm việc", "19"),
        ("CHƯƠNG 3: KẾT LUẬN", "23"),
        ("    1. Những thuận lợi và khó khăn trong công việc", "23"),
        ("        1.1. Thuận lợi", "23"),
        ("        1.2. Khó khăn", "23"),
        ("    2. Kết quả đạt được và hướng phát triển", "24"),
        ("TÀI LIỆU THAM KHẢO", "26"),
    ]

    for item, page in toc_items:
        p_t = doc.add_paragraph()
        p_t.paragraph_format.space_after = Pt(3)
        p_t.paragraph_format.line_spacing = 1.15
        r_item = p_t.add_run(item)
        r_dots = p_t.add_run(" " + "." * (85 - len(item) * 1) + " ")
        r_dots.font.color.rgb = RGBColor(150, 150, 150)
        r_page = p_t.add_run(page)
        r_page.font.bold = True

    doc.add_page_break()

    # -------------------------------------------------------------
    # DANH MỤC TỪ VIẾT TẮT
    # -------------------------------------------------------------
    h_abbr = doc.add_paragraph()
    h_abbr.alignment = WD_ALIGN_PARAGRAPH.CENTER
    r_ab = h_abbr.add_run("DANH MỤC THUẬT NGỮ VÀ TỪ VIẾT TẮT")
    r_ab.font.size = Pt(16)
    r_ab.font.bold = True
    r_ab.font.color.rgb = RGBColor(0, 32, 96)

    table_abbr = doc.add_table(rows=1, cols=3)
    table_abbr.alignment = WD_TABLE_ALIGNMENT.CENTER
    table_abbr.autofit = False

    hdr_cells = table_abbr.rows[0].cells
    hdr_cells[0].text = "STT"
    hdr_cells[1].text = "Thuật ngữ / Viết tắt"
    hdr_cells[2].text = "Ý nghĩa / Định nghĩa chi tiết"
    for cell in hdr_cells:
        set_cell_background(cell, "002060")
        set_cell_margins(cell, top=120, bottom=120, left=150, right=150)
        for p in cell.paragraphs:
            for r in p.runs:
                r.font.bold = True
                r.font.color.rgb = RGBColor(255, 255, 255)

    abbr_data = [
        ("1", "IAMI", "Institute of Applied Mechanics and Informatics (Viện Cơ học và Tin học Ứng dụng)"),
        ("2", "VAST", "Vietnam Academy of Science and Technology (Viện Hàn lâm Khoa học và Công nghệ Việt Nam)"),
        ("3", "HĐĐT", "Hóa đơn điện tử (theo quy định tại Nghị định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC)"),
        ("4", "CQT", "Cơ quan Thuế (Tổng cục Thuế)"),
        ("5", "MST", "Mã số thuế của doanh nghiệp hoặc hộ kinh doanh"),
        ("6", "API", "Application Programming Interface (Giao diện lập trình ứng dụng)"),
        ("7", "RESTful API", "Tiêu chuẩn kiến trúc thiết kế dịch vụ web truyền nhận dữ liệu HTTP/JSON"),
        ("8", "SPA", "Single Page Application (Ứng dụng web trang đơn - ReactJS)"),
        ("9", "EF Core", "Entity Framework Core (Framework ORM kết nối cơ sở dữ liệu trên nền .NET)"),
        ("10", "UI/UX", "User Interface / User Experience (Giao diện người dùng / Trải nghiệm người dùng)"),
        ("11", "PDF", "Portable Document Format (Định dạng tài liệu số chuẩn in ấn và lưu trữ)"),
        ("12", "XML", "Extensible Markup Language (Định dạng dữ liệu chuẩn của hóa đơn điện tử gốc CQT)"),
        ("13", "DI", "Dependency Injection (Mẫu thiết kế tiêm phụ thuộc trong ASP.NET Core)"),
    ]

    for stt, code, desc in abbr_data:
        row = table_abbr.add_row()
        c0, c1, c2 = row.cells
        c0.text = stt
        c1.text = code
        c2.text = desc
        c0.paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.CENTER
        c1.paragraphs[0].runs[0].font.bold = True
        set_cell_margins(c0)
        set_cell_margins(c1)
        set_cell_margins(c2)

    set_table_borders(table_abbr)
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
        "Trong bối cảnh chuyển đổi số quốc gia đang diễn ra mạnh mẽ, việc ứng dụng công nghệ thông tin vào quản lý tài chính "
        "kế toán và thủ tục hành chính thuế là xu hướng tất yếu của mọi doanh nghiệp và hộ kinh doanh. Kể từ khi Nghị định 123/2020/NĐ-CP "
        "và Thông tư 78/2021/TT-BTC có hiệu lực, 100% doanh nghiệp và tổ chức kinh tế tại Việt Nam đã chuyển đổi bắt buộc sang sử dụng "
        "Hóa đơn điện tử (HĐĐT). Số lượng hóa đơn phát sinh hàng ngày là vô cùng lớn, đặt ra bài toán cấp thiết về việc thu thập, lưu trữ, "
        "tra cứu, kiểm tra tính hợp pháp và trích xuất dữ liệu kế toán một cách tự động, chính xác và bảo mật.",

        "Xuất phát từ nhu cầu thực tiễn đó, trong đợt thực tập tốt nghiệp tại Viện Cơ học và Tin học Ứng dụng (IAMI), em đã được giao "
        "đề tài: 'Nghiên cứu, thiết kế giao diện và phát triển hệ thống quản lý hóa đơn điện tử, trang quản trị, hiển thị hóa đơn PDF "
        "và xuất dữ liệu Excel chuẩn'. Hệ thống hướng tới việc hỗ trợ tối đa cho nhân viên kế toán và ban lãnh đạo trong việc đồng bộ hóa đơn "
        "trực tiếp từ cổng Tổng cục Thuế, quản lý đa công ty/hộ kinh doanh, trực quan hóa trạng thái rủi ro của hóa đơn, hiển thị trực quan "
        "bản thể hiện PDF và xuất khẩu báo cáo theo các biểu mẫu chuẩn mực nhất phục vụ công tác thanh quyết toán thuế.",

        "Báo cáo thực tập này phản ánh toàn bộ quá trình tìm hiểu công nghệ (ReactJS, ASP.NET Web API), phân tích yêu cầu nghiệp vụ, "
        "thiết kế hệ thống, lập trình giao diện người dùng, xây dựng trang quản trị và phát triển các tính năng cốt lõi bao gồm hiển thị "
        "hóa đơn PDF và trích xuất Excel chuẩn kế toán."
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
    r_c1 = h_c1.add_run("CHƯƠNG 1: TỔNG QUAN VỀ VIỆN CƠ HỌC VÀ TIN HỌC ỨNG DỤNG")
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
        "Viện Cơ học và Tin học Ứng dụng (tên giao dịch quốc tế: Institute of Applied Mechanics and Informatics – IAMI) "
        "là cơ quan nghiên cứu khoa học trực thuộc Viện Hàn lâm Khoa học và Công nghệ Việt Nam (VAST) – cơ quan nghiên cứu khoa học "
        "tự nhiên và phát triển công nghệ hàng đầu của Nhà nước Việt Nam."
    )

    p_c1_2 = doc.add_paragraph()
    p_c1_2.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_2.add_run(
        "Viện Cơ học và Tin học Ứng dụng được thành lập với mục tiêu đẩy mạnh nghiên cứu cơ bản, nghiên cứu ứng dụng và triển khai công nghệ "
        "trong các lĩnh vực Cơ học, Tin học, Tự động hóa, Cơ điện tử và Chuyển đổi số. Viện đóng vai trò là cầu nối quan trọng giữa các "
        "nghiên cứu lý thuyết mang tính hàn lâm với các giải pháp công nghệ phục vụ trực tiếp cho sản xuất, quản trị kinh tế và đời sống xã hội."
    )

    p_c1_3 = doc.add_paragraph()
    p_c1_3.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_3.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_3.add_run(
        "Chức năng và nhiệm vụ chủ yếu của Viện bao gồm:\n"
        "• Nghiên cứu khoa học và phát triển công nghệ trong các lĩnh vực: Cơ học ứng dụng, Kỹ thuật tính toán, Công nghệ thông tin, "
        "Xử lý dữ liệu lớn, Trí tuệ nhân tạo (AI) và Tự động hóa.\n"
        "• Triển khai ứng dụng các thành tựu khoa học kỹ thuật và chuyển giao công nghệ mới cho các cơ quan quản lý nhà nước, doanh nghiệp "
        "và các tổ chức trong và ngoài nước.\n"
        "• Đào tạo nguồn nhân lực khoa học và công nghệ có trình độ cao (Thạc sĩ, Tiến sĩ) trong các chuyên ngành Cơ học và Công nghệ thông tin.\n"
        "• Thực hiện hợp tác quốc tế về nghiên cứu khoa học và phát triển công nghệ với các trường đại học, viện nghiên cứu uy tín trên thế giới."
    )

    # 2. Trụ sở làm việc của Viện
    h_1_2 = doc.add_paragraph()
    r_1_2 = h_1_2.add_run("2. Trụ sở làm việc của Viện")
    r_1_2.font.size = Pt(14)
    r_1_2.font.bold = True
    r_1_2.font.color.rgb = RGBColor(0, 70, 140)

    p_c1_4 = doc.add_paragraph()
    p_c1_4.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_4.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_4.add_run(
        "Trụ sở chính của Viện Cơ học và Tin học Ứng dụng tọa lạc tại vị trí trung tâm phát triển khoa học và giáo dục:\n"
        "• Địa chỉ trụ sở: Số 291 Điện Biên Phủ, Phường Võ Thị Sáu, Quận 3, Thành phố Hồ Chí Minh.\n"
        "• Website chính thức: http://iami.vast.vn\n"
        "• Đơn vị chủ quản: Viện Hàn lâm Khoa học và Công nghệ Việt Nam (Số 18 Hoàng Quốc Việt, Cầu Giấy, Hà Nội)."
    )

    p_c1_5 = doc.add_paragraph()
    p_c1_5.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_5.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_5.add_run(
        "Cơ sở vật chất của Viện được trang bị đồng bộ và hiện đại với hệ thống các phòng thí nghiệm chuyên ngành, trung tâm máy tính "
        "hiệu năng cao, thư viện điện tử khoa học, phòng hội thảo quốc tế và các phòng phát triển phần mềm chuyên nghiệp. "
        "Môi trường làm việc tại Viện mang tính học thuật cao, cởi mở, sáng tạo và luôn khuyến khích sinh viên thực tập phát huy tối đa "
        "năng lực tư duy logic, nghiên cứu công nghệ mới và thực hành giải quyết bài toán thực tiễn."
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
        "• Chức danh: Thực tập sinh Kỹ thuật Phần mềm / Lập trình viên Web (Software Engineering Intern / Web Developer).\n"
        "• Bộ phận công tác: Phòng Tin học Ứng dụng & Phát triển Phần mềm trực thuộc Viện Cơ học và Tin học Ứng dụng.\n"
        "• Phạm vi trách nhiệm: Tham gia vào toàn bộ vòng đời phát triển phần mềm (SDLC) của dự án Hệ thống Quản lý và Khai thác Hóa đơn Điện tử, "
        "tập trung vào phân tích nghiệp vụ hóa đơn, thiết kế giao diện tương tác (UI/UX), xây dựng trang quản trị hệ thống, xử lý bóc tách XML, "
        "kết xuất trực quan bản thể hiện hóa đơn định dạng PDF và xây dựng module xuất dữ liệu bảng kê Excel theo chuẩn mực kế toán."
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
        "Để đáp ứng tốt nhiệm vụ tại đơn vị nghiên cứu và phát triển phần mềm chuyên nghiệp, vị trí thực tập đòi hỏi các tiêu chuẩn:\n"
        "1. Kiến thức chuyên môn: Nắm vững cấu trúc dữ liệu và giải thuật, lập trình hướng đối tượng (OOP), kiến trúc ứng dụng Web đa tầng (N-tier architecture), "
        "RESTful API và các cơ sở dữ liệu quan hệ (SQL Server, PostgreSQL, SQLite).\n"
        "2. Kỹ năng lập trình Frontend: Có kinh nghiệm xây dựng giao diện hiện đại với HTML5/CSS3, JavaScript (ES6+), Bootstrap 5, tìm hiểu sâu về ReactJS "
        "để ứng dụng vào thiết kế giao diện tương tác động và trực quan hóa dữ liệu.\n"
        "3. Kỹ năng lập trình Backend: Thành thạo ngôn ngữ C# và nền tảng ASP.NET Core Web API / ASP.NET Core MVC, hiểu rõ cơ chế Dependency Injection (DI), "
        "Entity Framework Core, LINQ và bảo mật ứng dụng web.\n"
        "4. Kỹ năng phân tích nghiệp vụ: Khả năng đọc hiểu tài liệu kỹ thuật, chuẩn hóa dữ liệu XML theo thông điệp chuẩn của Tổng cục Thuế, hiểu các biểu mẫu "
        "kế toán tài chính theo thông tư, nghị định hiện hành.\n"
        "5. Tác phong làm việc: Có tinh thần kỷ luật cao, chủ động nghiên cứu tài liệu, giải quyết vấn đề độc lập kết hợp làm việc nhóm hiệu quả."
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
        "Cơ cấu tổ chức tại bộ phận thực tập được thiết kế khoa học nhằm đảm bảo chất lượng nghiên cứu và phát triển dự án:\n"
        "• Ban Lãnh đạo Viện: Định hướng chiến lược nghiên cứu, phê duyệt các đề tài và chương trình phát triển công nghệ cao.\n"
        "• Trưởng phòng Tin học Ứng dụng: Quản lý chung các dự án phần mềm, phân bổ nguồn lực và kiểm duyệt tiến độ các giai đoạn phát triển.\n"
        "• Cán bộ hướng dẫn / Senior Software Engineer: Trực tiếp định hướng đề tài, giao việc chi tiết từng tuần, code review và hỗ trợ giải quyết "
        "các vướng mắc kỹ thuật phức tạp (tối ưu hóa truy vấn CSDL, bảo mật mã hóa thông tin tài khoản, xử lý bất đồng bộ).\n"
        "• Nhóm sinh viên thực tập: Nghiên cứu công nghệ chỉ định, phân tích giao diện, triển khai mã nguồn, viết tài liệu kỹ thuật và báo cáo tiến độ."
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
        "Trong giai đoạn đầu của kỳ thực tập, sinh viên đã tiến hành nghiên cứu chuyên sâu về thư viện ReactJS – thư viện JavaScript "
        "mã nguồn mở do Meta (Facebook) phát triển, được sử dụng rộng rãi hàng đầu hiện nay để xây dựng giao diện người dùng (User Interface) "
        "cho các ứng dụng web trang đơn (Single Page Application - SPA). Các nội dung cốt lõi đã nghiên cứu bao gồm:"
    )

    react_points = [
        ("Cơ chế Virtual DOM (DOM ảo): ", "React duy trì một cây Virtual DOM trong bộ nhớ. Khi trạng thái (state) của ứng dụng thay đổi, "
         "React sẽ tính toán sự khác biệt (Diffing Algorithm) giữa cây Virtual DOM mới và cũ, sau đó chỉ cập nhật đúng các nút phần tử thực sự bị thay đổi "
         "trên DOM thật của trình duyệt (Reconciliation). Nhờ đó, hiệu năng render trang web tăng lên vượt bậc, loại bỏ hiện tượng giật lag khi hiển thị bảng dữ liệu hàng ngàn hóa đơn."),
        
        ("Kiến trúc Component-Based: ", "Giao diện được module hóa thành các khối độc lập, có khả năng tái sử dụng cao như: NavigationBar, "
         "CompanyDropdownSelector, InvoiceFilterBar, InvoiceTable, InvoiceSummaryCard, PdfPreviewModal, ExcelExportButton. Mỗi Component đóng gói "
         "logic, trạng thái và giao diện riêng, giúp mã nguồn tường minh, dễ bảo trì và dễ mở rộng."),

        ("JSX (JavaScript XML): ", "Cú pháp cho phép viết mã HTML trực tiếp bên trong JavaScript, kết hợp sức mạnh xử lý logic của JS và tính trực quan "
         "của cây thẻ HTML."),

        ("React Hooks (React 16.8+): ", "Ứng dụng các Functional Component kết hợp Hooks hiện đại:\n"
         "  • useState: Quản lý trạng thái cục bộ của component (danh sách hóa đơn, trạng thái bộ lọc, tiến trình tải dữ liệu).\n"
         "  • useEffect: Xử lý các tác vụ phụ (Side Effects) như gọi API lấy danh sách hóa đơn từ backend, lắng nghe sự kiện lọc ngày tháng, đồng bộ URL parameters.\n"
         "  • useContext & Redux: Quản lý trạng thái toàn cục (Global State) cho phiên làm việc của người dùng và định danh công ty/hộ kinh doanh đang được kích hoạt.\n"
         "  • useMemo, useCallback: Tối ưu hóa việc ghi nhớ các phép tính tổng tiền thuế và ngăn chặn việc re-render các component con không cần thiết."),

        ("Giao tiếp qua RESTful API: ", "Sử dụng thư viện Axios / Fetch API để gửi các HTTP Request (GET, POST, PUT, DELETE) kèm Token xác thực JWT đến máy chủ backend "
         "ASP.NET Web API để lấy dữ liệu JSON và hiển thị mượt mà lên giao diện người dùng.")
    ]

    for title, desc in react_points:
        p_pt = doc.add_paragraph()
        p_pt.paragraph_format.first_line_indent = Inches(0.5)
        p_pt.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        r_t = p_pt.add_run("• " + title)
        r_t.font.bold = True
        p_pt.add_run(desc)

    # 2.2 ASP.NET Web API
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.2. ASP.NET Web API")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_api1 = doc.add_paragraph()
    p_api1.paragraph_format.first_line_indent = Inches(0.5)
    p_api1.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_api1.add_run(
        "Nền tảng backend được nghiên cứu và ứng dụng là ASP.NET Core Web API (.NET 8/9) – một framework hiệu năng cực cao, đa nền tảng "
        "(Cross-platform), được thiết kế tối ưu cho việc xây dựng các dịch vụ web RESTful phân tán và các hệ thống quản trị dữ liệu quy mô doanh nghiệp. "
        "Các kiến trúc và thành phần chính đã tiếp cận gồm:"
    )

    api_points = [
        ("Mô hình kiến trúc Controller - Service - Repository: ", "Tách biệt rõ ràng các tầng trách nhiệm (Separation of Concerns):\n"
         "  • Controller Layer (AccountController, InvoiceController, TaxAccountController, ExportController): Tiếp nhận request, kiểm tra Model Validation, "
         "ủy quyền xử lý và trả về phản hồi chuẩn (JSON hoặc FileStream).\n"
         "  • Service Layer (TaxAccountContext, TaxCodeLookupService, GdtPortalProvider, AuditLogService): Chứa toàn bộ nghiệp vụ lõi về hóa đơn, "
         "tính toán đối soát, mã hóa dữ liệu kết nối thuế, bóc tách cấu trúc XML và tạo tệp Excel.\n"
         "  • Data Access Layer (ApplicationDbContext, EF Core): Tương tác trực tiếp với cơ sở dữ liệu qua các thực thể DbSet."),

        ("Entity Framework Core & LINQ: ", "Sử dụng Code-First Migration để quản lý lược đồ CSDL. Viết các truy vấn LINQ tối ưu với AsNoTracking(), "
         "phân trang (Skip/Take), gom nhóm thống kê doanh số và tiền thuế theo kỳ kế toán, giải quyết triệt để bài toán N+1 Query."),

        ("Cơ chế Dependency Injection (DI): ", "Tất cả các dịch vụ (DbContext, ContextAccessor, TokenProvider, XmlParser, ExcelBuilder) "
         "được đăng ký thông qua IoC Container (Inversion of Control) với các vòng đời thích hợp (Scoped, Transient, Singleton), giúp hệ thống "
         "vô cùng linh hoạt và dễ viết Unit Test."),

        ("Bảo mật và Xác thực (Authentication & Authorization): ", "Hệ thống triển khai kết hợp ASP.NET Core Identity và cơ chế phân quyền dựa trên Role "
         "(Admin, Accountant, Viewer). Sử dụng ICredentialProtector để mã hóa mật khẩu tài khoản thuế và hóa đơn điện tử khi lưu trữ trong cơ sở dữ liệu. "
         "Chống tấn công CSRF thông qua Anti-Forgery Token."),

        ("Xử lý tác vụ nền bất đồng bộ (Hangfire Background Jobs): ", "Tích hợp thư viện Hangfire để thực thi các tác vụ tải và đồng bộ hàng nghìn hóa đơn "
         "từ Tổng cục Thuế chạy ngầm mà không gây nghẽn luồng xử lý chính của người dùng web.")
    ]

    for title, desc in api_points:
        p_pt = doc.add_paragraph()
        p_pt.paragraph_format.first_line_indent = Inches(0.5)
        p_pt.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        r_t = p_pt.add_run("• " + title)
        r_t.font.bold = True
        p_pt.add_run(desc)

    # 2.3 Nhiệm vụ được giao trong đề tài
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.3. Nhiệm vụ được giao trong đề tài")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_duty_intro = doc.add_paragraph()
    p_duty_intro.paragraph_format.first_line_indent = Inches(0.5)
    p_duty_intro.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_duty_intro.add_run(
        "Dựa trên các nghiên cứu về công nghệ và nghiệp vụ quản lý hóa đơn, sinh viên được giao 4 nhiệm vụ cốt lõi trong đề tài "
        "Hệ thống Quản lý Hóa đơn & Kế toán Doanh nghiệp:"
    )

    # 2.3.1 Phân tích và thiết kế giao diện người dùng
    p_sub2 = doc.add_paragraph()
    r_sub2 = p_sub2.add_run("2.3.1. Phân tích và thiết kế giao diện người dùng (UI/UX)")
    r_sub2.font.size = Pt(13)
    r_sub2.font.bold = True
    r_sub2.font.italic = True

    p_ui_detail = doc.add_paragraph()
    p_ui_detail.paragraph_format.first_line_indent = Inches(0.5)
    p_ui_detail.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_ui_detail.add_run(
        "Phân tích hành vi và nhu cầu của nhân viên kế toán khi xử lý khối lượng lớn chứng từ mỗi ngày:\n"
        "• Bố cục giao diện hiện đại, tối giản và thân thiện: Lựa chọn tông màu chủ đạo xanh lam (#1d4ed8 / #1e3a8a) kết hợp nền sáng, "
        "tạo cảm giác chuyên nghiệp, tin cậy và không gây mỏi mắt khi làm việc thời gian dài.\n"
        "• Bảng điều khiển bộ lọc thông minh (Smart Filter Bar): Thiết kế bộ lọc đa tiêu chí gồm: Loại hóa đơn (Mua vào / Bán ra), "
        "kỳ thời gian (Hôm nay, Tháng này, Tháng trước, Quý này hoặc tùy chọn khoảng ngày), Trạng thái hóa đơn (Hóa đơn mới, Đã thay thế, Đã điều chỉnh, Bị hủy), "
        "Trạng thái đối soát và ô tìm kiếm tức thì theo MST người bán/người mua, tên đơn vị, số hóa đơn, ký hiệu.\n"
        "• Khối thẻ chỉ số tài chính (Financial Metric Cards): Hiển thị tức thời 5 chỉ số then chốt trên cùng màn hình:\n"
        "  (1) Tổng số lượng hóa đơn trong kỳ lọc;\n"
        "  (2) Số hóa đơn có mã CQT và không có mã CQT;\n"
        "  (3) Tổng tiền hàng chưa thuế;\n"
        "  (4) Tổng tiền thuế GTGT;\n"
        "  (5) Thẻ đặc biệt (Hero Card): Tổng tiền thanh toán đã gồm thuế.\n"
        "• Tính tương thích đa màn hình (Responsive Web Design): Giao diện tự động co giãn tối ưu từ màn hình máy tính để bàn (Desktop), laptop "
        "cho đến máy tính bảng và điện thoại di động nhờ hệ thống lưới Bootstrap 5 Grid và các Media Queries được tinh chỉnh kỹ lưỡng."
    )

    # 2.3.2 Xây dựng trang quản trị và phân quyền hệ thống
    p_sub2 = doc.add_paragraph()
    r_sub2 = p_sub2.add_run("2.3.2. Xây dựng trang quản trị và phân quyền hệ thống")
    r_sub2.font.size = Pt(13)
    r_sub2.font.bold = True
    r_sub2.font.italic = True

    p_adm_detail = doc.add_paragraph()
    p_adm_detail.paragraph_format.first_line_indent = Inches(0.5)
    p_adm_detail.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_adm_detail.add_run(
        "Xây dựng trung tâm quản trị doanh nghiệp và bảo mật thông tin tài chính theo các nghiệp vụ thực tế:\n"
        "• Phân quyền nghiêm ngặt theo vai trò người dùng (Strict Role-based Authorization):\n"
        "  - Tài khoản Admin công ty: Được bảo mật giới hạn, chỉ được xem và làm việc với đúng 01 công ty hoặc hộ kinh doanh của chính mình. "
        "Hệ thống tự động ẩn hoàn toàn nút 'Thêm công ty / Hộ kinh doanh' và chặn mọi quyền thêm mới hoặc xóa bỏ các công ty khác nhằm bảo mật dữ liệu.\n"
        "  - Tài khoản Kế toán (Accountant): Là vai trò dịch vụ kế toán chuyên nghiệp, có quyền quản lý toàn bộ danh sách công ty và hộ kinh doanh "
        "trong hệ thống. Kế toán được cấp quyền thêm công ty mới, thiết lập kết nối tài khoản thuế và chuyển đổi nhanh giữa các công ty chỉ bằng 1 cú nhấp chuột.\n"
        "• Cơ chế ghi nhớ doanh nghiệp một lần (One-Time Creation & Persistent Memory): Thiết kế cơ chế lưu trữ công ty vào cơ sở dữ liệu kết hợp "
        "Cookie định danh có thời hạn 365 ngày và đánh dấu IsDefault trong bảng UserTaxAccounts. Người dùng chỉ cần tạo doanh nghiệp và kết nối tài khoản "
        "1 lần duy nhất, các lần đăng nhập sau hệ thống tự động nạp công ty đã chọn mà không cần thao tác lại.\n"
        "• Modal thêm công ty chuẩn FDI: Thiết kế cửa sổ nhập liệu chuyên nghiệp gồm 2 tab: 'Công ty / Doanh nghiệp' và 'Hộ kinh doanh', hỗ trợ tra cứu "
        "và tự động điền tên doanh nghiệp, địa chỉ từ Tổng cục Thuế ngay khi nhập Mã số thuế; tích hợp khối lưu trữ mật khẩu mã hóa cho Tài khoản HĐĐT "
        "và Tài khoản Thuế điện tử (eTax).\n"
        "• Quản trị nhật ký kiểm toán (Audit Log): Ghi nhận toàn bộ thao tác hệ thống (đăng nhập, chuyển đổi công ty, tải hóa đơn, xuất file Excel) "
        "kèm địa chỉ IP và dấu thời gian, phục vụ công tác thanh tra và kiểm soát an ninh thông tin."
    )

    # 2.3.3 Hiển thị hóa đơn điện tử dạng PDF
    p_sub2 = doc.add_paragraph()
    r_sub2 = p_sub2.add_run("2.3.3. Hiển thị hóa đơn điện tử dạng PDF trực quan")
    r_sub2.font.size = Pt(13)
    r_sub2.font.bold = True
    r_sub2.font.italic = True

    p_pdf_detail = doc.add_paragraph()
    p_pdf_detail.paragraph_format.first_line_indent = Inches(0.5)
    p_pdf_detail.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_pdf_detail.add_run(
        "Hóa đơn điện tử theo quy định của Tổng cục Thuế có định dạng gốc là file XML chứa chữ ký số. Người dùng thông thường hoặc ban lãnh đạo "
        "không thể đọc trực tiếp các thẻ dữ liệu XML thô. Do đó, nhiệm vụ phát triển module hiển thị hóa đơn điện tử dạng PDF đóng vai trò vô cùng quan trọng:\n"
        "• Cơ chế bóc tách dữ liệu XML (Standard TCT XML Parser): Viết bộ phân tích cú pháp XML chuyên dụng (StandardTctParser) để giải mã chính xác "
        "toàn bộ các nút dữ liệu trong file XML theo chuẩn của Nghị định 123/2020/NĐ-CP: Thông tin chung (Mã cơ quan thuế cấp, Ký hiệu mẫu số, "
        "Ký hiệu hóa đơn, Số hóa đơn, Ngày lập), Thông tin bên bán (Tên, MST, Địa chỉ, Số tài khoản ngân hàng), Thông tin bên mua, "
        "Danh sách chi tiết từng dòng hàng (Tên hàng hóa dịch vụ, Đơn vị tính, Số lượng, Đơn giá, Thành tiền, Thuế suất GTGT, Tiền thuế), "
        "Tổng tiền thanh toán và Trạng thái chữ ký số điện tử.\n"
        "• Xây dựng bản thể hiện trực quan (Visual Electronic Invoice Template): Thiết kế mẫu hiển thị hóa đơn đạt tiêu chuẩn thẩm mỹ và pháp lý "
        "với khung viền hoa văn sắc nét, logo hóa đơn, dấu mộc số hóa hợp lệ và bảng dòng hàng chi tiết.\n"
        "• Nhúng trình xem PDF trực tiếp trên Web (In-browser PDF Viewer): Tích hợp cửa sổ Modal xem nhanh bản thể hiện PDF hoặc file PDF gốc "
        "mà không cần tải về máy tính. Cung cấp các nút chức năng tiện ích: Phóng to/thu nhỏ (Zoom), Xoay trang, Tải về file PDF gốc, Tải XML gốc "
        "và nút In trực tiếp (Print) kết nối máy in văn phòng.\n"
        "• Đóng gói tải hàng loạt (Batch PDF Zip Export): Xây dựng tính năng cho phép kế toán chọn hàng chục hoặc hàng trăm hóa đơn cùng lúc "
        "để hệ thống tự động kết xuất các tệp PDF và nén thành 1 file ZIP duy nhất theo mã số thuế và ngày tháng, tiết kiệm 95% thời gian lưu trữ hồ sơ."
    )

    # 2.3.4 Template Excel chuẩn xuất dữ liệu
    p_sub2 = doc.add_paragraph()
    r_sub2 = p_sub2.add_run("2.3.4. Xây dựng Template Excel chuẩn xuất dữ liệu kế toán")
    r_sub2.font.size = Pt(13)
    r_sub2.font.bold = True
    r_sub2.font.italic = True

    p_excel_detail = doc.add_paragraph()
    p_excel_detail.paragraph_format.first_line_indent = Inches(0.5)
    p_excel_detail.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_excel_detail.add_run(
        "Dữ liệu sau khi đồng bộ cần được kết xuất ra tệp bảng tính Excel để nhân viên kế toán tiến hành hạch toán số sách, làm tờ khai thuế GTGT "
        "hoặc nhập vào các phần mềm kế toán chuyên dụng. Module xuất dữ liệu Excel được sinh viên thiết kế với các tiêu chuẩn khắt khe:\n"
        "• Áp dụng thư viện OpenXML / EPPlus hiệu năng cao: Sinh tệp Excel định dạng chuẩn .xlsx trực tiếp trên bộ nhớ (MemoryStream) mà không phụ thuộc "
        "vào việc máy chủ phải cài đặt phần mềm Microsoft Office.\n"
        "• Thiết kế 5 mẫu biểu Excel chuẩn nghiệp vụ:\n"
        "  1. Mẫu Bảng kê chi tiết dòng hàng (ExcelDetailed): Thể hiện chi tiết từng mặt hàng của từng hóa đơn, mã sản phẩm, đơn vị tính, số lượng, đơn giá, "
        "tiền hàng, thuế suất, tiền thuế, trạng thái đối soát và số chứng từ kế toán liên kết.\n"
        "  2. Mẫu Bảng kê tổng hợp (ExcelSummary): Thể hiện tổng quát mỗi hóa đơn trên 1 dòng, bao gồm thông tin đối tác, tổng tiền chưa thuế, thuế GTGT "
        "và tổng tiền thanh toán, phục vụ đối chiếu sổ cái.\n"
        "  3. Mẫu Bảng kê mua vào chuẩn kê khai thuế (ExcelFullMuaVao): Bám sát mẫu biểu của Tờ khai thuế GTGT (Mẫu 01/GTGT), phân nhóm theo các nhóm thuế suất "
        "(Không chịu thuế, 0%, 5%, 8%, 10%).\n"
        "  4. Mẫu Bảng kê bán ra chuẩn kê khai thuế (ExcelFullBanRa): Bảng kê hóa đơn hàng hóa, dịch vụ bán ra theo đúng quy chuẩn kiểm toán.\n"
        "  5. Mẫu biểu tương thích phần mềm kế toán Smart Pro (ExcelSmartPro): Tự động gán mã tài khoản định khoản (Nợ TK 156/152/642, Có TK 331, Nợ TK 1331) "
        "để kế toán có thể import trực tiếp vào phần mềm kế toán Smart Pro mà không cần sửa tay.\n"
        "• Quy chuẩn định dạng chuyên nghiệp:\n"
        "  - Tiêu đề bảng biểu in hoa đậm, có ghi rõ Tên doanh nghiệp, MST, Địa chỉ và Kỳ trích xuất dữ liệu.\n"
        "  - Tiêu đề các cột tô màu nền xanh thương hiệu, chữ trắng nổi bật, có đường viền (Border) mảnh và tự động bật chức năng Lọc (AutoFilter).\n"
        "  - Các cột số tiền được định dạng chuẩn kế toán Việt Nam (#,##0) kèm căn lề phải; các cột mã số thuế căn giữa; ngày tháng hiển thị dd/MM/yyyy.\n"
        "  - Hàng tổng cộng (Total Row) ở cuối bảng sử dụng công thức hàm SUM() của Excel, tự động cập nhật số liệu khi người dùng lọc điều kiện."
    )

    # 2.4 Giao diện các màn hình làm việc
    p_sub = doc.add_paragraph()
    r_sub = p_sub.add_run("2.4. Giao diện các màn hình làm việc")
    r_sub.font.size = Pt(13)
    r_sub.font.bold = True

    p_screens_intro = doc.add_paragraph()
    p_screens_intro.paragraph_format.first_line_indent = Inches(0.5)
    p_screens_intro.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_screens_intro.add_run(
        "Hệ thống bao gồm các màn hình chính được thiết kế đồng bộ, trực quan và tối ưu cho quy trình tác nghiệp kế toán:"
    )

    screens = [
        ("Màn hình Đăng nhập (Login Screen): ", 
         "Được thiết kế tinh tế với nền gradient tối hiện đại. Màn hình tập trung vào bảo mật đăng nhập với tài khoản người dùng và mật khẩu, "
         "cung cấp tùy chọn 'Ghi nhớ đăng nhập 30 ngày', cảnh báo bảo mật chuẩn CQT và các nút đăng nhập nhanh cho các vai trò mẫu (Admin, Kế toán, Người xem). "
         "Giao diện loại bỏ hoàn toàn các phần chọn công ty phức tạp bên ngoài, đảm bảo chỉ người dùng xác thực mới được truy cập dữ liệu bên trong."),

        ("Màn hình Quản lý Doanh nghiệp & Modal Thêm Công ty (Company Management & Add Modal): ", 
         "Bao gồm bảng danh sách các công ty/hộ kinh doanh kèm chỉ số thống kê hóa đơn mua vào/bán ra, trạng thái kết nối HĐĐT và Thuế điện tử. "
         "Dropdown chọn công ty ở góc phải thanh Header cho phép tìm kiếm nhanh công ty và hiển thị công ty đang chọn với màu xanh nổi bật (#dbeafe). "
         "Modal 'Thêm công ty / Hộ kinh doanh mới' hỗ trợ chuyển đổi linh hoạt giữa Công ty và Hộ kinh doanh, tự động cào thông tin MST từ Cổng Thuế "
         "và lưu thông tin kết nối tài khoản an toàn."),

        ("Màn hình Bảng điều khiển Quản trị (Dashboard): ", 
         "Trực quan hóa toàn bộ bức tranh tài chính hóa đơn của doanh nghiệp thông qua các biểu đồ: Biểu đồ cột thể hiện biến động tiền hàng và thuế theo tháng, "
         "Biểu đồ tròn cơ cấu thuế suất (0%, 5%, 8%, 10%), Bảng xếp hạng Top 10 nhà cung cấp và khách hàng lớn nhất, cùng danh sách các hóa đơn có rủi ro cao "
         "cần lưu ý."),

        ("Màn hình Quản lý & Tra cứu Hóa đơn (Invoice Management Screen): ", 
         "Là màn hình trung tâm nơi nhân viên kế toán làm việc nhiều nhất. Tích hợp thanh chuyển đổi tab Hóa đơn Mua vào / Bán ra, bộ lọc thời gian thông minh, "
         "thanh tìm kiếm đa năng và bảng hiển thị chi tiết hóa đơn. Các hóa đơn có rủi ro sai lệch tiền hoặc hủy bỏ được gắn huy hiệu (Badge) màu cảnh báo "
         "để kế toán phát hiện tức thì."),

        ("Cửa sổ Xem chi tiết & Bản thể hiện PDF Hóa đơn (Invoice PDF Viewer Modal): ", 
         "Hiển thị hóa đơn điện tử chuẩn mẫu quy định, trình bày đầy đủ thông tin bên bán, bên mua, bảng chi tiết sản phẩm, tổng thanh toán bằng số và bằng chữ, "
         "dấu kiểm tra chữ ký số hợp lệ. Tích hợp thanh công cụ trực tiếp: Xem bản PDF gốc, Tải tệp PDF, Tải file XML gốc, và In ấn hóa đơn."),

        ("Màn hình Xuất báo cáo & Template Excel (Excel Export Center): ", 
         "Cung cấp menu xổ xuống với các tùy chọn xuất khẩu chuyên biệt: 'Xuất bảng kê chi tiết dòng hàng', 'Xuất bảng kê tổng hợp', "
         "'Xuất bảng kê mua vào chuẩn thuế', 'Xuất bảng kê bán ra' và 'Xuất file tích hợp Smart Pro'. Khi nhấp chọn, tệp Excel chuẩn mẫu "
         "sẽ được hệ thống khởi tạo và tải về máy tính chỉ trong 1-2 giây.")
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
        "Trong quá trình thực tập tại Viện Cơ học và Tin học Ứng dụng, sinh viên đã có được nhiều điều kiện thuận lợi:\n"
        "• Được sự chỉ dẫn nhiệt tình, sâu sát của Cán bộ hướng dẫn và các chuyên gia phần mềm tại Viện; được định hướng phương pháp tiếp cận "
        "bài toán khoa học và chuẩn hóa kiến trúc mã nguồn ngay từ đầu.\n"
        "• Cơ sở vật chất, hệ thống máy tính và đường truyền mạng tại Viện ổn định, hiện đại, phục vụ tốt cho việc cài đặt môi trường thử nghiệm "
        "và triển khai hệ thống.\n"
        "• Nền tảng công nghệ ASP.NET Core và ReactJS có hệ sinh thái thư viện phong phú, tài liệu hướng dẫn chính thức đầy đủ và cộng đồng lập trình viên "
        "hỗ trợ mạnh mẽ trên toàn cầu.\n"
        "• Sinh viên đã có nền tảng kiến thức căn bản về lập trình web, cơ sở dữ liệu quan hệ và tư duy logic từ quá trình học tập tại trường đại học."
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
        "Bên cạnh những thuận lợi, sinh viên cũng đối mặt với một số khó khăn và thách thức:\n"
        "• Tính đa dạng và phức tạp của dữ liệu XML hóa đơn: Mỗi nhà cung cấp dịch vụ giải pháp HĐĐT (VNPT, Viettel, MISA, BKAV, FPT...) "
        "dù cùng tuân theo chuẩn Tổng cục Thuế nhưng cấu trúc các thẻ mở rộng, thông tin ký hiệu và quy cách lưu trữ tệp đính kèm có sự khác biệt nhất định, "
        "đòi hỏi thuật toán bóc tách phải bao quát nhiều trường hợp ngoại lệ.\n"
        "• Yêu cầu nghiệp vụ kế toán chuyên sâu: Cần tìm hiểu kỹ các quy định về thuế GTGT, các nhóm thuế suất đặc thù (thuế 8% theo chính sách giảm thuế, "
        "hàng không chịu thuế, hàng chịu thuế 0%) và cách thức định khoản sổ sách để thiết kế các tệp Excel chuẩn xác 100%.\n"
        "• Xử lý hiệu năng khi tải dữ liệu lớn: Khi xuất tệp Excel chứa hàng chục nghìn dòng hàng hoặc đóng gói tệp ZIP chứa hàng trăm tệp PDF cùng lúc, "
        "nếu không tối ưu hóa bộ nhớ đệm (RAM) và luồng xử lý bất đồng bộ (async/await) thì máy chủ dễ bị quá tải.\n"
        "• Thời gian thực tập có hạn, trong khi khối lượng công việc từ phân tích, thiết kế UI, lập trình backend, tối ưu giao diện và kiểm thử là rất lớn."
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
        "Sau thời gian thực tập và nỗ lực nghiên cứu, sinh viên đã hoàn thành xuất sắc các mục tiêu đề ra trong đề tài:\n"
        "1. Hoàn thiện hệ thống giao diện người dùng (UI/UX) hiện đại, trực quan, thân thiện với nhân viên kế toán và tương thích trên mọi thiết bị.\n"
        "2. Xây dựng trang quản trị và cơ chế phân quyền bảo mật chặt chẽ: Tài khoản Admin chỉ xem duy nhất công ty của mình; Tài khoản Kế toán "
        "được quyền thêm mới, cấu hình kết nối thuế và quản lý đa công ty linh hoạt.\n"
        "3. Triển khai thành công cơ chế bóc tách dữ liệu XML và hiển thị hóa đơn điện tử dạng PDF trực tiếp trên trình duyệt web với độ chính xác cao, "
        "hỗ trợ in ấn và tải hàng loạt tệp PDF nén ZIP tiện lợi.\n"
        "4. Xây dựng thành công module kết xuất 5 mẫu biểu Excel chuẩn mực kế toán (Bảng kê chi tiết, Bảng kê tổng hợp, Mua vào, Bán ra, Tích hợp Smart Pro), "
        "định dạng số tiền và công thức tính toán tự động hoàn hảo.\n"
        "5. Bản thân sinh viên nâng cao vượt bậc kỹ năng lập trình thực tế với ASP.NET Core, ReactJS, quản trị CSDL và hình thành tác phong làm việc khoa học, "
        "chuyên nghiệp của một kỹ sư phần mềm."
    )

    p_res2 = doc.add_paragraph()
    p_res2.paragraph_format.first_line_indent = Inches(0.5)
    p_res2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_res2.add_run(
        "2.2. Hướng phát triển của đề tài:\n"
        "Để hệ thống ngày càng hoàn thiện và ứng dụng sâu rộng hơn vào thực tế, các hướng phát triển tiếp theo bao gồm:\n"
        "• Ứng dụng Trí tuệ nhân tạo (AI/OCR): Nhận dạng hóa đơn từ ảnh chụp, hóa đơn scan dạng PDF không có file XML gốc để tự động bóc tách số liệu.\n"
        "• Cảnh báo rủi ro hóa đơn tự động: Kết nối với cơ sở dữ liệu doanh nghiệp bỏ trốn, doanh nghiệp tạm ngừng hoạt động của Tổng cục Thuế "
        "để gửi cảnh báo tức thì qua Email/Telegram cho kế toán trước khi tiến hành kê khai thuế.\n"
        "• Tích hợp Open API đa nền tảng: Cung cấp Webhook và REST API mở để các phần mềm kế toán khác (MISA SME, Fast Accounting, Bravo) "
        "có thể tự động gọi đồng bộ hóa đơn trực tiếp vào phần mềm mà không cần thao tác tải file thủ công."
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
        "Tổng cục Thuế (2021), Quyết định số 1450/QĐ-TCT Quy định về thành phần chứa dữ liệu nghiệp vụ hóa đơn điện tử và phương thức truyền nhận.",
        "Microsoft Corporation (2024), ASP.NET Core Documentation & Web API Best Practices, Microsoft Learn.",
        "Meta Platforms, Inc. (2024), React Documentation – The library for web and native user interfaces, React.dev.",
        "Andrew Troelsen, Philip Japikse (2022), Pro C# 10 with .NET 6: Foundational Principles and Practices in Programming, Apress.",
        "Viện Cơ học và Tin học Ứng dụng (2024), Cổng thông tin điện tử và các tài liệu nghiên cứu khoa học nội bộ, IAMI VAST."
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
    out_file = os.path.join(out_dir, "Bao_Cao_Thuc_Tap_Vien_Co_Hoc_Tin_Hoc_Ung_Dung.docx")
    build_internship_report(out_file)
