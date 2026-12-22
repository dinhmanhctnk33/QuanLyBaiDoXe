// 1. Cấu hình SignalR với tính năng tự động kết nối lại (withAutomaticReconnect)
const connection = new signalR.HubConnectionBuilder()
    .withUrl("/dashboardHub")
    .withAutomaticReconnect() // Tự động kết nối lại nếu rớt mạng
    .configureLogging(signalR.LogLevel.Warning)
    .build();

//// 2. Hàm lấy dữ liệu từ GetStats và đổ vào giao diện
//function refreshDashboard() {
//    $.get("/Home/GetStats")
//        .done(function (data) {
//            // Cập nhật dữ liệu vào các ID tương ứng
//            // Sử dụng .html() hoặc .text() tùy thuộc vào định dạng của bạn
//            updateElement("#stat-xe-dang-gui", data.xeDangGui);
//            updateElement("#stat-doanh-thu", data.doanhThu);
//            updateElement("#stat-ve-thang", data.veThang);
//            updateElement("#stat-ve-sap-het", data.veSapHet);
//        })
//        .fail(function (error) {
//            console.error("Lỗi khi gọi API GetStats:", error);
//        });
//}

//// Hàm phụ để cập nhật giá trị và tạo hiệu ứng đổi màu nhẹ thay vì fadeOut/In (đỡ mỏi mắt)
//function updateElement(id, newValue) {
//    const el = $(id);
//    if (el.text() !== String(newValue)) {
//        el.text(newValue);
//        // Hiệu ứng đổi màu xanh nhẹ rồi trở về bình thường để báo hiệu có thay đổi
//        el.css("color", "#0d6efd").animate({ color: "#ffffff" }, 1000);
//    }
//}

//// 3. Lắng nghe sự kiện từ Server
//connection.on("UpdateDashboard", function () {
//    console.log("SignalR: Nhận tín hiệu cập nhật...");
//    refreshDashboard();
//});
// 2. Hàm lấy dữ liệu định kỳ (Giữ nguyên hoặc dùng làm dự phòng)
function refreshDashboard() {
    $.get("/Home/GetStats")
        .done(function (data) {
            updateElement("#stat-xe-dang-gui", data.xeDangGui);
            updateElement("#stat-doanh-thu", data.doanhThu);
            updateElement("#stat-ve-thang", data.veThang);
            updateElement("#stat-ve-sap-het", data.veSapHet);
        });
}

// 3. LẮNG NGHE SỰ KIỆN TỪ SERVER (CẬP NHẬT TRỰC TIẾP)
// Sửa hàm này để nhận tham số 'soXeMoi' từ Server gửi sang
connection.on("UpdateDashboard", function (soXeMoi) {
    console.log("SignalR: Nhận tín hiệu cập nhật. Số xe hiện tại:", soXeMoi);

    if (soXeMoi !== undefined && soXeMoi !== null) {
        // Cập nhật ngay con số xe đang gửi mà không cần gọi API GetStats
        updateElement("#stat-xe-dang-gui", soXeMoi);

        // Vẫn gọi refresh để cập nhật Doanh thu (nếu cần)
        refreshDashboard();
    } else {
        refreshDashboard();
    }
});

// Hàm cập nhật hiệu ứng (Sửa lại một chút để hiển thị rõ hơn)
function updateElement(id, newValue) {
    const el = $(id);
    if (el.length > 0 && el.text().trim() !== String(newValue)) {
        el.text(newValue);
        // Hiệu ứng nháy xanh để báo hiệu số lượng xe vừa thay đổi
        el.fadeOut(100).fadeIn(100).css("color", "#28a745");
        setTimeout(() => el.css("color", ""), 2000); // Trả về màu mặc định sau 2s
    }
}

// 4. Bắt đầu kết nối
async function startSignalR() {
    try {
        await connection.start();
        console.log("SignalR: Đã kết nối!");
        refreshDashboard(); // Lấy dữ liệu lần đầu
    } catch (err) {
        console.error("SignalR lỗi kết nối, thử lại sau 5s...", err);
        setTimeout(startSignalR, 5000);
    }
}

$(document).ready(function () {
    startSignalR();

    // 5. Dự phòng: Cập nhật định kỳ (tăng lên 10-15s nếu SignalR đã ổn định để đỡ tốn tài nguyên)
    setInterval(refreshDashboard, 10000);
});