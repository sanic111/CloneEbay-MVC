(() => {
    'use strict';
    const instances = new WeakMap();
    let dataPromise;
    const fetchData = () => dataPromise ??= fetch('/Addresses/ShippingOptions', { credentials: 'same-origin', cache: 'no-store' })
        .then(r => { if (!r.ok || r.redirected) throw new Error('Unable to load shipping options. Refresh and try again.'); return r.json(); });
    const opt = (value, label = value) => new Option(label, value);
    const normalize = s => String(s || '').normalize('NFD').replace(/[\u0300-\u036f]/g, '').replace(/đ/gi, 'd').toLowerCase().trim();
    const match = (options, value) => options.find(x => normalize(x) === normalize(value)) || '';
    function populate(select, values, placeholder, value) {
        select.replaceChildren(opt('', placeholder));
        values.forEach(x => select.add(opt(x)));
        select.value = match(values, value);
    }
    // Search narrows a native dropdown, but never submits a free-text locality.
    function searchable(wrapper, select, values, label, placeholder) {
        wrapper.querySelector('[data-locality-search]')?.remove();
        if (values.length < 2 || select.disabled) return;
        const search = document.createElement('input');
        search.type = 'search'; search.className = 'form-control form-control-sm mb-2';
        search.placeholder = 'Search ' + label.toLowerCase(); search.setAttribute('aria-label', search.placeholder);
        search.autocomplete = 'off'; search.dataset.localitySearch = '';
        search.addEventListener('keydown', e => { if (e.key === 'Enter') e.preventDefault(); });
        search.addEventListener('input', () => {
            const current = select.value;
            const key = normalize(search.value).replace(/[^a-z0-9]/g, '');
            const filtered = values.filter(x => normalize(x).replace(/[^a-z0-9]/g, '').includes(key));
            if (current && !filtered.includes(current)) filtered.unshift(current);
            populate(select, filtered, placeholder, current);
        });
        select.addEventListener('change', () => { search.value = ''; populate(select, values, placeholder, select.value); });
        wrapper.prepend(search);
    }
    function locality(wrapper, name, label, values, required, value, placeholder, forceSelect = false, disabled = false) {
        const old = wrapper.querySelector('[name="' + name + '"]');
        const useSelect = forceSelect || values.length > 0;
        const el = document.createElement(useSelect ? 'select' : 'input');
        el.name = name; el.required = required; el.disabled = disabled;
        el.className = useSelect ? 'form-select' : 'form-control';
        el.autocomplete = name === 'State' ? 'address-level1' : 'address-level2';
        wrapper.querySelector('span').textContent = label;
        const prompt = placeholder || 'Select ' + label.toLowerCase();
        if (useSelect) populate(el, values, prompt, value);
        else { el.maxLength = 50; el.placeholder = label; el.value = value || ''; }
        old.replaceWith(el);
        wrapper.querySelector('[data-locality-search]')?.remove();
        if (useSelect) searchable(wrapper, el, values, label, prompt);
        return el;
    }
    const ruleFor = form => instances.get(form)?.data.countries.find(c => c.name === form.elements.Country.value);
    function note(state, message) { state.note.textContent = message; state.note.classList.toggle('d-none', !message); }
    function selectedPostal(form) {
        const state = instances.get(form);
        return ruleFor(form)?.code === 'VN' ? state.data.vietnamPostalCodes?.[form.elements.State.value]?.[form.elements.City.value] : null;
    }
    function postalHint(form) {
        const state = instances.get(form), suggested = selectedPostal(form);
        const typed = state.postal.value.trim();
        const found = ruleFor(form)?.code === 'VN' && state.data.vietnamReady ? state.postalLookup.get(typed) : null;
        state.hint.replaceChildren();
        if (found && (found.province !== form.elements.State.value || found.ward !== form.elements.City.value)) {
            state.hint.append(document.createTextNode('Postal code ' + typed + ': ' + found.ward + ', ' + found.province + '. '));
            const use = document.createElement('button');
            use.type = 'button'; use.className = 'buyer-text-button'; use.textContent = 'Use this locality';
            use.addEventListener('click', () => {
                const dial = form.elements.countryCode.value;
                updateCountry(form, found.province, found.ward);
                form.elements.countryCode.value = dial;
                state.postal.value = typed; updatePostal(form);
                form.dispatchEvent(new Event('change', { bubbles: true }));
            });
            state.hint.append(use);
        } else if (suggested) {
            state.hint.textContent = 'Suggested postal code: ' + suggested + '. You can edit it if your delivery address uses a different code.';
        }
        state.hint.classList.toggle('d-none', !state.hint.textContent);
    }
    function updatePostal(form, replace = false) {
        const state = instances.get(form), code = selectedPostal(form);
        if (replace) state.postal.value = code || '';
        else if (code && !state.postal.value) state.postal.value = code;
        state.postal.setCustomValidity('');
        postalHint(form);
    }
    function updateCity(form, value = '') {
        const state = instances.get(form), rule = ruleFor(form);
        if (!rule) return;
        const region = form.elements.State.value;
        if (rule.code === 'VN') {
            const wards = state.data.vietnamWards?.[region] || [];
            const blocked = !state.data.vietnamReady || !region || !wards.length;
            locality(state.cityField, 'City', rule.cityLabel, wards, true, value,
                !state.data.vietnamReady ? 'Address data not installed' : !region ? 'Select province first' : 'Select ward / commune', true, blocked);
            note(state, !state.data.vietnamReady ? 'Vietnam address data is not installed. Run the address import script and rebuild, or select another country.' : '');
        } else if (rule.code === 'SG') {
            const field = locality(state.cityField, 'City', rule.cityLabel, ['Singapore'], true, 'Singapore');
            field.value = 'Singapore'; note(state, '');
        } else { locality(state.cityField, 'City', rule.cityLabel, [], true, value); note(state, ''); }
    }
    function updateCountry(form, region = '', city = '') {
        const state = instances.get(form), rule = ruleFor(form);
        if (!rule) {
            locality(state.regionField, 'State', 'State / Province', [], false, '', '', true, true);
            locality(state.cityField, 'City', 'City', [], false, '', '', true, true);
            form.elements.countryCode.value = ''; state.hint.classList.add('d-none');
            note(state, 'Select a country or region first.'); return;
        }
        locality(state.regionField, 'State', rule.regionLabel, rule.regions, rule.regions.length > 0, region);
        updateCity(form, city);
        state.postal.placeholder = rule.postalExample;
        state.postal.inputMode = ['VN', 'US', 'AU', 'JP', 'KR', 'SG'].includes(rule.code) ? 'numeric' : 'text';
        form.elements.countryCode.value = rule.dialCode;
        state.postal.setCustomValidity(''); form.elements.phoneNumber.setCustomValidity('');
        updatePostal(form);
    }
    const phonePatterns = { '+84': /^[1-9][0-9]{8,9}$/, '+1': /^[2-9][0-9]{9}$/, '+44': /^[1-9][0-9]{8,9}$/, '+61': /^[1-9][0-9]{8}$/, '+81': /^[1-9][0-9]{8,9}$/, '+82': /^[1-9][0-9]{7,9}$/, '+65': /^[3689][0-9]{7}$/ };
    function normalizePhone(form) {
        const state = instances.get(form), phone = form.elements.phoneNumber, dial = form.elements.countryCode;
        let digits = phone.value.trim().replace(/[ ()\-.]/g, ''), code = dial.value;
        if (digits.startsWith('+')) {
            const pasted = [...new Set(state.data.countries.map(c => c.dialCode))].sort((a, b) => b.length - a.length).find(c => digits.startsWith(c));
            if (pasted) { code = pasted; digits = digits.slice(pasted.length); }
        }
        if (['+84', '+44', '+61', '+81', '+82'].includes(code) && digits.startsWith('0')) digits = digits.slice(1);
        const ok = !!phonePatterns[code]?.test(digits) && /^\+[1-9][0-9]{4,14}$/.test(code + digits);
        phone.setCustomValidity(ok ? '' : 'Enter a valid phone number with the selected country code.');
        if (ok) { dial.value = code; phone.value = digits; if (form.elements.Phone) form.elements.Phone.value = code + ' ' + digits; }
        return ok;
    }
    function validate(form) {
        const rule = ruleFor(form), state = instances.get(form);
        if (!rule || !state) return false;
        if (rule.code === 'VN' && (!state.data.vietnamReady || !state.data.vietnamWards?.[form.elements.State.value]?.includes(form.elements.City.value))) {
            note(state, !state.data.vietnamReady ? 'Vietnam address data is not installed. Run the import script and rebuild.' : 'Select a valid province and ward / commune.');
            return false;
        }
        const p = state.postal;
        p.value = p.value.trim().toUpperCase();
        p.setCustomValidity(new RegExp(rule.postalPattern, 'i').test(p.value) ? '' : 'Enter a valid postal code, e.g. ' + rule.postalExample);
        normalizePhone(form);
        return form.reportValidity();
    }
    function fill(form, a) {
        const state = instances.get(form); if (!state) return;
        const alias = normalize(a?.country);
        const country = state.data.countries.find(c => [normalize(c.name), normalize(c.code)].includes(alias))
            || (['viet nam', 'vietnam'].includes(alias) ? state.data.countries.find(c => c.code === 'VN') : null);
        const countryField = form.elements.Country;
        populate(countryField, state.data.countries.map(c => c.name), 'Select country or region', a ? (country?.name || '') : 'Vietnam');
        state.countryField.querySelector('[data-locality-search]').value = '';
        const rule = ruleFor(form);
        if (!rule) {
            updateCountry(form); form.elements.phoneNumber.value = a?.phone || '';
            note(state, 'This saved country is not supported. Select a country before saving.'); return;
        }
        let region = a?.state || '', city = a?.city || '';
        if (rule.code === 'VN') {
            const aliases = { hanoi: 'Hà Nội', 'ho chi minh': 'Hồ Chí Minh', hochiminh: 'Hồ Chí Minh', 'tp. ho chi minh': 'Hồ Chí Minh' };
            const regionAlias = x => aliases[normalize(x)] || x;
            region = regionAlias(region);
            if (!match(rule.regions, region) && match(rule.regions, regionAlias(city))) [region, city] = [regionAlias(city), region];
        }
        updateCountry(form, region, city);
        const raw = String(a?.phone || '').trim();
        const code = [...new Set(state.data.countries.map(c => c.dialCode))].sort((a, b) => b.length - a.length).find(c => raw.startsWith(c));
        if (code) form.elements.countryCode.value = code;
        form.elements.phoneNumber.value = code ? raw.slice(code.length).trim() : raw;
        if (form.elements.Phone) form.elements.Phone.value = '';
        if (a && rule.code === 'VN' && state.data.vietnamReady && !form.elements.City.value) note(state, 'This older address needs review. Select the current province and ward before saving.');
    }
    async function init(form) {
        const data = await fetchData();
        const root = form.querySelector('[data-shipping-fields]');
        const postalLookup = new Map();
        for (const [province, wards] of Object.entries(data.vietnamPostalCodes || {}))
            for (const [ward, code] of Object.entries(wards)) postalLookup.set(code, { province, ward });
        const state = { data, postalLookup, countryField: root.querySelector('[data-country-field]'), regionField: root.querySelector('[data-region-field]'), cityField: root.querySelector('[data-city-field]'), note: root.querySelector('[data-address-data-note]'), hint: root.querySelector('[data-postal-hint]'), postal: form.elements.PostalCode || form.elements.postalCode };
        instances.set(form, state);
        const country = form.elements.Country, names = data.countries.map(c => c.name);
        populate(country, names, 'Select country or region', 'Vietnam');
        searchable(state.countryField, country, names, 'country', 'Select country or region');
        const dial = form.elements.countryCode;
        dial.replaceChildren();
        [...new Set(data.countries.map(c => c.dialCode))].forEach(code => dial.add(opt(code, data.countries.filter(c => c.dialCode === code).map(c => c.name).join(' / ') + ' ' + code)));
        updateCountry(form);
        country.addEventListener('change', () => { state.postal.value = ''; updateCountry(form); });
        form.addEventListener('change', e => {
            if (e.target.name === 'State' && ruleFor(form)?.code === 'VN') { updateCity(form); updatePostal(form, true); }
            if (e.target.name === 'City' && ruleFor(form)?.code === 'VN') updatePostal(form, true);
        });
        form.addEventListener('input', e => { if (e.target === state.postal || e.target.name === 'phoneNumber') e.target.setCustomValidity(''); if (e.target === state.postal) postalHint(form); });
        dial.addEventListener('change', () => form.elements.phoneNumber.setCustomValidity(''));
    }
    window.shippingAddressForm = { init, fill, validate };
})();
