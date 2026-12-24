# -*- coding: utf-8 -*-
"""
Script to generate standard university internship report in docx format.
Organization: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN (GNN SOFTWARE CO., LTD)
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

    # Set page margins: Top 2cm, Bottom 2cm, Left 3cm, Right 2cm (Chuẩn đồ án/báo cáo tốt nghiệp đại học)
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
    r = cover_p1.add_run("BỘ GIÁO DỤC VÀ ĐÀO TẠO / TRƯỜNG ĐẠI HỌC\nKHOA CÔNG NGHỆ THÔNG TIN\n***")
    r.font.size = Pt(13)
    r.font.bold = True
    r.font.color.rgb = RGBColor(0, 32, 96)

    doc.add_paragraph().paragraph_format.space_after = Pt(30)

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
    
    r_top = p_topic.add_run("NGHIÊN CỨU, THIẾT KẾ GIAO DIỆN VÀ PHÁT TRIỂN HỆ THỐNG QUẢN LÝ HÓA ĐƠN ĐIỆN TỬ, TRANG QUẢN TRỊ, HIỂN THỊ HÓA ĐƠN PDF VÀ XUẤT DỮ LIỆU EXCEL CHUẨN")
    r_top.font.size = Pt(14)
    r_top.font.bold = True
    r_top.font.color.rgb = RGBColor(0, 70, 140)

    doc.add_paragraph().paragraph_format.space_after = Pt(40)

    # Info table on cover
    p_info = doc.add_paragraph()
    p_info.paragraph_format.left_indent = Inches(1.0)
    p_info.paragraph_format.line_spacing = 1.3
    p_info.paragraph_format.space_after = Pt(4)

    r_info = p_info.add_run(
        "Đơn vị thực tập:        CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN\n"
        "Mã số thuế:            0314094922\n"
        "Chuyên ngành:          Kỹ thuật Phần mềm / Công nghệ Thông tin\n"
        "Người hướng dẫn tại DN: Trưởng bộ phận Kỹ thuật / Giám đốc\n"
        "Giảng viên hướng dẫn:  Giảng viên Khoa CNTT\n"
        "Sinh viên thực hiện:   Sinh viên Thực tập\n"
        "Thời gian thực tập:     Từ tháng 09/2026 đến tháng 11/2026\n"
    )
    r_info.font.size = Pt(13)

    doc.add_paragraph().paragraph_format.space_after = Pt(50)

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
        "lập trình viên tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN đã tin tưởng tiếp nhận, tạo điều kiện thuận lợi và nhiệt tình "
        "giúp đỡ em trong suốt đợt thực tập tốt nghiệp vừa qua."
    )

    p_th2 = doc.add_paragraph()
    p_th2.paragraph_format.first_line_indent = Inches(0.5)
    p_th2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th2.add_run(
        "Đặc biệt, em xin bày tỏ lòng biết ơn sâu sắc đến Cán bộ hướng dẫn kỹ thuật tại Công ty GNN Software. "
        "Sự chỉ dẫn tận tâm, những bài học thực tế về quy trình phát triển phần mềm doanh nghiệp, cách thiết kế giao diện tối ưu trải nghiệm người dùng (UX), "
        "kiến trúc dịch vụ backend ASP.NET Web API và chuẩn hóa biểu mẫu kế toán thuế đã giúp em tích lũy được nhiều kinh nghiệm thực tiễn quý báu "
        "mà trong giảng đường đại học khó có cơ hội trải nghiệm đầy đủ."
    )

    p_th3 = doc.add_paragraph()
    p_th3.paragraph_format.first_line_indent = Inches(0.5)
    p_th3.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_th3.add_run(
        "Đồng thời, em cũng xin chân thành cảm ơn các thầy cô giáo Khoa Công nghệ Thông tin đã truyền đạt nền tảng kiến thức vững chắc "
        "để em có thể tự tin áp dụng vào công việc thực tế. Do thời gian và kinh nghiệm còn hạn chế nên báo cáo không thể tránh khỏi "
        "những thiếu sót, em rất mong nhận được những ý kiến đóng góp quý báu từ quý công ty và quý thầy cô để đề án ngày càng hoàn thiện hơn."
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
        ("DANH MỤC THUẬT NGỮ VÀ TỪ VIẾT TẮT", "4"),
        ("LỜI MỞ ĐẦU", "5"),
        ("CHƯƠNG 1: TỔNG QUAN VỀ CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN", "6"),
        ("    1. Thông tin về đơn vị thực tập", "6"),
        ("    2. Trụ sở làm việc của Công ty", "7"),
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
        ("1", "GNN Software", "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN"),
        ("2", "MST", "Mã số thuế của doanh nghiệp hoặc hộ kinh doanh (0314094922)"),
        ("3", "HĐĐT", "Hóa đơn điện tử (theo Nghị định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC)"),
        ("4", "CQT", "Cơ quan Thuế (Tổng cục Thuế)"),
        ("5", "API", "Application Programming Interface (Giao diện lập trình ứng dụng)"),
        ("6", "RESTful API", "Tiêu chuẩn kiến trúc dịch vụ web truyền nhận dữ liệu HTTP/JSON"),
        ("7", "SPA", "Single Page Application (Ứng dụng web trang đơn - ReactJS)"),
        ("8", "EF Core", "Entity Framework Core (Framework ORM kết nối cơ sở dữ liệu trên nền .NET)"),
        ("9", "UI/UX", "User Interface / User Experience (Giao diện người dùng / Trải nghiệm người dùng)"),
        ("10", "PDF", "Portable Document Format (Định dạng tài liệu số chuẩn in ấn và lưu trữ)"),
        ("11", "XML", "Extensible Markup Language (Định dạng dữ liệu chuẩn của hóa đơn điện tử gốc CQT)"),
        ("12", "DI", "Dependency Injection (Mẫu thiết kế tiêm phụ thuộc trong ASP.NET Core)"),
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
        "Hiện nay, chuyển đổi số trong lĩnh vực tài chính, kế toán và quản trị doanh nghiệp đang diễn ra với tốc độ nhanh chóng. "
        "Kể từ khi Nghị định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC có hiệu lực, 100% doanh nghiệp, tổ chức và hộ kinh doanh tại Việt Nam "
        "bắt buộc phải sử dụng hóa đơn điện tử thay thế hoàn toàn cho hóa đơn giấy truyền thống. Hàng triệu hóa đơn phát sinh mỗi ngày đòi hỏi "
        "các doanh nghiệp phải có giải pháp công nghệ mạnh mẽ để thu thập, phân loại, tra cứu, đối soát và kết xuất dữ liệu một cách tự động, "
        "chính xác và minh bạch.",

        "Nhận thức rõ nhu cầu cấp bách của thị trường và các khách hàng doanh nghiệp, Công ty TNHH Giải pháp Công nghệ Phần mềm GNN "
        "đã đẩy mạnh nghiên cứu và phát triển các sản phẩm phần mềm quản lý hóa đơn, tự động hóa quy trình kế toán thuế. "
        "Trong thời gian thực tập tại công ty, em đã được tin tưởng giao nhiệm vụ thực hiện đề tài: 'Nghiên cứu, thiết kế giao diện và phát triển "
        "hệ thống quản lý hóa đơn điện tử, trang quản trị, hiển thị hóa đơn PDF và xuất dữ liệu Excel chuẩn'.",

        "Báo cáo thực tập này trình bày tổng quan về đơn vị thực tập (Công ty TNHH Giải pháp Công nghệ Phần mềm GNN), kiến thức công nghệ "
        "tiếp cận (ReactJS, ASP.NET Web API), kết quả phân tích nghiệp vụ, thiết kế giao diện người dùng hiện đại, trang quản trị phân quyền đa cấp, "
        "cơ chế phân tích bóc tách XML để hiển thị bản PDF hóa đơn trực quan và xây dựng hệ thống mẫu biểu Excel chuẩn kế toán phục vụ kê khai thuế."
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
        "tên viết tắt: GNN SOFTWARE CO., LTD) là một doanh nghiệp công nghệ thông tin chuyên nghiệp tại Thành phố Hồ Chí Minh, "
        "hoạt động chuyên sâu trong lĩnh vực phát triển phần mềm ứng dụng, cung cấp các giải pháp công nghệ chuyển đổi số và quản trị doanh nghiệp."
    )

    p_c1_info = doc.add_paragraph()
    p_c1_info.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_info.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_info.add_run(
        "Thông tin pháp lý chính thức của doanh nghiệp:\n"
        "• Tên doanh nghiệp: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN\n"
        "• Tên tiếng Anh: GNN SOLUTIONS TECHNOLOGY SOFTWARE COMPANY LIMITED (GNN SOFTWARE CO., LTD)\n"
        "• Mã số thuế (MST): 0314094922\n"
        "• Ngày cấp giấy phép đăng ký kinh doanh: 03/11/2016\n"
        "• Đại diện theo pháp luật: Bà Nguyễn Thị Hằng (Chức danh: Giám đốc)\n"
        "• Tình trạng hoạt động: Đang hoạt động và nộp thuế đầy đủ theo quy định của pháp luật\n"
        "• Cơ quan quản lý thuế: Chi cục Thuế Quận Phú Nhuận (TP. Hồ Chí Minh)"
    )

    p_c1_2 = doc.add_paragraph()
    p_c1_2.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_2.add_run(
        "Lĩnh vực hoạt động và thế mạnh cốt lõi của GNN Software:\n"
        "• Sản xuất và xuất bản phần mềm (Mã ngành: 5820): Chuyên phát triển các phần mềm quản trị doanh nghiệp (ERP, CRM), phần mềm quản trị "
        "bán hàng và giải pháp khai thác dữ liệu hóa đơn điện tử thông minh.\n"
        "• Lập trình máy vi tính (Mã ngành: 6201): Gia công, phát triển phần mềm theo đơn đặt hàng, xây dựng ứng dụng web và ứng dụng di động "
        "trên nền tảng công nghệ hiện đại (.NET Core, React, Vue, SQL Server, Cloud Computing).\n"
        "• Tư vấn máy vi tính và quản trị hệ thống (Mã ngành: 6202): Cung cấp dịch vụ tư vấn kiến trúc công nghệ thông tin, tối ưu hóa hệ thống máy chủ "
        "và hạ tầng số cho các đối tác kinh doanh.\n"
        "• Xử lý dữ liệu và dịch vụ lưu trữ (Mã ngành: 6311): Phát triển các giải pháp bóc tách dữ liệu lớn (Big Data), sao lưu và bảo mật an toàn thông tin."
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
        "Trụ sở chính của Công ty TNHH Giải pháp Công nghệ Phần mềm GNN đặt tại:\n"
        "• Địa chỉ đăng ký: Số 2/2 Phùng Văn Cung, Phường Cầu Kiệu (trước đây thuộc Phường 7), Quận Phú Nhuận, Thành phố Hồ Chí Minh, Việt Nam.\n"
        "• Vị trí nằm tại khu vực kinh tế - dịch vụ phát triển sôi động của TP. Hồ Chí Minh, giao thông thuận tiện kết nối với các quận trung tâm."
    )

    p_c1_5 = doc.add_paragraph()
    p_c1_5.paragraph_format.first_line_indent = Inches(0.5)
    p_c1_5.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_c1_5.add_run(
        "Môi trường làm việc tại GNN Software được xây dựng theo phong cách hiện đại, năng động và cởi mở của một công ty công nghệ phần mềm. "
        "Văn phòng được trang bị hệ thống máy vi tính cấu hình cao, mạng nội bộ tốc độ cao, hệ thống server test độc lập và không gian làm việc "
        "nhóm linh hoạt. Văn hóa làm việc tại công ty đề cao tính sáng tạo, tinh thần trách nhiệm, luôn tạo điều kiện thuận lợi và hướng dẫn nhiệt tình "
        "cho các thực tập sinh được tiếp cận các bài toán thực tế của khách hàng."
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
        "• Chức danh công việc: Thực tập sinh Lập trình Web / Kỹ sư Phát triển Phần mềm (Web Developer Intern / Software Engineer Intern).\n"
        "• Đơn vị trực thuộc: Phòng Kỹ thuật & Phát triển Phần mềm – Công ty TNHH Giải pháp Công nghệ Phần mềm GNN.\n"
        "• Trách nhiệm công việc: Trực tiếp tham gia phát triển dự án Hệ thống Quản lý và Khai thác Hóa đơn Điện tử Doanh nghiệp (InvoiceManager). "
        "Nhiệm vụ trọng tâm gồm: phân tích nghiệp vụ hóa đơn, thiết kế giao diện tương tác người dùng (UI/UX), xây dựng trang quản trị và phân quyền, "
        "bóc tách cấu trúc dữ liệu XML để hiển thị bản PDF trực quan và xây dựng module xuất bảng tính Excel chuẩn kế toán."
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
        "Yêu cầu chuyên môn và kỹ năng đặt ra đối với sinh viên thực tập tại GNN Software:\n"
        "1. Kiến thức công nghệ Frontend: Hiểu sâu về mô hình DOM, HTML5/CSS3, JavaScript ES6+, Bootstrap 5 và thư viện ReactJS để xây dựng giao diện người dùng "
        "linh hoạt, đáp ứng chuẩn Responsive Web Design.\n"
        "2. Kiến thức công nghệ Backend: Thành thạo ngôn ngữ lập trình C# và nền tảng ASP.NET Core Web API, hiểu rõ kiến trúc N-tier, Dependency Injection, "
        "cơ chế Entity Framework Core (EF Core) và kỹ thuật viết câu truy vấn LINQ tối ưu.\n"
        "3. Am hiểu nghiệp vụ thực tiễn: Khả năng đọc hiểu quy định pháp luật về hóa đơn điện tử (Nghị định 123/2020/NĐ-CP, Thông tư 78/2021/TT-BTC), "
        "cấu trúc thông điệp XML của Tổng cục Thuế và biểu mẫu tờ khai thuế GTGT.\n"
        "4. Kỹ năng làm việc thực tế: Sử dụng thành thạo hệ thống quản lý mã nguồn Git, tư duy giải quyết vấn đề độc lập, tuân thủ kỷ luật doanh nghiệp "
        "và phối hợp nhịp nhàng với các thành viên trong nhóm."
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
        "Cơ cấu tổ chức quản lý dự án tại GNN Software được phân cấp rõ ràng theo mô hình Agile/Scrum linh hoạt:\n"
        "• Ban Giám đốc: Định hướng phát triển sản phẩm, phê duyệt các yêu cầu nghiệp vụ và mục tiêu thương mại của hệ thống.\n"
        "• Trưởng bộ phận Kỹ thuật / Technical Leader: Phân rã bài toán, thiết kế kiến trúc tổng thể, phân công đầu việc và trực tiếp kiểm duyệt mã nguồn (Code Review).\n"
        "• Kỹ sư hướng dẫn (Senior Developer): Đồng hành hàng ngày, giải đáp các thắc mắc về kỹ thuật phức tạp (mã hóa mật khẩu, xử lý luồng bất đồng bộ, "
        "tối ưu hóa bộ nhớ khi xuất file lớn).\n"
        "• Sinh viên thực tập: Tiếp nhận các module công việc được giao, lập trình giao diện, viết backend API, tự kiểm thử (Unit Test) và báo cáo tiến độ định kỳ."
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
        "Trong quá trình thực tập tại công ty, sinh viên đã nghiên cứu chuyên sâu thư viện ReactJS – công nghệ cốt lõi hàng đầu hiện nay "
        "để phát triển các ứng dụng web trang đơn (Single Page Application - SPA) có tính tương tác cao. Các nội dung chính bao gồm:"
    )

    react_points = [
        ("Cơ chế Virtual DOM (DOM ảo) & Hiệu năng: ", "ReactJS quản lý một cây DOM ảo trong bộ nhớ. Khi dữ liệu của danh sách hóa đơn thay đổi "
         "(ví dụ: người dùng đổi điều kiện lọc ngày tháng hoặc chọn loại hóa đơn), React áp dụng thuật toán Diffing Algorithm để so sánh cây mới và cũ, "
         "sau đó chỉ cập nhật đúng các node DOM thật bị thay đổi (Reconciliation). Điều này giúp hệ thống đạt tốc độ phản hồi cực nhanh, không bị hiện tượng "
         "chớp nháy hoặc đơ lag khi hiển thị bảng dữ liệu hàng nghìn chứng từ."),

        ("Tư duy phân rã Component (Component-Based Architecture): ", "Giao diện được module hóa thành các khối độc lập và có thể tái sử dụng cao:\n"
         "  • Header & CompanyDropdown: Khối hiển thị thông tin tài khoản và menu chọn công ty có tích hợp ô tìm kiếm tức thì.\n"
         "  • InvoiceFilterBar: Khối bộ lọc thông minh (khoảng ngày, trạng thái, rủi ro, tìm kiếm text).\n"
         "  • FinancialMetricCards: Cụm 5 thẻ tóm tắt các chỉ số tài chính (Số lượng, Chưa thuế, Thuế, Tổng thanh toán).\n"
         "  • InvoiceTable: Bảng hiển thị danh sách dòng dữ liệu hóa đơn kèm các nút tác vụ chi tiết.\n"
         "  • PdfPreviewModal & ExcelExportDropdown: Cửa sổ xem trước PDF và menu xuất tệp."),

        ("Cú pháp JSX & Quản lý trạng thái với React Hooks: ", "Ứng dụng các Hooks hiện đại trong Functional Components:\n"
         "  • useState: Lưu trữ trạng thái cục bộ (danh sách hóa đơn đang hiển thị, ID công ty được chọn, trạng thái mở modal).\n"
         "  • useEffect: Kích hoạt gọi API tải dữ liệu từ backend ASP.NET Web API khi các tham số lọc thay đổi.\n"
         "  • useContext: Chia sẻ trạng thái toàn cục (Global Context) về phiên đăng nhập và định danh công ty đang kích hoạt.\n"
         "  • useMemo & useCallback: Tối ưu bộ nhớ đệm cho các hàm tính tổng tiền hàng, tiền thuế để tránh re-render không cần thiết."),

        ("Tương tác RESTful API: ", "Sử dụng Axios và Fetch API để gửi nhận dữ liệu JSON với Backend, truyền Token xác thực và xử lý bắt lỗi kết nối chuyên nghiệp.")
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
        "Nền tảng backend được nghiên cứu và phát triển là ASP.NET Core Web API (.NET 8/9). Đây là nền tảng hiệu năng cao của Microsoft, "
        "đáp ứng các tiêu chuẩn khắt khe về an toàn bảo mật và khả năng mở rộng trong doanh nghiệp. Các nội dung kỹ thuật cốt lõi đã làm chủ gồm:"
    )

    api_points = [
        ("Kiến trúc phân tầng Controller - Service - Repository: ", "Tách biệt rõ ràng các nhiệm vụ:\n"
         "  • Controllers (AccountController, InvoiceController, TaxAccountController, ExportController): Tiếp nhận request, xác thực dữ liệu đầu vào và trả về kết quả chuẩn.\n"
         "  • Services (TaxAccountContext, TaxCodeLookupService, AuditLogService, StandardTctParser): Xử lý các logic nghiệp vụ phức tạp về thuế, mã hóa kết nối và bóc tách XML.\n"
         "  • Data Layer (ApplicationDbContext, EF Core): Quản lý lưu trữ thực thể, mối quan hệ 1-N giữa Công ty, Hóa đơn và Chi tiết dòng hàng."),

        ("Entity Framework Core & Truy vấn LINQ tối ưu: ", "Sử dụng EF Core với kỹ thuật AsNoTracking() cho các thao tác đọc dữ liệu bảng kê, phân trang Skip/Take, "
         "kết hợp các hàm gom nhóm GroupBy để tính toán tức thời tổng tiền trước thuế và tiền thuế GTGT."),

        ("Dependency Injection (DI) & Inversion of Control: ", "Toàn bộ dịch vụ nghiệp vụ được đăng ký và giải phóng thông qua IoC Container của ASP.NET Core, "
         "giúp các thành phần liên kết lỏng (loosely coupled), dễ bảo trì và dễ viết kiểm thử tự động (Unit Test)."),

        ("Bảo mật dữ liệu & Xác thực (Security & Auth): ", "Sử dụng ASP.NET Core Identity kết hợp phân quyền Role-Based Authorization. "
         "Áp dụng dịch vụ ICredentialProtector để mã hóa mật khẩu kết nối cổng Tổng cục Thuế. Bảo vệ hệ thống khỏi tấn công CSRF bằng Anti-Forgery Token."),

        ("Xử lý tiến trình chạy nền với Hangfire: ", "Tích hợp Hangfire Background Jobs để thực thi các tác vụ đồng bộ hóa đơn hàng loạt từ Cổng Thuế "
         "chạy ngầm trong background mà không làm gián đoạn trải nghiệm của người dùng trên web.")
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
        "Tại GNN Software, sinh viên đã vận dụng các kiến thức được học để hoàn thành xuất sắc 4 nhiệm vụ trọng tâm của dự án:"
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
        "Xuất phát từ yêu cầu thực tiễn của nhân viên kế toán doanh nghiệp (thường xuyên phải xử lý chứng từ khối lượng lớn, "
        "cần giao diện tập trung, rõ ràng và hạn chế thao tác thừa):\n"
        "• Bố cục giao diện hiện đại & Màu sắc chuyên nghiệp: Sử dụng màu xanh thương hiệu (#1d4ed8 / #1e3a8a) làm màu chủ đạo, mang lại cảm giác tin cậy, "
        "trang nhã và bảo vệ thị giác người dùng khi làm việc liên tục.\n"
        "• Bộ lọc đa tiêu chí thông minh (Smart Filter Bar): Hỗ trợ chuyển đổi nhanh giữa tab 'Hóa đơn Mua vào' và 'Hóa đơn Bán ra', "
        "chọn nhanh các mốc thời gian thường dùng (Hôm nay, Tháng này, Tháng trước, Quý này), lọc theo trạng thái pháp lý của hóa đơn (Mới, Đã thay thế, Đã điều chỉnh, Bị hủy), "
        "và thanh tìm kiếm tức thì theo mã số thuế, tên người bán/mua hoặc số hóa đơn.\n"
        "• Khối thẻ chỉ số tài chính (Financial Metric Cards): Đặt ngay đầu trang làm việc, hiển thị trực quan 5 số liệu tức thời:\n"
        "  (1) Tổng số lượng hóa đơn trong kỳ lọc;\n"
        "  (2) Số lượng hóa đơn có mã CQT và không có mã CQT;\n"
        "  (3) Tổng tiền hàng chưa thuế;\n"
        "  (4) Tổng tiền thuế GTGT;\n"
        "  (5) Thẻ nổi bật (Hero Card): Tổng tiền thanh toán đã gồm thuế.\n"
        "• Thiết kế Responsive: Tương thích hoàn hảo từ màn hình máy tính bàn, laptop văn phòng cho đến máy tính bảng và điện thoại di động."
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
        "Xây dựng trung tâm quản trị doanh nghiệp và thiết lập cơ chế phân quyền bảo mật chặt chẽ theo đúng yêu cầu thực tế của công ty:\n"
        "• Phân quyền nghiêm ngặt theo vai trò người dùng:\n"
        "  - Tài khoản Admin công ty: Chỉ được quyền xem và làm việc với đúng 01 công ty hoặc hộ kinh doanh của chính mình. "
        "Hệ thống tự động ẩn toàn bộ nút 'Thêm công ty / Hộ kinh doanh' ở thanh Header và các trang quản trị, đồng thời chặn quyền tạo/xóa công ty ở tầng Backend Controller "
        "nhằm bảo vệ tính toàn vẹn dữ liệu.\n"
        "  - Tài khoản Kế toán (Accountant): Là vai trò kế toán dịch vụ chuyên nghiệp, có quyền quản lý toàn bộ danh sách các công ty và hộ kinh doanh trong hệ thống. "
        "Kế toán được cấp quyền thêm công ty mới, cấu hình tài khoản kết nối Cổng Thuế và chuyển đổi nhanh giữa các công ty qua Menu Dropdown ở Header.\n"
        "• Cơ chế tạo công ty 1 lần và ghi nhớ vĩnh viễn (One-Time Creation & Persistent Memory): Thiết kế đồng bộ giữa Cookie định danh có hạn 365 ngày "
        "và cờ IsDefault trong cơ sở dữ liệu. Người dùng chỉ cần thiết lập công ty 1 lần, các lần làm việc sau hệ thống tự động nạp sẵn cấu hình công ty đó.\n"
        "• Modal Thêm công ty / Hộ kinh doanh chuẩn FDI: Hỗ trợ 2 tab chuyển đổi 'Công ty / Doanh nghiệp' và 'Hộ kinh doanh', tự động cào tên công ty, địa chỉ "
        "chính thức từ Cổng Thuế ngay khi nhập Mã số thuế; tích hợp lưu trữ mật khẩu mã hóa cho Tài khoản HĐĐT và Tài khoản Thuế điện tử (eTax).\n"
        "• Nhật ký kiểm toán (Audit Logs): Tự động ghi vết mọi hoạt động đăng nhập, chuyển đổi công ty, tải hóa đơn và xuất báo cáo, phục vụ công tác giám sát an ninh."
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
        "Hóa đơn điện tử có định dạng gốc là tệp XML có chữ ký số. Người dùng thông thường không thể đọc hiểu trực tiếp tệp XML thô này. "
        "Module hiển thị hóa đơn điện tử dạng PDF được xây dựng nhằm giải quyết bài toán cốt lõi này:\n"
        "• Bộ phân tích cú pháp XML chuyên dụng (StandardTctParser): Bóc tách toàn diện các trường dữ liệu theo định dạng chuẩn XML của Tổng cục Thuế:\n"
        "  - Thông tin chung: Mã CQT cấp, Ký hiệu mẫu số (1C25T...), Ký hiệu hóa đơn, Số hóa đơn, Ngày lập, Đơn vị tiền tệ.\n"
        "  - Thông tin người bán & người mua: Tên công ty, Mã số thuế, Địa chỉ trụ sở, Số tài khoản ngân hàng.\n"
        "  - Danh sách dòng hàng chi tiết: Tên hàng hóa dịch vụ, Đơn vị tính, Số lượng, Đơn giá, Thành tiền chưa thuế, Thuế suất GTGT (0%, 5%, 8%, 10%), Tiền thuế.\n"
        "  - Tổng cộng: Tổng tiền hàng, Tổng tiền thuế GTGT, Tổng tiền thanh toán bằng số và bằng chữ, Trạng thái chữ ký điện tử.\n"
        "• Bản thể hiện trực quan (Visual E-Invoice Template): Thiết kế mẫu hóa đơn đạt chuẩn pháp lý và thẩm mỹ, hiển thị rõ ràng khung viền hoa văn, logo, "
        "bảng kê chi tiết và dấu kiểm tra tính toàn vẹn của chữ ký số.\n"
        "• Trình xem PDF nhúng trực tiếp (In-browser PDF Viewer): Tích hợp cửa sổ Modal xem nhanh bản thể hiện PDF hoặc file PDF gốc của nhà cung cấp "
        "ngay trên trình duyệt. Cung cấp đầy đủ công cụ: Phóng to/thu nhỏ, In trực tiếp ra máy in văn phòng, Tải tệp PDF và Tải tệp XML gốc.\n"
        "• Tải hàng loạt tệp PDF (Batch PDF Zip Export): Cho phép kế toán chọn nhiều hóa đơn cùng lúc để hệ thống tự động kết xuất các tệp PDF "
        "và đóng gói thành một file nén ZIP duy nhất theo ngày tháng và mã số thuế, tiết kiệm đến 95% thời gian lưu trữ hồ sơ chứng từ."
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
        "Nhằm đáp ứng yêu cầu hạch toán sổ sách và lập tờ khai thuế, sinh viên đã xây dựng hệ thống mẫu biểu xuất Excel tự động "
        "bằng thư viện OpenXML hiệu năng cao trên bộ nhớ (MemoryStream):\n"
        "• 5 Mẫu biểu Excel chuẩn mực kế toán doanh nghiệp:\n"
        "  1. Bảng kê chi tiết dòng hàng (ExcelDetailed): Thể hiện chi tiết từng mặt hàng của từng hóa đơn, mã sản phẩm, đơn vị tính, số lượng, đơn giá, "
        "tiền hàng, thuế suất, tiền thuế, trạng thái đối soát và số chứng từ kế toán liên kết.\n"
        "  2. Bảng kê tổng hợp hóa đơn (ExcelSummary): Mỗi hóa đơn là 1 dòng tổng hợp thông tin đối tác, tổng tiền trước thuế, thuế GTGT và tổng thanh toán, "
        "phục vụ đối chiếu số cái nhanh chóng.\n"
        "  3. Bảng kê mua vào chuẩn kê khai thuế (ExcelFullMuaVao): Bám sát mẫu bảng kê mua vào của Tờ khai thuế GTGT (Mẫu 01/GTGT), phân loại rành mạch theo từng nhóm thuế suất.\n"
        "  4. Bảng kê bán ra chuẩn kê khai thuế (ExcelFullBanRa): Bảng kê hóa đơn hàng hóa, dịch vụ bán ra theo đúng quy chuẩn kiểm toán.\n"
        "  5. Mẫu biểu tương thích phần mềm kế toán Smart Pro (ExcelSmartPro): Tự động gán mã tài khoản định khoản (Nợ TK 156/152/642, Có TK 331, Nợ TK 1331) "
        "để kế toán có thể import trực tiếp vào phần mềm kế toán Smart Pro mà không cần thao tác chỉnh sửa tay.\n"
        "• Quy chuẩn định dạng chuyên nghiệp:\n"
        "  - Tiêu đề bảng biểu in hoa đậm, đầy đủ thông tin Tên công ty, MST, Địa chỉ và Kỳ trích xuất dữ liệu.\n"
        "  - Header bảng tô màu xanh thương hiệu đồng bộ, chữ trắng đậm, có viền mỏng và tự động bật bộ lọc Excel (AutoFilter).\n"
        "  - Cột số tiền định dạng số kế toán Việt Nam (#,##0) căn lề phải; MST căn giữa; Ngày tháng hiển thị dạng dd/MM/yyyy.\n"
        "  - Dòng tổng cộng ở cuối bảng sử dụng công thức hàm =SUM(...) tự động của Excel, đảm bảo tính toán chính xác tuyệt đối."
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
        "Hệ thống bao gồm các màn hình chính được thiết kế đồng bộ, hiện đại và tối ưu hóa luồng thao tác của kế toán viên:"
    )

    screens = [
        ("Màn hình Đăng nhập (Login Screen): ", 
         "Được thiết kế hiện đại trên nền gradient tối sang trọng. Tập trung vào tính năng xác thực tài khoản và mật khẩu, "
         "cung cấp tùy chọn ghi nhớ 30 ngày, cảnh báo an ninh chuẩn CQT và các nút đăng nhập nhanh cho các vai trò (Admin, Kế toán, Người xem). "
         "Giao diện đã được tinh gọn loại bỏ các mục chọn công ty phức tạp bên ngoài, đảm bảo dữ liệu doanh nghiệp chỉ được truy cập sau khi xác thực."),

        ("Màn hình Quản lý Công ty & Dropdown Header (Company Management & Dropdown): ", 
         "Bảng thống kê toàn diện danh sách các công ty/hộ kinh doanh, số lượng hóa đơn mua vào/bán ra và trạng thái liên kết Cổng Thuế. "
         "Dropdown chọn công ty ở góc phải thanh Header cho phép tìm kiếm nhanh tên hoặc MST, làm nổi bật công ty đang chọn với màu xanh (#dbeafe). "
         "Modal 'Thêm công ty / Hộ kinh doanh mới' hỗ trợ 2 tab chuyển đổi, cào thông tin tự động từ Cổng Thuế và lưu trữ tài khoản kết nối an toàn."),

        ("Màn hình Bảng điều khiển Quản trị (Dashboard): ", 
         "Cung cấp bức tranh toàn cảnh về tình hình tài chính của doanh nghiệp: Biểu đồ cột thể hiện biến động tiền hàng và thuế theo tháng, "
         "Biểu đồ tròn cơ cấu thuế suất (0%, 5%, 8%, 10%), Top 10 đối tác có giá trị giao dịch lớn nhất và danh sách cảnh báo hóa đơn rủi ro cao."),

        ("Màn hình Quản lý & Tra cứu Hóa đơn (Invoice Management Screen): ", 
         "Trung tâm tác nghiệp chính của kế toán. Bao gồm thanh chuyển đổi Mua vào / Bán ra, bộ lọc thời gian thông minh, thanh tìm kiếm tức thời "
         "và bảng hiển thị chi tiết hóa đơn. Các hóa đơn có rủi ro sai lệch hoặc đã bị hủy được gắn huy hiệu cảnh báo màu sắc rõ ràng."),

        ("Cửa sổ Xem chi tiết & Bản thể hiện PDF Hóa đơn (Invoice PDF Viewer Modal): ", 
         "Hiển thị bản thể hiện hóa đơn điện tử trực quan theo quy chuẩn của Tổng cục Thuế, trình bày chi tiết người bán, người mua, danh sách sản phẩm, "
         "tổng tiền bằng số và bằng chữ, dấu kiểm tra chữ ký số. Tích hợp thanh công cụ: Xem bản gốc, Tải PDF, Tải XML và In trực tiếp."),

        ("Màn hình Xuất báo cáo & Template Excel (Excel Export Center): ", 
         "Cung cấp menu các mẫu biểu xuất dữ liệu chuyên biệt: Bảng kê chi tiết dòng hàng, Bảng kê tổng hợp, Bảng kê mua vào/bán ra chuẩn thuế, "
         "và tệp tích hợp phần mềm kế toán Smart Pro. Dữ liệu được kết xuất chuẩn định dạng và tải về tức thì chỉ sau 1 cú nhấp chuột.")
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
        "Quá trình thực tập tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN mang lại cho sinh viên nhiều điều kiện thuận lợi:\n"
        "• Được sự chỉ dẫn nhiệt tình, tận tâm của Ban Giám đốc và các anh/chị kỹ sư giàu kinh nghiệm; được tiếp cận trực tiếp với các bài toán nghiệp vụ "
        "thực tế mà doanh nghiệp đang giải quyết cho khách hàng.\n"
        "• Môi trường làm việc tại GNN Software cởi mở, năng động, khuyến khích sáng tạo và trang bị đầy đủ cơ sở vật chất, hệ thống máy tính và mạng nội bộ hiện đại.\n"
        "• Hệ sinh thái công nghệ ASP.NET Core và ReactJS vô cùng phong phú, tài liệu hướng dẫn chuẩn chỉ và cộng đồng hỗ trợ lớn.\n"
        "• Sinh viên có nền tảng kiến thức căn bản về lập trình web, cơ sở dữ liệu quan hệ và tư duy phân tích được đào tạo từ nhà trường."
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
        "Bên cạnh thuận lợi, sinh viên cũng gặp phải một số thử thách thực tế:\n"
        "• Sự đa dạng của cấu trúc XML hóa đơn từ các nhà cung cấp giải pháp khác nhau (VNPT, Viettel, MISA, BKAV, FPT...), đòi hỏi thuật toán bóc tách "
        "phải xử lý được nhiều trường hợp ngoại lệ để không làm mất dữ liệu dòng hàng.\n"
        "• Nghiệp vụ kế toán thuế đòi hỏi tính chính xác tuyệt đối: Phải tìm hiểu kỹ các quy định phân bổ tiền thuế GTGT (thuế suất 8% theo chính sách hỗ trợ, "
        "hàng không chịu thuế, hàng 0%) và các quy chuẩn định khoản kế toán.\n"
        "• Bài toán tối ưu hiệu năng: Xử lý xuất tệp Excel dung lượng lớn và nén hàng trăm tệp PDF thành file ZIP trong thời gian thực mà không gây quá tải bộ nhớ máy chủ.\n"
        "• Thời gian thực tập có hạn đòi hỏi sinh viên phải quản lý thời gian khoa học để vừa nghiên cứu công nghệ mới, vừa hoàn thành tốt mã nguồn và viết báo cáo."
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
        "Sau thời gian nỗ lực thực tập và làm việc nghiêm túc tại GNN Software, sinh viên đã hoàn thành 100% mục tiêu đề tài:\n"
        "1. Xây dựng hoàn chỉnh giao diện người dùng (UI/UX) hiện đại, trực quan, hỗ trợ bộ lọc thông minh và tương thích đa thiết bị (Responsive).\n"
        "2. Thiết lập trang quản trị phân quyền chặt chẽ: Tài khoản Admin chỉ quản lý đúng công ty của mình; Tài khoản Kế toán quản lý toàn diện đa công ty "
        "với cơ chế ghi nhớ tự động 1 lần duy nhất.\n"
        "3. Phát triển thành công bộ bóc tách XML chuẩn Tổng cục Thuế và hiển thị hóa đơn điện tử dạng PDF trực tiếp trên web, hỗ trợ in ấn và tải ZIP hàng loạt.\n"
        "4. Xây dựng module kết xuất 5 mẫu biểu Excel chuẩn kế toán (Chi tiết dòng hàng, Tổng hợp, Mua vào, Bán ra, Tích hợp Smart Pro) với định dạng số và công thức tự động chuẩn xác.\n"
        "5. Tích lũy được nhiều kinh nghiệm thực chiến quý báu về quy trình phát triển phần mềm doanh nghiệp, nâng cao kỹ năng làm việc nhóm và tác phong chuyên nghiệp."
    )

    p_res2 = doc.add_paragraph()
    p_res2.paragraph_format.first_line_indent = Inches(0.5)
    p_res2.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    p_res2.add_run(
        "2.2. Hướng phát triển của đề tài:\n"
        "Để tiếp tục nâng cao giá trị ứng dụng của hệ thống cho các doanh nghiệp khách hàng của GNN Software:\n"
        "• Ứng dụng Trí tuệ nhân tạo (AI/OCR): Nhận dạng và tự động bóc tách số liệu từ ảnh chụp hoặc hóa đơn scan dạng PDF không có file XML gốc.\n"
        "• Tích hợp Cảnh báo rủi ro thuế thông minh: Tự động đối chiếu mã số thuế người bán với cơ sở dữ liệu doanh nghiệp rủi ro, doanh nghiệp bỏ trốn "
        "của Tổng cục Thuế để cảnh báo sớm cho kế toán.\n"
        "• Mở rộng Open API & Webhook: Cho phép các phần mềm kế toán khác (MISA, Fast, Bravo) tự động kết nối và đồng bộ chứng từ trực tiếp qua API."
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
        "Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (2024), Quy chuẩn thiết kế phần mềm doanh nghiệp và tài liệu kỹ thuật nội bộ, GNN Software."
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
    out_file = os.path.join(out_dir, "Bao_Cao_Thuc_Tap_Cong_Ty_Phan_Mem_GNN.docx")
    build_internship_report(out_file)
