//window.openDeleteModal = function (id, bienSo) {
//    console.log("Đã nhận lệnh xóa cho ID:", id); // Kiểm tra ở Console

//    // Nạp dữ liệu vào các thẻ trong Modal ẩn
//    $('#delMaVeThang').val(id);
//    $('#delBienSo').text(bienSo);

//    // Hiển thị modal xác nhận xóa
//    var myModal = new bootstrap.Modal(document.getElementById('modalDeleteTicket'));
//    myModal.show();
//};

//window.executeDelete = function () {
//    const id = $('#delMaVeThang').val();
//    const btn = $('#modalDeleteTicket .btn-danger');

//    // Vô hiệu hóa nút để tránh bấm nhiều lần
//    btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span> Đang xóa...');

//    $.ajax({
//        url: '/VeThang/DeleteTicket', // Kiểm tra chính xác tên Controller/Action
//        type: 'POST',
//        data: { id: id },
//        success: function (res) {
//            if (res.success) {
//                location.reload(); // Xóa xong nạp lại trang
//            } else {
//                alert("Lỗi: " + res.message);
//                btn.prop('disabled', false).text('Đồng ý xóa');
//            }
//        },
//        error: function () {
//            alert("Lỗi kết nối máy chủ! Vui lòng kiểm tra lại đường dẫn API.");
//            btn.prop('disabled', false).text('Đồng ý xóa');
//        }
//    });
//};
window.openDeleteModal = function (id, bienSo) {
    console.log("Chuẩn bị xóa ID:", id);

    // Gán dữ liệu vào các field trong Modal
    $('#delMaVeThang').val(id);
    $('#delBienSo').text(bienSo);

    // Khởi tạo và hiển thị Modal
    var modalElement = document.getElementById('modalDeleteTicket');
    var myModal = bootstrap.Modal.getOrCreateInstance(modalElement);
    myModal.show();
};

window.executeDelete = function () {
    const id = $('#delMaVeThang').val();
    const btn = $('#modalDeleteTicket .btn-danger');
    const originalText = 'Đồng ý xóa';

    // Trạng thái chờ
    btn.prop('disabled', true).html('<span class="spinner-border spinner-border-sm"></span> Đang xóa...');

    $.ajax({
        url: '/VeThang/DeleteTicket', // ĐÃ ĐỔI TÊN: Khớp với Action trong Controller bên dưới
        type: 'POST',
        data: { id: id },
        success: function (res) {
            if (res.success) {
                // Tắt modal trước khi reload để tránh treo giao diện
                bootstrap.Modal.getOrCreateInstance(document.getElementById('modalDeleteTicket')).hide();
                location.reload();
            } else {
                alert("Lỗi hệ thống: " + res.message);
                btn.prop('disabled', false).text(originalText);
            }
        },
        error: function (xhr) {
            console.error(xhr.responseText);
            alert("Lỗi kết nối! Hãy chắc chắn Action 'Delete' trong VeThangController đã có [HttpPost].");
            btn.prop('disabled', false).text(originalText);
        }
    });
};