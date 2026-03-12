# Rebuild Details.cshtml
$content = Get-Content "C:\Users\admin\Documents\dayne\QuanLyAnNinhTratTu\QuanLyAnNinhTratTu\Views\VuViecTTXH\Edit.cshtml" -Raw
$content = $content -replace "C?P NH?T V? VI?C TR?T T? XÃ H?I", "CHI TI?T V? VI?C TR?T T? XÃ H?I"
$content = $content -replace '<form asp-action="Edit" method="post" id="frmVuViec" novalidate>', "<form asp-action=`"Edit`" method=`"post`" id=`"frmVuViec`" novalidate>`n                <fieldset disabled>"

# Replace the footer to close fieldset
$searchFooter = '(?s)<!-- FOOTER -->.*?</div>\s*</form>'
$replaceFooter = @"
<!-- FOOTER -->
                <div class="form-footer">
                    <a asp-action="Index" class="btn-nhaplai" style="background:#6c757d;">
                        <i class="fas fa-arrow-left"></i> Quay l?i
                    </a>
                    <a asp-action="Edit" asp-route-id="@Model.Id" class="btn-capnhat">
                        <i class="fas fa-edit"></i> Ch?nh s?a
                    </a>
                </div>
            </fieldset></form>
"@
$content = $content -replace $searchFooter, $replaceFooter

# Remove the btn-group (Add New Document)
$searchBtnGroup = '(?s)<div class="btn-group">\s*<button[^>]*data-bs-target="#modalThemTuLieu"[^>]*>.*?</button>\s*</div>'
$content = $content -replace $searchBtnGroup, ""

# Remove forms in Tabs
# Tab 1: Thi?t h?i ngu?i
$searchBiHai = '(?s)<div class="card border-primary border-opacity-25 mb-3".*?</button>\s*</div>\s*</div>\s*</div>\s*</div>'
$content = $content -replace $searchBiHai, ""

# Tab 2, 4, 5
$searchTaiSan = '(?s)<div class="card border-primary border-opacity-25 mb-3".*?</button>\s*</div>\s*</div>\s*</div>'
$content = $content -replace $searchTaiSan, ""

Set-Content -Path "C:\Users\admin\Documents\dayne\QuanLyAnNinhTratTu\QuanLyAnNinhTratTu\Views\VuViecTTXH\Details.cshtml" -Value $content -Encoding UTF8

