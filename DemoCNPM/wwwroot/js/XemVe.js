window.openViewModal = function (id) {
    console.log("Đang lấy dữ liệu cho vé ID:", id);

    $.ajax({
        url: '/VeThang/GetTicketDetail',
        type: 'GET',
        data: { id: id },
        success: function (res) {
            if (res.success) {
                // 1. Đổ dữ liệu cơ bản
                $('#displayHoTen').text(res.hoten || 'N/A');
                $('#displaySDT').text(res.sdt || 'N/A');
                $('#displayBienSo').text(res.bienso || 'N/A');
                $('#displayLoaiXe').text(res.loaixe || 'N/A');
                $('#displayNgayHH').text(res.ngayhh || 'N/A');

                // 2. Hiển thị Badge trạng thái
                let statusHtml = res.isexpired
                    ? '<span class="badge bg-danger">Hết hạn</span>'
                    : '<span class="badge bg-success">Còn hạn</span>';
                $('#displayStatusContainer').html(statusHtml);

                // 3. Xử lý lịch sử hóa đơn
                let historyHtml = '';
                if (res.history && res.history.length > 0) {
                    res.history.forEach(item => {
                        historyHtml += `
                            <tr>
                                <td>${item.ngayDong}</td>
                                <td>${item.thoiHan}</td>
                                <td class="text-end fw-bold">${item.soTien.toLocaleString()}đ</td>
                            </tr>`;
                    });
                } else {
                    historyHtml = '<tr><td colspan="3" class="text-center text-muted py-3">Không có lịch sử gia hạn</td></tr>';
                }
                $('#displayHistoryBody').html(historyHtml);

                // 4. Hiển thị Modal (Dùng cách này để tránh lỗi jQuery không nhận diện .modal())
                const modalEl = document.getElementById('veThangModal');
                if (modalEl) {
                    const myModal = new bootstrap.Modal(modalEl);
                    myModal.show();
                }
            } else {
                alert("Lỗi: " + (res.message || "Không thể lấy thông tin chi tiết"));
            }
        },
        error: function (xhr) {
            console.error("Lỗi AJAX:", xhr.responseText);
            alert("Không thể kết nối với máy chủ!");
        }
    });
};