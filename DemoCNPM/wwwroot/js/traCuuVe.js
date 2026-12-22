/**
 * Hàm hiển thị thông tin chi tiết lượt gửi xe
 * @param {number} id - ID của lượt gửi xe (MaLuotGui)
 */
function xemChiTietLichSu(id) {
    $.ajax({
        url: '/Manage/Details/' + id, // Action Details bạn vừa viết
        type: 'GET',
        success: function (res) {
            // 'res' nên là một object JSON chứa thông tin lượt gửi
            hienThiGiaoDienTuongUng(res);
        },
        error: function () {
            Swal.fire({
                icon: 'error',
                title: 'Lỗi',
                text: 'Không thể lấy thông tin chi tiết.'
            });
        }
    });
}

/**
 * Hàm logic để phân loại và hiển thị giao diện
 * @param {Object} ticketData - Dữ liệu lượt gửi từ Server
 */
function hienThiGiaoDienTuongUng(ticketData) {
    let htmlContent = "";

    // KIỂM TRA: Nếu không có giờ ra -> Hiển thị Vé điện tử
    if (!ticketData.gioRa) {
        htmlContent = `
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
    }
    // TRƯỜNG HỢP: Đã có giờ ra -> Hiển thị Hóa đơn thanh toán
    else {
        htmlContent = `
        <div style="font-family: 'Segoe UI', Tahoma, sans-serif; background: #fff; border-radius: 15px; overflow: hidden; box-shadow: 0 10px 30px rgba(0,0,0,0.3); text-align: left;">
            <div style="background: #28a745; color: white; padding: 15px 20px; text-align: center; position: relative;">
                <span onclick="Swal.close()" style="position: absolute; top: 10px; right: 15px; cursor: pointer; opacity: 0.8; font-size: 16px;">✕</span>
                <div style="font-size: 14px; font-weight: bold; margin-bottom: 15px; text-transform: uppercase; letter-spacing: 1px;">BÃI GỬI XE</div>
                <div style="font-size: 10px; opacity: 0.8; text-transform: uppercase; margin-bottom: 2px;">HÓA ĐƠN THANH TOÁN</div>
                <div style="font-size: 26px; font-weight: 800; letter-spacing: 1.5px;">${ticketData.maVe}</div>
            </div>
            <div style="padding: 15px 25px 5px 25px; text-align: center;">
                <div style="display: inline-flex; align-items: center; background: #f8f9fa; color: #6c757d; padding: 5px 18px; border-radius: 20px; font-size: 12px; font-weight: bold; border: 1px solid #dee2e6; margin-bottom: 10px;">
                    <span style="margin-right: 6px;">✔</span> Đã ra xe
                </div>
            </div>
            <div style="position: relative; height: 12px; background: #fff; margin: 5px 0;">
                <div style="position: absolute; width: 100%; height: 1px; top: 6px; border-top: 2px dashed #e9ecef;"></div>
            </div>
            <div style="padding: 10px 25px 20px 25px;">
                <div style="display: grid; grid-template-columns: 1fr 1fr; gap: 10px; margin-bottom: 15px;">
                    <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
                        <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">🚘 Biển số</small>
                        <strong style="font-size: 13px;">${ticketData.bienSo}</strong>
                    </div>
                    <div style="background: #f8f9fa; padding: 10px; border-radius: 10px; border: 1px solid #f1f3f5;">
                        <small style="color: #adb5bd; font-size: 10px; display: block; margin-bottom: 2px;">📍 Vị trí</small>
                        <strong style="font-size: 13px;">${ticketData.viTri}</strong>
                    </div>
                </div>
                <div style="font-size: 12px; color: #495057;">
                    <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
                        <span>Giờ vào:</span> <span>${ticketData.gioVao}</span>
                    </div>
                    <div style="display: flex; justify-content: space-between; margin-bottom: 8px;">
                        <span>Giờ ra:</span> <span>${ticketData.gioRa}</span>
                    </div>
                    <div style="display: flex; justify-content: space-between; padding-top: 10px; border-top: 1px solid #eee; font-weight: bold; color: #d63031; font-size: 15px;">
                        <span>Thành tiền:</span> <span>${ticketData.thanhTien}đ</span>
                    </div>
                </div>
            </div>
            <div style="background: #f1f3f5; padding: 15px 25px; border-top: 1px solid #eee;">
                <button onclick="Swal.close()" style="width: 100%; padding: 12px; border: none; border-radius: 8px; background: #28a745; color: white; font-weight: bold; cursor: pointer;">Đóng</button>
            </div>
        </div>`;
    }

    // Hiển thị nội dung đã chọn vào SweetAlert2
    Swal.fire({
        html: htmlContent,
        showConfirmButton: false, // Ẩn nút mặc định của Swal để dùng nút trong HTML của mình
        width: '380px',
        padding: '0',
        background: 'transparent'
    });
}