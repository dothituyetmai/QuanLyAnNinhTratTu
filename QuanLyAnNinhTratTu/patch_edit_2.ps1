$filePath = "Views\VuViecTTXH\Edit.cshtml"
$utf8 = New-Object System.Text.UTF8Encoding $false
$content = [System.IO.File]::ReadAllText($filePath, $utf8)

$content = $content.Replace("<td>@ts.TenLoaiTaiSan</td>", "<td>@ts.LoaiTaiSan</td>")

[System.IO.File]::WriteAllText($filePath, $content, $utf8)
Write-Output "Patcher succeeded."
