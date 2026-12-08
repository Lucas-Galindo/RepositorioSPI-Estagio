"""
Estilo visual da ERS v2.0 (padrão da v1.4): referência de estilos para o pandoc e pós-processamento do .docx.

Uso (chamado por gerar-docx.ps1):
  python -I estilo_ers.py referencia <saida-modelo.docx>
  python -I estilo_ers.py fundo <saida-fundo.png>
  python -I estilo_ers.py pos <entrada.docx> <saida.docx> <capa.md> <logo.png> <fundo.png>
"""
import copy
import re
import subprocess
import sys

from docx import Document
from docx.enum.style import WD_STYLE_TYPE
from docx.enum.text import WD_ALIGN_PARAGRAPH
from docx.oxml import parse_xml
from docx.oxml.ns import nsdecls, qn
from docx.shared import Cm, Emu, Pt, RGBColor

AZUL = RGBColor(0x2E, 0x75, 0xB6)
AZUL_ESCURO = RGBColor(0x1F, 0x4E, 0x79)
CINZA_CAPA = RGBColor(0x34, 0x3D, 0x46)
FONTE = "Calibri"
LARGURA_TEXTO_CM = 16.9   # 21 - 2,5 - 1,6
MAX_IMG_W_CM = 16.0
MAX_IMG_H_CM = 20.0


# ---------------------------------------------------------------- utilidades
def tira_tema(rfonts):
    for a in list(rfonts.attrib):
        if a.endswith("Theme"):
            del rfonts.attrib[a]


def fonte(style, nome=FONTE, tam=None, negrito=None, cor=None, italico=None):
    f = style.font
    f.name = nome
    rpr = style.element.get_or_add_rPr()
    rf = rpr.find(qn("w:rFonts"))
    if rf is not None:
        tira_tema(rf)
        for a in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
            rf.set(qn(a), nome)
    if tam is not None:
        f.size = Pt(tam)
    if negrito is not None:
        f.bold = negrito
    if italico is not None:
        f.italic = italico
    if cor is not None:
        f.color.rgb = cor


def borda_tabela(tbl, sz=4, cor="000000", interna=True):
    tblPr = tbl._tbl.tblPr
    for e in tblPr.findall(qn("w:tblBorders")):
        tblPr.remove(e)
    lados = ["top", "left", "bottom", "right"] + (["insideH", "insideV"] if interna else [])
    xml = "<w:tblBorders %s>%s%s</w:tblBorders>" % (
        nsdecls("w"),
        "".join('<w:%s w:val="single" w:sz="%d" w:space="0" w:color="%s"/>' % (l, sz, cor) for l in lados),
        "" if interna else "".join('<w:%s w:val="nil"/>' % l for l in ("insideH", "insideV")),
    )
    tblPr.append(parse_xml(xml))


def margens_celulas(tbl, lr=100, tb=40):
    tblPr = tbl._tbl.tblPr
    for e in tblPr.findall(qn("w:tblCellMar")):
        tblPr.remove(e)
    tblPr.append(parse_xml(
        '<w:tblCellMar %s><w:top w:w="%d" w:type="dxa"/><w:left w:w="%d" w:type="dxa"/>'
        '<w:bottom w:w="%d" w:type="dxa"/><w:right w:w="%d" w:type="dxa"/></w:tblCellMar>' % (nsdecls("w"), tb, lr, tb, lr)))


def largura_tabela(tbl, pct=5000):
    tblPr = tbl._tbl.tblPr
    w = tblPr.find(qn("w:tblW"))
    if w is None:
        w = parse_xml("<w:tblW %s/>" % nsdecls("w"))
        tblPr.append(w)
    w.set(qn("w:w"), str(pct))
    w.set(qn("w:type"), "pct")
    lay = tblPr.find(qn("w:tblLayout"))
    if lay is None:
        tblPr.append(parse_xml('<w:tblLayout %s w:type="fixed"/>' % nsdecls("w")))


def sombreia(cell, cor="F2F2F2"):
    tcPr = cell._tc.get_or_add_tcPr()
    for e in tcPr.findall(qn("w:shd")):
        tcPr.remove(e)
    tcPr.append(parse_xml('<w:shd %s w:val="clear" w:color="auto" w:fill="%s"/>' % (nsdecls("w"), cor)))


def define_larguras(tbl, pcts, total_cm=LARGURA_TEXTO_CM):
    """pcts: lista de percentuais (somam 100). Ajusta grade e células."""
    total_tw = int(total_cm / 2.54 * 1440)
    tws = [int(total_tw * p / 100) for p in pcts]
    grid = tbl._tbl.tblGrid
    for g in list(grid):
        grid.remove(g)
    for tw in tws:
        grid.append(parse_xml('<w:gridCol %s w:w="%d"/>' % (nsdecls("w"), tw)))
    for row in tbl.rows:
        for i, c in enumerate(row.cells):
            tcPr = c._tc.get_or_add_tcPr()
            for e in tcPr.findall(qn("w:tcW")):
                tcPr.remove(e)
            tcPr.insert(0, parse_xml('<w:tcW %s w:w="%d" w:type="dxa"/>' % (nsdecls("w"), tws[i])))


# ---------------------------------------------------------------- referência
def referencia(saida):
    subprocess.run(["pandoc", "-o", saida, "--print-default-data-file", "reference.docx"], check=True)
    d = Document(saida)
    st = d.styles
    # padrões do documento
    for rf in st.element.xpath("//w:docDefaults//w:rFonts"):
        tira_tema(rf)
        for a in ("w:ascii", "w:hAnsi", "w:cs", "w:eastAsia"):
            rf.set(qn(a), FONTE)
    for nome in ["Normal", "Body Text", "First Paragraph", "Compact", "Block Text", "Table Caption", "Image Caption",
                 "Footnote Text", "Definition", "Definition Term", "Heading 1", "Heading 2", "Heading 3",
                 "Heading 4", "Heading 5", "Heading 6"]:
        try:
            fonte(st[nome], tam=None)
        except KeyError:
            pass
    fonte(st["Normal"], tam=11)
    for nome in ("Body Text", "First Paragraph"):
        s = st[nome]
        fonte(s, tam=11)
        s.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
        s.paragraph_format.space_before = Pt(0)
        s.paragraph_format.space_after = Pt(10)
        s.paragraph_format.line_spacing = 1.15
    c = st["Compact"]
    fonte(c, tam=11)
    c.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    c.paragraph_format.space_before = Pt(0)
    c.paragraph_format.space_after = Pt(2)
    c.paragraph_format.line_spacing = 1.15
    b = st["Block Text"]
    fonte(b, tam=10.5, italico=False)
    b.paragraph_format.left_indent = Cm(0.6)
    b.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.JUSTIFY
    b.paragraph_format.space_after = Pt(8)
    # títulos
    h = {"Heading 1": (14, True, AZUL, 0, 14), "Heading 2": (13, False, AZUL, 18, 8),
         "Heading 3": (12, False, AZUL_ESCURO, 14, 6), "Heading 4": (11, True, AZUL_ESCURO, 12, 6),
         "Heading 5": (11, False, AZUL_ESCURO, 10, 4)}
    for nome, (tam, neg, cor, antes, depois) in h.items():
        s = st[nome]
        fonte(s, tam=tam, negrito=neg, cor=cor, italico=False)
        pf = s.paragraph_format
        pf.space_before, pf.space_after = Pt(antes), Pt(depois)
        pf.keep_with_next = True
        pf.alignment = WD_ALIGN_PARAGRAPH.LEFT
    st["Heading 1"].paragraph_format.page_break_before = True
    # título do histórico/sumário (não entra no sumário)
    ts = st.add_style("TituloSumario", WD_STYLE_TYPE.PARAGRAPH)
    ts.base_style = st["Normal"]
    fonte(ts, tam=16, negrito=False, cor=AZUL)
    ts.paragraph_format.page_break_before = True
    ts.paragraph_format.space_after = Pt(14)
    ts.paragraph_format.keep_with_next = True
    # estilos do sumário (sem pontilhado, recuos como na v1.4)
    for i, rec in ((1, 0), (2, 0.5), (3, 1.0)):
        s = st.add_style("toc %d" % i, WD_STYLE_TYPE.PARAGRAPH)
        s.base_style = st["Normal"]
        fonte(s, tam=11)
        s.paragraph_format.left_indent = Cm(rec)
        s.paragraph_format.space_after = Pt(6)
        s.paragraph_format.line_spacing = 1.0
        s.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
        pPr = s.element.get_or_add_pPr()
        pPr.append(parse_xml('<w:tabs %s><w:tab w:val="right" w:leader="none" w:pos="%d"/></w:tabs>'
                             % (nsdecls("w"), int(15.0 / 2.54 * 1440))))
    # código
    for nome in ("Source Code",):
        try:
            s = st[nome]
            fonte(s, nome="Consolas", tam=8.5)
            s.paragraph_format.alignment = WD_ALIGN_PARAGRAPH.LEFT
            s.paragraph_format.space_after = Pt(6)
        except KeyError:
            pass
    try:
        for s in st:
            if s.type == WD_STYLE_TYPE.CHARACTER and s.name in ("Verbatim Char",):
                fonte(s, nome="Consolas", tam=9)
    except Exception:
        pass
    # tabela padrão: bordas pretas finas
    tab = st["Table"]
    tpr = tab.element.find(qn("w:tblPr"))
    if tpr is not None:
        tab.element.remove(tpr)
    tab.element.append(parse_xml(
        '<w:tblPr %s><w:tblBorders>%s</w:tblBorders><w:tblCellMar><w:top w:w="40" w:type="dxa"/>'
        '<w:left w:w="100" w:type="dxa"/><w:bottom w:w="40" w:type="dxa"/><w:right w:w="100" w:type="dxa"/></w:tblCellMar></w:tblPr>'
        % (nsdecls("w"), "".join('<w:%s w:val="single" w:sz="4" w:space="0" w:color="000000"/>' % l
                                  for l in ("top", "left", "bottom", "right", "insideH", "insideV")))))
    # página A4; margens do corpo
    s0 = d.sections[0]
    s0.page_width, s0.page_height = Cm(21.0), Cm(29.7)
    s0.left_margin, s0.right_margin = Cm(2.5), Cm(1.6)
    s0.top_margin, s0.bottom_margin = Cm(2.5), Cm(2.3)
    s0.footer_distance = Cm(1.2)
    d.save(saida)


# ---------------------------------------------------------------- fundo da capa
def fundo(saida):
    from PIL import Image, ImageDraw
    dpi = 150
    W, H = int(8.2677 * dpi), int(11.6929 * dpi)
    k = dpi / 110.0
    im = Image.new("RGBA", (W, H), (255, 255, 255, 0))
    dr = ImageDraw.Draw(im)
    dr.rectangle([41 * k, 94 * k, 68 * k, 1147 * k], fill=(131, 151, 176, 255))
    dr.rectangle([41 * k, 1168 * k, 68 * k, 1192 * k], fill=(91, 156, 214, 255))
    im.save(saida)


# ---------------------------------------------------------------- capa
def linhas_capa(md):
    t = open(md, encoding="utf-8").read()
    i = t.index("## Capa")
    j = t.index("## Sumário") if "## Sumário" in t else len(t)
    corpo = re.sub(r"<!--.*?-->", "", t[i + len("## Capa"):j], flags=re.S)
    return [l.strip() for l in corpo.split("\n") if l.strip()]


def par(doc_body_first, texto, tam, align, cor=CINZA_CAPA, negrito=False, antes=0, depois=0, rec_dir=-0.45):
    p = doc_body_first.insert_paragraph_before()
    p.alignment = align
    pf = p.paragraph_format
    pf.space_before, pf.space_after = Pt(antes), Pt(depois)
    pf.right_indent = Cm(rec_dir)
    pf.line_spacing = 1.0
    r = p.add_run(texto)
    r.font.name = "Arial"
    rf = r._r.get_or_add_rPr().find(qn("w:rFonts"))
    for a in ("w:ascii", "w:hAnsi", "w:cs"):
        rf.set(qn(a), "Arial")
    r.font.size = Pt(tam)
    r.font.bold = negrito
    r.font.color.rgb = cor
    return p


def faz_capa(doc, md, logo, fundo_png):
    ls = linhas_capa(md)
    # ls: [FACULDADE (está no logo), título, versão..., PROGRAMA, nomes..., data]
    titulo = "MANUAL DO SISTEMA"
    programa = next(l for l in ls if l.upper().startswith("PROGRAMA"))
    iprog = ls.index(programa)
    nomes = ls[iprog + 1:]
    versao = "Especificação de Requisitos de Software (ERS) · versão 2.0"
    for l in ls:
        if "ERS" in l and "Versão" not in l and "ESPECIFICA" in l.upper():
            pass
    for l in ls:
        if l.lower().startswith("versão"):
            versao = "Especificação de Requisitos de Software (ERS) · " + l.lower().replace("versão", "versão")
    primeiro = doc.element.body[0]
    from docx.text.paragraph import Paragraph
    ref = Paragraph(primeiro, doc._body) if primeiro.tag == qn("w:p") else None
    if ref is None:
        raise RuntimeError("primeiro elemento do corpo não é parágrafo")
    # 1) logo + fundo
    p = ref.insert_paragraph_before()
    p.paragraph_format.left_indent = Cm(0.22)
    p.paragraph_format.space_before = Pt(7)
    p.paragraph_format.space_after = Pt(0)
    r = p.add_run()
    r.add_picture(logo, width=Cm(10.9))
    rb = p.add_run()
    rb.add_picture(fundo_png, width=Cm(21.0), height=Cm(29.7))
    inl = rb._r.xpath(".//wp:inline")[0]
    ext = inl.find(qn("wp:extent"))
    anchor = parse_xml(
        '<wp:anchor %s distT="0" distB="0" distL="0" distR="0" simplePos="0" relativeHeight="0" behindDoc="1" '
        'locked="0" layoutInCell="1" allowOverlap="1"><wp:simplePos x="0" y="0"/>'
        '<wp:positionH relativeFrom="page"><wp:posOffset>0</wp:posOffset></wp:positionH>'
        '<wp:positionV relativeFrom="page"><wp:posOffset>0</wp:posOffset></wp:positionV>'
        '<wp:extent cx="%s" cy="%s"/><wp:effectExtent l="0" t="0" r="0" b="0"/><wp:wrapNone/>'
        '<wp:docPr id="9001" name="FundoCapa"/><wp:cNvGraphicFramePr/></wp:anchor>'
        % (nsdecls("wp"), ext.get("cx"), ext.get("cy")))
    anchor.append(inl.find(qn("a:graphic")))
    inl.getparent().replace(inl, anchor)
    R = WD_ALIGN_PARAGRAPH.RIGHT
    par(ref, titulo, 26, R, antes=170, rec_dir=-1.1)
    par(ref, programa.upper(), 18, R, antes=0, rec_dir=-1.1)
    par(ref, versao, 9, RGBColor(0x80, 0x80, 0x80), antes=0) if False else None
    pv = par(ref, versao, 9, R, cor=RGBColor(0x80, 0x80, 0x80), antes=8, rec_dir=-1.1)
    # nomes (canto inferior direito)
    tams = [12.5, 9, 8.5]
    for i, n in enumerate(nomes):
        eh_data = (i == len(nomes) - 1)
        par(ref, n, 8 if eh_data else tams[min(i, 2)], R, negrito=eh_data, antes=(268 if i == 0 else 0), rec_dir=-0.6)


# ---------------------------------------------------------------- pós-processamento
def pos(entrada, saida, capa_md, logo, fundo_png):
    d = Document(entrada)
    corpo = d.element.body
    # figuras: caber na página (limites conforme a orientação da seção em que estão)
    secs0 = d.sections
    idx = 0
    for el in list(corpo):
        for inl in el.xpath(".//wp:inline"):
            sec = secs0[min(idx, len(secs0) - 1)]
            larg = sec.page_width - sec.left_margin - sec.right_margin
            alt = sec.page_height - sec.top_margin - sec.bottom_margin
            maxw = min(larg - Cm(0.9), Cm(25.0))
            maxh = min(alt - Cm(4.0), Cm(20.0)) if sec.page_width < sec.page_height else alt - Cm(2.2)
            ext = inl.find(qn("wp:extent"))
            # os PNG do mermaid-cli saem com escala 2 (192 dpi): tamanho natural = metade do que o pandoc calcula
            w, h = int(ext.get("cx")) // 2, int(ext.get("cy")) // 2
            k = min(1.0, maxw / w, maxh / h)
            nw, nh = int(w * k), int(h * k)
            ext.set("cx", str(nw)); ext.set("cy", str(nh))
            for e in inl.xpath(".//a:ext"):
                e.set("cx", str(nw)); e.set("cy", str(nh))
        if el.tag == qn("w:p") and el.find(qn("w:pPr")) is not None and el.find(qn("w:pPr")).find(qn("w:sectPr")) is not None:
            idx += 1
    # tabelas
    for t in d.tables:
        cab = [c.text.strip() for c in t.rows[0].cells]
        eh_estoria = len(t.columns) == 1 and len(t.rows) >= 2 and cab[0].startswith("Estória")
        if eh_estoria:
            borda_tabela(t, sz=8, interna=False)
            margens_celulas(t, lr=110, tb=60)
            largura_tabela(t)
            define_larguras(t, [100])
            sombreia(t.rows[0].cells[0], "F2F2F2")
            p0 = t.rows[0].cells[0].paragraphs[0]
            p0.paragraph_format.page_break_before = True
            p0.paragraph_format.keep_with_next = True
            for r in t.rows[0].cells[0].paragraphs[0].runs:
                r.font.bold = True
            tcPr = t.rows[0].cells[0]._tc.get_or_add_tcPr()
            tcPr.append(parse_xml('<w:tcBorders %s><w:bottom w:val="single" w:sz="8" w:space="0" w:color="000000"/></w:tcBorders>' % nsdecls("w")))
            for row in t.rows[1:]:
                for p in row.cells[0].paragraphs:
                    runs = [r for r in p.runs if r.text.strip()]
                    titulo = len(row.cells[0].paragraphs) == 1 and (p.text.startswith("Diagrama") or p.text.startswith("Detalhamento"))
                    if titulo:
                        p.paragraph_format.keep_with_next = True
                        p.paragraph_format.space_after = Pt(0)
                        row._tr.get_or_add_trPr().append(parse_xml("<w:cantSplit %s/>" % nsdecls("w")))
                    elif runs and len(p.text) < 100 and all(r.font.bold for r in runs):
                        p.paragraph_format.keep_with_next = True
        else:
            borda_tabela(t, sz=4)
            margens_celulas(t, lr=100, tb=20)
            largura_tabela(t)
            for row in t.rows:
                for c in row.cells:
                    for p in c.paragraphs:
                        p.alignment = WD_ALIGN_PARAGRAPH.LEFT
                        p.paragraph_format.space_after = Pt(0)
                        p.paragraph_format.line_spacing = 1.0
                        for r in p.runs:
                            r.font.size = Pt(10)
            for c in t.rows[0].cells:
                for p in c.paragraphs:
                    for r in p.runs:
                        r.font.bold = True
            if cab[:2] == ["Id", "Sobre a Estória de Usuário"]:
                define_larguras(t, [6, 52, 17, 25])
                for c in t.rows[0].cells:
                    for p in c.paragraphs:
                        p.alignment = WD_ALIGN_PARAGRAPH.CENTER
                        for r in p.runs:
                            r.font.bold = True
                for row in t.rows[1:]:
                    row.cells[0].paragraphs[0].alignment = WD_ALIGN_PARAGRAPH.CENTER
            elif cab[:3] == ["Versão", "Data", "Alteração"]:
                define_larguras(t, [11, 15, 47, 27], total_cm=15.0)
                for c in t.rows[0].cells:
                    for p in c.paragraphs:
                        for r in p.runs:
                            r.font.bold = True
            # linhas do cabeçalho não quebram
            for row in t.rows:
                trPr = row._tr.get_or_add_trPr()
                trPr.append(parse_xml("<w:cantSplit %s/>" % nsdecls("w")))
    # rodapé de cada seção do corpo: número à direita; a numeração recomeça em 1 na primeira seção do corpo
    def campo(xml_inner):
        return parse_xml('<w:r %s><w:rPr><w:rFonts w:ascii="Calibri" w:hAnsi="Calibri"/><w:sz w:val="22"/></w:rPr>%s</w:r>'
                         % (nsdecls("w"), xml_inner))
    for si, sec in enumerate(d.sections):
        if si == 0:
            continue
        sec.footer.is_linked_to_previous = False
        fp = sec.footer.paragraphs[0]
        fp.alignment = WD_ALIGN_PARAGRAPH.RIGHT
        for r in list(fp.runs):
            r._r.getparent().remove(r._r)
        sp = sec._sectPr
        for e in sp.findall(qn("w:pgNumType")):
            sp.remove(e)
        if si == 1:
            sp.find(qn("w:pgMar")).addnext(parse_xml('<w:pgNumType %s w:start="1"/>' % nsdecls("w")))
        fp._p.append(campo('<w:fldChar w:fldCharType="begin"/>'))
        fp._p.append(campo('<w:instrText xml:space="preserve"> PAGE </w:instrText>'))
        fp._p.append(campo('<w:fldChar w:fldCharType="separate"/>'))
        fp._p.append(campo('<w:t>1</w:t>'))
        fp._p.append(campo('<w:fldChar w:fldCharType="end"/>'))
    faz_capa(d, capa_md, logo, fundo_png)
    d.save(saida)


if __name__ == "__main__":
    cmd = sys.argv[1]
    if cmd == "referencia":
        referencia(sys.argv[2])
    elif cmd == "fundo":
        fundo(sys.argv[2])
    elif cmd == "pos":
        pos(*sys.argv[2:7])
    else:
        sys.exit("comando desconhecido")
