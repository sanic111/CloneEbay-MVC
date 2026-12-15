(() => {
    'use strict';
    const token = document.querySelector('#buyer-cart-token input')?.value;
    async function call(url, data) {
        const res = await fetch(url, {
            credentials: 'same-origin', cache: 'no-store',
            ...(data ? { method: 'POST', headers: { 'X-CSRF-TOKEN': token, 'X-Requested-With': 'XMLHttpRequest' }, body: data } : {})
        });
        if (!res.ok || res.redirected) throw new Error('Could not complete the request. Please refresh and try again.');
        return res.json();
    }
    const guest = document.querySelector('[data-guest-address-form]');
    if (guest) {
        const status = guest.querySelector('[data-guest-address-status]');
        const review = document.querySelector('[data-guest-address-review]');
        const summaryBox = review.querySelector('[data-guest-address-summary]');
        const guestFields = window.shippingAddressForm.init(guest);
        guestFields.catch(err => { status.textContent = err.message; status.className = 'text-danger'; });
        guest.addEventListener('input', () => { status.textContent = ''; delete guest.dataset.validated; document.dispatchEvent(new Event('checkout-address-changed')); });
        guest.addEventListener('change', () => { status.textContent = ''; delete guest.dataset.validated; document.dispatchEvent(new Event('checkout-address-changed')); });
        review.querySelector('[data-guest-address-change]').addEventListener('click', () => {
            review.classList.add('d-none'); guest.classList.remove('d-none'); status.textContent = ''; delete guest.dataset.validated;
            document.dispatchEvent(new Event('checkout-address-changed')); guest.elements.email.focus();
        });
        guest.addEventListener('submit', async e => {
            e.preventDefault();
            try { await guestFields; } catch (err) { status.textContent = err.message; return; }
            if (!window.shippingAddressForm.validate(guest) || !guest.reportValidity()) return;
            const controls = [...guest.querySelectorAll('input,select,button')].filter(el => !el.disabled);
            const data = new FormData(guest);
            controls.forEach(el => el.disabled = true);
            try {
                const result = await call('/Checkout/ValidateGuestAddress', data);
                status.textContent = result.message;
                status.className = 'mt-3 ' + (result.success ? 'text-success' : 'text-danger');
                if (result.success) {
                    guest.dataset.validated = 'true';
                    summaryBox.replaceChildren();
                    const values = [data.get('firstName') + ' ' + data.get('lastName'), data.get('street'), data.get('street2'), [data.get('City'), data.get('State'), data.get('postalCode')].filter(Boolean).join(', '), data.get('Country'), data.get('countryCode') + ' ' + data.get('phoneNumber'), data.get('email')];
                    values.filter(Boolean).forEach((value, i) => { const el = document.createElement(i === 0 ? 'strong' : 'div'); el.textContent = value; summaryBox.append(el); });
                    guest.classList.add('d-none'); review.classList.remove('d-none'); review.querySelector('[data-guest-address-change]').focus();
                } else delete guest.dataset.validated;
            } catch (err) { status.textContent = err.message; status.className = 'mt-3 text-danger'; delete guest.dataset.validated; }
            finally { controls.forEach(el => el.disabled = false); document.dispatchEvent(new Event('checkout-address-changed')); }
        });
    }
    const root = document.querySelector('[data-address-manager]');
    if (!root) return;
    const checkout = root.dataset.checkout === 'true';
    const modal = root.querySelector('#addressPicker');
    const list = root.querySelector('[data-address-list]');
    const form = root.querySelector('[data-address-form]');
    const choose = root.querySelector('[data-address-choose]');
    const add = root.querySelector('[data-address-add]');
    const fields = ['FullName', 'Street', 'Street2', 'PostalCode'];
    const addressFields = window.shippingAddressForm.init(form);
    addressFields.catch(err => error(err.message));
    let rows = [], selected = null, draft = null, busy = false;
    const node = (tag, cls, text) => { const el = document.createElement(tag); if (cls) el.className = cls; if (text != null) el.textContent = text; return el; };
    function error(message = '') { root.querySelectorAll('[data-address-error]').forEach(el => { el.textContent = message; el.classList.toggle('d-none', !message); }); }
    function summary(a) {
        const box = node('div', 'shipping-address-text');
        box.append(node('strong', '', a.fullName), node('div', '', [a.street, a.street2].filter(Boolean).join(', ')), node('div', '', [a.city, a.state, a.postalCode, a.country].filter(Boolean).join(', ')), node('div', '', a.phone));
        if (a.isDefault) box.append(node('span', 'shipping-primary-label', 'Primary shipping address'));
        return box;
    }
    const primary = () => rows.find(a => a.isDefault) || rows[0];
    const action = (label, handler) => { const b = node('button', 'buyer-text-button', label); b.type = 'button'; b.addEventListener('click', handler); return b; };
    function render() {
        list.replaceChildren();
        for (const a of rows) {
            const item = node('div', 'shipping-address-row');
            if (checkout) {
                const radio = node('input', 'form-check-input'); radio.type = 'radio'; radio.name = 'shippingChoice'; radio.value = a.id; radio.checked = draft === a.id; radio.setAttribute('aria-label', 'Ship to ' + a.street); radio.addEventListener('change', () => { draft = a.id; choose.disabled = false; }); item.append(radio);
            }
            const content = node('div', 'flex-grow-1'); content.append(summary(a));
            const actions = node('div', 'shipping-address-actions');
            actions.append(action('Edit', () => edit(a)), action('Remove', () => { if (confirm('Remove this shipping address?')) mutate('/Addresses/Delete', a.id); }));
            if (!a.isDefault) actions.append(action('Make primary', () => mutate('/Addresses/SetDefault', a.id)));
            content.append(actions); item.append(content); list.append(item);
        }
        if (!rows.length) list.append(node('p', 'text-muted', 'No saved shipping addresses. Add a new address.'));
        choose.classList.toggle('d-none', !checkout); choose.disabled = !draft;
        if (checkout) {
            const display = root.querySelector('[data-selected-address]'); const a = rows.find(x => x.id === selected);
            display.replaceChildren(a ? summary(a) : node('p', 'text-muted', 'Add a shipping address to continue.'));
            root.querySelector('#SelectedAddressId').value = a ? a.id : ''; document.dispatchEvent(new Event('checkout-address-changed'));
        } else {
            const book = root.querySelector('[data-address-book]'); book.replaceChildren();
            for (const a of rows) { const panel = node('div', 'buyer-panel'); panel.append(summary(a)); book.append(panel); }
            if (!rows.length) book.append(node('p', 'text-muted', 'No saved shipping addresses.'));
        }
    }
    async function load(preferDefault = false) {
        rows = await call('/Addresses/List');
        if (preferDefault || !rows.some(a => a.id === selected)) selected = primary()?.id ?? null;
        if (!rows.some(a => a.id === draft)) draft = selected;
        render();
    }
    function closeForm() { form.classList.add('d-none'); list.classList.remove('d-none'); add.classList.remove('d-none'); choose.classList.toggle('d-none', !checkout); }
    async function edit(a) {
        if (busy) return;
        try { await addressFields; } catch (err) { error(err.message); return; }
        error(); form.reset(); form.elements.Id.value = a?.id || 0;
        for (const f of fields) form.elements[f].value = a?.[f[0].toLowerCase() + f.slice(1)] || '';
        window.shippingAddressForm.fill(form, a);
        form.elements.IsDefault.checked = a ? !!a.isDefault : !rows.length;
        form.querySelector('[data-address-form-title]').textContent = a ? 'Edit address' : 'Add a new address';
        list.classList.add('d-none'); add.classList.add('d-none'); choose.classList.add('d-none'); form.classList.remove('d-none'); form.elements.FullName.focus();
    }
    async function mutate(url, id, formData) {
        if (busy) return;
        busy = true; error();
        const data = formData || new FormData(); if (id != null) data.set('addressId', String(id));
        const controls = [...modal.querySelectorAll('button,input,select')].filter(el => !el.disabled); controls.forEach(el => el.disabled = true);
        try {
            const result = await call(url, data); if (!result.success) throw new Error(result.message);
            await load(); closeForm();
        } catch (err) { error(err.message); }
        finally { busy = false; controls.forEach(el => el.disabled = false); choose.disabled = !draft; }
    }
    add.addEventListener('click', () => edit(null));
    form.querySelector('[data-address-cancel]').addEventListener('click', () => { error(); closeForm(); });
    form.addEventListener('submit', async e => { e.preventDefault(); try { await addressFields; } catch (err) { error(err.message); return; } if (window.shippingAddressForm.validate(form) && form.reportValidity()) mutate('/Addresses/Save', null, new FormData(form)); });
    choose.addEventListener('click', () => { if (!busy && rows.some(a => a.id === draft)) { selected = draft; render(); window.bootstrap.Modal.getOrCreateInstance(modal).hide(); } });
    modal.addEventListener('show.bs.modal', () => { error(); draft = selected; closeForm(); render(); });
    load(true).catch(err => error(err.message));
})();
