$filePath = "Views\VuViecTTXH\Edit.cshtml"
$destPath = "Views\VuViecTTXH\Details.cshtml"

Copy-Item $filePath -Destination $destPath -Force

$utf8 = New-Object System.Text.UTF8Encoding $false
$content = [System.IO.File]::ReadAllText($destPath, $utf8)

$content = $content.Replace('@model QuanLyAnNinhTratTu.Models.VuViecTTXH', '@model QuanLyAnNinhTratTu.Models.VuViecTTXH' + [Environment]::NewLine + '@{ ViewData["Title"] = "Chi tiết vụ việc TTXH"; }')
$content = $content.Replace('Thêm mới vụ việc TTXH', 'Chi tiết vụ việc TTXH')
$content = $content.Replace('Cập nhật vụ việc TTXH', 'Chi tiết vụ việc TTXH')
$content = $content.Replace('<form asp-action="Edit">', '<form><fieldset disabled>')
$content = $content.Replace('<form asp-action="Create">', '<form><fieldset disabled>')
$content = $content.Replace('</form>', '</fieldset></form>')
$modelIdStr = "@Model.Id"
$content = $content.Replace('<button type="submit" class="btn btn-primary">Lưu</button>', '<a href="/VuViecTTXH/Edit/' + $modelIdStr + '" class="btn btn-warning"><i class="fas fa-edit me-1"></i>Xin phép sửa</a>')

[System.IO.File]::WriteAllText($destPath, $content, $utf8)
Write-Output "Done"
