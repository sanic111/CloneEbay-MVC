(() => {
    const root = document.querySelector('[data-activity-server]');
    if (!root) return;
    const serverTime = Date.parse(root.dataset.activityServer);
    const started = performance.now();
    const deadlines = [...root.querySelectorAll('[data-activity-end]')];
    function tick() {
        const now = serverTime + (performance.now() - started);
        for (const el of deadlines) {
            const remaining = Math.ceil((Date.parse(el.dataset.activityEnd) - now) / 1000);
            if (!Number.isFinite(remaining)) { el.textContent = 'Unavailable'; continue; }
            if (remaining <= 0) { el.textContent = 'Ended - refresh status'; continue; }
            const d = Math.floor(remaining / 86400), h = Math.floor(remaining % 86400 / 3600);
            const m = Math.floor(remaining % 3600 / 60), s = remaining % 60;
            el.textContent = `${d ? `${d}d ` : ''}${h}h ${m}m ${s}s`;
        }
    }
    if (deadlines.length) { tick(); window.setInterval(tick, 1000); }
    for (const form of root.querySelectorAll('[data-activity-withdraw]')) {
        form.addEventListener('submit', e => {
            if (!window.confirm('Retract this pending offer? It will still count toward your offer limit.')) e.preventDefault();
        });
    }
})();
