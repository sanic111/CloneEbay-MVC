(() => {
    'use strict';
    const root = document.querySelector('[data-offer-root]');
    if (!root) return;
    const modal = root.querySelector('#bestOfferModal');
    const open = root.querySelector('[data-offer-open]');
    const form = root.querySelector('[data-offer-form]');
    const withdraw = root.querySelector('[data-offer-withdraw]');
    const checkout = root.querySelector('[data-offer-checkout]');
    const history = root.querySelector('[data-offer-history]');
    const error = root.querySelector('[data-offer-error]');
    const input = form.elements.amount;
    const money = n => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(n);
    const visible = (el, yes) => el.classList.toggle('d-none', !yes);
    let busy = false, sending = false, lastSnapshot = null;
    const labels = { Pending: 'Pending seller response', Accepted: 'Your offer was accepted!', Declined: 'Your offer was declined', Expired: 'Offer expired', Withdrawn: 'Offer withdrawn' };
    function render(s) {
        lastSnapshot = s;
        const offers = s.offers || [];
        const latest = offers[0];
        const active = offers.find(o => o.canWithdraw || o.canCheckout || (!o.purchased && (o.status === 'Pending' || o.status === 'Accepted')));
        const review = !!latest;
        open.textContent = review ? 'Review offer' : 'Make Offer';
        root.querySelector('#bestOfferTitle').textContent = review ? 'Review your offer' : 'Make an offer';
        root.querySelector('[data-offer-price]').textContent = money(s.listedPrice);
        root.querySelector('[data-offer-attempts]').textContent = `${s.attemptsRemaining} offer(s) remaining for this item.`;
        root.querySelector('[data-offer-inline]').textContent = latest ? (latest.purchased ? 'Order created' : labels[latest.status] || latest.status) : '';
        visible(form, s.canSubmit);
        input.max = Math.max(0, Math.round(s.listedPrice * 100 - 1) / 100).toFixed(2);
        visible(withdraw, !!active?.canWithdraw);
        withdraw.elements.offerId.value = active?.canWithdraw ? String(active.id) : '';
        visible(checkout, !!active?.canCheckout);
        const checkoutLink = checkout.querySelector('[data-offer-checkout-link]');
        if (active?.canCheckout) {
            const query = new URLSearchParams({ productId: String(s.productId), purchaseType: 'BestOffer', offerId: String(active.id) });
            checkoutLink.href = '/Checkout/Index?' + query;
        } else checkoutLink.removeAttribute('href');
        history.replaceChildren();
        for (const o of offers) {
            const box = document.createElement('div');
            box.className = 'border rounded p-3 mb-3';
            const status = document.createElement('strong');
            status.className = o.purchased || o.status === 'Accepted' ? 'text-success' : o.status === 'Declined' ? 'text-danger' : 'text-muted';
            status.textContent = o.purchased ? 'Order created' : (labels[o.status] || o.status);
            const amount = document.createElement('div');
            amount.textContent = `Your offer: ${money(o.amount)}`;
            box.append(status, amount);
            if (o.acceptedPrice != null) {
                const accepted = document.createElement('div');
                accepted.textContent = `Accepted price: ${money(o.acceptedPrice)}`;
                box.append(accepted);
            }
            if (!o.purchased && (o.status === 'Pending' || o.status === 'Accepted')) {
                const deadline = document.createElement('small');
                deadline.className = 'text-muted';
                deadline.textContent = `Expires: ${new Date(o.expiresUtc).toLocaleString()}`;
                box.append(deadline);
            }
            history.append(box);
        }
        if (!s.available) {
            error.textContent = 'This item is no longer available for offers. Accepted offers do not reserve stock.';
            visible(error, true);
        } else if (!s.canSubmit && !active && s.attemptsRemaining === 0) {
            error.textContent = 'You have used all your offers for this item.';
            visible(error, true);
        } else visible(error, false);
    }
    async function refresh() {
        if (busy || sending) return;
        busy = true;
        try {
            const res = await fetch(root.dataset.statusUrl, { credentials: 'same-origin', cache: 'no-store', headers: { Accept: 'application/json' } });
            if (!res.ok) throw new Error('Unable to load your offers. Sign in again or refresh the page.');
            render(await res.json());
        } catch (e) {
            error.textContent = e.message || 'Unable to load offers.';
            visible(error, true);
            visible(form, false); visible(withdraw, false); visible(checkout, false);
            lastSnapshot = null;
        } finally { busy = false; }
    }
    form.addEventListener('submit', e => {
        if (sending || !lastSnapshot?.canSubmit || !form.checkValidity()) { e.preventDefault(); return; }
        sending = true;
        form.querySelector('[data-offer-send]').disabled = true;
    });
    withdraw.addEventListener('submit', e => {
        if (sending || !withdraw.elements.offerId.value) { e.preventDefault(); return; }
        sending = true;
        withdraw.querySelector('button').disabled = true;
    });
    modal.addEventListener('show.bs.modal', refresh);
    window.addEventListener('pageshow', e => {
        if (e.persisted) { sending = false; form.querySelector('[data-offer-send]').disabled = false; withdraw.querySelector('button').disabled = false; refresh(); }
    });
    refresh();
    if (new URLSearchParams(location.search).get('reviewOffer')?.toLowerCase() === 'true' && window.bootstrap) {
        bootstrap.Modal.getOrCreateInstance(modal).show();
    }
    setInterval(() => { if (!document.hidden && modal.classList.contains('show')) refresh(); }, 10000);
})();
