// ---------- product detail: click a thumbnail to change the main image ----------
document.addEventListener('click', function (e) {
    var thumb = e.target.closest('[data-gallery-thumb]');
    if (!thumb) return;
    var main = document.getElementById('mainImage');
    if (main) main.src = thumb.src;
    document.querySelectorAll('[data-gallery-thumb]').forEach(function (t) { t.classList.remove('active'); });
    thumb.classList.add('active');
});

// ---------- profile: preview the chosen avatar before uploading ----------
document.addEventListener('change', function (e) {
    var input = e.target.closest('[data-avatar-input]');
    if (!input || !input.files || !input.files[0]) return;
    var preview = document.getElementById('avatarPreview');
    if (preview) preview.src = URL.createObjectURL(input.files[0]);
});

// ---------- home: hero carousel pause / play button ----------
document.addEventListener('click', function (e) {
    var btn = e.target.closest('[data-hero-toggle]');
    if (!btn) return;
    var el = document.getElementById('heroCarousel');
    if (!el || typeof bootstrap === 'undefined') return;

    var carousel = bootstrap.Carousel.getOrCreateInstance(el);
    var paused = btn.classList.toggle('is-paused');
    if (paused) carousel.pause(); else carousel.cycle();

    btn.querySelector('.icon-pause').classList.toggle('d-none', paused);
    btn.querySelector('.icon-play').classList.toggle('d-none', !paused);
});

// ---------- home: "Today's Deals" scroll arrows ----------
document.addEventListener('click', function (e) {
    var btn = e.target.closest('[data-scroll]');
    if (!btn) return;
    var track = document.getElementById(btn.getAttribute('data-target'));
    if (!track) return;
    track.scrollBy({ left: Number(btn.getAttribute('data-scroll')) * track.clientWidth * 0.9, behavior: 'smooth' });
});

// ---------- home: heart buttons (saved on this device only) ----------
(function () {
    var KEY = 'cloneebay.watchlist';

    function load() {
        try { return JSON.parse(localStorage.getItem(KEY) || '[]'); } catch (err) { return []; }
    }
    function save(list) {
        try { localStorage.setItem(KEY, JSON.stringify(list)); } catch (err) { /* storage blocked: keep working */ }
    }
    function paint(btn, on) {
        btn.classList.toggle('active', on);
        btn.setAttribute('aria-pressed', on ? 'true' : 'false');
    }

    document.addEventListener('DOMContentLoaded', function () {
        var saved = load();
        document.querySelectorAll('[data-heart]').forEach(function (btn) {
            paint(btn, saved.indexOf(btn.getAttribute('data-heart')) >= 0);
        });
    });

    document.addEventListener('click', function (e) {
        var btn = e.target.closest('[data-heart]');
        if (!btn) return;
        e.preventDefault();
        var id = btn.getAttribute('data-heart');
        var list = load();
        var index = list.indexOf(id);
        if (index >= 0) list.splice(index, 1); else list.push(id);
        save(list);
        paint(btn, index < 0);
    });
})();
