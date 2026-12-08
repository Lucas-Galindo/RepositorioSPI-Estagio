-- Filtro do pandoc para a ERS v2.0
-- 1) <br> (usado nas tabelas em Markdown) vira quebra de linha
-- 2) Cada estória vira uma caixa de duas células, como na v1.4:
--      célula de cima: "Estória N: Título" (negrito) + frase COMO...
--      célula de baixo: situação, "Especificação do Requisito", fluxos, diagramas e protótipo
--    Títulos internos da estória (nível 4 em diante) viram parágrafos em negrito.

function RawInline(el)
  if el.format == 'html' and el.text:match('^<br%s*/?>$') then
    return pandoc.LineBreak()
  end
end

local function negrito(h)
  return pandoc.Para({ pandoc.Strong(h.content) })
end

local function eh_como(b)
  return b.t == 'Para' and pandoc.utils.stringify(b):match('^COMO%s')
end

local espaco = pandoc.RawBlock('openxml',
  '<w:p><w:pPr><w:spacing w:before="0" w:after="0" w:line="20" w:lineRule="exact"/></w:pPr></w:p>')

function Pandoc(doc)
  local blocks = doc.blocks
  local out = {}
  local i = 1
  while i <= #blocks do
    local b = blocks[i]
    if b.t == 'Header' and b.level == 3 and pandoc.utils.stringify(b):match('^Estória%s+%d+') then
      local j = i + 1
      local corpo = {}
      while j <= #blocks do
        local c = blocks[j]
        if c.t == 'Header' and c.level <= 3 then break end
        table.insert(corpo, c)
        j = j + 1
      end
      local topo = { negrito(b) }
      local linhas = {}          -- linhas após a de cima
      local atual = {}
      local achou_como = false
      local function fecha()
        if #atual > 0 then table.insert(linhas, { atual }); atual = {} end
      end
      for _, c in ipairs(corpo) do
        if (not achou_como) and eh_como(c) then
          table.insert(topo, c)
          achou_como = true
        elseif c.t == 'Header' then
          local txt = pandoc.utils.stringify(c)
          if txt:match('^Diagrama') or txt:match('^Detalhamento') then
            fecha()
            table.insert(linhas, { { negrito(c) } })   -- linha só do título (presa à seguinte)
          else
            table.insert(atual, negrito(c))
          end
        else
          table.insert(atual, c)
        end
      end
      fecha()
      if #linhas == 0 then linhas = { { { pandoc.Para({}) } } } end
      local todas = { { topo } }
      for _, l in ipairs(linhas) do table.insert(todas, l) end
      local st = pandoc.SimpleTable(pandoc.Inlines({}), { pandoc.AlignDefault }, { 1 }, {}, todas)
      st.rows = todas
      table.insert(out, pandoc.utils.from_simple_table(st))
      table.insert(out, espaco)
      i = j
    else
      table.insert(out, b)
      i = i + 1
    end
  end
  doc.blocks = out
  return doc
end
