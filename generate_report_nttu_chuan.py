# -*- coding: utf-8 -*-
"""
Master Word (.docx) generator strictly following:
TRƯỜNG ĐẠI HỌC NGUYỄN TẤT THÀNH – KHOA CÔNG NGHỆ THÔNG TIN
"QUI ĐỊNH NỘI DUNG THỰC TẬP TỐT NGHIỆP"

Exact order per regulation:
1. Trang bìa (Cover page with formal border)
2. Trang bìa trong (Inner cover page)
3. Lời cảm ơn
4. Lời mở đầu
5. Nhận xét của Giảng viên hướng dẫn (Nhận xét GVHD)
6. Nhận xét của Cơ quan thực tập (Nhận xét CQTT)
7. Trang Mục lục (Auto Word TOC + structured preview)
8. Danh mục các bảng biểu
9. Danh mục các hình ảnh
10. Danh mục chữ viết tắt
11. Nhật ký thực tập tốt nghiệp (8 tuần: 05/10/2026 – 29/11/2026)
12. Phiếu nhận xét sinh viên thực tập (Phiếu Nhận xét SVTT)
13. Chương 1. Giới thiệu cơ quan thực tập và đề tài
14. Chương 2. Cơ sở lý luận về vấn đề nghiên cứu
15. Chương 3. Mô hình lý thuyết
16. Chương 4. Mô hình thực nghiệm
17. Chương 5. Kết luận và kiến nghị
18. Tài liệu tham khảo
19. Phụ lục
"""
import os
import shutil
import docx
from docx import Document
from docx.shared import Inches, Pt, Cm, RGBColor
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.enum.table import WD_TABLE_ALIGNMENT, WD_ALIGN_VERTICAL
from docx.enum.section import WD_SECTION
from docx.oxml import OxmlElement, parse_xml
from docx.oxml.ns import nsdecls, qn

from report_content_chapters import (
    TOPIC_TITLE_FULL,
    build_chapter_1,
    build_chapter_2,
    build_chapter_3,
    build_chapter_4,
    build_chapter_5,
    build_references_and_appendices,
)

NAVY = RGBColor(0, 32, 96)       # #002060
BLUE = RGBColor(29, 78, 216)     # #1D4ED8
DARK = RGBColor(15, 23, 42)      # #0F172A
MUTED = RGBColor(71, 85, 105)    # #475569
RED = RGBColor(185, 28, 28)      # #B91C1C


def set_cell_bg(cell, hex_color):
    tcPr = cell._tc.get_or_add_tcPr()
    tcPr.append(parse_xml(f'<w:shd {nsdecls("w")} w:fill="{hex_color}"/>'))


def set_cell_margins(cell, top=90, bottom=90, left=130, right=130):
    tcPr = cell._tc.get_or_add_tcPr()
    tcMar = OxmlElement('w:tcMar')
    for m, val in [('top', top), ('bottom', bottom), ('left', left), ('right', right)]:
        node = OxmlElement(f'w:{m}')
        node.set(qn('w:w'), str(val))
        node.set(qn('w:type'), 'dxa')
        tcMar.append(node)
    tcPr.append(tcMar)


def set_table_borders(table, color="CBD5E1"):
    tblPr = table._tbl.tblPr
    borders = parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        f'  <w:top w:val="single" w:sz="6" w:space="0" w:color="1E3A8A"/>'
        f'  <w:bottom w:val="single" w:sz="6" w:space="0" w:color="1E3A8A"/>'
        f'  <w:left w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'  <w:right w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'  <w:insideH w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'  <w:insideV w:val="single" w:sz="4" w:space="0" w:color="{color}"/>'
        f'</w:tblBorders>'
    )
    tblPr.append(borders)


def set_page_border(section):
    sectPr = section._sectPr
    pgBorders = parse_xml(
        f'<w:pgBorders {nsdecls("w")} w:offsetFrom="page">'
        f'  <w:top w:val="double" w:sz="12" w:space="24" w:color="002060"/>'
        f'  <w:left w:val="double" w:sz="12" w:space="24" w:color="002060"/>'
        f'  <w:bottom w:val="double" w:sz="12" w:space="24" w:color="002060"/>'
        f'  <w:right w:val="double" w:sz="12" w:space="24" w:color="002060"/>'
        f'</w:pgBorders>'
    )
    sectPr.append(pgBorders)


def set_section_margins(section):
    section.page_width = Cm(21.0)
    section.page_height = Cm(29.7)
    section.top_margin = Cm(2.5)
    section.bottom_margin = Cm(2.5)
    section.left_margin = Cm(3.5)
    section.right_margin = Cm(2.0)


def set_page_number_format(section, fmt="decimal", start=None):
    sectPr = section._sectPr
    pgNumType = sectPr.find(qn('w:pgNumType'))
    if pgNumType is None:
        pgNumType = OxmlElement('w:pgNumType')
        sectPr.append(pgNumType)
    pgNumType.set(qn('w:fmt'), fmt)
    if start is not None:
        pgNumType.set(qn('w:start'), str(start))


def add_field(paragraph, field_text):
    run = paragraph.add_run()
    run.font.name = "Times New Roman"
    run.font.size = Pt(11)
    fldChar1 = parse_xml(r'<w:fldChar %s w:fldCharType="begin"/>' % nsdecls('w'))
    instrText = parse_xml(r'<w:instrText %s xml:space="preserve"> %s </w:instrText>' % (nsdecls('w'), field_text))
    fldChar2 = parse_xml(r'<w:fldChar %s w:fldCharType="separate"/>' % nsdecls('w'))
    fldChar3 = parse_xml(r'<w:fldChar %s w:fldCharType="end"/>' % nsdecls('w'))
    run._r.append(fldChar1)
    run._r.append(instrText)
    run._r.append(fldChar2)
    run._r.append(fldChar3)


def configure_header_footer(section, show_header=True, show_page_num=True):
    section.header.is_linked_to_previous = False
    section.footer.is_linked_to_previous = False

    hp = section.header.paragraphs[0]
    hp.text = ""
    if show_header:
        hp.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        r = hp.add_run("Báo cáo Thực tập Tốt nghiệp – SVTH: Lê Ngọc Kim Ngân (2311559031) – Khoa CNTT, ĐH Nguyễn Tất Thành")
        r.font.name = "Times New Roman"
        r.font.size = Pt(10)
        r.font.italic = True
        r.font.color.rgb = MUTED
        pPr = hp._p.get_or_add_pPr()
        pPr.append(parse_xml(f'<w:pBdr {nsdecls("w")}><w:bottom w:val="single" w:sz="4" w:space="4" w:color="CBD5E1"/></w:pBdr>'))

    fp = section.footer.paragraphs[0]
    fp.text = ""
    if show_page_num:
        fp.alignment = WD_ALIGN_PARAGRAPH.CENTER
        r_pre = fp.add_run("Trang ")
        r_pre.font.name = "Times New Roman"
        r_pre.font.size = Pt(11)
        r_pre.font.color.rgb = MUTED
        add_field(fp, "PAGE")


def repeat_header_row(row):
    trPr = row._tr.get_or_add_trPr()
    trPr.append(OxmlElement('w:tblHeader'))


class ReportBuilder:
    def __init__(self):
        self.doc = Document()
        self.tables_list = []
        self.figures_list = []
        self._init_styles()

    def _init_styles(self):
        normal = self.doc.styles['Normal']
        normal.font.name = 'Times New Roman'
        normal.font.size = Pt(13)
        normal.font.color.rgb = RGBColor(0, 0, 0)
        normal.paragraph_format.line_spacing = 1.5
        normal.paragraph_format.space_before = Pt(0)
        normal.paragraph_format.space_after = Pt(6)

        for lvl, size, color in [(1, 15, NAVY), (2, 13.5, BLUE), (3, 13, DARK)]:
            st = self.doc.styles[f'Heading {lvl}']
            st.font.name = 'Times New Roman'
            st.font.size = Pt(size)
            st.font.bold = True
            st.font.color.rgb = color
            st.paragraph_format.space_before = Pt(14 if lvl == 1 else 10)
            st.paragraph_format.space_after = Pt(6)
            st.paragraph_format.keep_with_next = True

        set_section_margins(self.doc.sections[0])

    def add_page_break(self):
        self.doc.add_page_break()

    def add_front_heading(self, title):
        p = self.doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(6)
        p.paragraph_format.space_after = Pt(14)
        r = p.add_run(title.upper())
        r.font.name = 'Times New Roman'
        r.font.size = Pt(15)
        r.font.bold = True
        r.font.color.rgb = NAVY
        return p

    def add_chapter(self, title, numbered=True):
        p = self.doc.add_heading(title, level=1)
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_before = Pt(8)
        p.paragraph_format.space_after = Pt(12)
        for run in p.runs:
            run.font.name = 'Times New Roman'
            run.font.size = Pt(15)
            run.font.bold = True
            run.font.color.rgb = NAVY
        return p

    def add_h2(self, title):
        p = self.doc.add_heading(title, level=2)
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        for run in p.runs:
            run.font.name = 'Times New Roman'
            run.font.size = Pt(13.5)
            run.font.bold = True
            run.font.color.rgb = BLUE
        return p

    def add_h3(self, title):
        p = self.doc.add_heading(title, level=3)
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        for run in p.runs:
            run.font.name = 'Times New Roman'
            run.font.size = Pt(13)
            run.font.bold = True
            run.font.italic = False
            run.font.color.rgb = DARK
        return p

    def add_p(self, text, indent=True, bold=False, italic=False, align=WD_ALIGN_PARAGRAPH.JUSTIFY):
        p = self.doc.add_paragraph()
        p.alignment = align
        if indent:
            p.paragraph_format.first_line_indent = Cm(1.27)
        p.paragraph_format.line_spacing = 1.5
        p.paragraph_format.space_after = Pt(6)
        # Support simple **bold** inline markup
        parts = text.split("**")
        for idx, part in enumerate(parts):
            if not part:
                continue
            r = p.add_run(part)
            r.font.name = 'Times New Roman'
            r.font.size = Pt(13)
            r.font.bold = bold or (idx % 2 == 1)
            r.font.italic = italic
        return p

    def add_bullets(self, items):
        for item in items:
            p = self.doc.add_paragraph()
            p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
            p.paragraph_format.left_indent = Cm(1.27)
            p.paragraph_format.first_line_indent = Cm(-0.45)
            p.paragraph_format.line_spacing = 1.45
            p.paragraph_format.space_after = Pt(5)
            r_bul = p.add_run("–  ")
            r_bul.font.name = 'Times New Roman'
            r_bul.font.size = Pt(13)
            r_bul.font.bold = True
            parts = item.split("**")
            for idx, part in enumerate(parts):
                if not part:
                    continue
                r = p.add_run(part)
                r.font.name = 'Times New Roman'
                r.font.size = Pt(13)
                r.font.bold = (idx % 2 == 1)

    def add_formula(self, formula_text):
        tbl = self.doc.add_table(rows=1, cols=1)
        tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
        cell = tbl.cell(0, 0)
        set_cell_bg(cell, "F8FAFC")
        set_cell_margins(cell, top=90, bottom=90, left=180, right=180)
        set_table_borders(tbl, color="CBD5E1")
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.space_after = Pt(0)
        p.paragraph_format.line_spacing = 1.25
        r = p.add_run(formula_text)
        r.font.name = "Cambria Math"
        r.font.size = Pt(11.5)
        r.font.bold = True
        r.font.color.rgb = NAVY
        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_after = Pt(4)

    def add_code_block(self, caption, code_text):
        p_cap = self.doc.add_paragraph()
        p_cap.paragraph_format.space_before = Pt(6)
        p_cap.paragraph_format.space_after = Pt(3)
        p_cap.paragraph_format.keep_with_next = True
        rc = p_cap.add_run(caption)
        rc.font.name = 'Times New Roman'
        rc.font.size = Pt(12)
        rc.font.bold = True
        rc.font.italic = True
        rc.font.color.rgb = BLUE

        tbl = self.doc.add_table(rows=1, cols=1)
        tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
        cell = tbl.cell(0, 0)
        set_cell_bg(cell, "F1F5F9")
        set_cell_margins(cell, top=100, bottom=100, left=160, right=160)
        set_table_borders(tbl, color="94A3B8")
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
        p.paragraph_format.line_spacing = 1.15
        p.paragraph_format.space_after = Pt(0)
        r = p.add_run(code_text)
        r.font.name = "Consolas"
        r.font.size = Pt(9.5)
        r.font.color.rgb = DARK

        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_after = Pt(4)

    def add_table(self, caption, headers, rows, col_widths=None):
        self.tables_list.append(caption)
        p_cap = self.doc.add_paragraph()
        p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_cap.paragraph_format.space_before = Pt(8)
        p_cap.paragraph_format.space_after = Pt(4)
        p_cap.paragraph_format.keep_with_next = True
        rc = p_cap.add_run(caption)
        rc.font.name = 'Times New Roman'
        rc.font.size = Pt(12)
        rc.font.bold = True
        rc.font.italic = True
        rc.font.color.rgb = NAVY

        table = self.doc.add_table(rows=1 + len(rows), cols=len(headers))
        table.alignment = WD_TABLE_ALIGNMENT.CENTER
        table.autofit = False
        set_table_borders(table)

        # Header row
        hdr_row = table.rows[0]
        repeat_header_row(hdr_row)
        for j, h_text in enumerate(headers):
            cell = hdr_row.cells[j]
            if col_widths:
                cell.width = Inches(col_widths[j])
            cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
            set_cell_bg(cell, "1E3A8A")
            set_cell_margins(cell, top=90, bottom=90, left=100, right=100)
            p = cell.paragraphs[0]
            p.alignment = WD_ALIGN_PARAGRAPH.CENTER
            p.paragraph_format.line_spacing = 1.15
            p.paragraph_format.space_after = Pt(0)
            r = p.add_run(h_text)
            r.font.name = 'Times New Roman'
            r.font.size = Pt(11.5)
            r.font.bold = True
            r.font.color.rgb = RGBColor(255, 255, 255)

        # Data rows
        for i, row_data in enumerate(rows):
            row = table.rows[i + 1]
            bg = "F8FAFC" if i % 2 == 1 else "FFFFFF"
            for j, val in enumerate(row_data):
                cell = row.cells[j]
                if col_widths:
                    cell.width = Inches(col_widths[j])
                cell.vertical_alignment = WD_ALIGN_VERTICAL.CENTER
                set_cell_bg(cell, bg)
                set_cell_margins(cell, top=75, bottom=75, left=100, right=100)
                p = cell.paragraphs[0]
                p.alignment = WD_ALIGN_PARAGRAPH.CENTER if j == 0 and len(str(val)) <= 8 else WD_ALIGN_PARAGRAPH.LEFT
                p.paragraph_format.line_spacing = 1.2
                p.paragraph_format.space_after = Pt(0)
                r = p.add_run(str(val))
                r.font.name = 'Times New Roman'
                r.font.size = Pt(11)
                if j == 0 and len(str(val)) <= 10:
                    r.font.bold = True

        sp = self.doc.add_paragraph()
        sp.paragraph_format.space_after = Pt(6)

    def add_figure(self, img_path, caption, width=6.0):
        self.figures_list.append(caption)
        p_img = self.doc.add_paragraph()
        p_img.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_img.paragraph_format.space_before = Pt(8)
        p_img.paragraph_format.space_after = Pt(4)
        p_img.paragraph_format.keep_with_next = True
        run = p_img.add_run()
        run.add_picture(img_path, width=Inches(width))

        p_cap = self.doc.add_paragraph()
        p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_cap.paragraph_format.space_after = Pt(10)
        rc = p_cap.add_run(caption)
        rc.font.name = 'Times New Roman'
        rc.font.size = Pt(11.5)
        rc.font.italic = True
        rc.font.bold = True
        rc.font.color.rgb = DARK

    def add_screenshot_placeholder(self, caption, hint):
        self.figures_list.append(caption)
        tbl = self.doc.add_table(rows=1, cols=1)
        tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
        cell = tbl.cell(0, 0)
        cell.width = Inches(6.2)
        set_cell_bg(cell, "F8FAFC")
        set_cell_margins(cell, top=360, bottom=360, left=200, right=200)
        set_table_borders(tbl, color="93C5FD")
        p = cell.paragraphs[0]
        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p.paragraph_format.line_spacing = 1.3
        p.paragraph_format.space_after = Pt(0)
        r1 = p.add_run("[ KHUNG ĐỊNH VỊ CHÈN ẢNH CHỤP MÀN HÌNH THỰC TẾ ]\n")
        r1.font.name = 'Times New Roman'
        r1.font.size = Pt(11.5)
        r1.font.bold = True
        r1.font.color.rgb = BLUE
        r2 = p.add_run(hint)
        r2.font.name = 'Times New Roman'
        r2.font.size = Pt(11)
        r2.font.italic = True
        r2.font.color.rgb = MUTED

        p_cap = self.doc.add_paragraph()
        p_cap.alignment = WD_ALIGN_PARAGRAPH.CENTER
        p_cap.paragraph_format.space_before = Pt(4)
        p_cap.paragraph_format.space_after = Pt(10)
        rc = p_cap.add_run(caption)
        rc.font.name = 'Times New Roman'
        rc.font.size = Pt(11.5)
        rc.font.italic = True
        rc.font.bold = True
        rc.font.color.rgb = DARK

    def add_ref_item(self, text):
        p = self.doc.add_paragraph()
        p.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        p.paragraph_format.left_indent = Cm(1.0)
        p.paragraph_format.first_line_indent = Cm(-1.0)
        p.paragraph_format.line_spacing = 1.35
        p.paragraph_format.space_after = Pt(5)
        r = p.add_run(text)
        r.font.name = 'Times New Roman'
        r.font.size = Pt(12.5)


def build_cover_page(r, is_inner=False):
    """Build Trang bìa (is_inner=False) or Trang bìa trong (is_inner=True)"""
    p_top = r.doc.add_paragraph()
    p_top.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_top.paragraph_format.line_spacing = 1.25
    p_top.paragraph_format.space_after = Pt(4)
    r1 = p_top.add_run("BỘ GIÁO DỤC VÀ ĐÀO TẠO\n")
    r1.font.name = 'Times New Roman'
    r1.font.size = Pt(13)
    r1.font.bold = True
    r2 = p_top.add_run("TRƯỜNG ĐẠI HỌC NGUYỄN TẤT THÀNH\n")
    r2.font.name = 'Times New Roman'
    r2.font.size = Pt(15)
    r2.font.bold = True
    r2.font.color.rgb = NAVY
    r3 = p_top.add_run("KHOA CÔNG NGHỆ THÔNG TIN\n")
    r3.font.name = 'Times New Roman'
    r3.font.size = Pt(14)
    r3.font.bold = True
    r3.font.color.rgb = BLUE
    r4 = p_top.add_run("────────── ★ ──────────")
    r4.font.name = 'Times New Roman'
    r4.font.size = Pt(12)
    r4.font.color.rgb = NAVY

    r.doc.add_paragraph().paragraph_format.space_after = Pt(22)

    p_title = r.doc.add_paragraph()
    p_title.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_title.paragraph_format.space_after = Pt(14)
    rt = p_title.add_run("BÁO CÁO THỰC TẬP TỐT NGHIỆP")
    rt.font.name = 'Times New Roman'
    rt.font.size = Pt(22)
    rt.font.bold = True
    rt.font.color.rgb = RED

    p_sub = r.doc.add_paragraph()
    p_sub.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_sub.paragraph_format.space_after = Pt(8)
    rs = p_sub.add_run("ĐỀ TÀI THỰC HIỆN:")
    rs.font.name = 'Times New Roman'
    rs.font.size = Pt(13)
    rs.font.bold = True
    rs.font.color.rgb = DARK

    # Framed Topic Box
    tbl = r.doc.add_table(rows=1, cols=1)
    tbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    cell = tbl.cell(0, 0)
    cell.width = Inches(6.0)
    set_cell_bg(cell, "EFF6FF" if not is_inner else "FFFFFF")
    set_cell_margins(cell, top=140, bottom=140, left=160, right=160)
    set_table_borders(tbl, color="1E3A8A")
    pt = cell.paragraphs[0]
    pt.alignment = WD_ALIGN_PARAGRAPH.CENTER
    pt.paragraph_format.line_spacing = 1.35
    pt.paragraph_format.space_after = Pt(0)
    r_topic = pt.add_run(TOPIC_TITLE_FULL)
    r_topic.font.name = 'Times New Roman'
    r_topic.font.size = Pt(13.5)
    r_topic.font.bold = True
    r_topic.font.color.rgb = NAVY

    r.doc.add_paragraph().paragraph_format.space_after = Pt(28)

    # Info block
    info_rows = [
        ("Giảng viên hướng dẫn:", "ThS. LÝ QUANG VINH"),
        ("Sinh viên thực hiện:", "LÊ NGỌC KIM NGÂN"),
        ("Mã số sinh viên:", "2311559031"),
        ("Khóa học / Chuyên ngành:", "Khóa 2023 – 2027  |  Công nghệ Thông tin"),
        ("Đơn vị thực tập:", "CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN"),
        ("Mã số thuế đơn vị:", "0314094922"),
    ]
    if is_inner:
        info_rows.append(("Cán bộ hướng dẫn tại DN:", "Bà Nguyễn Thị Hằng (Giám đốc) / Trưởng bộ phận Kỹ thuật"))
        info_rows.append(("Thời gian thực tập:", "Từ 05/10/2026 đến 29/11/2026 (08 tuần)"))

    itbl = r.doc.add_table(rows=len(info_rows), cols=2)
    itbl.alignment = WD_TABLE_ALIGNMENT.CENTER
    # Borderless info table
    tblPr = itbl._tbl.tblPr
    tblPr.append(parse_xml(
        f'<w:tblBorders {nsdecls("w")}>'
        '  <w:top w:val="none"/><w:bottom w:val="none"/>'
        '  <w:left w:val="none"/><w:right w:val="none"/>'
        '  <w:insideH w:val="none"/><w:insideV w:val="none"/>'
        '</w:tblBorders>'
    ))
    for idx, (k, v) in enumerate(info_rows):
        c0 = itbl.cell(idx, 0)
        c1 = itbl.cell(idx, 1)
        c0.width = Inches(2.2)
        c1.width = Inches(3.8)
        set_cell_margins(c0, top=45, bottom=45, left=80, right=40)
        set_cell_margins(c1, top=45, bottom=45, left=40, right=80)
        p0 = c0.paragraphs[0]
        p0.paragraph_format.space_after = Pt(0)
        rk = p0.add_run(k)
        rk.font.name = 'Times New Roman'
        rk.font.size = Pt(12.5)
        rk.font.bold = True

        p1 = c1.paragraphs[0]
        p1.paragraph_format.space_after = Pt(0)
        rv = p1.add_run(v)
        rv.font.name = 'Times New Roman'
        rv.font.size = Pt(12.5)
        rv.font.bold = idx in (0, 1, 2, 4)
        if idx in (0, 1):
            rv.font.color.rgb = NAVY

    r.doc.add_paragraph().paragraph_format.space_after = Pt(36 if not is_inner else 18)

    p_loc = r.doc.add_paragraph()
    p_loc.alignment = WD_ALIGN_PARAGRAPH.CENTER
    rl = p_loc.add_run("TP. HỒ CHÍ MINH, THÁNG 11 NĂM 2026")
    rl.font.name = 'Times New Roman'
    rl.font.size = Pt(12.5)
    rl.font.bold = True
    rl.font.color.rgb = NAVY


def build_front_matter(r):
    """Build all front-matter sections strictly in NTTU regulation order"""
    # ------------------------------------------------------------
    # 3. LỜI CẢM ƠN
    # ------------------------------------------------------------
    r.add_front_heading("LỜI CẢM ƠN")
    r.add_p(
        "Lời đầu tiên, em xin gửi lời cảm ơn chân thành và sâu sắc nhất đến Ban Giám hiệu Trường Đại học Nguyễn Tất "
        "Thành cùng quý thầy cô Khoa Công nghệ Thông tin đã tận tâm truyền đạt nền tảng kiến thức chuyên môn vững chắc "
        "và tạo điều kiện thuận lợi để em tham gia kỳ Thực tập Tốt nghiệp gắn liền với môi trường doanh nghiệp thực tế."
    )
    r.add_p(
        "Em xin bày tỏ lòng biết ơn sâu sắc đến ThS. Lý Quang Vinh – Giảng viên hướng dẫn thực tập, người đã tận tình "
        "định hướng phương pháp nghiên cứu khoa học, góp ý hoàn thiện cấu trúc báo cáo và theo sát tiến độ học tập của "
        "em trong suốt thời gian thực hiện đề tài."
    )
    r.add_p(
        "Em xin trân trọng cảm ơn Ban Giám đốc (Bà Nguyễn Thị Hằng) cùng tập thể các anh/chị kỹ sư phần mềm tại Công ty "
        "TNHH Giải pháp Công nghệ Phần mềm GNN (GNN Software Co., Ltd) đã tin tưởng tiếp nhận, tạo không gian làm việc "
        "chuyên nghiệp và chia sẻ nhiều kinh nghiệm quý báu về quy trình thiết kế giao diện người dùng (UI/UX), chuẩn hóa "
        "nghiệp vụ hóa đơn điện tử và kiểm thử phần mềm thực chiến."
    )
    r.add_p(
        "Đồng thời, em cũng xin gửi lời cảm ơn đến bạn Trương Bảo Duy – thành viên phụ trách Backend trong dự án "
        "InvoiceManager, đã luôn phối hợp ăn ý, hỗ trợ xây dựng các API đồng bộ dữ liệu chính xác giúp em hoàn thiện trọn "
        "vẹn các phân hệ giao diện theo đúng tiến độ. Dù đã nỗ lực tối đa, báo cáo khó tránh khỏi những thiếu sót nhất "
        "định; em rất mong nhận được ý kiến đóng góp quý báu từ quý thầy cô để hoàn thiện hơn trong chặng đường nghề "
        "nghiệp sắp tới."
    )
    p_sig = r.doc.add_paragraph()
    p_sig.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p_sig.paragraph_format.space_before = Pt(12)
    rs = p_sig.add_run("TP. Hồ Chí Minh, tháng 11 năm 2026\nSinh viên thực hiện\n\nLê Ngọc Kim Ngân")
    rs.font.name = 'Times New Roman'
    rs.font.size = Pt(12.5)
    rs.font.bold = True
    rs.font.italic = True
    r.add_page_break()

    # ------------------------------------------------------------
    # 4. LỜI MỞ ĐẦU
    # ------------------------------------------------------------
    r.add_front_heading("LỜI MỞ ĐẦU")
    r.add_p(
        "Trong bối cảnh chuyển đổi số mạnh mẽ của nền kinh tế Việt Nam, việc áp dụng bắt buộc Hóa đơn điện tử theo Nghị "
        "định 123/2020/NĐ-CP và Thông tư 78/2021/TT-BTC đã tạo ra khối lượng dữ liệu chứng từ khổng lồ phát sinh mỗi ngày "
        "tại các doanh nghiệp và hộ kinh doanh. Tuy nhiên, thực tế tác nghiệp cho thấy đội ngũ kế toán vẫn gặp nhiều trở "
        "ngại khi phải quản lý đồng thời nhiều mã số thuế trên các giao diện tra cứu rời rạc, thiếu trực quan, khó đối "
        "soát sai lệch thuế và tốn nhiều thao tác thủ công khi lưu trữ bản gốc PDF/XML hay kết xuất Excel hạch toán."
    )
    r.add_p(
        "Đợt Thực tập Tốt nghiệp tại Công ty TNHH Giải pháp Công nghệ Phần mềm GNN (bắt đầu từ ngày 05/10/2026) là cơ "
        "hội quý báu giúp em vận dụng kiến thức lý thuyết từ giảng đường vào dự án thực tế: “InvoiceManager — Hệ thống "
        "quản lý, tra cứu, đối soát và đồng bộ hóa đơn điện tử doanh nghiệp”. Trong dự án này, em đảm nhận vai trò phát "
        "triển toàn bộ phân hệ Giao diện và Trải nghiệm Người dùng (Frontend UI/UX) bằng nền tảng ASP.NET Core 8 MVC "
        "Razor Views, HTML5/CSS3/JavaScript, Bootstrap 5 và thư viện biểu đồ Chart.js."
    )
    r.add_p(
        "Báo cáo này trình bày có hệ thống toàn bộ kết quả nghiên cứu, cơ sở lý luận, mô hình lý thuyết thiết kế giao "
        "diện – phân quyền thích ứng, quá trình cài đặt thực nghiệm, kiểm thử luồng người dùng và những bài học kinh "
        "nghiệm tích lũy được trong suốt kỳ thực tập tại doanh nghiệp."
    )
    r.add_page_break()

    # ------------------------------------------------------------
    # 5. NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN
    # ------------------------------------------------------------
    r.add_front_heading("NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN")
    r.add_p("Họ và tên sinh viên: Lê Ngọc Kim Ngân                                   MSSV: 2311559031", indent=False, bold=True)
    r.add_p("Giảng viên hướng dẫn: ThS. Lý Quang Vinh                               Khoa: Công nghệ Thông tin", indent=False, bold=True)
    r.add_p("Đơn vị thực tập: Công ty TNHH Giải pháp Công nghệ Phần mềm GNN", indent=False, bold=True)
    r.add_p("Nội dung nhận xét (về tinh thần, thái độ, tiến độ, chất lượng nội dung và hình thức báo cáo):", indent=False, bold=True)
    for _ in range(11):
        r.add_p("................................................................................................................................................", indent=False)
    r.add_p("Đánh giá chung:   ☐ Đạt yêu cầu bảo vệ        ☐ Chỉnh sửa bổ sung        ☐ Không đạt", indent=False, bold=True)
    r.add_p("Điểm đánh giá (thang điểm 10): ............. / 10   (Bằng chữ: ............................................................)", indent=False, bold=True)
    p_s1 = r.doc.add_paragraph()
    p_s1.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p_s1.paragraph_format.space_before = Pt(14)
    r_s1 = p_s1.add_run("TP. Hồ Chí Minh, ngày ..... tháng ..... năm 2026\nGIẢNG VIÊN HƯỚNG DẪN\n(Ký và ghi rõ họ tên)\n\n\nThS. Lý Quang Vinh")
    r_s1.font.name = 'Times New Roman'
    r_s1.font.size = Pt(12.5)
    r_s1.font.bold = True
    r.add_page_break()

    # ------------------------------------------------------------
    # 6. NHẬN XÉT CỦA CƠ QUAN THỰC TẬP
    # ------------------------------------------------------------
    r.add_front_heading("NHẬN XÉT CỦA CƠ QUAN THỰC TẬP")
    r.add_p("Tên cơ quan thực tập: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN", indent=False, bold=True)
    r.add_p("Địa chỉ: Số 2/2 Phùng Văn Cung, Phường Cầu Kiệu, Quận Phú Nhuận, TP. Hồ Chí Minh", indent=False)
    r.add_p("Họ và tên sinh viên thực tập: Lê Ngọc Kim Ngân                       MSSV: 2311559031", indent=False, bold=True)
    r.add_p("Thời gian thực tập: Từ ngày 05/10/2026 đến ngày 29/11/2026", indent=False)
    r.add_p("Bộ phận / Vị trí thực tập: Phòng Kỹ thuật & Phát triển Phần mềm – Frontend UI/UX Developer", indent=False)
    r.add_p("Nhận xét của Cơ quan thực tập về ý thức kỷ luật, năng lực chuyên môn và kết quả công việc:", indent=False, bold=True)
    for _ in range(10):
        r.add_p("................................................................................................................................................", indent=False)
    r.add_p("Đánh giá mức độ hoàn thành:   ☐ Xuất sắc     ☐ Tốt     ☐ Khá     ☐ Trung bình     ☐ Không đạt", indent=False, bold=True)
    p_s2 = r.doc.add_paragraph()
    p_s2.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p_s2.paragraph_format.space_before = Pt(14)
    r_s2 = p_s2.add_run("TP. Hồ Chí Minh, ngày ..... tháng ..... năm 2026\nXÁC NHẬN CỦA CƠ QUAN THỰC TẬP\n(Ký tên, ghi rõ họ tên và đóng dấu)")
    r_s2.font.name = 'Times New Roman'
    r_s2.font.size = Pt(12.5)
    r_s2.font.bold = True
    r.add_page_break()

    # ------------------------------------------------------------
    # 7. MỤC LỤC (Word Auto TOC Field + hướng dẫn cập nhật)
    # ------------------------------------------------------------
    r.add_front_heading("MỤC LỤC")
    p_toc_hint = r.doc.add_paragraph()
    p_toc_hint.alignment = WD_ALIGN_PARAGRAPH.CENTER
    p_toc_hint.paragraph_format.space_after = Pt(8)
    rh = p_toc_hint.add_run("(Mục lục tự động chuẩn Word — Nhấp chuột phải vào vùng mục lục bên dưới chọn 'Update Field' để cập nhật số trang sau khi chèn thêm ảnh chụp màn hình)")
    rh.font.name = 'Times New Roman'
    rh.font.size = Pt(10.5)
    rh.font.italic = True
    rh.font.color.rgb = MUTED

    p_toc = r.doc.add_paragraph()
    add_field(p_toc, 'TOC \\o "1-3" \\h \\z \\u')

    # Also provide a clean structured outline preview below the TOC field so it's readable immediately
    outline_items = [
        ("LỜI CẢM ƠN", "i"),
        ("LỜI MỞ ĐẦU", "ii"),
        ("NHẬN XÉT CỦA GIẢNG VIÊN HƯỚNG DẪN", "iii"),
        ("NHẬN XÉT CỦA CƠ QUAN THỰC TẬP", "iv"),
        ("MỤC LỤC", "v"),
        ("DANH MỤC CÁC BẢNG BIỂU", "vi"),
        ("DANH MỤC CÁC HÌNH ẢNH", "vii"),
        ("DANH MỤC CHỮ VIẾT TẮT", "viii"),
        ("NHẬT KÝ THỰC TẬP TỐT NGHIỆP", "ix"),
        ("PHIẾU NHẬN XÉT SINH VIÊN THỰC TẬP", "xi"),
        ("CHƯƠNG 1. GIỚI THIỆU CƠ QUAN THỰC TẬP VÀ ĐỀ TÀI", "1"),
        ("    1.1. Giới thiệu cơ quan thực tập", "1"),
        ("    1.2. Lý do chọn đề tài", ""),
        ("    1.3. Mục tiêu đề tài", ""),
        ("    1.4. Đối tượng nghiên cứu", ""),
        ("    1.5. Phạm vi nghiên cứu", ""),
        ("    1.6. Bố cục đề tài", ""),
        ("CHƯƠNG 2. CƠ SỞ LÝ LUẬN VỀ VẤN ĐỀ NGHIÊN CỨU", ""),
        ("    2.1. Tóm tắt hoạt động tại cơ quan thực tập liên quan đến đề tài", ""),
        ("    2.2. Các lý thuyết và nghiên cứu trước đây liên quan đến đề tài", ""),
        ("    2.3. Phân tích vấn đề cần giải quyết", ""),
        ("    2.4. Đề xuất giải pháp", ""),
        ("CHƯƠNG 3. MÔ HÌNH LÝ THUYẾT", ""),
        ("    3.1. Các khái niệm và nền tảng công nghệ giải quyết vấn đề", ""),
        ("    3.2. Mô hình phân tích yêu cầu và các ràng buộc hệ thống", ""),
        ("    3.3. Mô hình toán học tổng hợp tài chính và Luồng tương tác hệ thống", ""),
        ("    3.4. Thiết kế kiến trúc giao diện (UI/UX Design System)", ""),
        ("CHƯƠNG 4. MÔ HÌNH THỰC NGHIỆM", ""),
        ("    4.1. Môi trường cài đặt, triển khai và dữ liệu thực nghiệm", ""),
        ("    4.2. Kết quả hiện thực hóa các phân hệ giao diện thực nghiệm", ""),
        ("    4.3. Thực nghiệm kiểm thử hệ thống và phân tích đánh giá kết quả", ""),
        ("CHƯƠNG 5. KẾT LUẬN VÀ KIẾN NGHỊ", ""),
        ("    5.1. Tổng kết quá trình thực hiện và khẳng định kết quả đề tài", ""),
        ("    5.2. Đóng góp của đề tài, thuận lợi và khó khăn trong quá trình thực tập", ""),
        ("    5.3. Hạn chế còn tồn tại", ""),
        ("    5.4. Kiến nghị và hướng phát triển trong tương lai", ""),
        ("TÀI LIỆU THAM KHẢO", ""),
        ("PHỤ LỤC", ""),
    ]
    for title, pg in outline_items:
        p = r.doc.add_paragraph()
        p.paragraph_format.space_after = Pt(2)
        p.paragraph_format.line_spacing = 1.2
        is_major = not title.startswith("    ")
        rr = p.add_run(title + (f"   ({pg})" if pg else ""))
        rr.font.name = 'Times New Roman'
        rr.font.size = Pt(11.5 if is_major else 11)
        rr.font.bold = is_major
        if is_major:
            rr.font.color.rgb = NAVY
    r.add_page_break()

    # ------------------------------------------------------------
    # 8. DANH MỤC CÁC BẢNG BIỂU
    # ------------------------------------------------------------
    r.add_front_heading("DANH MỤC CÁC BẢNG BIỂU")
    list_tables = [
        ["Bảng 1.1", "Thông tin pháp lý cơ bản của Công ty TNHH Giải pháp Công nghệ Phần mềm GNN", "Chương 1"],
        ["Bảng 1.2", "Danh mục ngành nghề kinh doanh và giải pháp trọng tâm của GNN Software", "Chương 1"],
        ["Bảng 1.3", "Phân công trách nhiệm chi tiết giữa các thành viên trong dự án InvoiceManager", "Chương 1"],
        ["Bảng 1.4", "Hệ thống mục tiêu cụ thể và tiêu chí đánh giá hoàn thành của đề tài", "Chương 1"],
        ["Bảng 2.1", "Tổng hợp các văn bản pháp lý làm cơ sở thiết kế giao diện nghiệp vụ hóa đơn điện tử", "Chương 2"],
        ["Bảng 2.2", "Vận dụng 10 nguyên lý Heuristic của Jakob Nielsen vào thiết kế giao diện InvoiceManager", "Chương 2"],
        ["Bảng 2.3", "So sánh đánh giá giao diện và trải nghiệm người dùng của các hệ thống liên quan", "Chương 2"],
        ["Bảng 2.4", "Ánh xạ giữa các vấn đề nghiên cứu và giải pháp Frontend đề xuất", "Chương 2"],
        ["Bảng 3.1", "Đặc tả danh mục yêu cầu chức năng cho lớp giao diện Frontend hệ thống InvoiceManager", "Chương 3"],
        ["Bảng 3.2", "Ma trận phân quyền hiển thị giao diện và kiểm soát thao tác (RBAC UI Matrix)", "Chương 3"],
        ["Bảng 3.3", "Hệ thống quy chuẩn màu sắc, kiểu chữ và không gian (Design Tokens) của InvoiceManager", "Chương 3"],
        ["Bảng 4.1", "Môi trường cài đặt và thông số bộ dữ liệu thực nghiệm của dự án InvoiceManager", "Chương 4"],
        ["Bảng 4.2", "Kết quả thực thi 15 kịch bản kiểm thử luồng người dùng (UAT) trên hệ thống InvoiceManager", "Chương 4"],
        ["Bảng 4.3", "Kết quả đo lường hiệu năng giao diện Web trên các màn hình trọng yếu (Lighthouse)", "Chương 4"],
        ["Bảng PL.1", "Thông tin tài khoản kiểm thử phân quyền trên môi trường chạy cục bộ", "Phụ lục"],
    ]
    r.add_table("Danh mục các bảng biểu sử dụng trong báo cáo", ["Ký hiệu", "Tên bảng biểu", "Vị trí"], list_tables, [1.0, 4.5, 1.0])
    r.add_page_break()

    # ------------------------------------------------------------
    # 9. DANH MỤC CÁC HÌNH ẢNH
    # ------------------------------------------------------------
    r.add_front_heading("DANH MỤC CÁC HÌNH ẢNH")
    list_figs = [
        ["Hình 1.1", "Sơ đồ cơ cấu tổ chức Công ty TNHH Giải pháp Công nghệ Phần mềm GNN và phân công nhóm dự án", "Chương 1"],
        ["Hình 2.1", "Quy trình nghiệp vụ quản lý, đối soát và lưu trữ Hóa đơn điện tử chuẩn NĐ 123/2020/NĐ-CP", "Chương 2"],
        ["Hình 3.1", "Kiến trúc tổng thể hệ thống InvoiceManager và phân tách ranh giới Frontend – Backend", "Chương 3"],
        ["Hình 3.2", "Mô hình phân quyền thích ứng giao diện người dùng (Adaptive RBAC UI) cho 03 vai trò", "Chương 3"],
        ["Hình 3.3", "Sơ đồ tuần tự luồng tương tác bất đồng bộ Tải hàng loạt hóa đơn gốc PDF/XML và xuất file nén ZIP", "Chương 3"],
        ["Hình 4.1", "Giao diện màn hình Đăng nhập (/Account/Login) và Trang Quản trị người dùng (/Account/Settings)", "Chương 4"],
        ["Hình 4.2", "Thanh Header chuyển đổi nhanh Multi-Tenant và Giao diện Quản lý Công ty / Hộ kinh doanh (/TaxAccount)", "Chương 4"],
        ["Hình 4.3", "Màn hình Quản lý, Tra cứu Hóa đơn điện tử (/phan-mem-ke-toan) và Bộ lọc Offcanvas Filter Drawer", "Chương 4"],
        ["Hình 4.4", "Giao diện xem bản thể hiện Hóa đơn PDF chuẩn NĐ 123, Tiến trình tải hàng loạt PDF+XML và Xuất Excel", "Chương 4"],
        ["Hình 4.5", "Giao diện Bảng điều khiển Tài chính (Dashboard) và các biểu đồ trực quan Chart.js (/Dashboard)", "Chương 4"],
        ["Hình 4.6", "Giao diện Trung tâm Nhập & Đồng bộ Hóa đơn trực tiếp từ Cổng Thuế và Tải lên tệp (/Import)", "Chương 4"],
        ["Hình 4.7", "So sánh trang /Feedback theo vai trò (Admin công ty vs Kế toán) và Modal Feedback kèm Chụp trạng thái", "Chương 4"],
        ["Hình 4.8", "Kết quả thực nghiệm so sánh số bước thao tác nghiệp vụ và điểm đánh giá hiệu năng Lighthouse", "Chương 4"],
    ]
    r.add_table("Danh mục các hình ảnh và sơ đồ kỹ thuật trong báo cáo", ["Ký hiệu", "Tên hình ảnh / sơ đồ", "Vị trí"], list_figs, [1.0, 4.5, 1.0])
    r.add_page_break()

    # ------------------------------------------------------------
    # 10. DANH MỤC CHỮ VIẾT TẮT
    # ------------------------------------------------------------
    r.add_front_heading("DANH MỤC CHỮ VIẾT TẮT")
    abbr_rows = [
        ["AJAX", "Asynchronous JavaScript and XML", "Kỹ thuật trao đổi dữ liệu bất đồng bộ không tải lại trang"],
        ["API", "Application Programming Interface", "Giao diện lập trình ứng dụng"],
        ["CLS", "Cumulative Layout Shift", "Chỉ số độ dịch chuyển bố cục tích lũy của trang Web"],
        ["CQT", "Cơ quan Thuế", "Cơ quan quản lý thuế Nhà nước (Tổng cục Thuế / Chi cục Thuế)"],
        ["CSRF", "Cross-Site Request Forgery", "Tấn công giả mạo yêu cầu liên trang"],
        ["CSS", "Cascading Style Sheets", "Ngôn ngữ định dạng trình bày giao diện Web"],
        ["DN", "Doanh nghiệp", "Tổ chức kinh tế có mã số thuế hoạt động theo luật doanh nghiệp"],
        ["DOM", "Document Object Model", "Mô hình đối tượng tài liệu HTML trên trình duyệt"],
        ["FCP", "First Contentful Paint", "Thời gian hiển thị nội dung đầu tiên của trang Web"],
        ["GDT", "General Department of Taxation", "Tổng cục Thuế Việt Nam (hoadondientu.gdt.gov.vn)"],
        ["GTGT", "Giá trị gia tăng", "Thuế giá trị gia tăng (VAT)"],
        ["HĐĐT", "Hóa đơn điện tử", "Hóa đơn có mã hoặc không có mã của CQT ở dạng dữ liệu điện tử"],
        ["HKD", "Hộ kinh doanh", "Hộ kinh doanh cá thể nộp thuế theo phương pháp kê khai"],
        ["HTML", "HyperText Markup Language", "Ngôn ngữ đánh dấu siêu văn bản"],
        ["JSON", "JavaScript Object Notation", "Định dạng trao đổi dữ liệu nhẹ giữa Frontend và Backend"],
        ["KCT", "Không chịu thuế", "Đối tượng hàng hóa dịch vụ không chịu thuế GTGT"],
        ["KPI", "Key Performance Indicator", "Chỉ số đo lường tổng hợp tài chính – hiệu suất"],
        ["LCP", "Largest Contentful Paint", "Thời gian vẽ thành phần nội dung lớn nhất của trang Web"],
        ["MST", "Mã số thuế", "Dãy 10 hoặc 14 chữ số định danh duy nhất người nộp thuế"],
        ["MVC", "Model – View – Controller", "Mẫu kiến trúc phân tách dữ liệu, giao diện và điều khiển"],
        ["NĐ-CP", "Nghị định Chính phủ", "Văn bản quy phạm pháp luật do Chính phủ ban hành"],
        ["PDF", "Portable Document Format", "Định dạng tài liệu di động thể hiện hóa đơn gốc"],
        ["QĐ-TCT", "Quyết định Tổng cục Thuế", "Quy chuẩn kỹ thuật do Tổng cục Thuế ban hành"],
        ["RBAC", "Role-Based Access Control", "Cơ chế kiểm soát truy cập và phân quyền theo vai trò"],
        ["TT-BTC", "Thông tư Bộ Tài chính", "Văn bản hướng dẫn nghiệp vụ do Bộ Tài chính ban hành"],
        ["UAT", "User Acceptance Testing", "Kiểm thử chấp nhận luồng nghiệp vụ người dùng cuối"],
        ["UI / UX", "User Interface / User Experience", "Giao diện người dùng / Trải nghiệm người dùng"],
        ["WCAG", "Web Content Accessibility Guidelines", "Bộ tiêu chuẩn khả năng tiếp cận nội dung Web của W3C"],
        ["XML", "eXtensible Markup Language", "Ngôn ngữ đánh dấu mở rộng lưu trữ cấu trúc hóa đơn gốc"]
    ]
    r.add_table("Danh mục các thuật ngữ và chữ viết tắt sử dụng trong báo cáo", ["Viết tắt", "Tên đầy đủ tiếng Anh / Tiếng Việt", "Giải thích ngắn gọn"], abbr_rows, [0.95, 2.55, 3.0])
    r.add_page_break()

    # ------------------------------------------------------------
    # 11. NHẬT KÝ THỰC TẬP TỐT NGHIỆP (8 tuần: 05/10/2026 - 29/11/2026)
    # ------------------------------------------------------------
    r.add_front_heading("NHẬT KÝ THỰC TẬP TỐT NGHIỆP")
    r.add_p("Sinh viên thực hiện: Lê Ngọc Kim Ngân (MSSV: 2311559031) – Đơn vị thực tập: Công ty TNHH Giải pháp Công nghệ Phần mềm GNN", indent=False, bold=True)
    diary_rows = [
        ["Tuần 1\n(05/10 – 11/10/2026)", "Tiếp nhận thực tập, tìm hiểu quy trình nghiệp vụ HĐĐT (NĐ 123, TT 78, QĐ 1450), môi trường làm việc và phân công nhóm dự án InvoiceManager (Trương Bảo Duy – Backend; Lê Ngọc Kim Ngân – Frontend).", "Hoàn thành tài liệu khảo sát yêu cầu giao diện & sơ đồ màn hình (Wireframe).", "Đạt"],
        ["Tuần 2\n(12/10 – 18/10/2026)", "Xây dựng bộ khung Master Layout (_Layout.cshtml), thiết lập Design Tokens CSS (Inter font, tabular-nums, bảng màu ngữ nghĩa) và màn hình Đăng nhập (/Account/Login).", "Hoàn thiện bộ khung giao diện chuẩn Responsive Desktop – Mobile.", "Đạt"],
        ["Tuần 3\n(19/10 – 25/10/2026)", "Thiết kế và lập trình thanh Header chuyển đổi nhanh đa công ty (Multi-Tenant Switcher có tìm kiếm tức thời), trang Quản lý Công ty / Hộ kinh doanh (/TaxAccount) và Modal thêm mới hỗ trợ tra cứu MST.", "Chuyển đổi đa công ty mượt mà trong 2 click; tích hợp LookupApi.", "Đạt"],
        ["Tuần 4\n(26/10 – 01/11/2026)", "Xây dựng màn hình trung tâm Quản lý & Tra cứu Hóa đơn (/phan-mem-ke-toan), tách Tab Mua vào / Bán ra, hệ thống thẻ KPI tài chính, bảng 16 cột chuẩn NĐ 123 và ngăn kéo lọc Offcanvas Filter Drawer.", "Hoàn thành giao diện bảng hóa đơn & bộ lọc nâng cao Flatpickr dd/MM/yyyy.", "Đạt"],
        ["Tuần 5\n(02/11 – 08/11/2026)", "Xây dựng Bảng điều khiển Tài chính (/Dashboard) tích hợp biểu đồ cột xu hướng và biểu đồ tròn cơ cấu thuế suất bằng Chart.js 4.x, bảng Top đối tác và lịch sử đồng bộ.", "Biểu đồ trực quan hóa chính xác dữ liệu tài chính và tự co giãn đa thiết bị.", "Đạt"],
        ["Tuần 6\n(09/11 – 15/11/2026)", "Thiết kế giao diện trang Trung tâm Nhập & Đồng bộ hóa đơn (/Import) kết nối API Cổng Thuế trực tiếp trên Web (Hangfire Polling) và vùng tải tệp kéo-thả XML/ZIP/Excel; xây dựng giao diện xem PDF gốc & xuất Template Excel Smart Pro.", "Luồng đồng bộ nền hiển thị tiến độ thời gian thực; xuất Excel & xem PDF chuẩn.", "Đạt"],
        ["Tuần 7\n(16/11 – 22/11/2026)", "Xây dựng trang Cài đặt & Quản trị người dùng (/Account/Settings), trang & Modal Tiếp nhận Phản hồi (/Feedback) kèm chụp trạng thái hệ thống tự động (State Snapshot) và hoàn thiện cơ chế phân quyền giao diện RBAC.", "Admin công ty chỉ thấy công ty mình, ẩn nút thêm HKD; Kế toán thấy toàn bộ công ty.", "Đạt"],
        ["Tuần 8\n(23/11 – 29/11/2026)", "Tối ưu tải hàng loạt hóa đơn gốc PDF+XML (original-invoice-handler.js), bổ sung dữ liệu demo, thực thi 15 kịch bản kiểm thử UAT, đo hiệu năng Lighthouse và hoàn thiện báo cáo + slide bảo vệ thực tập.", "15/15 Test Cases đạt 100%; hoàn tất bàn giao giao diện & báo cáo thực tập.", "Đạt"]
    ]
    r.add_table("Bảng nhật ký theo dõi tiến độ thực tập tốt nghiệp theo tuần", ["Thời gian", "Nội dung công việc thực hiện", "Kết quả đạt được", "Xác nhận"], diary_rows, [1.1, 2.75, 1.95, 0.7])
    r.add_page_break()

    # ------------------------------------------------------------
    # 12. PHIẾU NHẬN XÉT SINH VIÊN THỰC TẬP
    # ------------------------------------------------------------
    r.add_front_heading("PHIẾU NHẬN XÉT SINH VIÊN THỰC TẬP")
    r.add_p("Đơn vị thực tập: CÔNG TY TNHH GIẢI PHÁP CÔNG NGHỆ PHẦN MỀM GNN", indent=False, bold=True)
    r.add_p("Họ và tên sinh viên: Lê Ngọc Kim Ngân                 MSSV: 2311559031                 Khóa: 2023 – 2027", indent=False, bold=True)
    eval_rows = [
        ["1", "Chấp hành nội quy, giờ giấc và tác phong chuyên nghiệp tại cơ quan thực tập", "2.0", ".........."],
        ["2", "Tinh thần học hỏi, thái độ cầu thị và kỹ năng phối hợp làm việc nhóm (Frontend – Backend)", "2.0", ".........."],
        ["3", "Năng lực chuyên môn (HTML5/CSS3/JS, Bootstrap 5, ASP.NET Core Razor Views, Chart.js)", "3.0", ".........."],
        ["4", "Chất lượng sản phẩm bàn giao thực tế trong dự án InvoiceManager (UI/UX, phân quyền, kiểm thử)", "3.0", ".........."],
        ["TỔNG", "TỔNG ĐIỂM ĐÁNH GIÁ CỦA CƠ QUAN THỰC TẬP", "10.0", ".........."]
    ]
    r.add_table("Phiếu đánh giá kết quả thực tập tốt nghiệp của sinh viên tại doanh nghiệp", ["STT", "Tiêu chí đánh giá sinh viên thực tập", "Điểm tối đa", "Điểm đạt"], eval_rows, [0.6, 4.1, 0.9, 0.9])
    r.add_p("Ý kiến nhận xét bổ sung của Cán bộ hướng dẫn tại doanh nghiệp:", indent=False, bold=True)
    for _ in range(4):
        r.add_p("................................................................................................................................................", indent=False)
    p_s3 = r.doc.add_paragraph()
    p_s3.alignment = WD_ALIGN_PARAGRAPH.RIGHT
    p_s3.paragraph_format.space_before = Pt(10)
    r_s3 = p_s3.add_run("TP. Hồ Chí Minh, ngày ..... tháng ..... năm 2026\nCÁN BỘ HƯỚNG DẪN / ĐẠI DIỆN DOANH NGHIỆP\n(Ký tên, ghi rõ họ tên và đóng dấu)")
    r_s3.font.name = 'Times New Roman'
    r_s3.font.size = Pt(12.5)
    r_s3.font.bold = True


def main():
    r = ReportBuilder()

    # SECTION 1: Trang bìa + Trang bìa trong (with formal double border, no page numbers)
    sec1 = r.doc.sections[0]
    set_section_margins(sec1)
    set_page_border(sec1)
    configure_header_footer(sec1, show_header=False, show_page_num=False)

    build_cover_page(r, is_inner=False)
    r.add_page_break()
    build_cover_page(r, is_inner=True)

    # SECTION 2: Front Matter (Roman numerals i, ii, iii..., no page border)
    sec2 = r.doc.add_section(WD_SECTION.NEW_PAGE)
    set_section_margins(sec2)
    # Remove page border inherited from sec1
    pb = sec2._sectPr.find(qn('w:pgBorders'))
    if pb is not None:
        sec2._sectPr.remove(pb)
    set_page_number_format(sec2, fmt="lowerRoman", start=1)
    configure_header_footer(sec2, show_header=False, show_page_num=True)

    build_front_matter(r)

    # SECTION 3: Main Content (Arabic numerals 1, 2, 3..., running header + footer)
    sec3 = r.doc.add_section(WD_SECTION.NEW_PAGE)
    set_section_margins(sec3)
    set_page_number_format(sec3, fmt="decimal", start=1)
    configure_header_footer(sec3, show_header=True, show_page_num=True)

    build_chapter_1(r)
    build_chapter_2(r)
    build_chapter_3(r)
    build_chapter_4(r)
    build_chapter_5(r)
    build_references_and_appendices(r)

    out_primary = r"d:\Itern\QuanLyFile\Bao_Cao_Thuc_Tap_Tot_Nghiep_Le_Ngoc_Kim_Ngan_NTTU.docx"
    out_legacy = r"d:\Itern\QuanLyFile\Bao_Cao_Thuc_Tap_Le_Ngoc_Kim_Ngan_Frontend.docx"
    r.doc.save(out_primary)
    shutil.copyfile(out_primary, out_legacy)

    print("SUCCESS!")
    print("Primary file:", out_primary)
    print("Updated copy:", out_legacy)
    print(f"Total paragraphs: {len(r.doc.paragraphs)}, Tables: {len(r.doc.tables)}, Figures registered: {len(r.figures_list)}")


if __name__ == "__main__":
    main()
