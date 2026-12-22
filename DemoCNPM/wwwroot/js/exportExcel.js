//function exportExcel() {
//    const start = document.getElementById('startDate').value;
//    const end = document.getElementById('endDate').value;

//    if (!start || !end) {
//        alert("Vui lòng chọn đầy đủ khoảng thời gian!");
//        return;
//    }

//    // Chuyển hướng trình duyệt đến link xuất file
//    window.location.href = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;
//}
//function exportExcel() {
//    // Lấy ngày từ các input trên giao diện
//    var start = document.getElementById("startDate").value;
//    var end = document.getElementById("endDate").value;

//    if (!start || !end) {
//        alert("Vui lòng chọn khoảng thời gian!");
//        return;
//    }

//    // ĐƯỜNG DẪN PHẢI CHÍNH XÁC: /TênController/TênAction
//    // Dựa trên lỗi 404, bạn hãy chắc chắn Controller là Report
//    var url = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

//    // Lệnh này sẽ kích hoạt trình tải xuống của trình duyệt
//    window.location.href = url;
//}
//function exportExcel() {
//    var start = document.getElementById("startDate").value;
//    var end = document.getElementById("endDate").value;

//    if (!start || !end) {
//        alert("Vui lòng chọn ngày!");
//        return;
//    }

//    // Tạo URL động
//    var url = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

//    // Tạo một thẻ link ẩn để "lừa" trình duyệt tải file mà không chuyển trang
//    var link = document.createElement('a');
//    link.href = url;
//    link.download = ''; // Thuộc tính này ép trình duyệt phải tải về
//    document.body.appendChild(link);
//    link.click();
//    document.body.removeChild(link);
//}
//function exportExcel() {
//    var start = document.getElementById("startDate").value;
//    var end = document.getElementById("endDate").value;

//    if (!start || !end) {
//        alert("Vui lòng chọn ngày!");
//        return;
//    }

//    var url = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

//    // Tạo link tải file trực tiếp
//    var link = document.createElement('a');
//    link.href = url;
//    // Không đặt thuộc tính link.download nếu muốn dùng tên file từ server trả về
//    document.body.appendChild(link);
//    link.click();
//    document.body.removeChild(link);
//}
//function exportExcel() {
//    var start = document.getElementById("startDate").value;
//    var end = document.getElementById("endDate").value;

//    if (!start || !end) {
//        alert("Vui lòng chọn ngày!");
//        return;
//    }

//    // Đảm bảo đường dẫn này khớp với Route trong Controller của bạn
//    var url = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

//    // Tạo thẻ link ẩn để kích hoạt trình tải xuống
//    var link = document.createElement('a');
//    link.href = url;
//    link.target = "_blank"; // Mở luồng tải trong tab ẩn để tránh lỗi Unsafe
//    document.body.appendChild(link);
//    link.click();
//    document.body.removeChild(link);
//}
//function exportExcel() {
//    const start = document.getElementById("startDate").value;
//    const end = document.getElementById("endDate").value;

//    if (!start || !end) return alert("Chọn ngày đã!");

//    // Tạo một thẻ link ảo để kích hoạt tải xuống ngầm
//    const link = document.createElement('a');
//    link.href = `/Report/ExportExcel?startDate=${start}&endDate=${end}`; // Khớp với tên Controller/Action
//    document.body.appendChild(link);
//    link.click();
//    document.body.removeChild(link);
//}
//function exportExcel() {
//    const start = document.getElementById("startDate").value;
//    const end = document.getElementById("endDate").value;

//    if (!start || !end) {
//        alert("Bạn chưa chọn ngày kìa!");
//        return;
//    }

//    // Hiển thị loading nhẹ (nếu muốn)
//    const btn = document.querySelector('.btn-export-now');
//    btn.innerHTML = "ĐANG XỬ LÝ...";
//    btn.style.opacity = "0.7";

//    // Tạo URL chuẩn khớp với Controller của bạn
//    const url = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

//    // Cách tải file an toàn nhất: Tạo thẻ link ảo
//    const link = document.createElement('a');
//    link.href = url;
//    link.setAttribute('download', ''); // Ép tải xuống
//    document.body.appendChild(link);
//    link.click();

//    // Reset lại nút sau 2 giây
//    setTimeout(() => {
//        btn.innerHTML = "XUẤT BÁO CÁO NGAY";
//        btn.style.opacity = "1";
//        document.body.removeChild(link);
//    }, 2000);
//}
function exportExcel() {
    const start = document.getElementById("startDate").value;
    const end = document.getElementById("endDate").value;

    if (!start || !end) {
        alert("Vui lòng chọn khoảng thời gian báo cáo!");
        return;
    }

    const btn = document.querySelector('.btn-export');
    const originalText = btn.innerHTML;
    btn.innerHTML = '<i class="fas fa-spinner fa-spin"></i> Đang xuất...';
    btn.disabled = true;

    // URL phải khớp với Controller Report và Action ExportExcel
    window.location.href = `/Report/ExportExcel?startDate=${start}&endDate=${end}`;

    // Trả lại trạng thái nút sau khi trình duyệt nhận lệnh tải
    setTimeout(() => {
        btn.innerHTML = originalText;
        btn.disabled = false;
    }, 3000);
}