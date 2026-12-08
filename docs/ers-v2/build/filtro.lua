-- Converte <br> (usado nas tabelas em Markdown) em quebra de linha no .docx
function RawInline(el)
  if el.format == 'html' and el.text:match('^<br%s*/?>$') then
    return pandoc.LineBreak()
  end
end
