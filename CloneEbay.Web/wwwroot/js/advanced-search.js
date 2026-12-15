// Advanced search page: section switching, helper checkboxes, clean query strings.
(function () {
    'use strict';
    var root = document.querySelector('.adv');
    if (!root) return;

    // ---------------------------------------------------------------- left menu: switch panels without a reload
    var panels = root.querySelectorAll('[data-adv-panel]');
    var links = root.querySelectorAll('[data-adv-nav]');
    var CHECK = '<svg class="adv-check" viewBox="0 0 24 24" aria-hidden="true"><path d="M5 12.500l4.500 4.500L19 7.500" fill="none" stroke="currentColor" stroke-width="2.500" stroke-linecap="round" stroke-linejoin="round"/></svg>';

    function open(name, pushUrl) {
        panels.forEach(function (p) { p.hidden = p.getAttribute('data-adv-panel') !== name; });
        links.forEach(function (a) {
            var on = a.getAttribute('data-adv-nav') === name;
            a.classList.toggle('is-active', on);
            var old = a.querySelector('.adv-check');
            if (old) old.remove();
            if (on) a.insertAdjacentHTML('beforeend', CHECK);
        });
        if (pushUrl && history.replaceState) {
            var url = location.pathname + (name === 'find' ? '' : '?mode=' + name);
            history.replaceState(null, '', url);
        }
        var first = root.querySelector('[data-adv-panel="' + name + '"] input:not([type=hidden]):not([type=checkbox]):not([type=radio])');
        if (first) first.focus({ preventScroll: true });
    }
    links.forEach(function (a) {
        a.addEventListener('click', function (e) {
            e.preventDefault();
            open(a.getAttribute('data-adv-nav'), true);
        });
    });

    var tipLinks = root.querySelectorAll('[data-adv-tips]');
    var tipBox = root.querySelector('[data-adv-tipbox]');
    tipLinks.forEach(function (a) {
        a.addEventListener('click', function (e) { e.preventDefault(); if (tipBox) tipBox.hidden = !tipBox.hidden; });
    });

    // ---------------------------------------------------------------- typing in a dependent field ticks its checkbox
    function box(name) { return root.querySelector('input[type=checkbox][name="' + name + '"]'); }
    root.querySelectorAll('[data-adv-enables]').forEach(function (el) {
        var cb = box(el.getAttribute('data-adv-enables'));
        var tick = function () { if (cb && (el.value !== '' || el.tagName === 'SELECT')) cb.checked = true; };
        el.addEventListener('input', tick);
        el.addEventListener('change', tick);
    });
    root.querySelectorAll('[data-adv-selects-radio]').forEach(function (sel) {
        sel.addEventListener('change', function () {
            var r = root.querySelector('input[type=radio][name=location][value="' + sel.getAttribute('data-adv-selects-radio') + '"]');
            if (r) r.checked = true;
        });
    });

    // ---------------------------------------------------------------- submit: send only what the person actually set
    function clean(form) {
        var enabled = {};
        form.querySelectorAll('input[type=checkbox]').forEach(function (c) { enabled[c.name] = c.checked; });
        var loc = form.querySelector('input[type=radio][name=location]:checked');
        var locValue = loc ? loc.value : 'default';

        Array.prototype.forEach.call(form.elements, function (el) {
            if (!el.name || el.disabled) return;
            var dep = el.getAttribute('data-adv-enables');
            if (dep && !enabled[dep]) { el.disabled = true; return; }
            if (el.name === 'locatedIn' && locValue !== 'located') { el.disabled = true; return; }
            if (el.name === 'availableTo' && locValue !== 'available') { el.disabled = true; return; }
            if (el.type === 'checkbox' || el.type === 'radio') return;
            if (el.value === '') { el.disabled = true; return; }
            if (el.name === 'keywordMode' && el.value === 'all') el.disabled = true;
        });
        if (locValue === 'default') {
            var d = form.querySelector('input[type=radio][name=location][value=default]');
            if (d) d.disabled = true;
        }
    }
    var form = root.querySelector('[data-adv-form]');
    if (form) {
        form.addEventListener('submit', function () { clean(form); });
        // back/forward cache: re-enable everything that was disabled for the previous submit
        window.addEventListener('pageshow', function () {
            Array.prototype.forEach.call(form.elements, function (el) { if (el.name !== 'sellersKind') el.disabled = false; });
        });
    }
    root.querySelectorAll('[data-adv-simple]').forEach(function (f) {
        f.addEventListener('submit', function () {
            Array.prototype.forEach.call(f.elements, function (el) { if (el.name && el.value === '' && el.type !== 'hidden') el.disabled = true; });
        });
    });
    window.addEventListener('pageshow', function () {
        root.querySelectorAll('[data-adv-simple]').forEach(function (f) {
            Array.prototype.forEach.call(f.elements, function (el) { el.disabled = false; });
        });
    });

    // "Clear options" resets the form in place
    var clear = root.querySelector('[data-adv-clear]');
    if (clear && form) clear.addEventListener('click', function (e) {
        e.preventDefault();
        Array.prototype.forEach.call(form.elements, function (el) {
            if (!el.name || el.name === 'sellersKind') return;
            if (el.type === 'checkbox' || el.type === 'radio') el.checked = (el.name === 'location' && el.value === 'default');
            else if (el.tagName === 'SELECT') el.selectedIndex = (el.name === 'locatedIn' || el.name === 'availableTo') ? Array.prototype.findIndex.call(el.options, function (o) { return o.value === 'US'; }) : 0;
            else el.value = '';
        });
        var k = form.querySelector('[name=keyword]'); if (k) k.focus();
    });
})();
