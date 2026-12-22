function viewOldTicket(maLuotGui) {
    // 1. Hiển thị loading trong khi chờ lấy dữ liệu từ server
    Swal.fire({
        title: 'Đang tải thông tin...',
        allowOutsideClick: false,
        didOpen: () => {
            Swal.showLoading();
        }
    });

    // 2. Gọi API để lấy thông tin vé (Thay đổi URL /Ticket/GetDetail cho đúng với Controller của bạn)
    fetch(`/Ticket/GetDetail?id=${maLuotGui}`)
        .then(response => {
            if (!response.ok) throw new Error('Không thể lấy thông tin vé');
            return response.json();
        })
        .then(data => {
            // Giả sử server trả về object data có các trường tương ứng
            // Nếu data trả về là PascalCase (từ C#), hãy chỉnh lại ticketData bên dưới
            const ticketData = {
                maVe: data.maVe || `#V-${String(maLuotGui).padStart(5, '0')}`,
                bienSo: data.bienSoVao || 'N/A',
                viTri: data.tenViTri || 'Chưa rõ',
                loaiVe: data.laVeThang ? 'Vé tháng' : 'Vé lượt',
                gioVao: data.gioVaoStr || 'N/A' // Nên format sẵn chuỗi ngày tháng từ Server
            };

            // 3. Render HTML và hiển thị bằng SweetAlert2
            const ticketHtml = `
                <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; box-shadow: 0 10px 30px rgba(0,0,0,0.3); text-align: left;">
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

                    <div style="padding: 10px 25px 20px 25px;">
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
                            <button onclick="Swal.close()" style="flex: 1; padding: 10px; border: none; border-radius: 8px; background: #e9ecef; color: #495057; font-weight: bold; cursor: pointer; font-size: 13px;">Đóng</button>
                            <button onclick="window.print()" style="flex: 1.2; padding: 10px; border: none; border-radius: 8px; background: #004dc0; color: white; font-weight: bold; cursor: pointer; display: flex; align-items: center; justify-content: center; gap: 6px; font-size: 13px;">
                                <i class="fas fa-print" style="font-size: 11px;"></i> In vé
                            </button>
                        </div>
                    </div>
                </div>`;

            Swal.fire({
                html: ticketHtml,
                showConfirmButton: false,
                width: '380px',
                padding: '0',
                background: 'transparent',
                customClass: {
                    popup: 'bg-transparent shadow-none'
                }
            });
        })
        .catch(error => {
            Swal.fire('Lỗi', error.message, 'error');
        });
}
function handleThanhToan(maLuotGui) {
    Swal.fire({
        title: 'Đang tính toán...',
        allowOutsideClick: false,
        didOpen: () => { Swal.showLoading(); }
    });

    fetch(`/Ticket/GetDetail?id=${maLuotGui}`)
        .then(response => {
            if (!response.ok) throw new Error('Không tìm thấy vé');
            return response.json();
        })
        .then(data => {
            const ticketHtml = `
                <div style="font-family: 'Segoe UI', sans-serif; background: #fff; border-radius: 15px; overflow: hidden; text-align: left;">
                    <div style="background: #004dc0; color: white; padding: 15px; text-align: center;">
                        <div style="font-size: 12px; opacity: 0.8;">HÓA ĐƠN THANH TOÁN</div>
                        <div style="font-size: 24px; font-weight: 800;">${data.maVe}</div>
                    </div>

                    <div style="padding: 20px 25px 10px;">
                        <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 15px;">
                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px;">
                                <small style="color: #adb5bd; font-size: 10px; display: block;">🚘 Biển số</small>
                                <strong style="font-size: 14px;">${data.bienSoVao}</strong>
                            </div>
                            <div style="background: #f8f9fa; padding: 10px; border-radius: 10px;">
                                <small style="color: #adb5bd; font-size: 10px; display: block;">📍 Vị trí</small>
                                <strong style="font-size: 14px;">${data.tenViTri}</strong>
                            </div>
                        </div>

                        <div style="font-size: 13px; color: #495057; border-top: 1px dashed #eee; padding-top: 10px;">
                            <div style="display: flex; justify-content: space-between; margin-bottom: 5px;">
                                <span><i class="far fa-clock"></i> Thời gian vào:</span>
                                <span>${data.gioVaoStr}</span>
                            </div>
                            <div style="display: flex; justify-content: space-between; margin-bottom: 5px;">
                                <span><i class="fas fa-history"></i> Thời gian ra:</span>
                                <strong>${data.gioRaStr}</strong>
                            </div>
                            <div style="display: flex; justify-content: space-between; color: #004dc0;">
                                <span><i class="fas fa-hourglass-half"></i> Tổng thời gian:</span>
                                <strong>${data.tongThoiGian}</strong>
                            </div>
                        </div>

                        <div style="margin-top: 15px; padding-top: 15px; border-top: 2px solid #f1f3f5;">
                            <div style="display: flex; justify-content: space-between; margin-bottom: 5px; font-size: 13px;">
                                <span style="color: #868e96;">Giá gửi (đơn giá):</span>
                                <span>${data.donGia}</span>
                            </div>
                            <div style="display: flex; justify-content: space-between; align-items: center;">
                                <span style="font-weight: bold; font-size: 16px;">Thành tiền:</span>
                                <span style="font-size: 24px; font-weight: 800; color: #e03131;">${data.thanhTien}</span>
                            </div>
                        </div>
                    </div>

                    <div style="background: #f8f9fa; padding: 15px 25px; display: flex; gap: 10px;">
                        <button onclick="Swal.close()" style="flex: 1; padding: 12px; border: none; border-radius: 8px; background: #dee2e6; font-weight: bold; cursor: pointer;">Hủy</button>
                        <button onclick="xacNhanThanhToan(${maLuotGui})" style="flex: 1.5; padding: 12px; border: none; border-radius: 8px; background: #0ca678; color: white; font-weight: bold; cursor: pointer;">
                             Xác nhận trả xe
                        </button>
                    </div>
                </div>`;

            Swal.fire({
                html: ticketHtml,
                showConfirmButton: false,
                width: '400px',
                padding: '0'
            });
        })
        .catch(error => {
            Swal.fire('Lỗi', error.message, 'error');
        });
}

// HÀM XÁC NHẬN THANH TOÁN THỰC TẾ
function xacNhanThanhToan(id) {
    Swal.fire({
        title: 'Đang xử lý trả xe...',
        allowOutsideClick: false,
        didOpen: () => { Swal.showLoading(); }
    });

    // Gọi AJAX đến Action xử lý logic lưu Database (ví dụ: ThanhToanAjax)
    $.ajax({
        url: '/Manage/ThanhToanAjax',
        type: 'POST',
        data: { id: id },
        success: function (response) {
            Swal.fire({
                icon: 'success',
                title: 'Thanh toán thành công!',
                text: 'Xe đã có thể ra khỏi bãi.',
                timer: 2000,
                showConfirmButton: false
            }).then(() => {
                // Reload trang hoặc cập nhật UI danh sách xe tại đây
                location.reload();
            });
        },
        error: function (xhr) {
            Swal.fire('Thất bại', xhr.responseText || 'Có lỗi xảy ra khi lưu dữ liệu', 'error');
        }
    });
}