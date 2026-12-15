(() => {
    'use strict';
    const key = 'cloneebay.cart';
    const signedIn = document.body.dataset.buyerAuth === 'true';
    const token = document.querySelector('#buyer-cart-token input')?.value;
    const page = document.querySelector('[data-cart-page]');
    const status = document.querySelector('#buyer-cart-status');
    const money = n => new Intl.NumberFormat('en-US', { style: 'currency', currency: 'USD' }).format(n);
    const read = () => {
        const data = JSON.parse(localStorage.getItem(key) || '[]');
        if (!Array.isArray(data)) throw new Error('Your local cart could not be read.');
        return data.filter(x => Number.isSafeInteger(x.productId) && x.productId > 0 && Number.isSafeInteger(x.quantity) && x.quantity > 0 && x.quantity <= 2147483647);
    };
    const save = items => localStorage.setItem(key, JSON.stringify(items));
    async function request(url, body) {
        const json = Array.isArray(body);
        const response = await fetch(url, {
            method: 'POST', credentials: 'same-origin',
            headers: { 'X-CSRF-TOKEN': token, 'X-Requested-With': 'XMLHttpRequest', ...(json ? { 'Content-Type': 'application/json' } : {}) },
            body: json ? JSON.stringify(body) : body
        });
        if (!response.ok || response.redirected) throw new Error('Could not update your cart. Please refresh and try again.');
        return response.json();
    }
    function showError(error, root = page || document) {
        const el = root.querySelector('[data-cart-error]');
        if (el) { el.textContent = error.message || String(error); el.classList.remove('d-none'); }
        else if (status) { status.textContent = error.message || String(error); status.hidden = false; status.className = 'ebay-container alert alert-warning'; }
    }
    function clearError(root = page || document) { root.querySelector('[data-cart-error]')?.classList.add('d-none'); }
    async function count() {
        let n;
        if (signedIn) {
            const res = await fetch('/Cart/Count', { credentials: 'same-origin', cache: 'no-store' });
            if (!res.ok || res.redirected) throw new Error('Could not load cart count.');
            n = await res.json();
        } else n = read().reduce((sum, item) => sum + item.quantity, 0);
        document.querySelectorAll('[data-cart-count]').forEach(el => { el.textContent = n; el.hidden = !n; });
    }
    async function merge() {
        if (!signedIn) return;
        const snapshot = localStorage.getItem(key);
        if (!snapshot) return;
        const items = read();
        if (!items.length) return;
        const result = await request('/Cart/Merge', items);
        if (!result.success) throw new Error(result.message);
        // Don't discard changes another tab made while this request was in flight.
        if (localStorage.getItem(key) === snapshot) localStorage.removeItem(key);
        if (status) { status.textContent = result.message; status.className = 'ebay-container alert alert-info'; status.hidden = false; }
    }
    const ready = merge().catch(err => { showError(err, document); return false; });
    let busy = false;
    let reviewedLines = [], placing = false, completed = false;
    let appliedCoupon = null;
    const placeButton = page?.querySelector('[data-place-order]');
    const guestForm = page?.querySelector('[data-guest-address-form]');
    const couponInput = page?.querySelector('[data-coupon-input]');
    const couponApplyBtn = page?.querySelector('[data-coupon-apply]');
    const couponRemoveBtn = page?.querySelector('[data-coupon-remove]');
    const couponStatusEl = page?.querySelector('[data-coupon-status]');
    const couponDiscountRow = page?.querySelector('[data-coupon-discount-row]');
    const couponAppliedCodeEl = page?.querySelector('[data-coupon-applied-code]');
    const couponDiscountAmountEl = page?.querySelector('[data-coupon-discount-amount]');
    const checkoutTotalEl = page?.querySelector('[data-checkout-total]');

    function updateSummaryTotals(subtotal) {
        const isEditable = page?.dataset.cartPage === 'cart';
        const prefix = isEditable ? '' : 'US ';
        page?.querySelectorAll('[data-cart-subtotal]').forEach(el => {
            if (el === checkoutTotalEl) return;
            el.textContent = prefix + money(subtotal);
        });
        const discount = appliedCoupon ? appliedCoupon.discountAmount : 0;
        const net = Math.max(0, subtotal - discount);
        if (couponDiscountRow && couponAppliedCodeEl && couponDiscountAmountEl) {
            if (appliedCoupon && discount > 0) {
                couponAppliedCodeEl.textContent = appliedCoupon.code;
                couponDiscountAmountEl.textContent = '-' + prefix + money(discount);
                couponDiscountRow.classList.remove('d-none');
            } else {
                couponDiscountRow.classList.add('d-none');
            }
        }
        if (checkoutTotalEl) checkoutTotalEl.textContent = prefix + money(net);
    }

    function setCouponStatus(message, kind = 'muted') {
        if (!couponStatusEl) return;
        couponStatusEl.textContent = message;
        couponStatusEl.className = 'd-block mt-1 ' + (kind === 'success' ? 'text-success fw-semibold' : kind === 'danger' ? 'text-danger' : 'text-muted');
    }

    function clearAppliedCoupon(message) {
        appliedCoupon = null;
        if (couponRemoveBtn) couponRemoveBtn.classList.add('d-none');
        if (couponInput) couponInput.readOnly = false;
        if (message) setCouponStatus(message, 'muted');
        const subtotal = reviewedLines.reduce((sum, line) => sum + (line.available ? line.lineTotal : 0), 0);
        updateSummaryTotals(subtotal);
    }

    async function applyCouponCode() {
        if (!page || !couponInput || completed || placing) return;
        const code = couponInput.value.trim();
        if (!code) {
            setCouponStatus('Please enter a coupon code.', 'danger');
            return;
        }
        if (!reviewedLines.length) {
            setCouponStatus('Wait for checkout items to load before applying a coupon.', 'danger');
            return;
        }
        couponApplyBtn.disabled = true;
        try {
            const direct = Boolean(page.dataset.productId);
            const body = {
                code,
                direct,
                productId: page.dataset.productId ? Number(page.dataset.productId) : null,
                quantity: page.dataset.quantity ? Number(page.dataset.quantity) : 1,
                purchaseType: page.dataset.purchaseType || 'FixedPrice',
                offerId: page.dataset.offerId ? Number(page.dataset.offerId) : null,
                items: reviewedLines.map(x => ({ productId: x.productId, quantity: x.quantity, unitPrice: x.unitPrice }))
            };
            const res = await fetch('/Coupons/ValidateCheckout', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json', 'X-CSRF-TOKEN': token, 'X-Requested-With': 'XMLHttpRequest' },
                body: JSON.stringify(body)
            });
            if (!res.ok || res.redirected) throw new Error('Could not validate coupon code.');
            const result = await res.json();
            if (!result.success) {
                appliedCoupon = null;
                if (couponRemoveBtn) couponRemoveBtn.classList.add('d-none');
                setCouponStatus(result.message || 'Invalid coupon code.', 'danger');
                const subtotal = reviewedLines.reduce((sum, line) => sum + (line.available ? line.lineTotal : 0), 0);
                updateSummaryTotals(subtotal);
                return;
            }
            appliedCoupon = {
                code: result.code,
                discountPercent: result.discountPercent,
                discountAmount: result.discountAmount
            };
            couponInput.value = result.code;
            couponInput.readOnly = true;
            if (couponRemoveBtn) couponRemoveBtn.classList.remove('d-none');
            setCouponStatus(result.message, 'success');
            updateSummaryTotals(result.subtotal);
        } catch (err) {
            setCouponStatus(err.message || 'Could not validate coupon code.', 'danger');
        } finally {
            couponApplyBtn.disabled = completed || placing;
        }
    }

    couponApplyBtn?.addEventListener('click', applyCouponCode);
    couponInput?.addEventListener('keydown', e => { if (e.key === 'Enter') { e.preventDefault(); applyCouponCode(); } });
    couponRemoveBtn?.addEventListener('click', () => {
        if (couponInput) couponInput.value = '';
        clearAppliedCoupon('Coupon removed.');
    });
    function canGuest(lines) { return lines.length > 0 && lines.every(x => x.available && x.unitPrice > 0 && x.unitPrice < 5000); }
    function updatePlaceButton() {
        if (!placeButton) return;
        const addressReady = signedIn ? Number(document.querySelector('#SelectedAddressId')?.value) > 0 : guestForm?.dataset.validated === 'true';
        const itemsReady = reviewedLines.length > 0 && reviewedLines.every(x => x.available && x.unitPrice > 0) && (signedIn || canGuest(reviewedLines));
        placeButton.disabled = placing || completed || !addressReady || !itemsReady;
    }
    document.addEventListener('checkout-address-changed', updatePlaceButton);
    placeButton?.addEventListener('click', async () => {
        if (placeButton.disabled || placing || completed) return;
        if (await ready === false) return;
        if (placeButton.disabled || placing || completed) return;
        placing = true; updatePlaceButton(); clearError();
        const resultBox = page.querySelector('[data-order-result]');
        const direct = Boolean(page.dataset.productId);
        const items = reviewedLines.map(x => ({ productId: x.productId, quantity: x.quantity, unitPrice: x.unitPrice }));
        const payload = { requestId: page.dataset.requestId, direct, items, purchaseType: page.dataset.purchaseType || "FixedPrice" };
        if (page.dataset.offerId) payload.offerId = Number(page.dataset.offerId);
        if (appliedCoupon?.code) payload.couponCode = appliedCoupon.code;
        if (signedIn) payload.addressId = Number(document.querySelector('#SelectedAddressId').value);
        else {
            const data = new FormData(guestForm);
            payload.guestEmail = String(data.get('email') || '').trim();
            payload.guestAddress = {
                fullName: (String(data.get('firstName') || '').trim() + ' ' + String(data.get('lastName') || '').trim()),
                street: data.get('street'), street2: data.get('street2'), city: data.get('City'), state: data.get('State'), country: data.get('Country'),
                postalCode: data.get('postalCode'), phone: data.get('countryCode') + ' ' + String(data.get('phoneNumber') || '').trim()
            };
        }
        try {
            const paymentMethod = page.querySelector('[data-payment-method]:checked')?.value || 'PayPal';
            const res = await fetch('/Checkout/ConfirmAndPay', {
                method: 'POST', credentials: 'same-origin',
                headers: { 'Content-Type': 'application/json', 'X-CSRF-TOKEN': token, 'X-Requested-With': 'XMLHttpRequest' },
                body: JSON.stringify({ order: payload, paymentMethod })
            });
            if (!res.ok || res.redirected) throw new Error('Payment request failed. Retry the same button before refreshing.');
            const result = await res.json();
            if (!result.success) throw new Error(result.message);
            completed = true;
            resultBox.className = 'mt-3 alert alert-success';
            resultBox.replaceChildren();
            resultBox.append(
                element('div', 'fw-semibold', 'Order #' + result.orderId + ' — ' + result.orderStatus + ' (' + result.paymentMethod + ': ' + result.paymentStatus + ')'),
                element('div', 'small mt-1', 'Total: ' + money(result.total) + ' · Transaction ID: ' + (result.transactionId || '-'))
            );
            if (result.detailUrl) {
                const detailLink = link('View order details →', result.detailUrl);
                detailLink.className = 'btn btn-sm btn-primary mt-2';
                resultBox.append(detailLink);
            }
            if (!signedIn && !direct) {
                // Remove only purchased quantities; keep items added in another tab during checkout.
                try {
                    const ordered = new Map(items.map(x => [x.productId, x.quantity]));
                    save(read().map(x => ({ ...x, quantity: x.quantity - (ordered.get(x.productId) || 0) })).filter(x => x.quantity > 0));
                } catch (_) { resultBox.append(element('div', 'small mt-1', 'Your order is saved, but the local cart could not be updated.')); }
            }
            try { await count(); } catch (_) { resultBox.append(element('div', 'small mt-1', 'Refresh to update your cart count.')); }
            page.querySelectorAll('[data-address-manager] button, [data-guest-address-change], [data-guest-address-form] button, [data-payment-method], [data-coupon-input], [data-coupon-apply], [data-coupon-remove]').forEach(b => b.disabled = true);
        } catch (err) { showError(err, page); }
        finally { placing = false; updatePlaceButton(); }
    });
    const form = document.querySelector('[data-add-cart]');
    const buyNowModal = document.getElementById('buyNowModal');
    buyNowModal?.addEventListener('hidden.bs.modal', () => form?.querySelector('[data-buy-now]')?.focus());
    function setProductCartState(inCart) {
        if (!form) return;
        form.querySelector('[data-add-button]').classList.toggle('d-none', inCart);
        form.querySelector('[data-see-cart]').classList.toggle('d-none', !inCart);
    }
    async function refreshProductCartState() {
        if (!form) return;
        const productId = Number(form.querySelector('[name=productId]').value);
        if (!signedIn) {
            setProductCartState(read().some(x => x.productId === productId));
            return;
        }
        const res = await fetch('/Cart/Contains?productId=' + encodeURIComponent(productId), {
            credentials: 'same-origin', cache: 'no-store'
        });
        if (!res.ok || res.redirected) throw new Error('Could not check whether this item is in your cart.');
        setProductCartState(await res.json());
    }
    if (form) form.addEventListener('submit', async event => {
        // Guests choose a checkout mode on the product page first.
        // Signed-in Buy It Now uses the normal MVC POST; guest button posts checkoutMode=guest.
        if (event.submitter?.hasAttribute('data-buy-now')) {
            const modal = document.getElementById('buyNowModal');
            if (!signedIn) {
                event.preventDefault();
                if (modal && window.bootstrap?.Modal) {
                    window.bootstrap.Modal.getOrCreateInstance(modal).show(event.submitter);
                } else {
                    showError(new Error('Could not open checkout options. Please refresh.'), form);
                }
            }
            return;
        }
        if (event.submitter && !event.submitter.hasAttribute('data-add-button')) return;
        event.preventDefault();
        if (busy || !form.querySelector('[data-see-cart]').classList.contains('d-none')) return;
        busy = true;
        const btn = form.querySelector('[data-add-button]');
        btn.disabled = true;
        clearError(form);
        try {
            if (await ready === false) throw new Error('Guest cart synchronization failed. Refresh to retry.');
            const data = new FormData(form);
            const productId = Number(data.get('productId'));
            const quantity = Number(data.get('quantity'));
            if (!Number.isSafeInteger(quantity) || quantity < 1) throw new Error('Enter a valid quantity.');
            if (signedIn) {
                const result = await request(form.action, data);
                if (!result.success) throw new Error(result.message);
            } else {
                const items = read();
                const item = items.find(x => x.productId === productId);
                const next = (item?.quantity || 0) + quantity;
                if (next > 2147483647 || (!item && items.length >= 100)) throw new Error('Cart limit reached.');
                data.set('quantity', String(next));
                const result = await request(form.action, data);
                if (!result.success) throw new Error(result.message);
                if (item) item.quantity = next; else items.push({ productId, quantity });
                save(items);
            }
            setProductCartState(true);
            await count();
        } catch (err) { showError(err, form); }
        finally { btn.disabled = false; busy = false; }
    });
    const element = (tag, cls, text) => {
        const node = document.createElement(tag);
        if (cls) node.className = cls;
        if (text !== undefined) node.textContent = text;
        return node;
    };
    const link = (text, href) => { const a = element('a', '', text); a.href = href; return a; };
    const dataFor = (id, qty) => { const data = new FormData(); data.set('productId', String(id)); if (qty !== undefined) data.set('quantity', String(qty)); return data; };
    async function mutate(line, qty, remove) {
        if (busy) return;
        busy = true;
        clearError();
        const controls = page.querySelectorAll('button, input');
        controls.forEach(el => el.disabled = true);
        try {
            if (signedIn) {
                const result = await request(remove ? '/Cart/Remove' : '/Cart/Update', dataFor(line.productId, qty));
                if (!result.success) throw new Error(result.message);
            } else {
                let items = read();
                if (remove) items = items.filter(x => x.productId !== line.productId);
                else {
                    const proposed = await request('/Cart/Preview?direct=true', [{ productId: line.productId, quantity: qty }]);
                    if (!proposed[0]?.available) throw new Error(proposed[0]?.message || 'Invalid quantity.');
                    const item = items.find(x => x.productId === line.productId);
                    if (!item) throw new Error('Item no longer in cart.');
                    item.quantity = qty;
                }
                save(items);
            }
            await render(); await count();
        } catch (err) { showError(err); }
        finally { controls.forEach(el => el.disabled = false); busy = false; }
    }
    function renderLine(line, editable) {
        const row = element('div', 'buyer-line');
        const img = element('img', 'buyer-line-image');
        // Only image URLs from the product database; reject non-HTTP schemes.
        try { const url = new URL(line.imageUrl, location.origin); if (['http:', 'https:'].includes(url.protocol)) img.src = url.href; } catch (_) { }
        img.alt = '';
        img.addEventListener('error', () => { if (!img.src.endsWith('/images/no-image.svg')) img.src = '/images/no-image.svg'; });
        row.append(img);
        const info = element('div', 'buyer-line-info');
        info.append(link(line.title, '/Products/Details/' + encodeURIComponent(line.productId)));
        if (editable) info.append(element('p', 'text-muted small mb-2', 'Item price: ' + money(line.unitPrice)));
        else info.append(element('strong', 'checkout-item-price', 'US ' + money(line.unitPrice)));
        if (!line.available) info.append(element('p', 'text-danger small', line.message));
        if (editable) {
            const controls = element('div', 'buyer-line-controls');
            const label = element('label', 'd-flex align-items-center gap-2', 'Qty');
            const input = element('input', 'form-control buyer-quantity'); input.type = 'number'; input.min = '1'; input.max = String(Math.max(1, line.stock)); input.value = String(line.quantity); input.setAttribute('aria-label', 'Quantity for ' + line.title);
            label.append(input);
            const update = element('button', 'buyer-text-button', 'Update'); update.type = 'button';
            update.addEventListener('click', () => { const qty = Number(input.value); if (!Number.isSafeInteger(qty) || qty < 1 || qty > line.stock) { showError(new Error('Choose an available quantity.')); return; } mutate(line, qty, false); });
            const remove = element('button', 'buyer-text-button', 'Remove'); remove.type = 'button'; remove.addEventListener('click', () => mutate(line, undefined, true));
            controls.append(label, update, remove); info.append(controls);
        } else info.append(element('p', 'small mb-0', 'Quantity: ' + line.quantity));
        row.append(info);
        if (editable || line.quantity > 1) row.append(element('strong', 'buyer-line-price', money(line.lineTotal)));
        return row;
    }
    async function render() {
        if (!page) return;
        if (completed || placing) return;
        reviewedLines = []; updatePlaceButton();
        const direct = Boolean(page.dataset.productId);
        const editable = page.dataset.cartPage === 'cart';
        const input = direct ? [{ productId: Number(page.dataset.productId), quantity: Number(page.dataset.quantity) }] : signedIn ? [] : read();
        let lines;
        const purchaseType = page.dataset.purchaseType || 'FixedPrice';
        if (purchaseType !== 'FixedPrice') {
            const query = new URLSearchParams({ productId: page.dataset.productId, purchaseType });
            if (page.dataset.offerId) query.set('offerId', page.dataset.offerId);
            const res = await fetch('/Checkout/SpecialPreview?' + query, { credentials: 'same-origin', cache: 'no-store' });
            if (!res.ok || res.redirected) throw new Error('This purchase is no longer available. Review the listing or Bids / Offers.');
            lines = await res.json();
        } else lines = await request('/Cart/Preview?direct=' + direct, input);
        const target = page.querySelector('[data-cart-lines]');
        target.replaceChildren();
        const groups = new Map();
        lines.forEach(line => { const id = line.sellerId ?? line.sellerName; if (!groups.has(id)) groups.set(id, []); groups.get(id).push(line); });
        if (!lines.length) {
            const empty = element('div', 'buyer-panel'); empty.append(element('h2', '', 'Your cart is empty'), element('p', 'text-muted', 'Find something you love and add it to your cart.'), link('Continue shopping', '/Products')); target.append(empty);
        }
        for (const group of groups.values()) {
            const panel = element('div', 'buyer-panel buyer-seller');
            if (editable) panel.append(element('h2', 'buyer-seller-name', 'Seller: ' + group[0].sellerName));
            group.forEach(line => panel.append(renderLine(line, editable)));
            if (!editable) panel.append(element('div', 'checkout-seller-footer', group[0].sellerName));
            target.append(panel);
        }
        const total = lines.reduce((sum, line) => sum + (line.available ? line.lineTotal : 0), 0);
        updateSummaryTotals(total);
        const checkoutCount = page.querySelector('[data-checkout-item-count]'); if (checkoutCount) checkoutCount.textContent = lines.reduce((sum, line) => sum + line.quantity, 0);
        const titleCount = page.querySelector('[data-cart-title-count]'); if (titleCount) titleCount.textContent = '(' + lines.reduce((sum, line) => sum + line.quantity, 0) + ')';
        const enabled = lines.length > 0 && lines.every(x => x.available);
        page.querySelectorAll('[data-checkout-link]').forEach(a => { a.classList.toggle('buyer-disabled', !enabled); a.setAttribute('aria-disabled', String(!enabled)); });
        const guestAllowed = canGuest(lines);
        const guestLink = page.querySelector('[data-guest-checkout-link]');
        if (guestLink) guestLink.classList.toggle('d-none', !guestAllowed);
        if (!signedIn && page.dataset.guest === 'true' && !guestAllowed) {
            // Anonymous cart contents originate in localStorage. Final POST checks the same rule in SQL.
            if (enabled && lines.some(x => x.unitPrice >= 5000)) {
                const url = new URL(location.href); url.searchParams.delete('guest'); location.replace(url.href); return;
            }
            guestForm?.closest('section')?.classList.add('d-none');
        } else if (guestForm) guestForm.closest('section')?.classList.remove('d-none');
        reviewedLines = lines;
        updatePlaceButton();
    }
    document.addEventListener('click', e => { if (e.target.closest('a.buyer-disabled')) e.preventDefault(); });
    (async () => { try { if (await ready === false) return; await refreshProductCartState(); await count(); await render(); } catch (err) { showError(err, form || page || document); } })();
    window.addEventListener('storage', e => {
        if (!signedIn && (e.key === key || e.key === null)) {
            refreshProductCartState().catch(err => showError(err, form || document));
            count().catch(err => showError(err));
            render().catch(err => showError(err));
        }
    });
    window.addEventListener('pageshow', async event => {
        if (!event.persisted) return;
        try { if (await ready === false) return; await refreshProductCartState(); await count(); await render(); }
        catch (err) { showError(err, form || page || document); }
    });
})();
