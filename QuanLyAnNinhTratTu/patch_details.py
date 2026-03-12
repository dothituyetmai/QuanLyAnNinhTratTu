import sys

file_path = "Views/VuViecTTXH/Details.cshtml"

try:
    with open(file_path, "r", encoding="utf-8") as f:
        lines = f.readlines()
except Exception as e:
    print(f"Error reading file: {e}")
    sys.exit(1)

# Function to clear lines (inclusive 1-based indices)
def clear_lines(start, end, replacement=None):
    # lines array is 0-indexed
    for i in range(start - 1, end):
        lines[i] = ""
    if replacement is not None:
        lines[start - 1] = replacement

# 1. Fix Footer (Lines 356-364)
# We will just replace lines 356 to 364
footer_replacement = """                <!-- FOOTER -->
                <div class="form-footer">
                    <a asp-action="Index" class="btn-nhaplai" style="background:#6c757d;">
                        <i class="fas fa-arrow-left"></i> Quay lại
                    </a>
                </div>
            </fieldset></form>
"""
clear_lines(355, 364, footer_replacement)

# 2. Remove Tab 3 form (lines 467 to 540)
clear_lines(467, 540)

# 3. Remove Tab 4 form (lines 554 to 655)
clear_lines(554, 655)

# 4. Tab 5 -> Replace form with a simple table (lines 668 to 786)
tab5_list_html = """            <div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách đối tượng cá nhân</div>
            <table class="table table-sm table-hover table-bordered mb-0" style="font-size:13px">
                <thead style="background:#1a73e8; color:#fff; border-color:#1a73e8;">
                    <tr><th>STT</th><th>Họ và tên</th><th>Giới tính</th><th>Ngày sinh</th><th>Số CCCD</th></tr>
                </thead>
                <tbody>
                    <tr><td colspan="5" class="text-center text-muted py-3">Không có bản ghi nào trong danh sách</td></tr>
                </tbody>
            </table>
"""
clear_lines(668, 786, tab5_list_html)

# 5. Tab 6 -> Remove form (lines 790 to 852)
clear_lines(790, 852)

# 6. Remove 'Thêm mới' and 'Xóa' from JS loadTuLieu (lines 936 to 937)
clear_lines(936, 937)

with open(file_path, "w", encoding="utf-8") as f:
    f.writelines(lines)

print("Patch applied successfully.")
