    document.addEventListener("DOMContentLoaded", function () {
        const headers = document.querySelectorAll('.group-header');

        headers.forEach(header => {
        header.addEventListener('click', function () {
            const group = this.parentElement;

            // Đóng các group khác nếu bạn muốn kiểu "Accordion" (chỉ mở 1 cái)
            // Nếu muốn mở nhiều cái cùng lúc thì xóa đoạn forEach dưới đây
            document.querySelectorAll('.menu-group').forEach(otherGroup => {
                if (otherGroup !== group) {
                    otherGroup.classList.remove('open');
                }
            });

            // Toggle class 'open' cho group hiện tại
            group.classList.toggle('open');
        });
        });

    // Giữ menu luôn mở nếu đang ở trong trang con (Tùy chọn)
    const currentPath = window.location.pathname;
        document.querySelectorAll('.sub-menu a').forEach(link => {
            if (link.getAttribute('href') === currentPath) {
        link.closest('.menu-group').classList.add('open');
            }
        });
    });