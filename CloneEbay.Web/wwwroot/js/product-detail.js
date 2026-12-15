// Product detail page: gallery, variant selection, share, feedback filters, seller helpers.
(function () {
    'use strict';
    var root = document.querySelector('.pd');
    if (!root) return;

    // ---------------------------------------------------------------- gallery
    var main = document.getElementById('mainImage');
    var thumbs = Array.prototype.slice.call(root.querySelectorAll('[data-pd-thumb]'));
    var current = 0;

    function show(index) {
        if (!thumbs.length || !main) return;
        current = (index + thumbs.length) % thumbs.length;
        main.src = thumbs[current].getAttribute('data-src');
        thumbs.forEach(function (t, i) { t.classList.toggle('active', i === current); });
        thumbs[current].scrollIntoView({ block: 'nearest', inline: 'nearest' });
        var big = root.querySelector('[data-pd-lightbox-img]');
        if (big) big.src = main.src;
    }
    thumbs.forEach(function (t, i) {
        t.addEventListener('click', function () { show(i); });
        t.addEventListener('mouseenter', function () { show(i); });
    });
    root.querySelectorAll('[data-pd-step]').forEach(function (b) {
        b.addEventListener('click', function () { show(current + Number(b.getAttribute('data-pd-step'))); });
    });
    var stage = root.querySelector('.pd-stage');
    if (stage) stage.addEventListener('keydown', function (e) {
        if (e.key === 'ArrowLeft') show(current - 1);
        if (e.key === 'ArrowRight') show(current + 1);
    });
    var expand = root.querySelector('[data-pd-expand]');
    if (expand) expand.addEventListener('click', function () {
        var big = root.querySelector('[data-pd-lightbox-img]');
        if (big && main) big.src = main.src;
    });

    // ---------------------------------------------------------------- watchlist hearts (keep both hearts in sync)
    document.addEventListener('click', function (e) {
        if (!e.target.closest('[data-heart]')) return;
        setTimeout(function () {
            var on = e.target.closest('[data-heart]').classList.contains('active');
            var id = e.target.closest('[data-heart]').getAttribute('data-heart');
            document.querySelectorAll('[data-heart="' + id + '"]').forEach(function (h) {
                h.classList.toggle('active', on);
                h.setAttribute('aria-pressed', on ? 'true' : 'false');
            });
        }, 0);
    });

    // ---------------------------------------------------------------- variants: quantity unlocks after every option is chosen
    var buybox = root.querySelector('[data-pd-buybox]');
    if (buybox) {
        var selects = Array.prototype.slice.call(buybox.querySelectorAll('[data-pd-variant]'));
        var qty = buybox.querySelector('input[name=quantity]');
        var err = buybox.querySelector('[data-pd-variant-error]');
        var missing = function () { return selects.filter(function (s) { return !s.value; }); };

        function sync() {
            var ok = missing().length === 0;
            if (qty && selects.length) qty.disabled = !ok;
            selects.forEach(function (s) { s.closest('.pd-select').classList.toggle('has-error', false); });
            if (ok && err) err.hidden = true;
        }
        selects.forEach(function (s) {
            s.addEventListener('change', sync);
            var label = s.closest('.pd-select').querySelector('.pd-select-label');
            if (label) s.style.paddingLeft = (label.offsetWidth + 22) + 'px';
        });
        sync();

        // Block Buy It Now / Add to cart until every option is selected (capture: runs before cart.js).
        buybox.addEventListener('click', function (e) {
            var btn = e.target.closest('[data-buy-now],[data-add-button]');
            if (!btn || !selects.length) return;
            var miss = missing();
            if (!miss.length) return;
            e.preventDefault();
            e.stopImmediatePropagation();
            miss.forEach(function (s) { s.closest('.pd-select').classList.add('has-error'); });
            if (err) {
                err.textContent = 'Please select ' + miss.map(function (s) { return s.getAttribute('data-pd-variant'); }).join(' and ') + '.';
                err.hidden = false;
            }
            miss[0].focus();
        }, true);
    }
    var focusSize = root.querySelector('[data-pd-focus-size]');
    if (focusSize) focusSize.addEventListener('click', function () {
        var s = root.querySelector('[data-pd-variant*="ize"]') || root.querySelector('[data-pd-variant]');
        if (s) { s.scrollIntoView({ behavior: 'smooth', block: 'center' }); s.focus(); }
    });

    // ---------------------------------------------------------------- share
    var share = root.querySelector('[data-pd-share]');
    var note = root.querySelector('[data-pd-share-note]');
    if (share) share.addEventListener('click', function () {
        var data = { title: document.title, url: location.href.split('#')[0] };
        function done(msg) { if (note) { note.textContent = msg; setTimeout(function () { note.textContent = ''; }, 2500); } }
        if (navigator.share) { navigator.share(data).catch(function () { }); return; }
        if (navigator.clipboard && navigator.clipboard.writeText) {
            navigator.clipboard.writeText(data.url).then(function () { done('Link copied'); }, function () { done(data.url); });
        } else done(data.url);
    });

    // ---------------------------------------------------------------- item specifics: condition read more
    var cond = root.querySelector('[data-pd-cond]');
    var more = root.querySelector('[data-pd-readmore]');
    if (cond && more) {
        if (cond.textContent.length > 110) cond.classList.add('is-clamped'); else more.hidden = true;
        more.addEventListener('click', function () {
            var open = cond.classList.toggle('is-clamped') === false;
            more.setAttribute('aria-expanded', open ? 'true' : 'false');
            more.textContent = open ? 'Read less' : 'Read more';
        });
    }

    // ---------------------------------------------------------------- seller: see more, save seller
    var clamp = root.querySelector('[data-pd-clamp]');
    var seeMore = root.querySelector('[data-pd-seemore]');
    if (clamp && seeMore) {
        if (clamp.scrollHeight <= clamp.clientHeight + 2) seeMore.hidden = true;
        seeMore.addEventListener('click', function () {
            var open = clamp.classList.toggle('is-open');
            seeMore.setAttribute('aria-expanded', open ? 'true' : 'false');
            seeMore.firstChild.textContent = open ? 'See less ' : 'See more ';
        });
    }
    var KEY = 'cloneebay.sellers';
    function loadSaved() { try { return JSON.parse(localStorage.getItem(KEY) || '[]'); } catch (x) { return []; } }
    function storeSaved(list) { try { localStorage.setItem(KEY, JSON.stringify(list)); } catch (x) { /* storage blocked */ } }
    var saveBtn = root.querySelector('[data-pd-save-seller]');
    if (saveBtn) {
        var sid = saveBtn.getAttribute('data-pd-save-seller');
        var label = saveBtn.querySelector('[data-pd-save-label]');
        var paint = function (on) {
            saveBtn.setAttribute('aria-pressed', on ? 'true' : 'false');
            saveBtn.classList.toggle('active', on);
            if (label) label.textContent = on ? 'Seller saved' : 'Save seller';
        };
        paint(loadSaved().indexOf(sid) >= 0);
        saveBtn.addEventListener('click', function () {
            var list = loadSaved(), i = list.indexOf(sid);
            if (i >= 0) list.splice(i, 1); else list.push(sid);
            storeSaved(list);
            paint(i < 0);
        });
    }

    // ---------------------------------------------------------------- feedback: tabs, rating filter, topic chips
    var tabs = root.querySelectorAll('[data-pd-fbtab]');
    var lists = root.querySelectorAll('[data-pd-fblist]');
    var ratingSel = root.querySelector('[data-pd-fbrating]');
    var topics = Array.prototype.slice.call(root.querySelectorAll('[data-pd-fbtopic]'));

    function applyFilters() {
        var rating = ratingSel ? ratingSel.value : '';
        var active = topics.filter(function (t) { return t.getAttribute('aria-pressed') === 'true'; })
            .map(function (t) { return new RegExp(t.getAttribute('data-pd-fbtopic'), 'i'); });
        lists.forEach(function (list) {
            var shown = 0;
            list.querySelectorAll('.pd-fb').forEach(function (item) {
                var text = item.textContent;
                var ok = (!rating || item.getAttribute('data-sentiment') === rating) &&
                    active.every(function (rx) { return rx.test(text); });
                item.hidden = !ok;
                if (ok) shown++;
            });
            var empty = list.querySelector('[data-pd-fbempty]');
            var total = list.querySelectorAll('.pd-fb').length;
            if (empty) empty.hidden = !(total > 0 && shown === 0);
        });
    }
    tabs.forEach(function (tab) {
        tab.addEventListener('click', function () {
            var which = tab.getAttribute('data-pd-fbtab');
            tabs.forEach(function (t) {
                var on = t === tab;
                t.classList.toggle('active', on);
                t.setAttribute('aria-selected', on ? 'true' : 'false');
            });
            lists.forEach(function (l) { l.hidden = l.getAttribute('data-pd-fblist') !== which; });
        });
    });
    if (ratingSel) ratingSel.addEventListener('change', applyFilters);
    topics.forEach(function (t) {
        t.addEventListener('click', function () {
            t.setAttribute('aria-pressed', t.getAttribute('aria-pressed') === 'true' ? 'false' : 'true');
            applyFilters();
        });
    });
})();
