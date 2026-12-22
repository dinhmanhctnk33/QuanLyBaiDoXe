var isProcessing = false;

$(document).ready(function () {
    // 1. Xử lý sự kiện click vào các nút Tab lọc
    // Sử dụng $(document).on để sự kiện không bị mất khi vùng danh sách load lại
    $(document).on('click', '.tab-btn', function (e) {
        e.preventDefault();

        // Đổi trạng thái Active cho nút
        $('.tab-btn').removeClass('active');
        $(this).addClass('active');

        // Lấy ID và thực hiện lọc
        var filterId = $(this).attr('id');
        applyFilter(filterId);
    });
});

// HÀM LỌC: Đảm bảo khớp ID với các nút trên giao diện của bạn
function applyFilter(filterId) {
    // Lưu ý: Kiểm tra kỹ ID nút ở HTML (ví dụ: tab-all hay tab-total)
    if (filterId === "tab-all") {
        $('.vehicle-card').fadeIn(200);
    }
    else if (filterId === "tab-sending") {
        $('.vehicle-card').hide();
        $('.vehicle-card[data-status="sending"]').fadeIn(200);
    }
    else if (filterId === "tab-exit") {
        $('.vehicle-card').hide();
        $('.vehicle-card[data-status="exited"]').fadeIn(200);
    }
}

// 2. Hàm cập nhật UI dùng chung cho cả Tạo vé và Thanh toán
function updateUI(htmlResults, xhr) {
    // Cập nhật HTML vào vùng chứa danh sách
    $('#vung-danh-sach').html(htmlResults);

    // Lấy số lượng từ Header do Server gửi về
    var tong = xhr.getResponseHeader("X-Total-Count");
    var dangGui = xhr.getResponseHeader("X-Sending-Count");
    var daRa = xhr.getResponseHeader("X-Exit-Count");

    // Cập nhật text cho các Badge thống kê (góc trên phải)
    if (dangGui !== null) $('#badge-sending').text(dangGui + ' đang gửi');
    if (tong !== null) $('#badge-total').text(tong + ' tổng');

    // Cập nhật số lượng vào text bên trong các nút Tab
    if (tong !== null) $('#tab-all').text('Tất cả (' + tong + ')');
    if (dangGui !== null) $('#tab-sending').text('Đang gửi (' + dangGui + ')');
    if (daRa !== null) $('#tab-exit').text('Đã ra (' + daRa + ')');

    // QUAN TRỌNG: Lấy Tab đang được chọn hiện tại để áp dụng lại bộ lọc cho danh sách mới
    var currentFilter = $('.tab-btn.active').attr('id');
    if (currentFilter) {
        applyFilter(currentFilter);
    }
}
// 3. Hàm xử lý chính
function handleTaoVe() {
    if (isProcessing) return;

    const $btn = $('#btnTaoVe');
    const formData = $('#formTaoVe').serialize();

    isProcessing = true;
    $btn.prop('disabled', true).text('Đang xử lý...');

    $.ajax({
        url: '/Manage/TaoVeAjax',
        type: 'POST',
        data: formData,
        success: function (results, status, xhr) {
            // Cập nhật lại danh sách xe bên phải
            updateUI(results, xhr);

            // Lấy dữ liệu vé từ Header (Để tránh lỗi Object Cycle)
            const ticketHeader = xhr.getResponseHeader("X-Ticket-Data");
            let ticketData = null;

            try {
                if (ticketHeader) {
                    ticketData = JSON.parse(decodeURIComponent(ticketHeader));
                }
            } catch (e) {
                console.error("Lỗi parse JSON vé:", e);
            }

            // Nếu không có header, lấy dữ liệu từ card đầu tiên vừa tạo
            if (!ticketData) {
                const firstCard = $('.vehicle-card').first();
                ticketData = {
                    maVe: firstCard.find('.ticket-code').text().trim() || "VE-" + new Date().getTime(),
                    bienSo: $('#txtBienSo').val() || "N/A",
                    viTri: firstCard.find('.position-info').text().trim() || "Chưa rõ",
                    loaiVe: $('#LaVeThang').is(':checked') ? "Vé Tháng" : "Vé Lượt",
                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
                };
            }

            // HIỂN THỊ VÉ (SweetAlert2) - Sẽ không bị mất vì ta đã chặn reload trang
            Swal.fire({
                showConfirmButton: false,
                width: '400px',
                background: 'transparent',
                html: `
                <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; box-shadow: 0 10px 30px rgba(0,0,0,0.3);">

                    <div style="background: #004dc0; color: white; padding: 15px 20px; text-align: center; position: relative;">
                        <span onclick="Swal.close()" style="position: absolute; top: 10px; right: 15px; cursor: pointer; opacity: 0.8; font-size: 16px;">✕</span>
                        <div style="font-size: 14px; font-weight: bold; margin-bottom: 15px; text-transform: uppercase; letter-spacing: 1px;">BÃI GỬI XE</div>
                        <div style="font-size: 10px; opacity: 0.8; text-transform: uppercase; margin-bottom: 2px;">VÉ ĐIỆN TỬ</div>
                        <div style="font-size: 26px; font-weight: 800; letter-spacing: 1.5px;">${ticketData.maVe}</div>
                    </div>

                    <div style="padding: 15px 25px 5px 25px; text-align: center;">
                        <div style="display: inline-flex; align-items: center; background: #e6fffa; color: #0ca678; padding: 5px 18px; border-radius: 20px; font-size: 12px; font-weight: bold; border: 1px solid #b2f5ea; margin-bottom: 10px;">
                            <span style="margin-right: 6px;">✔</span> Đang gửi xe
                        </div>
                    </div>

                    <div style="position: relative; height: 12px; background: #fff; margin: 5px 0;">
                        <div style="position: absolute; width: 100%; height: 1px; top: 6px; border-top: 2px dashed #e9ecef;"></div>
                    </div>

                    <div style="padding: 10px 25px 20px 25px; text-align: left;">
                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 15px;">

                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;"># Mã vé</small>
                                <strong style="font-size: 12px; color: #333; word-break: break-all;">${ticketData.maVe}</strong>
                            </div>
                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">🚘 Biển số</small>
                                <strong style="font-size: 13px; color: #333;">${ticketData.bienSo}</strong>
                            </div>

                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">📍 Vị trí</small>
                                <strong style="font-size: 13px; color: #495057; font-weight: 800;">${ticketData.viTri}</strong>
                            </div>
                            <div style="background: #fff9db; padding: 10px; border-radius: 10px; border: 1px solid #fff3bf;">
                                <small style="color: #f08c00; font-size: 10px; display: block; margin-bottom: 2px;">🎫 Loại vé</small>
                                <strong style="font-size: 13px; color: #e67e22; font-weight: bold;">${ticketData.loaiVe}</strong>
                            </div>

                        </div>

                        <div style="display: flex; justify-content: space-between; align-items: center; border-top: 1px dashed #dee2e6; padding-top: 12px;">
                            <span style="font-size: 12px; color: #495057;"><i class="far fa-clock"></i> Thời gian vào</span>
                            <span style="font-size: 12px; font-weight: 700;">${ticketData.gioVao}</span>
                        </div>
                    </div>

                    <div style="background: #f1f3f5; padding: 15px 25px; border-top: 1px solid #eee;">
                        <div style="font-size: 11px; color: #868e96; margin-bottom: 15px; text-align: center;">
                            Vui lòng giữ vé để xuất trình khi lấy xe.<br>Cảm ơn bạn!
                        </div>
                        <div style="display: flex; gap: 8px;">
                            <button onclick="location.reload()" style="flex: 1; padding: 10px; border: none; border-radius: 8px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer; font-size: 13px;">Đóng</button>
                            <button onclick="window.print()" style="flex: 1.2; padding: 10px; border: none; border-radius: 8px; background: #004dc0; color: white; font-weight: bold; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 6px; font-size: 13px;">
                                <i class="fas fa-print" style="font-size: 11px;"></i> In vé
                            </button>
                        </div>
                    </div>
                </div>`
            });

            $('#txtBienSo').val('').focus();
        },
        error: function (err) {
            Swal.fire('Lỗi', err.responseText, 'error');
        },
        complete: function () {
            isProcessing = false;
            $btn.prop('disabled', false).text('Tạo vé điện tử (Enter)');
        }
    });
}

// 4. CHẶN FORM SUBMIT (Đây là lý do vé bị mất)
$(document).ready(function () {
    $('#formTaoVe').on('submit', function (e) {
        e.preventDefault(); // CHẶN LOAD LẠI TRANG
        handleTaoVe();
        return false;
    });

    $('#btnTaoVe').on('click', function (e) {
        e.preventDefault();
        handleTaoVe();
    });
});

//// 3. Xử lý Tạo vé (AJAX)
//function handleTaoVe() {
//    if (isProcessing) return;

//    var formData = $('#formTaoVe').serialize();
//    isProcessing = true;
//    $('#btnTaoVe').prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax',
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            updateUI(results, xhr);
//            $('#txtBienSo').val('').focus();
//            alert('Tạo vé thành công!');
//        },
//        error: function (err) {
//            alert('Lỗi: ' + err.responseText);
//        },
//        complete: function () {
//            isProcessing = false;
//            $('#btnTaoVe').prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}

 //4. Xử lý Thanh toán (AJAX)
function handleThanhToan(maVe) {
    if (!confirm("Xác nhận thanh toán cho xe này?")) return;

    $.ajax({
        url: '/Manage/ThanhToanAjax',
        type: 'POST',
        data: { id: maVe },
        success: function (results, status, xhr) {
            updateUI(results, xhr);
            alert("Thanh toán thành công!");
            location.reload();
        },
        error: function (err) {
            alert("Lỗi: " + err.responseText);
        }
    });
}
//function handleThanhToan(maVe) {
//    // 1. Hiển thị loading trong khi tính toán tiền từ Server
//    Swal.fire({
//        title: 'Đang tính toán tiền gửi...',
//        allowOutsideClick: false,
//        didOpen: () => { Swal.showLoading(); }
//    });

//    // 2. Gọi API lấy thông tin thanh toán (Sử dụng Action ThanhToanAjax đã viết lại)
//    // Lưu ý: Lúc này server chỉ tính toán và trả về Header, chưa chốt dữ liệu nếu bạn muốn xem trước.
//    // Hoặc bạn có thể dùng một Action "PreviewThanhToan" riêng. 
//    // Ở đây mình sẽ xử lý theo hướng: Click -> Tính tiền -> Hiện vé -> Bấm nút trên vé mới Chốt.

//    $.ajax({
//        url: '/Manage/ThanhToanAjax', // Action trả về PartialView và Headers
//        type: 'POST',
//        data: { id: maVe },
//        success: function (results, status, xhr) {
//            // Lấy dữ liệu từ Headers mà Action C# đã gửi về
//            const data = {
//                maVe: xhr.getResponseHeader("X-Data-MaVe"),
//                bienSo: xhr.getResponseHeader("X-Data-BienSo"),
//                viTri: xhr.getResponseHeader("X-Data-ViTri"),
//                loaiVe: xhr.getResponseHeader("X-Data-LoaiVe"),
//                gioVao: xhr.getResponseHeader("X-Data-GioVao"),
//                gioRa: xhr.getResponseHeader("X-Data-GioRa"),
//                tongThoiGian: xhr.getResponseHeader("X-Data-TongThoiGian"),
//                giaMoiGio: xhr.getResponseHeader("X-Data-GiaMoiGio"),
//                thanhTien: xhr.getResponseHeader("X-Data-ThanhTien")
//            };

//            // 3. Render HTML giao diện vé thanh toán (giống ảnh cuối bạn gửi)
//            const paymentHtml = `
//                <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; text-align: left; box-shadow: 0 10px 25px rgba(0,0,0,0.1);">
//        <div style="background: #0ca678; color: white; padding: 18px; text-align: center; position: relative;">
//            <span onclick="Swal.close()" style="position: absolute; top: 10px; right: 15px; cursor: pointer; opacity: 0.8; font-size: 18px;">✕</span>
//            <div style="font-size: 11px; text-transform: uppercase; letter-spacing: 2px; opacity: 0.9; margin-bottom: 5px;">Hóa đơn thanh toán</div>
//            <div style="font-size: 24px; font-weight: 800; letter-spacing: 1px;">${data.maVe}</div>
//        </div>

//        <div style="padding: 20px;">
//            <div style="display: flex; justify-content: space-between; gap: 10px; margin-bottom: 15px;">
//                <div style="background: #f8f9fa; padding: 10px 15px; border-radius: 10px; flex: 1; border: 1px solid #f1f3f5;">
//                    <small style="display:block; color: #adb5bd; font-size: 10px; font-weight: 600; text-transform: uppercase;">🚘 Biển số</small>
//                    <strong style="font-size: 15px; color: #333;">${data.bienSo}</strong>
//                </div>
//                <div style="background: #f8f9fa; padding: 10px 15px; border-radius: 10px; flex: 1; border: 1px solid #f1f3f5;">
//                    <small style="display:block; color: #adb5bd; font-size: 10px; font-weight: 600; text-transform: uppercase;">📍 Vị trí đỗ</small>
//                    <strong style="font-size: 15px; color: #333;">${data.viTri}</strong>
//                </div>
//                <div style="background: #fff9db; padding: 10px; border-radius: 10px; border: 1px solid #fff3bf;">
//                    <small style="color: #f08c00; font-size: 10px; display: block; margin-bottom: 2px;">🎫 Loại vé</small>
//                    <strong style="font-size: 13px; color: #e67e22; font-weight: bold;">${data.loaiVe}</strong>
//                </div>
//            </div>

//            <div style="border-top: 1px dashed #dee2e6; padding-top: 15px; font-size: 13px; color: #495057;">
//                <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
//                    <span style="color: #868e96;"><i class="far fa-clock"></i> Giờ vào:</span>
//                    <span style="font-weight: 500;">${data.gioVao}</span>
//                </div>
//                <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
//                    <span style="color: #868e96;"><i class="fas fa-sign-out-alt"></i> Giờ ra:</span>
//                    <strong style="color: #212529;">${data.gioRa}</strong>
//                </div>
//                <div style="display: flex; justify-content: space-between; margin-bottom: 8px; padding: 8px 10px; background: #e7f5ff; border-radius: 6px; color: #004dc0;">
//                    <span><i class="fas fa-hourglass-half"></i> Tổng thời gian:</span>
//                    <strong style="font-size: 14px;">${data.tongThoiGian}</strong>
//                </div>
//            </div>

//            <div style="margin-top: 15px; padding-top: 15px; border-top: 2px solid #f8f9fa;">
//                <div style="display: flex; justify-content: space-between; margin-bottom: 10px; font-size: 13px;">
//                    <span style="color: #868e96;">Đơn giá gửi xe:</span>
//                    <span style="font-weight: 500;">${data.giaMoiGio}</span>
//                </div>
//                <div style="display: flex; justify-content: space-between; align-items: center;">
//                    <span style="font-weight: 800; font-size: 18px; color: #212529;">TỔNG TIỀN:</span>
//                    <span style="font-size: 28px; font-weight: 900; color: #e03131;">${data.thanhTien}</span>
//                </div>
//            </div>
//        </div>

//        <div style="background: #f8f9fa; padding: 15px 20px; display: flex; gap: 10px; border-top: 1px solid #eee;">
//            <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 8px; background: #dee2e6; color: #495057; font-weight: bold; cursor: pointer; transition: 0.3s;">
//                Đóng
//            </button>
//            <button onclick="window.print()" style="flex: 1.5; padding: 12px; border: none; border-radius: 8px; background: #004dc0; color: white; font-weight: bold; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 8px; box-shadow: 0 4px 12px rgba(0,77,192,0.2);">
//                <i class="fas fa-print" style="font-size: 14px;"></i> IN HÓA ĐƠN
//            </button>
//        </div>
//    </div>`;

//            // 4. Hiển thị Popup
//            Swal.fire({
//                html: paymentHtml,
//                showConfirmButton: false,
//                width: '400px',
//                padding: '0',
//                background: '#fff',
//                allowOutsideClick: false
//            }).then(() => {
//                // Sau khi đóng popup thì mới cập nhật danh sách hoặc reload
//                // Cập nhật danh sách từ PartialView nhận được
//                updateUI(results, xhr);
//            });
//        },
//        error: function (err) {
//            Swal.fire("Lỗi", err.responseText, "error");
//        }
//    });
//}
//function handleThanhToan(maVe) {
//    // 1. Hiển thị loading ngay lập tức
//    Swal.fire({
//        title: 'Đang tính toán tiền gửi...',
//        allowOutsideClick: false,
//        didOpen: () => { Swal.showLoading(); }
//    });

//    // 2. Gọi AJAX (Đảm bảo URL và dữ liệu đồng nhất với Backend)
//    $.ajax({
//        url: '/Manage/ThanhToanAjax',
//        type: 'POST',
//        data: { id: maVe }, // Truyền tham số 'id' khớp với 'int id' trong C#
//        success: function (results, status, xhr) {
//            // Lấy dữ liệu từ Headers an toàn (Dùng dấu phẩy đầy đủ để tránh SyntaxError)
//            const data = {
//                maVe: xhr.getResponseHeader("X-Data-MaVe"),
//                bienSo: xhr.getResponseHeader("X-Data-BienSo"),
//                viTri: xhr.getResponseHeader("X-Data-ViTri"),
//                loaiVe: xhr.getResponseHeader("X-Data-LoaiVe"),
//                gioVao: xhr.getResponseHeader("X-Data-GioVao"),
//                gioRa: xhr.getResponseHeader("X-Data-GioRa"),
//                tongThoiGian: xhr.getResponseHeader("X-Data-TongThoiGian"),
//                giaMoiGio: xhr.getResponseHeader("X-Data-GiaMoiGio"),
//                thanhTien: xhr.getResponseHeader("X-Data-ThanhTien")
//            };

//            // 3. Xây dựng giao diện Hóa đơn
//            const paymentHtml = `
//                <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; text-align: left; box-shadow: 0 10px 25px rgba(0,0,0,0.1);">
//                    <div style="background: #0ca678; color: white; padding: 18px; text-align: center; position: relative;">
//                        <span onclick="Swal.close()" style="position: absolute; top: 10px; right: 15px; cursor: pointer; opacity: 0.8; font-size: 18px;">✕</span>
//                        <div style="font-size: 11px; text-transform: uppercase; letter-spacing: 2px; opacity: 0.9; margin-bottom: 5px;">Hóa đơn thanh toán</div>
//                        <div style="font-size: 24px; font-weight: 800; letter-spacing: 1px;">${data.maVe || '#N/A'}</div>
//                    </div>

//                    <div style="padding: 20px;">
//                        <div style="display: flex; justify-content: space-between; gap: 10px; margin-bottom: 15px;">
//                            <div style="background: #f8f9fa; padding: 10px 15px; border-radius: 10px; flex: 1; border: 1px solid #f1f3f5;">
//                                <small style="display:block; color: #adb5bd; font-size: 10px; font-weight: 600; text-transform: uppercase;">🚘 Biển số</small>
//                                <strong style="font-size: 15px; color: #333;">${data.bienSo || '...'}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 10px 15px; border-radius: 10px; flex: 1; border: 1px solid #f1f3f5;">
//                                <small style="display:block; color: #adb5bd; font-size: 10px; font-weight: 600; text-transform: uppercase;">📍 Vị trí đỗ</small>
//                                <strong style="font-size: 15px; color: #333;">${data.viTri || '...'}</strong>
//                            </div>
//                        </div>

//                        <div style="border-top: 1px dashed #dee2e6; padding-top: 15px; font-size: 13px; color: #495057;">
//                            <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
//                                <span style="color: #868e96;"><i class="far fa-clock"></i> Giờ vào:</span>
//                                <span style="font-weight: 500;">${data.gioVao || '...'}</span>
//                            </div>
//                            <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
//                                <span style="color: #868e96;"><i class="fas fa-sign-out-alt"></i> Giờ ra:</span>
//                                <strong style="color: #212529;">${data.gioRa || '...'}</strong>
//                            </div>
//                            <div style="display: flex; justify-content: space-between; margin-bottom: 8px; padding: 8px 10px; background: #e7f5ff; border-radius: 6px; color: #004dc0;">
//                                <span><i class="fas fa-hourglass-half"></i> Tổng thời gian:</span>
//                                <strong style="font-size: 14px;">${data.tongThoiGian || '00:00:00'}</strong>
//                            </div>
//                        </div>

//                        <div style="margin-top: 15px; padding-top: 15px; border-top: 2px solid #f8f9fa;">
//                            <div style="display: flex; justify-content: space-between; align-items: center;">
//                                <span style="font-weight: 800; font-size: 18px; color: #212529;">TỔNG TIỀN:</span>
//                                <span style="font-size: 28px; font-weight: 900; color: #e03131;">${data.thanhTien || '0đ'}</span>
//                            </div>
//                        </div>
//                    </div>

//                    <div style="background: #f8f9fa; padding: 15px 20px; display: flex; gap: 10px; border-top: 1px solid #eee;">
//                        <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 8px; background: #dee2e6; color: #495057; font-weight: bold; cursor: pointer;">Đóng</button>
//                        <button onclick="window.print()" style="flex: 1.5; padding: 12px; border: none; border-radius: 8px; background: #004dc0; color: white; font-weight: bold; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 8px;">
//                            <i class="fas fa-print"></i> IN HÓA ĐƠN
//                        </button>
//                    </div>
//                </div>`;

//            // 4. Hiển thị Popup và cập nhật UI danh sách sau khi hoàn tất
//            Swal.fire({
//                html: paymentHtml,
//                showConfirmButton: false,
//                width: '400px',
//                padding: '0',
//                background: '#fff',
//                allowOutsideClick: false
//            }).then(() => {
//                // Cập nhật lại danh sách xe và số lượng badge
//                updateUI(results, xhr);
//            });
//        },
//        error: function (err) {
//            Swal.fire("Lỗi", err.responseText || "Không thể kết nối máy chủ", "error");
//        }
//    });
//}
function updateUI(results, xhr) {
    // Cập nhật vùng chứa danh sách xe
    $("#danh-sach-xe-container").html(results);

    // Cập nhật con số thống kê trên Dashboard (nếu có)
    const count = xhr.getResponseHeader("X-Sending-Count");
    if (count) {
        $("#count-dang-gui").text(count);
    }
}

// --- Gán sự kiện nhấn phím Enter và Click nút ---
$(document).ready(function() {
    $('#txtBienSo').on('keypress', function (e) {
        if (e.which == 13) {
            e.preventDefault();
            handleTaoVe();
        }
    });

    $(document).on('click', '#btnTaoVe', function (e) {
        e.preventDefault();
        handleTaoVe();
    });
});
$(document).ready(function () {
    // Sự kiện khi gõ vào ô tìm kiếm
    $(document).on('keyup', '#txtSearch', function () {
        var value = $(this).val().toLowerCase().trim(); // Nội dung tìm kiếm
        var activeTab = $('.tab-btn.active').attr('id'); // Tab đang chọn (Tất cả, Đang gửi...)

        $(".vehicle-card").each(function () {
            // Lấy toàn bộ text trong card để tìm cho nhanh
            var cardText = $(this).text().toLowerCase();
            var status = $(this).attr('data-status'); // 'sending' hoặc 'exited'

            // Điều kiện 1: Khớp nội dung tìm kiếm
            var isMatched = cardText.indexOf(value) > -1;

            // Điều kiện 2: Khớp với Tab đang chọn
            var isTabMatched = true;
            if (activeTab === "tab-sending") {
                isTabMatched = (status === "sending");
            } else if (activeTab === "tab-exit") {
                isTabMatched = (status === "exited");
            }

            // Hiển thị nếu thỏa mãn cả 2 điều kiện
            if (isMatched && isTabMatched) {
                $(this).show();
            } else {
                $(this).hide();
            }
        });
    });

    // Cập nhật lại sự kiện click Tab để reset tìm kiếm khi chuyển Tab
    $(document).on('click', '.tab-btn', function () {
        $('#txtSearch').val(''); // Xóa nội dung tìm kiếm khi chuyển Tab
        // Logic chuyển Tab cũ của bạn giữ nguyên...
    });
});
//function handleTaoVe() {
//    if (isProcessing) return;

//    var formData = $('#formTaoVe').serialize();
//    isProcessing = true;
//    $('#btnTaoVe').prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax', // Đảm bảo đường dẫn này đúng với Controller của bạn
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            //// 1. Cập nhật danh sách xe như cũ
//            //updateUI(results, xhr);
//            //$('#txtBienSo').val('').focus();

//            //// 2. LẤY DỮ LIỆU TỪ CARD XE MỚI NHẤT ĐỂ HIỆN VÉ
//            //// Card mới nhất thường nằm đầu danh sách
//            //var firstCard = $('.vehicle-card').first();

//            //var ticketData = {
//            //    maVe: firstCard.find('.ticket-code').text() || "VE-" + new Date().getTime(),
//            //    bienSo: firstCard.find('.license-plate').text() || $('#txtBienSo').val(),
//            //    viTri: firstCard.find('.position-info').text() || "Chưa rõ",
//            //    // Lấy loại vé: Nếu checkbox Vé Thắng được tích thì hiện Vé Tháng, ngược lại Vé Lượt
//            //    loaiVe: $('#LaVeThang').is(':checked') ? "Vé Tháng" : "Vé Lượt",
//            //    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//            //};
//            // 1. Cập nhật UI trước
//            updateUI(results, xhr);

//            // 2. Lấy thông tin biển số từ input (để dự phòng nếu Card chưa load kịp)
//            var bienSoInput = $('#txtBienSo').val() || $('#BienSo').val();

//            // Đợi một chút xíu (khoảng 50ms) để DOM kịp cập nhật card mới
//            setTimeout(function () {
//                var firstCard = $('.vehicle-card').first();

//                var ticketData = {
//                    // Ưu tiên lấy mã vé từ Card vừa hiện, nếu không có thì lấy mã tạm
//                    maVe: firstCard.find('.ticket-code').text() || firstCard.find('strong').first().text() || "VE-" + new Date().getTime(),
//                    bienSo: firstCard.find('.license-plate').text() || bienSoInput,
//                    viTri: firstCard.find('.position-info').text() || "Chưa rõ",
//                    // Kiểm tra đúng ID của checkbox vé tháng
//                    loaiVe: ($('#LaVeThang').is(':checked') || $('#VeThang').is(':checked')) ? "Vé Tháng" : "Vé Lượt",
//                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//                };

//            // 3. HIỂN THỊ VÉ ĐIỆN TỬ
//            Swal.fire({
//                showConfirmButton: false,
//                width: '400px',
//                background: 'transparent',
//                html: `
//                <div style="font-family: Arial; text-align: left; background: #fff; border-radius: 20px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.2);">
//                    <div style="background: #0056b3; color: white; padding: 25px 10px; text-align: center;">
//                        <span style="font-size: 13px; text-transform: uppercase; opacity: 0.9;">Hệ Thống Quản Lý Gửi Xe</span>
//                        <h2 style="margin: 10px 0 0 0; font-size: 26px;">${ticketData.maVe}</h2>
//                    </div>

//                    <div style="padding: 20px; background: #fff;">
//                        <div style="text-align: center; margin-bottom: 20px;">
//                            <span style="background: #e6fffa; color: #38b2ac; padding: 6px 18px; border-radius: 20px; font-size: 14px; border: 1px solid #b2f5ea; font-weight: bold;">
//                                ✓ ĐÃ TẠO VÉ THÀNH CÔNG
//                            </span>
//                        </div>

//                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 12px;">
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;"># Mã vé</small>
//                                <strong style="font-size: 14px;">${ticketData.maVe}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">🚖 Biển số</small>
//                                <strong style="font-size: 14px;">${ticketData.bienSo}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">📍 Vị trí</small>
//                                <strong style="font-size: 14px;">${ticketData.viTri}</strong>
//                            </div>
//                            <div style="background: #fff3cd; padding: 12px; border-radius: 12px; border: 1px solid #ffeeba;">
//                                <small style="color: #856404; display: block; margin-bottom: 4px;">🎫 Loại vé</small>
//                                <strong style="font-size: 14px; color: #856404;">${ticketData.loaiVe}</strong>
//                            </div>
//                        </div>

//                        <div style="margin-top: 20px; border-top: 1px dashed #ced4da; padding-top: 15px; display: flex; justify-content: space-between; align-items: center;">
//                            <span style="color: #6c757d; font-size: 13px;">🕒 Thời gian vào:</span>
//                            <strong style="font-size: 13px;">${ticketData.gioVao}</strong>
//                        </div>
//                    </div>

//                    <div style="background: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;">
//                        <div style="display: flex; gap: 10px;">
//                            <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer;">Đóng</button>
//                            <button onclick="window.print()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #0056b3; color: white; font-weight: bold; cursor: pointer;">In vé</button>
//                        </div>
//                    </div>
//                </div>`
//            });
//        },
//        error: function (err) {
//            alert('Lỗi: ' + err.responseText);
//        },
//        complete: function () {
//            isProcessing = false;
//            $('#btnTaoVe').prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}
//function handleTaoVe() {
//    if (isProcessing) return;

//    var formData = $('#formTaoVe').serialize();
//    isProcessing = true;
//    $('#btnTaoVe').prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax',
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            // 1. CẬP NHẬT DANH SÁCH XE & DASHBOARD (Yêu cầu 2 & 3)
//            // 'results' lúc này chứa HTML từ return PartialView("_DanhSachXePartial")
//            updateUI(results, xhr);

//            // 2. LẤY DỮ LIỆU VÉ TỪ HEADER (Yêu cầu 1)
//            // Chúng ta lấy JSON từ Header "X-Ticket-Data" để tránh lỗi Object Cycle
//            var ticketHeader = xhr.getResponseHeader("X-Ticket-Data");
//            var ticketData;

//            if (ticketHeader) {
//                ticketData = JSON.parse(ticketHeader);
//            } else {
//                // Dự phòng nếu không lấy được Header (Quét từ Card đầu tiên như bạn đã viết)
//                var firstCard = $('.vehicle-card').first();
//                ticketData = {
//                    maVe: firstCard.find('.ticket-code').text() || firstCard.find('strong').first().text() || "VE-" + new Date().getTime(),
//                    bienSo: firstCard.find('.license-plate').text() || $('#txtBienSo').val(),
//                    viTri: firstCard.find('.position-info').text() || "Chưa rõ",
//                    loaiVe: ($('#LaVeThang').is(':checked') || $('#VeThang').is(':checked')) ? "Vé Tháng" : "Vé Lượt",
//                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//                };
//            }

//            // 3. HIỂN THỊ VÉ ĐIỆN TỬ (Yêu cầu 1)
//            Swal.fire({
//                showConfirmButton: false,
//                width: '400px',
//                background: 'transparent',
//                html: `
//                <div style="font-family: Arial; text-align: left; background: #fff; border-radius: 20px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.2);">
//                    <div style="background: #0056b3; color: white; padding: 25px 10px; text-align: center;">
//                        <span style="font-size: 13px; text-transform: uppercase; opacity: 0.9;">Hệ Thống Quản Lý Gửi Xe</span>
//                        <h2 style="margin: 10px 0 0 0; font-size: 26px;">${ticketData.maVe}</h2>
//                    </div>

//                    <div style="padding: 20px; background: #fff;">
//                        <div style="text-align: center; margin-bottom: 20px;">
//                            <span style="background: #e6fffa; color: #38b2ac; padding: 6px 18px; border-radius: 20px; font-size: 14px; border: 1px solid #b2f5ea; font-weight: bold;">
//                                ✓ ĐÃ TẠO VÉ THÀNH CÔNG
//                            </span>
//                        </div>

//                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 12px;">
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;"># Mã vé</small>
//                                <strong style="font-size: 14px;">${ticketData.maVe}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">🚖 Biển số</small>
//                                <strong style="font-size: 14px;">${ticketData.bienSo}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">📍 Vị trí</small>
//                                <strong style="font-size: 14px;">${ticketData.viTri}</strong>
//                            </div>
//                            <div style="background: #fff3cd; padding: 12px; border-radius: 12px; border: 1px solid #ffeeba;">
//                                <small style="color: #856404; display: block; margin-bottom: 4px;">🎫 Loại vé</small>
//                                <strong style="font-size: 14px; color: #856404;">${ticketData.loaiVe}</strong>
//                            </div>
//                        </div>

//                        <div style="margin-top: 20px; border-top: 1px dashed #ced4da; padding-top: 15px; display: flex; justify-content: space-between; align-items: center;">
//                            <span style="color: #6c757d; font-size: 13px;">🕒 Thời gian vào:</span>
//                            <strong style="font-size: 13px;">${ticketData.gioVao}</strong>
//                        </div>
//                    </div>

//                    <div style="background: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;">
//                        <div style="display: flex; gap: 10px;">
//                            <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer;">Đóng</button>
//                            <button onclick="window.print()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #0056b3; color: white; font-weight: bold; cursor: pointer;">In vé</button>
//                        </div>
//                    </div>
//                </div>`
//            });

//            // Xóa nội dung input và focus lại để nhập xe tiếp theo
//            $('#txtBienSo').val('').focus();
//        },
//        error: function (err) {
//            alert('Lỗi: ' + err.responseText);
//        },
//        complete: function () {
//            isProcessing = false;
//            $('#btnTaoVe').prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}
//let isProcessing = false;
//function handleTaoVe() {
//    if (isProcessing) return;

//    var formData = $('#formTaoVe').serialize();
//    isProcessing = true;
//    $('#btnTaoVe').prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax',
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            // 1. CẬP NHẬT DANH SÁCH XE & DASHBOARD (Yêu cầu 2 & 3)
//            // 'results' chứa HTML từ return PartialView
//            updateUI(results, xhr);

//            // 2. LẤY DỮ LIỆU VÉ TỪ HEADER (Yêu cầu 1)
//            // Lưu ý quan trọng: Tên header phải khớp tuyệt đối với Server (X-Ticket-Data)
//            var ticketHeader = xhr.getResponseHeader("X-Ticket-Data");
//            var ticketData = null;

//            try {
//                if (ticketHeader) {
//                    ticketData = JSON.parse(ticketHeader);
//                }
//            } catch (e) {
//                console.error("Lỗi parse JSON vé:", e);
//            }

//            // Nếu không lấy được từ Header, ta dùng phương án dự phòng (Fallback)
//            if (!ticketData) {
//                var firstCard = $('.vehicle-card').first();
//                ticketData = {
//                    maVe: firstCard.find('.ticket-code').text().trim() || "VE-" + new Date().getTime(),
//                    bienSo: firstCard.find('.license-plate').text().trim() || $('#txtBienSo').val() || "---",
//                    viTri: firstCard.find('.position-info').text().trim() || "Chưa rõ",
//                    loaiVe: ($('#LaVeThang').is(':checked') || $('#VeThang').is(':checked')) ? "Vé Tháng" : "Vé Lượt",
//                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//                };
//            }

//            // 3. HIỂN THỊ VÉ ĐIỆN TỬ (Yêu cầu 1)
//            Swal.fire({
//                showConfirmButton: false,
//                width: '400px',
//                background: 'transparent',
//                html: `
//                <div style="font-family: Arial; text-align: left; background: #fff; border-radius: 20px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.2);">
//                    <div style="background: #0056b3; color: white; padding: 25px 10px; text-align: center;">
//                        <span style="font-size: 13px; text-transform: uppercase; opacity: 0.9;">Hệ Thống Quản Lý Gửi Xe</span>
//                        <h2 style="margin: 10px 0 0 0; font-size: 26px;">${ticketData.maVe}</h2>
//                    </div>

//                    <div style="padding: 20px; background: #fff;">
//                        <div style="text-align: center; margin-bottom: 20px;">
//                            <span style="background: #e6fffa; color: #38b2ac; padding: 6px 18px; border-radius: 20px; font-size: 14px; border: 1px solid #b2f5ea; font-weight: bold;">
//                                ✓ ĐÃ TẠO VÉ THÀNH CÔNG
//                            </span>
//                        </div>

//                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 12px;">
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;"># Mã vé</small>
//                                <strong style="font-size: 14px;">${ticketData.maVe}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">🚖 Biển số</small>
//                                <strong style="font-size: 14px;">${ticketData.bienSo}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">📍 Vị trí</small>
//                                <strong style="font-size: 14px;">${ticketData.viTri}</strong>
//                            </div>
//                            <div style="background: #fff3cd; padding: 12px; border-radius: 12px; border: 1px solid #ffeeba;">
//                                <small style="color: #856404; display: block; margin-bottom: 4px;">🎫 Loại vé</small>
//                                <strong style="font-size: 14px; color: #856404;">${ticketData.loaiVe}</strong>
//                            </div>
//                        </div>

//                        <div style="margin-top: 20px; border-top: 1px dashed #ced4da; padding-top: 15px; display: flex; justify-content: space-between; align-items: center;">
//                            <span style="color: #6c757d; font-size: 13px;">🕒 Thời gian vào:</span>
//                            <strong style="font-size: 13px;">${ticketData.gioVao}</strong>
//                        </div>
//                    </div>

//                    <div style="background: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;">
//                        <div style="display: flex; gap: 10px;">
//                            <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer;">Đóng</button>
//                            <button onclick="window.print()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #0056b3; color: white; font-weight: bold; cursor: pointer;">In vé</button>
//                        </div>
//                    </div>
//                </div>`
//            });

//            // Xóa nội dung input và focus lại
//            $('#txtBienSo').val('').focus();
//        },
//        error: function (err) {
//            alert('Lỗi hệ thống: ' + err.responseText);
//        },
//        complete: function () {
//            isProcessing = false;
//            $('#btnTaoVe').prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}
//let isProcessing = false;
//function updateUI(results) {
//    // Thay '#danhSachXeContainer' bằng ID thật của vùng chứa danh sách xe trong Infor.cshtml
//    const container = $('vung-danh-sach');
//    if (container.length > 0) {
//        container.html(results);
//    } else {
//        // Nếu không tìm thấy vùng chứa, tải lại trang để cập nhật dữ liệu
//        location.reload();
//    }
//}
//function handleTaoVe() {
//    if (isProcessing) return;

//    var formData = $('#formTaoVe').serialize();
//    isProcessing = true;
//    $('#btnTaoVe').prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax',
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            // 1. CẬP NHẬT DANH SÁCH XE & DASHBOARD
//            updateUI(results, xhr);

//            // 2. LẤY DỮ LIỆU VÉ TỪ HEADER (Giải pháp dứt điểm lỗi Object Cycle)
//            var ticketHeader = xhr.getResponseHeader("X-Ticket-Data");
//            var ticketData = null;

//            try {
//                if (ticketHeader) {
//                    // Giải mã chuỗi JSON từ Server gửi về trong Header
//                    ticketData = JSON.parse(decodeURIComponent(ticketHeader));
//                }
//            } catch (e) {
//                console.error("Lỗi parse JSON vé:", e);
//            }

//            // Nếu không lấy được từ Header, dùng phương án dự phòng (Fallback)
//            if (!ticketData) {
//                var firstCard = $('.vehicle-card').first();
//                ticketData = {
//                    maVe: firstCard.find('.ticket-code').text().trim() || "VE-" + new Date().getTime(),
//                    bienSo: firstCard.find('.license-plate').text().trim() || $('#txtBienSo').val() || "N/A",
//                    viTri: firstCard.find('.position-info').text().trim() || "Chưa rõ",
//                    loaiVe: ($('#LaVeThang').is(':checked') || $('#VeThang').is(':checked')) ? "Vé Tháng" : "Vé Lượt",
//                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//                };
//            }

//            // 3. HIỂN THỊ VÉ ĐIỆN TỬ BẰNG SWEETALERT2
//            Swal.fire({
//                showConfirmButton: false,
//                width: '400px',
//                background: 'transparent',
//                html: `
//                <div style="font-family: Arial; text-align: left; background: #fff; border-radius: 20px; overflow: hidden; box-shadow: 0 10px 25px rgba(0,0,0,0.2);">
//                    <div style="background: #0056b3; color: white; padding: 25px 10px; text-align: center;">
//                        <span style="font-size: 13px; text-transform: uppercase; opacity: 0.9;">Hệ Thống Quản Lý Gửi Xe</span>
//                        <h2 style="margin: 10px 0 0 0; font-size: 26px;">${ticketData.maVe}</h2>
//                    </div>

//                    <div style="padding: 20px; background: #fff;">
//                        <div style="text-align: center; margin-bottom: 20px;">
//                            <span style="background: #e6fffa; color: #38b2ac; padding: 6px 18px; border-radius: 20px; font-size: 14px; border: 1px solid #b2f5ea; font-weight: bold;">
//                                ✓ ĐÃ TẠO VÉ THÀNH CÔNG
//                            </span>
//                        </div>

//                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 12px;">
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;"># Mã vé</small>
//                                <strong style="font-size: 14px;">${ticketData.maVe}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">🚖 Biển số</small>
//                                <strong style="font-size: 14px;">${ticketData.bienSo}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 12px; border-radius: 12px;">
//                                <small style="color: #6c757d; display: block; margin-bottom: 4px;">📍 Vị trí</small>
//                                <strong style="font-size: 14px;">${ticketData.viTri}</strong>
//                            </div>
//                            <div style="background: #fff3cd; padding: 12px; border-radius: 12px; border: 1px solid #ffeeba;">
//                                <small style="color: #856404; display: block; margin-bottom: 4px;">🎫 Loại vé</small>
//                                <strong style="font-size: 14px; color: #856404;">${ticketData.loaiVe}</strong>
//                            </div>
//                        </div>

//                        <div style="margin-top: 20px; border-top: 1px dashed #ced4da; padding-top: 15px; display: flex; justify-content: space-between; align-items: center;">
//                            <span style="color: #6c757d; font-size: 13px;">🕒 Thời gian vào:</span>
//                            <strong style="font-size: 13px;">${ticketData.gioVao}</strong>
//                        </div>
//                    </div>

//                    <div style="background: #f8f9fa; padding: 20px; text-align: center; border-top: 1px solid #eee;">
//                        <div style="display: flex; gap: 10px;">
//                            <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer;">Đóng</button>
//                            <button onclick="window.print()" style="flex: 1; padding: 12px; border: none; border-radius: 10px; background: #0056b3; color: white; font-weight: bold; cursor: pointer;">In vé</button>
//                        </div>
//                    </div>
//                </div>`
//            });

//            // Xóa nội dung input và focus lại
//            $('#txtBienSo').val('').focus();
//        },
//        error: function (err) {
//            // Hiển thị lỗi đỏ nếu server trả về lỗi
//            Swal.fire('Lỗi hệ thống', err.responseText, 'error');
//        },
//        complete: function () {
//            isProcessing = false;
//            $('#btnTaoVe').prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}
//// 1. Khai báo biến trạng thái toàn cục
//let isProcessing = false;
////$(document).ready(function () {
////    // 1. Xử lý sự kiện click vào các nút Tab lọc
////    // Sử dụng $(document).on để sự kiện không bị mất khi vùng danh sách load lại
////    $(document).on('click', '.tab-btn', function (e) {
////        e.preventDefault();

////        // Đổi trạng thái Active cho nút
////        $('.tab-btn').removeClass('active');
////        $(this).addClass('active');

////        // Lấy ID và thực hiện lọc
////        var filterId = $(this).attr('id');
////        applyFilter(filterId);
////    });
////});

////// --- Gán sự kiện nhấn phím Enter và Click nút ---
////$(document).ready(function () {
////    $('#txtBienSo').on('keypress', function (e) {
////        if (e.which == 13) {
////            e.preventDefault();
////            handleTaoVe();
////        }
////    });

////    $(document).on('click', '#btnTaoVe', function (e) {
////        e.preventDefault();
////        handleTaoVe();
////    });
////});

////// HÀM LỌC: Đảm bảo khớp ID với các nút trên giao diện của bạn
////function applyFilter(filterId) {
////    // Lưu ý: Kiểm tra kỹ ID nút ở HTML (ví dụ: tab-all hay tab-total)
////    if (filterId === "tab-all") {
////        $('.vehicle-card').fadeIn(200);
////    }
////    else if (filterId === "tab-sending") {
////        $('.vehicle-card').hide();
////        $('.vehicle-card[data-status="sending"]').fadeIn(200);
////    }
////    else if (filterId === "tab-exit") {
////        $('.vehicle-card').hide();
////        $('.vehicle-card[data-status="exited"]').fadeIn(200);
////    }
////}
//$(document).ready(function () {
//    // 1. Bắt sự kiện nhấn phím Enter trên ô tìm kiếm
//    $(document).on('keypress', '#txtSearch', function (e) {
//        if (e.which == 13) { // 13 là mã phím Enter
//            e.preventDefault(); // Chặn hành động mặc định của trình duyệt

//            const keyword = $(this).val().trim();

//            // Nếu bạn muốn lọc tại chỗ (Client-side):
//            applyCombinedFilter();

//            // HOẶC nếu bạn muốn gọi về Server (C# Search Action) như ảnh trước:
//            // thucHienTimKiemServer(keyword);
//        }
//    });

//    // 2. Hàm lọc kết hợp (Đảm bảo bạn đã có hàm này từ các bước trước)
//    function applyCombinedFilter() {
//        const keyword = $('#txtSearch').val().toLowerCase().trim();
//        const activeTab = $('.tab-btn.active').attr('id');

//        $(".vehicle-card").each(function () {
//            const cardText = $(this).text().toLowerCase();
//            const status = $(this).attr('data-status');

//            const isMatched = keyword === "" || cardText.indexOf(keyword) > -1;
//            let isTabMatched = true;
//            if (activeTab === "tab-sending") isTabMatched = (status === "sending");
//            else if (activeTab === "tab-exit") isTabMatched = (status === "exited");

//            if (isMatched && isTabMatched) {
//                $(this).attr('style', 'display: block !important');
//            } else {
//                $(this).attr('style', 'display: none !important');
//            }
//        });
//    }
//});

//    // Sự kiện khi gõ vào ô tìm kiếm (Dùng delegate để không bị mất sự kiện)
//    $(document).on('input', '#txtSearch', function () {
//        applyCombinedFilter();
//    });

//    // Sự kiện khi nhấn vào Tab
//    $(document).on('click', '.tab-btn', function (e) {
//        e.preventDefault();
//        $('.tab-btn').removeClass('active');
//        $(this).addClass('active');
//        applyCombinedFilter();
//    });
//});
//// 2. Hàm cập nhật danh sách xe (để không bị lỗi 'updateUI is not defined')
//function updateUI(results) {
//    const container = $('vung-danh-sach'); // Đảm bảo trong Infor.cshtml có id này
//    if (container.length > 0) {
//        container.html(results);
//    }
//}

//// 3. Hàm xử lý chính
//function handleTaoVe() {
//    if (isProcessing) return;

//    const $btn = $('#btnTaoVe');
//    const formData = $('#formTaoVe').serialize();

//    isProcessing = true;
//    $btn.prop('disabled', true).text('Đang xử lý...');

//    $.ajax({
//        url: '/Manage/TaoVeAjax',
//        type: 'POST',
//        data: formData,
//        success: function (results, status, xhr) {
//            // Cập nhật lại danh sách xe bên phải
//            updateUI(results);

//            // Lấy dữ liệu vé từ Header (Để tránh lỗi Object Cycle)
//            const ticketHeader = xhr.getResponseHeader("X-Ticket-Data");
//            let ticketData = null;

//            try {
//                if (ticketHeader) {
//                    ticketData = JSON.parse(decodeURIComponent(ticketHeader));
//                }
//            } catch (e) {
//                console.error("Lỗi parse JSON vé:", e);
//            }

//            // Nếu không có header, lấy dữ liệu từ card đầu tiên vừa tạo
//            if (!ticketData) {
//                const firstCard = $('.vehicle-card').first();
//                ticketData = {
//                    maVe: firstCard.find('.ticket-code').text().trim() || "VE-" + new Date().getTime(),
//                    bienSo: $('#txtBienSo').val() || "N/A",
//                    viTri: firstCard.find('.position-info').text().trim() || "Chưa rõ",
//                    loaiVe: $('#LaVeThang').is(':checked') ? "Vé Tháng" : "Vé Lượt",
//                    gioVao: new Date().toLocaleTimeString() + " " + new Date().toLocaleDateString()
//                };
//            }

//            // HIỂN THỊ VÉ (SweetAlert2) - Sẽ không bị mất vì ta đã chặn reload trang
//            Swal.fire({
//                showConfirmButton: false,
//                width: '400px',
//                background: 'transparent',
//                html: `
//                <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; box-shadow: 0 10px 30px rgba(0,0,0,0.3);">

//                    <div style="background: #004dc0; color: white; padding: 15px 20px; text-align: center; position: relative;">
//                        <span onclick="Swal.close()" style="position: absolute; top: 10px; right: 15px; cursor: pointer; opacity: 0.8; font-size: 16px;">✕</span>
//                        <div style="font-size: 14px; font-weight: bold; margin-bottom: 15px; text-transform: uppercase; letter-spacing: 1px;">BÃI GỬI XE</div>
//                        <div style="font-size: 10px; opacity: 0.8; text-transform: uppercase; margin-bottom: 2px;">VÉ ĐIỆN TỬ</div>
//                        <div style="font-size: 26px; font-weight: 800; letter-spacing: 1.5px;">${ticketData.maVe}</div>
//                    </div>

//                    <div style="padding: 15px 25px 5px 25px; text-align: center;">
//                        <div style="display: inline-flex; align-items: center; background: #e6fffa; color: #0ca678; padding: 5px 18px; border-radius: 20px; font-size: 12px; font-weight: bold; border: 1px solid #b2f5ea; margin-bottom: 10px;">
//                            <span style="margin-right: 6px;">✔</span> Đang gửi xe
//                        </div>
//                    </div>

//                    <div style="position: relative; height: 12px; background: #fff; margin: 5px 0;">
//                        <div style="position: absolute; width: 100%; height: 1px; top: 6px; border-top: 2px dashed #e9ecef;"></div>
//                    </div>

//                    <div style="padding: 10px 25px 20px 25px; text-align: left;">
//                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 15px;">

//                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
//                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;"># Mã vé</small>
//                                <strong style="font-size: 12px; color: #333; word-break: break-all;">${ticketData.maVe}</strong>
//                            </div>
//                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
//                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">🚘 Biển số</small>
//                                <strong style="font-size: 13px; color: #333;">${ticketData.bienSo}</strong>
//                            </div>

//                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
//                                <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">📍 Vị trí</small>
//                                <strong style="font-size: 13px; color: #495057; font-weight: 800;">${ticketData.viTri}</strong>
//                            </div>
//                            <div style="background: #fff9db; padding: 10px; border-radius: 10px; border: 1px solid #fff3bf;">
//                                <small style="color: #f08c00; font-size: 10px; display: block; margin-bottom: 2px;">🎫 Loại vé</small>
//                                <strong style="font-size: 13px; color: #e67e22; font-weight: bold;">${ticketData.loaiVe}</strong>
//                            </div>

//                        </div>

//                        <div style="display: flex; justify-content: space-between; align-items: center; border-top: 1px dashed #dee2e6; padding-top: 12px;">
//                            <span style="font-size: 12px; color: #495057;"><i class="far fa-clock"></i> Thời gian vào</span>
//                            <span style="font-size: 12px; font-weight: 700;">${ticketData.gioVao}</span>
//                        </div>
//                    </div>

//                    <div style="background: #f1f3f5; padding: 15px 25px; border-top: 1px solid #eee;">
//                        <div style="font-size: 11px; color: #868e96; margin-bottom: 15px; text-align: center;">
//                            Vui lòng giữ vé để xuất trình khi lấy xe.<br>Cảm ơn bạn!
//                        </div>
//                        <div style="display: flex; gap: 8px;">
//                            <button onclick="location.reload()" style="flex: 1; padding: 10px; border: none; border-radius: 8px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer; font-size: 13px;">Đóng</button>
//                            <button onclick="window.print()" style="flex: 1.2; padding: 10px; border: none; border-radius: 8px; background: #004dc0; color: white; font-weight: bold; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 6px; font-size: 13px;">
//                                <i class="fas fa-print" style="font-size: 11px;"></i> In vé
//                            </button>
//                        </div>
//                    </div>
//                </div>`
//            });

//            $('#txtBienSo').val('').focus();
//        },
//        error: function (err) {
//            Swal.fire('Lỗi', err.responseText, 'error');
//        },
//        complete: function () {
//            isProcessing = false;
//            $btn.prop('disabled', false).text('Tạo vé điện tử (Enter)');
//        }
//    });
//}

//// 4. CHẶN FORM SUBMIT (Đây là lý do vé bị mất)
//$(document).ready(function () {
//    $('#formTaoVe').on('submit', function (e) {
//        e.preventDefault(); // CHẶN LOAD LẠI TRANG
//        handleTaoVe();
//        return false;
//    });

//    $('#btnTaoVe').on('click', function (e) {
//        e.preventDefault();
//        handleTaoVe();
//    });
//});
//function handleThanhToan(maVe) {
//    if (!confirm("Xác nhận thanh toán cho xe này?")) return;

//    $.ajax({
//        url: '/Manage/ThanhToanAjax',
//        type: 'POST',
//        data: { id: maVe },
//        success: function (results, status, xhr) {
//            updateUI(results, xhr);
//            alert("Thanh toán thành công!");
//            location.reload();
//        },
//        error: function (err) {
//            alert("Lỗi: " + err.responseText);
//        }
//    });
//}