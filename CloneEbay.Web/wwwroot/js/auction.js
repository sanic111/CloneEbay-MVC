(() => {
    'use strict';
    const root = document.querySelector('[data-auction-status-url]');
    if (!root) return;
    const money = value => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(value);
    const set = (selector, value) => document.querySelectorAll(selector).forEach(el => el.textContent = value);
    const form = document.querySelector('[data-place-bid-form]');
    const submit = form?.querySelector('[data-submit-bid]');
    const bidInput = form?.querySelector('[name=maximumBid]');
    let loading = false, submitting = false, timer, countdownTimer;
    let endTime = NaN, clockOffset = 0, isOpen = false;
    function countdown() {
        const el = document.querySelector('[data-auction-countdown]');
        if (!el) return;
        const seconds = Math.max(0, Math.ceil((endTime - (Date.now() + clockOffset)) / 1000));
        if (!Number.isFinite(endTime)) return;
        if (!isOpen || seconds === 0) {
            el.textContent = 'Auction ended or unavailable';
            if (submit) submit.disabled = true;
            document.querySelectorAll('[data-auction-action]').forEach(a => {
                if (a instanceof HTMLButtonElement) a.disabled = true;
                else { a.removeAttribute('href'); a.setAttribute('aria-disabled', 'true'); }
            });
            return;
        }
        const d = Math.floor(seconds / 86400), h = Math.floor(seconds / 3600) % 24, m = Math.floor(seconds / 60) % 60;
        el.textContent = `${d ? d + 'd ' : ''}${h}h ${m}m ${seconds % 60}s`;
    }
    function render(s) {
        endTime = Date.parse(s.endUtc);
        clockOffset = Date.parse(s.serverUtc) - Date.now();
        isOpen = s.status === 'Open';
        set('[data-bid-label]', s.status === 'Won' ? 'Winning price:' : s.status === 'BuyItNow' ? 'Sold price:' : s.bidCount ? 'Current bid:' : 'Starting bid:');
        set('[data-current-bid], [data-modal-current-bid]', money(s.currentPrice));
        set('[data-bid-count]', s.bidCount);
        const text = { Winning: 'You are the highest bidder.', Outbid: 'You have been outbid.', Won: 'You won! Open My eBay > Bids / Offers to check out.', Lost: 'You did not win this auction.' };
        const status = s.status === 'Closing' ? 'Auction ended. Finalizing result...' : s.status === 'NoSale' ? 'Auction ended without a sale.' : s.status === 'BuyItNow' ? 'Sold via Buy It Now.' : s.status === 'Won' && s.myStatus !== 'Won' && s.myStatus !== 'Lost' ? 'Auction ended.' : s.status === 'Unavailable' ? 'Auction unavailable.' : '';
        set('[data-my-bid-status]', [status, s.status === 'Closing' ? '' : (text[s.myStatus] || '')].filter(Boolean).join(' '));
        set('[data-reserve-status]', s.reserveNotMet ? 'Reserve not met' : '');
        set('[data-my-maximum]', s.myMaximumBid == null ? '' : 'Your maximum bid: ' + money(s.myMaximumBid));
        if (s.minimumBid != null && bidInput) bidInput.min = String(s.minimumBid);
        set('[data-minimum-bid]', s.canBid && s.minimumBid != null ? 'Enter ' + money(s.minimumBid) + ' or more.' : 'Bidding is unavailable.');
        if (submit) submit.disabled = !s.canBid || submitting;
        document.querySelectorAll('[data-auction-action]').forEach(el => {
            if (el.matches('[data-bs-target="#bidPreviewModal"]')) el.disabled = !s.canBid;
            if (el.matches('[data-bs-target="#auctionBuyPreviewModal"]')) el.disabled = !s.canBuyNow;
        });
        document.querySelectorAll('[data-hybrid-option]').forEach(el => el.classList.toggle('d-none', !s.canBuyNow));
        const tbody = document.querySelector('[data-bid-history]');
        if (tbody) {
            tbody.replaceChildren();
            for (const event of s.history || []) {
                const row = document.createElement('tr');
                for (const text of [event.bidder, money(event.currentPrice), event.timeUtc ? new Date(event.timeUtc).toLocaleString() : '—']) {
                    const cell = document.createElement('td'); cell.textContent = text; row.append(cell);
                }
                tbody.append(row);
            }
            if (!tbody.children.length) { const row = tbody.insertRow(); const cell = row.insertCell(); cell.colSpan = 3; cell.textContent = 'No public bids yet.'; }
        }
        countdown();
        if (s.status === 'Won' || s.status === 'NoSale' || s.status === 'BuyItNow') { clearInterval(timer); clearInterval(countdownTimer); }
    }
    async function refresh() {
        if (loading || submitting) return;
        loading = true;
        try {
            const response = await fetch(root.dataset.auctionStatusUrl, { cache: 'no-store', credentials: 'same-origin', headers: { 'Accept': 'application/json' } });
            if (!response.ok) throw Error('Status unavailable');
            render(await response.json());
            set('[data-bid-refresh-error]', '');
        } catch {
            if (submit) submit.disabled = true;
            set('[data-bid-refresh-error]', 'Unable to refresh auction status. Retrying...');
        } finally { loading = false; }
    }
    form?.addEventListener('submit', () => { submitting = true; if (submit) submit.disabled = true; });
    document.getElementById('bidPreviewModal')?.addEventListener('show.bs.modal', refresh);
    timer = setInterval(() => { if (!document.hidden) refresh(); }, 5000);
    document.addEventListener('visibilitychange', () => { if (!document.hidden) refresh(); });
    countdownTimer = setInterval(countdown, 1000);
    refresh();
})();
