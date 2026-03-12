import re

with open('Views/VuViecTTXH/Edit.cshtml', 'r', encoding='utf-8') as f:
    text = f.read()

# 1. Title
text = text.replace('CẬP NHẬT VỤ VIỆC TRẬT TỰ XÃ HỘI', 'CHI TIẾT VỤ VIỆC TRẬT TỰ XÃ HỘI')

# 2. Add fieldset disabled
text = text.replace('<form asp-action="Edit" method="post" id="frmVuViec" novalidate>', '<form asp-action="Edit" method="post" id="frmVuViec" novalidate>\n                <fieldset disabled>')

# 3. Fix main footer and close fieldset
footer_old = '''                <!-- FOOTER -->
                <div class="form-footer">
                    <a asp-action="Index" class="btn-nhaplai" style="background:#6c757d;">
                        <i class="fas fa-times"></i> Hủy
                    </a>
                    <button type="submit" class="btn-capnhat">
                        <i class="fas fa-save"></i> Cập nhật
                    </button>
                </div>
            </form>'''

footer_new = '''                <!-- FOOTER -->
                <div class="form-footer">
                    <a asp-action="Index" class="btn-nhaplai" style="background:#6c757d;">
                        <i class="fas fa-arrow-left"></i> Quay lại
                    </a>
                    <a asp-action="Edit" asp-route-id="@Model.Id" class="btn-capnhat">
                        <i class="fas fa-edit"></i> Chỉnh sửa
                    </a>
                </div>
            </fieldset></form>'''

text = text.replace(footer_old, footer_new)

# 4. Remove Add New Document button
btn_group_old = '''                <div class="btn-group">
                    <button type="button" class="btn btn-sm btn-outline-primary" title="Thêm mới" data-bs-toggle="modal" data-bs-target="#modalThemTuLieu">
                        <i class="fas fa-plus"></i>
                    </button>
                </div>'''
text = text.replace(btn_group_old, '')

# 5. Remove forms in tabs using regular expressions

# Tab 1
text = re.sub(r'<div class="card border-primary border-opacity-25 mb-3" style="border-radius:0; background:#f0f6ff;">.*?<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách thiệt hại về người</div>', '<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách thiệt hại về người</div>', text, flags=re.DOTALL)

# Tab 2
text = re.sub(r'<div class="card border-primary border-opacity-25 mb-3" style="border-radius:0; background:#f0f6ff;">.*?<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách thiệt hại về tài sản</div>', '<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách thiệt hại về tài sản</div>', text, flags=re.DOTALL)

# Tab 4 (Thu giu)
text = re.sub(r'<div class="card border-primary border-opacity-25 mb-3" style="border-radius:0; background:#f0f6ff;">.*?<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách tài sản thu giữ</div>', '<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách tài sản thu giữ</div>', text, flags=re.DOTALL)

# Tab 5 (Doi tuong ca nhan)
text = re.sub(r'<div class="card border-primary border-opacity-25 mb-3" style="border-radius:0; background:#f0f6ff;">.*?<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách đối tượng</div>', '<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách đối tượng</div>', text, flags=re.DOTALL)

# Tab 6 (Doi tuong to chuc)
text = re.sub(r'<div class="card border-primary border-opacity-25 mb-3" style="border-radius:0; background:#f0f6ff;">.*?<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách đối tượng tổ chức, pháp nhân</div>', '<div class="fw-bold text-white p-2 small" style="background:#1a73e8;">Danh sách đối tượng tổ chức, pháp nhân</div>', text, flags=re.DOTALL)

# 6. Remove hover-row logic (prevent clicking)
text = text.replace('class="hover-row"', '')

with open('Views/VuViecTTXH/Details.cshtml', 'w', encoding='utf-8') as f:
    f.write(text)

print("Python script completed!")
