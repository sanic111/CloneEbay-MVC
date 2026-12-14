(() => {
    'use strict';
    const countdown = document.querySelector('[data-auction-countdown]');
    if (!countdown) return;
    const end = Date.parse(countdown.dataset.auctionCountdown);
    let timer;
    const update = () => {
        const remaining = Math.max(0, Math.ceil((end - Date.now()) / 1000));
        if (!Number.isFinite(end) || remaining <= 0) {
            countdown.textContent = 'Auction ended';
            document.querySelectorAll('[data-auction-action]').forEach(el => {
                if (el instanceof HTMLButtonElement) el.disabled = true;
                else { el.removeAttribute('href'); el.setAttribute('aria-disabled', 'true'); el.classList.add('buyer-disabled'); }
            });
            clearInterval(timer);
            return;
        }
        const d = Math.floor(remaining / 86400), h = Math.floor(remaining / 3600) % 24,
            m = Math.floor(remaining / 60) % 60, s = remaining % 60;
        countdown.textContent = `${d ? d + 'd ' : ''}${h}h ${m}m ${s}s`;
    };
    timer = setInterval(update, 1000);
    update();
})();
