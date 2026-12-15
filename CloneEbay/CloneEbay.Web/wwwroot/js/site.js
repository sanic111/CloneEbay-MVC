// Product detail: click a thumbnail to change the main image.
document.addEventListener('click', function (e) {
    var thumb = e.target.closest('[data-gallery-thumb]');
    if (!thumb) return;
    var main = document.getElementById('mainImage');
    if (main) main.src = thumb.src;
    document.querySelectorAll('[data-gallery-thumb]').forEach(function (t) { t.classList.remove('active'); });
    thumb.classList.add('active');
});

// Profile: preview the chosen avatar before uploading.
document.addEventListener('change', function (e) {
    var input = e.target.closest('[data-avatar-input]');
    if (!input || !input.files || !input.files[0]) return;
    var preview = document.getElementById('avatarPreview');
    if (preview) preview.src = URL.createObjectURL(input.files[0]);
});
