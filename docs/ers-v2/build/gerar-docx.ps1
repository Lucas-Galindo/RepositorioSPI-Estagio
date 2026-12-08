<#
.SYNOPSIS
  Gera docs/ers-v2/ERS-v2.0.docx a partir dos arquivos Markdown de docs/ers-v2.

.DESCRIPTION
  Etapas:
   1. Monta um Markdown único: sumário, capítulos 1 e 2, estórias 1..31, capítulo 3 (espaços marcados
      para os diagramas), capítulos 4 e 5.
   2. pandoc + build/filtro.lua (caixa de duas células por estória) usando o modelo de estilos gerado por
      build/estilo_ers.py (Calibri, títulos azuis, texto justificado, tabelas com borda preta).
   3. build/estilo_ers.py pos: capa (logo + barra), seções (sem número até o sumário; corpo com número à direita,
      recomeçando em 1), tabelas no estilo do documento original.
   4. Word (COM): preenche o sumário com os números de página, salva o .docx e exporta um PDF de conferência.
      Sem o Word instalado, o sumário fica como campo a atualizar (clique direito > Atualizar campo).

  O conteúdo só se altera nos arquivos .md. O estilo vem do estilo_ers.py; o PDF assinado
  original nunca é alterado.

  Requisitos: pandoc, python com python-docx e Pillow, Word (para o sumário e o PDF).
#>
param(
  [string]$Saida = '',
  [string]$PdfSaida = ''
)
$ErrorActionPreference = 'Stop'
$base = Split-Path -Parent $PSScriptRoot            # docs/ers-v2
$repo = Split-Path -Parent (Split-Path -Parent $base)
if (-not $Saida) { $Saida = Join-Path $base 'ERS-v2.0.docx' }
$utf8 = New-Object Text.UTF8Encoding($false)
$tmp = Join-Path $env:TEMP 'ers-v2-build'
if (Test-Path $tmp) { Remove-Item $tmp -Recurse -Force }
New-Item -ItemType Directory $tmp | Out-Null
if (-not $PdfSaida) { $PdfSaida = Join-Path $tmp 'ERS-v2.0.pdf' }

$env:Path = [Environment]::GetEnvironmentVariable('Path','Machine') + ';' + [Environment]::GetEnvironmentVariable('Path','User')
if (-not (Get-Command pandoc -ErrorAction SilentlyContinue)) { throw 'pandoc não encontrado. Instale: winget install JohnMacFarlane.Pandoc' }
$estilo = Join-Path $base 'build/estilo_ers.py'

function Ler($p) { [IO.File]::ReadAllText($p, [Text.Encoding]::UTF8) }

# Soma n níveis aos títulos (fora de blocos de código)
function Shift-Titulos([string]$t, [int]$n) {
  if ($n -eq 0) { return $t }
  $dentro = $false; $out = New-Object Collections.Generic.List[string]
  foreach ($l in ($t -split "`r?`n")) {
    if ($l -match '^\s*```') { $dentro = -not $dentro }
    if (-not $dentro -and $l -match '^(#{1,6})\s') { $l = ('#' * $n) + $l }
    $out.Add($l)
  }
  $out -join "`n"
}
# Garante linha em branco antes de listas coladas a um parágrafo (o pandoc as trataria como texto corrido)
function Corrige-Listas([string]$t) {
  $dentro = $false; $out = New-Object Collections.Generic.List[string]; $ant = ''
  foreach ($l in ($t -split "`r?`n")) {
    if ($l -match '^\s*```') { $dentro = -not $dentro }
    if (-not $dentro -and $l -match '^(- |\* |\d+\. )' -and $ant.Trim() -ne '' -and $ant -notmatch '^(\s|- |\* |\d+\. |>|\|)' -and $ant -notmatch '^#') { $out.Add('') }
    $out.Add($l); $ant = $l
  }
  $out -join "`n"
}
function Sem-H1([string]$t) { [regex]::Replace($t, '^\s*# [^\n]*\n', '', 1) }

# ---------- Tabela de revisões ----------
$arqEst = @(Get-ChildItem $base -Filter 'estoria-*.md') + @(Get-ChildItem (Join-Path $base 'estorias-novas') -Filter 'estoria-*.md')
$arqEst = $arqEst | Sort-Object { [int]([regex]::Match($_.Name, 'estoria-(\d+)-').Groups[1].Value) }
# ---------- Montagem ----------
$capaTxt = Ler (Join-Path $base '00-capa-e-introducao.md')
$parteCorpo = $capaTxt.Substring($capaTxt.IndexOf('# 1. INTRODUÇÃO'))

$toc = "::: {custom-style=`"TituloSumario`"}`nSumário`n:::`n`n" + '```{=openxml}' + "`n" +
  '<w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-3" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:t>Clique com o botão direito aqui e escolha "Atualizar campo" para gerar o sumário.</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>' + "`n" + '```' + "`n`n"
# fim da seção da capa/sumário (sem número de página); margens 3 cm
$fimSecao = '```{=openxml}' + "`n" +
  '<w:p><w:pPr><w:sectPr><w:type w:val="nextPage"/><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1417" w:right="1701" w:bottom="1134" w:left="1701" w:header="709" w:footer="709" w:gutter="0"/></w:sectPr></w:pPr></w:p>' + "`n" + '```' + "`n`n"

$partes = New-Object Collections.Generic.List[string]
$partes.Add($toc); $partes.Add($fimSecao)
$partes.Add($parteCorpo)
foreach ($f in $arqEst) { $partes.Add((Shift-Titulos (Ler $f.FullName) 2)) }

$cap3 = Ler (Join-Path $base '90-projeto-de-software.md')
$partes.Add($cap3)
$partes.Add((Ler (Join-Path $base '95-procedimentos-de-instalacao.md')))
$partes.Add((Ler (Join-Path $base '99-referencias.md')))

$md = Corrige-Listas ($partes -join "`n`n")
$mdPath = Join-Path $tmp 'ERS-v2.0.md'
[IO.File]::WriteAllText($mdPath, $md, $utf8)

# ---------- Modelo de estilos, capa e conversão ----------
$ref = Join-Path $base 'build/modelo-padrao.docx'
& python -I $estilo referencia $ref
if ($LASTEXITCODE -ne 0) { throw 'falha ao gerar o modelo de estilos' }
$fundo = Join-Path $base 'build/capa-fundo.png'
& python -I $estilo fundo $fundo
$logo = Join-Path $base 'build/logo-fipp.png'
$bruto = Join-Path $tmp 'bruto.docx'
Push-Location $tmp
try {
  & pandoc ERS-v2.0.md -f markdown-implicit_figures -t docx --reference-doc $ref `
    --lua-filter (Join-Path $base 'build/filtro.lua') -M lang=pt-BR -o $bruto
  if ($LASTEXITCODE -ne 0) { throw "pandoc falhou ($LASTEXITCODE)" }
} finally { Pop-Location }
& python -I $estilo pos $bruto $Saida (Join-Path $base '00-capa-e-introducao.md') $logo $fundo
if ($LASTEXITCODE -ne 0) { throw 'falha no pós-processamento (python-docx)' }

# ---------- Word: sumário preenchido + PDF de conferência ----------
$sumarioOk = $false
try {
  $word = New-Object -ComObject Word.Application
  $word.Visible = $false; $word.DisplayAlerts = 0
  $doc = $word.Documents.Open($Saida)
  $doc.Repaginate()
  if ($doc.TablesOfContents.Count -gt 0) { $doc.TablesOfContents.Item(1).TabLeader = 0; $doc.TablesOfContents.Item(1).Update(); $sumarioOk = $true }
  $doc.Fields.Update() | Out-Null
  if ($doc.TablesOfContents.Count -gt 0) { $doc.TablesOfContents.Item(1).Update() }
  $doc.Save()
  $doc.ExportAsFixedFormat($PdfSaida, 17)   # 17 = wdExportFormatPDF
  $doc.Close(0); $word.Quit()
} catch {
  Write-Warning "Word indisponível ou falhou ($($_.Exception.Message)): o sumário ficou como campo a atualizar e não foi gerado PDF."
  try { $word.Quit() } catch { }
}

Write-Host "Gerado: $Saida"
Write-Host "Sumário preenchido pelo Word: $sumarioOk ; PDF de conferência: $PdfSaida"

# ---------- Pendências ----------
$pend = New-Object Collections.Generic.List[string]
$pend.Add('# Pendências da ERS (geradas por build/gerar-docx.ps1)'); $pend.Add('')
$fontes = @(Get-ChildItem $base -Recurse -Filter '*.md' | Where-Object { $_.FullName -notmatch '\\(diagramas|build)\\' -and $_.Name -notin @('rastreio.md','decisoes.md','pendencias.md') })
foreach ($tag in @('A CONFIRMAR', 'SUBSTITUIR POR PRINT', 'CONFERIR OCR')) {
  $achados = foreach ($f in ($fontes | Sort-Object FullName)) {
    $i = 0
    foreach ($l in ([IO.File]::ReadAllLines($f.FullName, [Text.Encoding]::UTF8))) {
      $i++
      foreach ($m in [regex]::Matches($l, "\[$tag[^\]]*\]")) { [pscustomobject]@{ Arq = $f.FullName.Substring($base.Length + 1).Replace('\','/'); Linha = $i; Texto = $m.Value } }
    }
  }
  $pend.Add("## $tag ($(@($achados).Count))"); $pend.Add('')
  foreach ($a in $achados) { $pend.Add("- $($a.Arq):$($a.Linha) — $($a.Texto -replace '\|','/')") }
  $pend.Add('')
}
[IO.File]::WriteAllText((Join-Path $base 'pendencias.md'), ($pend -join "`n"), $utf8)
Write-Host 'Pendências listadas em docs/ers-v2/pendencias.md'
