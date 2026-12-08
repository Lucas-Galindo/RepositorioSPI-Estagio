<#
.SYNOPSIS
  Gera docs/ers-v2/ERS-v2.0.docx a partir dos arquivos Markdown de docs/ers-v2.

.DESCRIPTION
  Ordem: capa -> tabela de revisões -> cap. 1 e 2 (2.1, 2.2, 2.3 intro) -> estórias 1..31
  -> cap. 3 (com diagramas incluídos) -> cap. 4 -> cap. 5.
  O conteúdo só se altera nos arquivos .md; este script apenas monta e converte.

  Requisitos: pandoc (winget install JohnMacFarlane.Pandoc) e, para os diagramas Mermaid
  virarem imagem, mermaid-cli (mmdc) + Chrome. Informe a pasta que contém node_modules\.bin\mmdc.cmd
  em -MmdcDir (ou na variável MMDC_DIR) e o Chrome em -Chrome. Sem mmdc, os diagramas ficam como bloco
  de código Mermaid no .docx (e o script avisa).

  Se existir docs/ers/modelo.docx, ele é usado como referência de estilo; senão, usa-se o modelo
  padrão do pandoc (com bordas nas tabelas), gravado em build/modelo-padrao.docx.
#>
param(
  [string]$MmdcDir = $env:MMDC_DIR,
  [string]$Chrome = 'C:/Program Files/Google/Chrome/Application/chrome.exe',
  [string]$Saida = ''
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

$env:Path = [Environment]::GetEnvironmentVariable('Path','Machine') + ';' + [Environment]::GetEnvironmentVariable('Path','User')
if (-not (Get-Command pandoc -ErrorAction SilentlyContinue)) { throw 'pandoc não encontrado. Instale: winget install JohnMacFarlane.Pandoc' }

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

# Remove o 1º título (# ...) de um texto
function Sem-H1([string]$t) { [regex]::Replace($t, '^\s*# [^\n]*\n', '', 1) }

# ---------- Mermaid -> PNG ----------
$mmdc = $null
if ($MmdcDir) { $c = Join-Path $MmdcDir 'node_modules\.bin\mmdc.cmd'; if (Test-Path $c) { $mmdc = $c } }
if ($mmdc) {
  $pp = Join-Path $tmp 'pp.json'
  [IO.File]::WriteAllText($pp, (@{ executablePath = $Chrome; args = @('--no-sandbox') } | ConvertTo-Json -Compress), $utf8)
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
    & $mmdc -p $pp -i $mmd -o $png -s 2 -b white -q 2>&1 | Out-Null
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
$rev.Add('| 1.4 | [A CONFIRMAR: data da v1.4] | Versão original, assinada (PDF), com 19 estórias | — |')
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
$revisoes = "# Histórico de Revisões`n`n" + ($rev -join "`n") + "`n"

# ---------- Montagem ----------
$pb = "`n``````{=openxml}`n<w:p><w:r><w:br w:type=`"page`"/></w:r></w:p>`n```````n`n"
$capaTxt = Ler (Join-Path $base '00-capa-e-introducao.md')
$iCap = $capaTxt.IndexOf('# 1. INTRODUÇÃO')
$parteCapa = $capaTxt.Substring(0, $iCap)
$parteCorpo = $capaTxt.Substring($iCap)
# capa: tira título de arquivo e a seção "Sumário" (o sumário é gerado pelo pandoc)
$parteCapa = Sem-H1 $parteCapa
$parteCapa = [regex]::Replace($parteCapa, '(?s)## Sumário.*$', '')
$parteCapa = [regex]::Replace($parteCapa, '(?m)^## Capa\s*$', '')

$partes = New-Object Collections.Generic.List[string]
$partes.Add($parteCapa); $partes.Add($pb)
$partes.Add($revisoes); $partes.Add($pb)
$partes.Add('\tableofcontents'); $partes.Add($pb)
$partes.Add($parteCorpo)
foreach ($f in $arqEst) { $partes.Add((Shift-Titulos (Ler $f.FullName) 2)) }

$cap3 = Ler (Join-Path $base '90-projeto-de-software.md')
$cap3 = [regex]::Replace($cap3, '<!-- INCLUIR: (diagramas/[\w\.-]+) -->', {
  param($m)
  $x = Sem-H1 (Ler (Join-Path $base $m.Groups[1].Value))
  # classes.md e er.md: sob 3.1/3.2 (nível 2) -> subtítulos viram nível 3; diferencas.md idem
  Shift-Titulos $x 1
})
$partes.Add($cap3)
$partes.Add((Ler (Join-Path $base '95-procedimentos-de-instalacao.md')))
$partes.Add((Ler (Join-Path $base '99-referencias.md')))

$md = ($partes -join "`n`n")
$md = Mermaid-Imagens $md
# sumário: campo TOC do Word (atualizar ao abrir)
$toc = "**Sumário**`n`n" + '```{=openxml}' + "`n" + '<w:p><w:r><w:fldChar w:fldCharType="begin" w:dirty="true"/></w:r><w:r><w:instrText xml:space="preserve"> TOC \o "1-3" \h \z \u </w:instrText></w:r><w:r><w:fldChar w:fldCharType="separate"/></w:r><w:r><w:t>Clique com o botão direito aqui e escolha "Atualizar campo" para gerar o sumário.</w:t></w:r><w:r><w:fldChar w:fldCharType="end"/></w:r></w:p>' + "`n" + '```' + "`n"
$md = $md.Replace('\tableofcontents', $toc)
$mdPath = Join-Path $tmp 'ERS-v2.0.md'
[IO.File]::WriteAllText($mdPath, $md, $utf8)

# ---------- Modelo de estilo ----------
$modeloUsuario = Join-Path $repo 'docs/ers/modelo.docx'
if (Test-Path $modeloUsuario) { $ref = $modeloUsuario; $msgModelo = 'modelo do usuário (docs/ers/modelo.docx)' }
else {
  $ref = Join-Path $base 'build/modelo-padrao.docx'
  if (-not (Test-Path $ref)) {
    & pandoc -o $ref --print-default-data-file reference.docx
    # bordas nas tabelas (estilo "Table")
    Add-Type -AssemblyName System.IO.Compression.FileSystem
    $z = [IO.Compression.ZipFile]::Open($ref, 'Update')
    $e = $z.GetEntry('word/styles.xml')
    $sr = New-Object IO.StreamReader($e.Open()); $x = $sr.ReadToEnd(); $sr.Close()
    $b = '<w:tblPr><w:tblBorders><w:top w:val="single" w:sz="4" w:space="0" w:color="808080"/><w:left w:val="single" w:sz="4" w:space="0" w:color="808080"/><w:bottom w:val="single" w:sz="4" w:space="0" w:color="808080"/><w:right w:val="single" w:sz="4" w:space="0" w:color="808080"/><w:insideH w:val="single" w:sz="4" w:space="0" w:color="808080"/><w:insideV w:val="single" w:sz="4" w:space="0" w:color="808080"/></w:tblBorders><w:tblCellMar><w:left w:w="80" w:type="dxa"/><w:right w:w="80" w:type="dxa"/></w:tblCellMar></w:tblPr>'
    $x2 = [regex]::Replace($x, '(<w:style w:type="table"[^>]*w:styleId="Table"[^>]*>.*?)<w:tblPr>.*?</w:tblPr>', ('$1' + $b), 'Singleline')
    if ($x2 -eq $x) { Write-Warning 'Não foi possível aplicar bordas ao estilo de tabela.' }
    $e.Delete(); $ne = $z.CreateEntry('word/styles.xml')
    $sw = New-Object IO.StreamWriter($ne.Open(), $utf8); $sw.Write($x2); $sw.Close(); $z.Dispose()
  }
  $msgModelo = 'modelo padrão gerado (build/modelo-padrao.docx), pois docs/ers/modelo.docx não existe'
}

# ---------- Conversão ----------
Push-Location $tmp
try {
  & pandoc ERS-v2.0.md -f markdown-implicit_figures -t docx --reference-doc $ref `
    --lua-filter (Join-Path $base 'build/filtro.lua') -M lang=pt-BR -o $Saida
  if ($LASTEXITCODE -ne 0) { throw "pandoc falhou ($LASTEXITCODE)" }
} finally { Pop-Location }

Write-Host "Gerado: $Saida"
Write-Host "Modelo de estilo: $msgModelo"
Write-Host "Diagramas Mermaid convertidos em imagem: $script:nImg ; mantidos como código: $script:nMermaidSemImg"

# ---------- Pendências ----------
$pend = New-Object Collections.Generic.List[string]
$pend.Add('# Pendências da ERS v2.0 (geradas por build/gerar-docx.ps1)'); $pend.Add('')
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
