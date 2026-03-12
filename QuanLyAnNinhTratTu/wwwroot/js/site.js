// Please see documentation at https://learn.microsoft.com/aspnet/core/client-side/bundling-and-minification
// for details on configuring this project to bundle and minify static web assets.

// Write your JavaScript code.

document.addEventListener('DOMContentLoaded', function () {
    function updateActionSelectState() {
        var anyChecked = document.querySelectorAll('.row-checkbox:checked').length > 0;
        document.querySelectorAll('.action-select').forEach(function (select) {
            select.disabled = !anyChecked;
            if (!anyChecked) {
                select.value = "";
            }
        });
    }

    // Lắng nghe click/change từ các checkbox của row
    document.addEventListener('change', function (e) {
        if (e.target && e.target.classList.contains('row-checkbox')) {
            updateActionSelectState();
        }
    });

    // Bắt sự kiện click selectAll (vì code inline cúa .cshtml không tạo ra event change trên các row)
    document.addEventListener('change', function (e) {
        if (e.target && e.target.id === 'selectAll') {
            setTimeout(updateActionSelectState, 0);
        }
    });

    // Gọi lần đầu để đảm bảo select bị disable khi load lại trang
    updateActionSelectState();
});

function handleBulkAction(selectElement, actionUrl) {
    if (selectElement.value === 'delete') {
        var selectedIds = Array.from(document.querySelectorAll('.row-checkbox:checked')).map(cb => cb.value);
        if (selectedIds.length === 0) {
            alert('Vui lòng chọn ít nhất một mục để thao tác.');
            selectElement.value = '';
            return;
        }
        if (confirm('Bạn có chắc chắn muốn xóa ' + selectedIds.length + ' mục đã chọn không?')) {
            var form = document.createElement('form');
            form.method = 'POST';
            form.action = actionUrl;

            var tokenElement = document.querySelector('input[name="__RequestVerificationToken"]');
            if (tokenElement) {
                var tokenInput = document.createElement('input');
                tokenInput.type = 'hidden';
                tokenInput.name = '__RequestVerificationToken';
                tokenInput.value = tokenElement.value;
                form.appendChild(tokenInput);
            }

            selectedIds.forEach(id => {
                var input = document.createElement('input');
                input.type = 'hidden';
                input.name = 'ids';
                input.value = id;
                form.appendChild(input);
            });
            document.body.appendChild(form);
            form.submit();
        } else {
            selectElement.value = '';
        }
    }
}
