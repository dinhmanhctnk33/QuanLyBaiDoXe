// Hàm này gọi khi bấm nút "Gia hạn" ở danh sách
function openGiaHan(maVe) {
    $('#giaHanMaVeThang').val(maVe); // Gán ID vào input ẩn
    $('#displayMaVeGiaHan').val("VE-" + maVe); // Hiển thị cho đẹp
    $('#modalGiaHan').modal('show'); // Hiện form ẩn lên
}

function submitGiaHan() {
    const data = {
        maVeThang: $('#giaHanMaVeThang').val(),
        soThang: $('#giaHanSoThang').val()
    };

    $.ajax({
        url: '/VeThang/GiaHanVe', // Nhớ thay đúng tên Controller của bạn
        type: 'POST',
        data: data,
        success: function (res) {
            if (res.success) {
                // Bạn có thể dùng SweetAlert2 hoặc alert thường
                alert("Gia hạn thành công! Hạn mới: " + res.newExpiry);
                $('#modalGiaHan').modal('hide');

                // SignalR sẽ tự lo việc cập nhật Dashboard
                // Nếu muốn bảng tại chỗ cập nhật luôn thì reload:
                location.reload();
            } else {
                alert("Lỗi: " + res.message);
            }
        },
        error: function () {
            alert("Lỗi kết nối máy chủ!");
        }
    });
}