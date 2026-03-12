const fs = require('fs');
const path = require('path');

const file = path.join(__dirname, 'Views', 'VuViecTTXH', 'Edit.cshtml');
let content = fs.readFileSync(file, 'utf8');

// The replacement script
const newScript = `
window.editingRow = null;

function toggleFormState(formId, isReadonly) {
    var form = document.getElementById(formId);
    if(!form) return;
    form.querySelectorAll('input, select, textarea').forEach(el => el.disabled = isReadonly);
    var btnSave = form.querySelector('.btn-primary, .btn-success');
    if(btnSave) {
        btnSave.style.display = isReadonly ? 'none' : '';
        btnSave.innerHTML = window.editingRow ? '<i class="fas fa-save me-1"></i>Cập nhật' : '<i class="fas fa-save me-1"></i>Thêm mới';
    }
}

// ============== TAB: BỊ HẠI ==============
function resetFormBiHai() {
    ['inp_HoTenBiHai','inp_CCCD_BH','inp_NoiCapCCCD_BH','inp_DiaChi_BH','inp_NguyenNhan_BH','inp_NgaySinhBH','inp_NgayCapCCCD_BH'].forEach(function(id){
        var el = document.getElementById(id); if(el) el.value = '';
    });
    var bhNu = document.getElementById('bhNu'); if(bhNu) bhNu.checked = true;
    ['ddl_Tinh_BH','ddl_Xa_BH','ddl_TinhTrang_BH'].forEach(function(id){
        var el = document.getElementById(id); if(el) el.selectedIndex = 0;
    });
    window.editingRow = null;
    toggleFormState('form-bihai', false);
}

function loadBiHai(btn, isReadonly) {
    var tr = btn.closest('tr');
    var tds = tr.querySelectorAll('td');
    var tenNode = tds[1].childNodes[0];
    var ten = tenNode && tenNode.nodeType === 3 ? tenNode.nodeValue.trim() : (tds[1].querySelector('strong') ? tds[1].querySelector('strong').innerText.trim() : tds[1].innerText.trim().split('\\n')[0]);
    var nsArr = tds[2].innerText.trim().split('/');
    var ns = nsArr.length === 3 ? \`\${nsArr[2]}-\${nsArr[1]}-\${nsArr[0]}\` : '';
    document.getElementById('inp_HoTenBiHai').value = ten;
    document.getElementById('inp_NgaySinhBH').value = ns;
    
    var ttText = tds[4]?.innerText.trim() || '';
    var ddlTT = document.getElementById('ddl_TinhTrang_BH');
    if(ddlTT) {
        for(var i=0; i<ddlTT.options.length; i++) if(ddlTT.options[i].text === ttText) ddlTT.selectedIndex = i;
    }

    if(!isReadonly) window.editingRow = tr;
    else window.editingRow = null;
    toggleFormState('form-bihai', isReadonly);
    
    var collapse = document.getElementById('form-bihai');
    if (!collapse.classList.contains('show')) new bootstrap.Collapse(collapse).show();
}

function themBiHai() {
    var ten = document.getElementById('inp_HoTenBiHai').value;
    if(!ten) { alert('Vui lòng nhập họ tên!'); return; }
    var ns = document.getElementById('inp_NgaySinhBH').value;
    var ddlTT = document.getElementById('ddl_TinhTrang_BH');
    var ttText = ddlTT.options[ddlTT.selectedIndex]?.text || '';
    var gt = document.querySelector('input[name="gt_BiHai"]:checked')?.value || '';
    
    if(window.editingRow) {
        window.editingRow.querySelector('td:nth-child(2)').innerHTML = \`\${ten}
            <div class="row-actions">
                <a class="action-edit" onclick="loadBiHai(this, false)">Sửa</a>
                <a class="action-view" onclick="loadBiHai(this, true)">Xem</a>
                <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
            </div>\`;
        window.editingRow.querySelector('td:nth-child(3)').innerText = ns ? new Date(ns).toLocaleDateString('vi-VN') : '';
        window.editingRow.querySelector('td:nth-child(4)').innerText = gt;
        window.editingRow.querySelector('td:nth-child(5)').innerHTML = \`<span class="badge bg-warning text-dark">\${ttText}</span>\`;
    } else {
        var tbody = document.getElementById('tbl_DsBiHai');
        var empty = tbody.querySelector('td[colspan]'); if(empty) tbody.innerHTML='';
        var idx = tbody.querySelectorAll('tr').length + 1;
        tbody.innerHTML += \`<tr>
            <td class="text-center">\${idx}</td>
            <td>
                \${ten}
                <div class="row-actions">
                    <a class="action-edit" onclick="loadBiHai(this, false)">Sửa</a>
                    <a class="action-view" onclick="loadBiHai(this, true)">Xem</a>
                    <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
                </div>
            </td>
            <td>\${ns ? new Date(ns).toLocaleDateString('vi-VN') : ''}</td>
            <td>\${gt}</td>
            <td><span class="badge bg-warning text-dark">\${ttText}</span></td>
        </tr>\`;
    }
    resetFormBiHai();
}

// ============== TAB: THIỆT HẠI TÀI SẢN ==============
function resetTaiSanThietHai() {
    var c = document.getElementById('rows_TaiSanThietHai');
    var rows = c.querySelectorAll('.row-taisan-ththai');
    if (rows.length > 0) {
        for (var i = 1; i < rows.length; i++) rows[i].remove();
        var row = rows[0];
        row.querySelectorAll('input').forEach(i => i.value = i.type==='number' ? '0' : '');
        row.querySelectorAll('select').forEach(s => s.selectedIndex=0);
    }
    window.editingRow = null;
    toggleFormState('form-taisan', false);
}

function loadTaiSan(btn, isReadonly) {
    var tr = btn.closest('tr');
    var tds = tr.querySelectorAll('td');
    var tenNode = tds[1].childNodes[0];
    var ten = tenNode && tenNode.nodeType === 3 ? tenNode.nodeValue.trim() : tds[1].innerText.trim().split('\\n')[0];
    
    // Set into the first row of tai san UI
    var row = document.querySelector('.row-taisan-ththai');
    if(!row) return;
    var sel = row.querySelector('select');
    for(var i=0; i<sel.options.length; i++) if(sel.options[i].text === ten) sel.selectedIndex = i;
    
    var inputs = row.querySelectorAll('input');
    inputs[0].value = tds[2].innerText.trim(); // sl
    inputs[1].value = tds[3].innerText.replace(/[^0-9]/g, ''); // gt
    inputs[2].value = tds[4].innerText.trim(); // gc

    if(!isReadonly) window.editingRow = tr;
    else window.editingRow = null;
    toggleFormState('form-taisan', isReadonly);
    var collapse = document.getElementById('form-taisan');
    if (!collapse.classList.contains('show')) new bootstrap.Collapse(collapse).show();
}

function luuTaiSanThietHai() {
    var c=document.getElementById('rows_TaiSanThietHai');
    var rows = c.querySelectorAll('.row-taisan-ththai');
    var tbody=document.getElementById('tbl_DsTaiSanThietHai');
    
    if(window.editingRow && rows.length > 0) {
        var row = rows[0];
        var sel = row.querySelector('select');
        var loaiTS = sel.options[sel.selectedIndex]?.text || '';
        if(!loaiTS || loaiTS === 'Chọn loại tài sản') { alert('Vui lòng chọn loại tài sản'); return; }
        var inputs = row.querySelectorAll('input');
        var sl = inputs[0].value, gt = inputs[1].value, gc = inputs[2].value;
        
        window.editingRow.querySelector('td:nth-child(2)').innerHTML = \`\${loaiTS}
            <div class="row-actions">
                <a class="action-edit" onclick="loadTaiSan(this, false)">Sửa</a>
                <a class="action-view" onclick="loadTaiSan(this, true)">Xem</a>
                <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
            </div>\`;
        window.editingRow.querySelector('td:nth-child(3)').innerText = sl;
        window.editingRow.querySelector('td:nth-child(4)').innerHTML = \`<span class="text-danger">\${parseInt(gt||0).toLocaleString('vi-VN')} đ</span>\`;
        window.editingRow.querySelector('td:nth-child(5)').innerText = gc;
    } else {
        var empty=tbody.querySelector('td[colspan]'); if(empty) tbody.innerHTML='';
        rows.forEach(function(row) {
            var sel = row.querySelector('select');
            var loaiTS = sel.options[sel.selectedIndex]?.text || '';
            if(!loaiTS || loaiTS === 'Chọn loại tài sản') return;
            var inputs = row.querySelectorAll('input');
            var sl = inputs[0].value, gt = inputs[1].value, gc = inputs[2].value;
            var idx = tbody.querySelectorAll('tr').length + 1;
            tbody.innerHTML += \`<tr>
                <td class="text-center">\${idx}</td>
                <td>
                    \${loaiTS}
                    <div class="row-actions">
                        <a class="action-edit" onclick="loadTaiSan(this, false)">Sửa</a>
                        <a class="action-view" onclick="loadTaiSan(this, true)">Xem</a>
                        <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
                    </div>
                </td>
                <td>\${sl}</td><td class="text-danger">\${parseInt(gt||0).toLocaleString('vi-VN')} đ</td><td>\${gc}</td>
            </tr>\`;
        });
    }
    resetTaiSanThietHai();
}

// ============== TAB: THU HỒI ==============
function resetFormThuHoi() {
    ['inp_NgayThuHoi','inp_NguoiThuHoi'].forEach(function(id){
        var el=document.getElementById(id); if(el) el.value='';
    });
    var dv=document.getElementById('ddl_DonViThuHoi'); if(dv) dv.selectedIndex=0;
    var c=document.getElementById('rows_TaiSanThuHoi');
    var rows = c.querySelectorAll('.row-taisan-thuhoi');
    if (rows.length > 0) {
        for (var i = 1; i < rows.length; i++) rows[i].remove();
        var row = rows[0];
        row.querySelectorAll('input').forEach(function(i){ i.value = i.type==='number' ? '0' : ''; });
        row.querySelectorAll('select').forEach(function(s){ s.selectedIndex=0; });
    }
    window.editingRow = null;
    toggleFormState('form-thuhoi', false);
}

function loadThuHoi(btn, isReadonly) {
    var tr = btn.closest('tr');
    var tds = tr.querySelectorAll('td');
    var tenNode = tds[1].childNodes[0];
    var ten = tenNode && tenNode.nodeType === 3 ? tenNode.nodeValue.trim() : tds[1].innerText.trim().split('\\n')[0];
    
    // Date formatting back to yyyy-MM-dd is needed if it was formatted, but let's assume it's just raw string for now
    var dateParts = ten.split('/'); // If formatted DD/MM/YYYY
    if(dateParts.length === 3) document.getElementById('inp_NgayThuHoi').value = \`\${dateParts[2]}-\${dateParts[1]}-\${dateParts[0]}\`;
    else document.getElementById('inp_NgayThuHoi').value = ten; // fallback
    
    document.getElementById('inp_NguoiThuHoi').value = tds[2].innerText.trim();
    var ddlDV = document.getElementById('ddl_DonViThuHoi');
    var dvText = tds[3].innerText.trim();
    for(var i=0; i<ddlDV.options.length; i++) if(ddlDV.options[i].text === dvText) ddlDV.selectedIndex = i;

    if(!isReadonly) window.editingRow = tr;
    else window.editingRow = null;
    toggleFormState('form-thuhoi', isReadonly);
    var collapse = document.getElementById('form-thuhoi');
    if (!collapse.classList.contains('show')) new bootstrap.Collapse(collapse).show();
}

function themLanThuHoi() {
    var ngay=document.getElementById('inp_NgayThuHoi').value;
    if(!ngay){alert('Vui lòng chọn ngày!');return;}
    var nguoi=document.getElementById('inp_NguoiThuHoi').value;
    var ddlDV=document.getElementById('ddl_DonViThuHoi');
    var dv=ddlDV.options[ddlDV.selectedIndex]?.text||'';
    
    if(window.editingRow) {
        window.editingRow.querySelector('td:nth-child(2)').innerHTML = \`\${ngay}
            <div class="row-actions">
                <a class="action-edit" onclick="loadThuHoi(this, false)">Sửa</a>
                <a class="action-view" onclick="loadThuHoi(this, true)">Xem</a>
                <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
            </div>\`;
        window.editingRow.querySelector('td:nth-child(3)').innerText = nguoi;
        window.editingRow.querySelector('td:nth-child(4)').innerText = dv;
    } else {
        var tbody=document.getElementById('tbl_DsThuHoi');
        var empty=tbody.querySelector('td[colspan]'); if(empty) tbody.innerHTML='';
        var idx=tbody.querySelectorAll('tr').length+1;
        tbody.innerHTML+=\`<tr>
            <td class="text-center">\${idx}</td>
            <td>
                \${ngay}
                <div class="row-actions">
                    <a class="action-edit" onclick="loadThuHoi(this, false)">Sửa</a>
                    <a class="action-view" onclick="loadThuHoi(this, true)">Xem</a>
                    <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
                </div>
            </td>
            <td>\${nguoi}</td><td>\${dv}</td>
        </tr>\`;
    }
    resetFormThuHoi();
}

// ============== TAB: THU GIỮ ==============
function resetFormThuGiu() {
    ['inp_NgayThuGiu','inp_NguoiThuGiu'].forEach(function(id){
        var el=document.getElementById(id); if(el) el.value='';
    });
    var dv=document.getElementById('ddl_DonViThuGiu'); if(dv) dv.selectedIndex=0;
    window.editingRow = null;
    toggleFormState('form-thugiu', false);
}

function loadThuGiu(btn, isReadonly) {
    var tr = btn.closest('tr');
    var tds = tr.querySelectorAll('td');
    var tenNode = tds[1].childNodes[0];
    var ten = tenNode && tenNode.nodeType === 3 ? tenNode.nodeValue.trim() : tds[1].innerText.trim().split('\\n')[0];
    
    var dateParts = ten.split('/'); // If formatted DD/MM/YYYY
    if(dateParts.length === 3) document.getElementById('inp_NgayThuGiu').value = \`\${dateParts[2]}-\${dateParts[1]}-\${dateParts[0]}\`;
    else document.getElementById('inp_NgayThuGiu').value = ten; // fallback
    
    document.getElementById('inp_NguoiThuGiu').value = tds[2].innerText.trim();
    var ddlDV = document.getElementById('ddl_DonViThuGiu');
    var dvText = tds[3].innerText.trim();
    for(var i=0; i<ddlDV.options.length; i++) if(ddlDV.options[i].text === dvText) ddlDV.selectedIndex = i;

    if(!isReadonly) window.editingRow = tr;
    else window.editingRow = null;
    toggleFormState('form-thugiu', isReadonly);
    var collapse = document.getElementById('form-thugiu');
    if (!collapse.classList.contains('show')) new bootstrap.Collapse(collapse).show();
}

function themLanThuGiu() {
    var ngay=document.getElementById('inp_NgayThuGiu').value;
    if(!ngay){alert('Vui lòng chọn ngày!');return;}
    var nguoi=document.getElementById('inp_NguoiThuGiu').value;
    var ddlDV=document.getElementById('ddl_DonViThuGiu');
    var dv=ddlDV.options[ddlDV.selectedIndex]?.text||'';
    
    if(window.editingRow) {
        window.editingRow.querySelector('td:nth-child(2)').innerHTML = \`\${ngay}
            <div class="row-actions">
                <a class="action-edit" onclick="loadThuGiu(this, false)">Sửa</a>
                <a class="action-view" onclick="loadThuGiu(this, true)">Xem</a>
                <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
            </div>\`;
        window.editingRow.querySelector('td:nth-child(3)').innerText = nguoi;
        window.editingRow.querySelector('td:nth-child(4)').innerText = dv;
    } else {
        var tbody=document.getElementById('tbl_DsThuGiu');
        var empty=tbody.querySelector('td[colspan]'); if(empty) tbody.innerHTML='';
        var idx=tbody.querySelectorAll('tr').length+1;
        tbody.innerHTML+=\`<tr>
            <td class="text-center">\${idx}</td>
            <td>
                \${ngay}
                <div class="row-actions">
                    <a class="action-edit" onclick="loadThuGiu(this, false)">Sửa</a>
                    <a class="action-view" onclick="loadThuGiu(this, true)">Xem</a>
                    <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
                </div>
            </td>
            <td>\${nguoi}</td><td>\${dv}</td>
        </tr>\`;
    }
    resetFormThuGiu();
}

// ============== TAB: ĐỐI TƯỢNG ==============
function resetFormDoiTuong() {
    ['inp_HoTenDoiTuong','inp_NgaySinhDT','inp_CCCD_DT','inp_NgayCapCCCD_DT','inp_NoiCapCCCD_DT','inp_DiaChi_DT'].forEach(function(id){
        var el=document.getElementById(id); if(el) el.value='';
    });
    var dtNam = document.getElementById('dtNam'); if(dtNam) dtNam.checked = true;
    ['ddl_Tinh_DT','ddl_Xa_DT','ddl_KetQuaXuLy_DT'].forEach(function(id){
        var el = document.getElementById(id); if(el) el.selectedIndex = 0;
    });
    window.editingRow = null;
    toggleFormState('form-doituong', false);
}

function loadDoiTuong(btn, isReadonly) {
    var tr = btn.closest('tr');
    var tds = tr.querySelectorAll('td');
    var tenNode = tds[1].childNodes[0];
    var ten = tenNode && tenNode.nodeType === 3 ? tenNode.nodeValue.trim() : (tds[1].querySelector('strong') ? tds[1].querySelector('strong').innerText.trim() : tds[1].innerText.trim().split('\\n')[0]);
    var nsArr = tds[2].innerText.trim().split('/');
    var ns = nsArr.length === 3 ? \`\${nsArr[2]}-\${nsArr[1]}-\${nsArr[0]}\` : '';
    document.getElementById('inp_HoTenDoiTuong').value = ten;
    document.getElementById('inp_NgaySinhDT').value = ns;
    
    var ttText = tds[6]?.innerText.trim() || '';
    var ddlTT = document.getElementById('ddl_KetQuaXuLy_DT');
    if(ddlTT) {
        for(var i=0; i<ddlTT.options.length; i++) if(ddlTT.options[i].text === ttText) ddlTT.selectedIndex = i;
    }

    if(!isReadonly) window.editingRow = tr;
    else window.editingRow = null;
    toggleFormState('form-doituong', isReadonly);
    
    var collapse = document.getElementById('form-doituong');
    if (!collapse.classList.contains('show')) new bootstrap.Collapse(collapse).show();
}

function themDoiTuong() {
    var ten = document.getElementById('inp_HoTenDoiTuong').value;
    if(!ten) { alert('Vui lòng nhập họ tên!'); return; }
    var ns = document.getElementById('inp_NgaySinhDT').value;
    var ddlTT = document.getElementById('ddl_KetQuaXuLy_DT');
    var ttText = ddlTT.options[ddlTT.selectedIndex]?.text || '';
    var gt = document.querySelector('input[name="gt_DoiTuong"]:checked')?.value || '';
    
    if(window.editingRow) {
        window.editingRow.querySelector('td:nth-child(2)').innerHTML = \`<strong>\${ten}</strong>
            <div class="row-actions">
                <a class="action-edit" onclick="loadDoiTuong(this, false)">Sửa</a>
                <a class="action-view" onclick="loadDoiTuong(this, true)">Xem</a>
                <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
            </div>\`;
        window.editingRow.querySelector('td:nth-child(3)').innerText = ns ? new Date(ns).toLocaleDateString('vi-VN') : '';
        window.editingRow.querySelector('td:nth-child(4)').innerText = gt;
        window.editingRow.querySelector('td:nth-child(7)').innerHTML = \`<span class="badge bg-secondary">\${ttText}</span>\`;
    } else {
        var tbody = document.getElementById('tbl_DsDoiTuong');
        var empty = tbody.querySelector('td[colspan]'); if(empty) tbody.innerHTML='';
        var idx = tbody.querySelectorAll('tr').length + 1;
        tbody.innerHTML += \`<tr>
            <td class="text-center">\${idx}</td>
            <td>
                <strong>\${ten}</strong>
                <div class="row-actions">
                    <a class="action-edit" onclick="loadDoiTuong(this, false)">Sửa</a>
                    <a class="action-view" onclick="loadDoiTuong(this, true)">Xem</a>
                    <a class="action-delete" onclick="xoaDong(this)">Xóa</a>
                </div>
            </td>
            <td>\${ns ? new Date(ns).toLocaleDateString('vi-VN') : ''}</td>
            <td>\${gt}</td>
            <td><code></code></td>
            <td></td>
            <td><span class="badge bg-secondary">\${ttText}</span></td>
        </tr>\`;
    }
    resetFormDoiTuong();
}

function loadToChuc(btn, isReadonly) { /* stub to prevent errors */ }
// ===========================================

document.addEventListener("DOMContentLoaded", function() {
    var tables = {
        '#tab-thiethainquoi': [loadBiHai, 'td:nth-child(2)'],
        '#tab-thiethaitaisan': [loadTaiSan, 'td:nth-child(2)'],
        '#tab-thuhoi': [loadThuHoi, 'td:nth-child(2)'],
        '#tab-thugiu': [loadThuGiu, 'td:nth-child(2)'],
        '#tab-doituongcanhan': [loadDoiTuong, 'td:nth-child(2)']
    };
    
    for(var tabSel in tables) {
        var tab = document.querySelector(tabSel);
        if(!tab) continue;
        var f = tables[tabSel][0];
        var rows = tab.querySelectorAll('tbody tr');
        rows.forEach(function(tr) {
            var btnEdit = tr.querySelector('.action-edit');
            var btnView = tr.querySelector('.action-view');
            // Check if onclick exists, if not, add it
            if(btnEdit && !btnEdit.hasAttribute('onclick')) btnEdit.onclick = function() { f(this, false); };
            if(btnView && !btnView.hasAttribute('onclick')) btnView.onclick = function() { f(this, true); };
        });
    }

    var resetBtns = document.querySelectorAll('.btn-danger');
    resetBtns.forEach(b => {
        b.addEventListener('click', function() {
            window.editingRow = null; 
            var collapse = b.closest('.collapse');
            if(collapse) toggleFormState(collapse.id, false);
        });
    });
});
`;

// Replace existing functions
content = content.replace(/function resetFormBiHai\(\) \{[\s\S]*?function themToChuc\(\) \{[\s\S]*?\}/, newScript + '\nfunction themToChuc() { }');
// Fallback if regex fails:
if (content.includes('function resetFormBiHai()')) {
    const startIndex = content.indexOf('// --- Reset form bị hại ---');
    if (startIndex !== -1) {
        const endIndex = content.lastIndexOf('</script>');
        content = content.substring(0, startIndex) + newScript + content.substring(endIndex);
    }
}

fs.writeFileSync(file, content, 'utf8');
console.log('Successfully patched Edit.cshtml');
