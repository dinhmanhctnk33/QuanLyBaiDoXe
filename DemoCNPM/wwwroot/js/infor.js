// 1. Hàm Load danh sách không cần F5
function loadList() {
    $('#vung-danh-sach').load('/Manage/GetDanhSachXe');
}

// 2. Hàm Tạo vé (Xe vào)
function handleTaoVe() {
    let data = $('#formTaoVe').serialize();
    $.post('/Manage/TaoVe', data, function (res) {
        if (res.success) {
            alert("Đã nhận xe thành công!");
            loadList(); // Cập nhật danh sách bên phải ngay lập tức
            $('#formTaoVe')[0].reset(); // Xóa trắng form để nhập xe tiếp theo
        }
    });
}

// 3. Hàm Thanh toán (Xe ra)
function handleThanhToan(id) {
    if (confirm("Xác nhận xe ra và tính tiền?")) {
        $.post('/Manage/ThanhToan', { id: id }, function (res) {
            if (res.success) {
                // Đổ dữ liệu vào Modal vé (Cái này tùy thuộc vào ID bạn đặt trong mẫu vé)
                $('#lblBienSoXe').text(res.data.bienSo);
                $('#lblTongTien').text(res.data.tongTien);
                $('#lblLoaiVe').text(res.data.loaiVe);

                $('#modalTicket').fadeIn(); // Hiện hóa đơn cực đẹp
                loadList(); // Cập nhật trạng thái xe đã ra
            }
        });
    }
}

// Tự động cập nhật đồng hồ
setInterval(() => {
    let now = new Date();
    $('#currentTime').text(now.toLocaleTimeString('vi-VN'));
}, 1000);
