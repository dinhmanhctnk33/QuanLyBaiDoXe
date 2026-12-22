setInterval(() => {
    const now = new Date();
    // Cập nhật giờ (21:37:25)
    document.querySelector('.time').textContent = now.toLocaleTimeString('vi-VN');
    // Cập nhật ngày (Th 5, 02/04/2026)
    document.querySelector('.date').textContent = now.toLocaleDateString('vi-VN', { weekday: 'short', day: '2-digit', month: '2-digit', year: 'numeric' });
}, 1000);