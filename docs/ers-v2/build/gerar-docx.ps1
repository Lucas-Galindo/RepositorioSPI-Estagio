<#
.SYNOPSIS
  Gera docs/ers-v2/ERS-v2.0.docx (padrão visual da v1.4) a partir dos arquivos Markdown de docs/ers-v2.

.DESCRIPTION
  Etapas:
   1. Monta um Markdown único: histórico de revisões, sumário, capítulos 1 e 2, estórias 1..31,
      capítulo 3 (diagramas incluídos), capítulos 4 e 5. Diagramas Mermaid viram PNG (mermaid-cli + Chrome).
   2. pandoc + build/filtro.lua (caixa de duas células por estória) usando o modelo de estilos gerado por
      build/estilo_ers.py (Calibri, títulos azuis, texto justificado, tabelas com borda preta).
   3. build/estilo_ers.py pos: capa (logo + barra), seções (sem número até o sumário; corpo com número à direita,
      recomeçando em 1), figuras ajustadas à página, tabelas no estilo da v1.4.
   4. Word (COM): preenche o sumário com os números de página, salva o .docx e exporta um PDF de conferência.
      Sem o Word instalado, o sumário fica como campo a atualizar (clique direito > Atualizar campo).

  O conteúdo só se altera nos arquivos .md. O estilo vem do estilo_ers.py (padrão da v1.4); o PDF assinado
  da v1.4 nunca é alterado.

  Requisitos: pandoc, python com python-docx e Pillow, mermaid-cli (-MmdcDir) e Chrome (-Chrome).
#>
param(
  [string]$MmdcDir = $env:MMDC_DIR,
  [string]$Chrome = 'C:/Program Files/Google/Chrome/Application/chrome.exe',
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
$img = Join-Path $tmp 'img'; New-Item -ItemType Directory $img | Out-Null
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

# ---------- Mermaid -> PNG ----------
$mmdc = $null
if ($MmdcDir) { $c = Join-Path $MmdcDir 'node_modules\.bin\mmdc.cmd'; if (Test-Path $c) { $mmdc = $c } }
if ($mmdc) {
  $pp = Join-Path $tmp 'pp.json'
  [IO.File]::WriteAllText($pp, (@{ executablePath = $Chrome; args = @('--no-sandbox') } | ConvertTo-Json -Compress), $utf8)
  $mmcfg = Join-Path $tmp 'mm.json'
  [IO.File]::WriteAllText($mmcfg, '{"er":{"useMaxWidth":false},"class":{"useMaxWidth":false}}', $utf8)
} else { Write-Warning 'mmdc não encontrado: os diagramas Mermaid ficarão como bloco de código no .docx.' }
$script:nImg = 0; $script:nMermaidSemImg = 0
function Mermaid-Imagens([string]$t) {
  [regex]::Replace($t, '(?s)```mermaid\r?\n(.*?)```', {
    param($m)
    if (-not $mmdc) { $script:nMermaidSemImg++; return $m.Value }
    $script:nImg++
    $nome = 'd{0:000}' -f $script:nImg
    $mmd = Join-Path $img "$nome.mmd"; $png = Join-Path $img "$nome.png"
    [IO.File]::WriteAllText($mmd, $m.Groups[1].Value, $utf8)
    & $mmdc -p $pp -c $mmcfg -i $mmd -o $png -s 2 -b white -q 2>&1 | Out-Null
    if ($LASTEXITCODE -ne 0 -or -not (Test-Path $png)) { $script:nMermaidSemImg++; return $m.Value }
    "![]($($png -replace '\\','/'))"
  })
}

# ---------- Tabela de revisões ----------
$arqEst = @(Get-ChildItem $base -Filter 'estoria-*.md') + @(Get-ChildItem (Join-Path $base 'estorias-novas') -Filter 'estoria-*.md')
$arqEst = $arqEst | Sort-Object { [int]([regex]::Match($_.Name, 'estoria-(\d+)-').Groups[1].Value) }
function Specs-De([string]$t) {
  $nums = New-Object Collections.Generic.SortedSet[string]
  foreach ($m in [regex]::Matches($t, '<!--(.*?)-->', 'Singleline')) {
    if ($m.Groups[1].Value -match 'spec') {
      foreach ($n in [regex]::Matches($m.Groups[1].Value, '\b(0\d\d|09\d)\b')) { [void]$nums.Add($n.Value) }
    }
  }
  if ($nums.Count -eq 0) { return '—' }
  ($nums -join ', ')
}
$rev = New-Object Collections.Generic.List[string]
$rev.Add('| Versão | Data | Alteração | Spec de origem |')
$rev.Add('|---|---|---|---|')
$rev.Add('| 1.4 | 17/09/2026 | Versão original, assinada (PDF), com 19 estórias | — |')
$rev.Add('| 2.0 | 12/2026 | Revisão geral da ERS a partir das specs e do código: capa, capítulos 1, 2.1, 2.2, 4 e 5 | ' + (Specs-De (Ler (Join-Path $base '00-capa-e-introducao.md'))) + ' |')
foreach ($f in $arqEst) {
  $t = Ler $f.FullName
  $n = [int]([regex]::Match($f.Name, 'estoria-(\d+)-').Groups[1].Value)
  $tit = ([regex]::Match($t, '^# Estória \d+: (.+)$', 'Multiline').Groups[1].Value).Trim()
  $acao = if ($n -le 19) { 'Estória revisada' } else { 'Estória nova' }
  $rev.Add("| 2.0 | 12/2026 | $acao $($n): $tit | $(Specs-De $t) |")
}
$rev.Add('| 2.0 | 12/2026 | Capítulo 3 refeito: diagramas de classes e ER reais e lista de diferenças em relação à v1.4 | ver diagramas/diferencas.md |')
$rev.Add('| 2.0 | 12/2026 | Capítulos 4 e 5 reescritos (instalação .NET 10 + Next.js; referências) | — |')

# ---------- Montagem ----------
$capaTxt = Ler (Join-Path $base '00-capa-e-introducao.md')
$parteCorpo = $capaTxt.Substring($capaTxt.IndexOf('# 1. INTRODUÇÃO'))

$tituloRev = "::: {custom-style=`"TituloSumario`"}`nHistórico de Revisões`n:::`n`n"
$toc = "::: {custom-style=`"TituloSumario`"}`nSumário`n:::`n`n" + '```{=openxml}' + "`n" +
  '<w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-3" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:t>Clique com o botão direito aqui e escolha "Atualizar campo" para gerar o sumário.</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>' + "`n" + '```' + "`n`n"
# fim da seção da capa/sumário (sem número de página); margens 3 cm
$fimSecao = '```{=openxml}' + "`n" +
  '<w:p><w:pPr><w:sectPr><w:type w:val="nextPage"/><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1417" w:right="1701" w:bottom="1134" w:left="1701" w:header="709" w:footer="709" w:gutter="0"/></w:sectPr></w:pPr></w:p>' + "`n" + '```' + "`n`n"

$partes = New-Object Collections.Generic.List[string]
$partes.Add($tituloRev); $partes.Add($rev -join "`n"); $partes.Add("`n")
$partes.Add($toc); $partes.Add($fimSecao)
$partes.Add($parteCorpo)
foreach ($f in $arqEst) { $partes.Add((Shift-Titulos (Ler $f.FullName) 2)) }

$cap3 = Ler (Join-Path $base '90-projeto-de-software.md')
$cap3 = [regex]::Replace($cap3, '<!-- INCLUIR: (diagramas/[\w\.-]+) -->', {
  param($m)
  $x = Sem-H1 (Ler (Join-Path $base $m.Groups[1].Value))
  Shift-Titulos $x 2      # subtítulos dos diagramas ficam fora do sumário
})
# diagramas completos do capítulo 3 (3.1 e 3.2) em páginas em paisagem
$retrato = '```{=openxml}' + "`n" + '<w:p><w:pPr><w:sectPr><w:type w:val="nextPage"/><w:pgSz w:w="11906" w:h="16838"/><w:pgMar w:top="1417" w:right="907" w:bottom="1304" w:left="1417" w:header="709" w:footer="680" w:gutter="0"/></w:sectPr></w:pPr></w:p>' + "`n" + '```' + "`n`n"
$paisagem = '```{=openxml}' + "`n" + '<w:p><w:pPr><w:sectPr><w:type w:val="nextPage"/><w:pgSz w:w="16838" w:h="11906" w:orient="landscape"/><w:pgMar w:top="1417" w:right="907" w:bottom="1304" w:left="1417" w:header="709" w:footer="680" w:gutter="0"/></w:sectPr></w:pPr></w:p>' + "`n" + '```' + "`n`n"
$cap3 = $cap3.Replace("## 3.1 Diagrama de Classes Final", $retrato + "## 3.1 Diagrama de Classes Final")
$cap3 = $cap3.Replace("## 3.3 Diferenças em relação à versão 1.4", $paisagem + "## 3.3 Diferenças em relação à versão 1.4")
$partes.Add($cap3)
$partes.Add((Ler (Join-Path $base '95-procedimentos-de-instalacao.md')))
$partes.Add((Ler (Join-Path $base '99-referencias.md')))

$md = Corrige-Listas ($partes -join "`n`n")
$md = Mermaid-Imagens $md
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
Write-Host "Diagramas Mermaid convertidos em imagem: $script:nImg ; mantidos como código: $script:nMermaidSemImg"

# ---------- Pendências ----------
$pend = New-Object Collections.Generic.List[string]
$pend.Add('# Pendências da ERS v2.0 (geradas por build/gerar-docx.ps1)'); $pend.Add('')
$fontes = @(Get-ChildItem $base -Recurse -Filter '*.md' | Where-Object { $_.FullName -notmatch '\\(diagramas|build)\\' -and $_.Name -notin @('rastreio.md','decisoes.md','pendencias.md') })
$fontes += Get-Item (Join-Path $base 'diagramas/diferencas.md')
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
