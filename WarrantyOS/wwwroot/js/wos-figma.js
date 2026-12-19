// Scripts صغيرة للصفحات الجديدة (Products cards / QR Code / فورم الصورة). كلها اختيارية ومحمية من null.
(function () {
    // 1) رفع صورة المنتج من الكارت أول ما المستخدم يختار ملف
    document.querySelectorAll('input[data-autosubmit]').forEach(input => {
        input.addEventListener('change', () => {
            if (!input.files.length) return;
            if (input.files[0].size > 3 * 1024 * 1024) { alert('Image is too large. Maximum size is 3 MB.'); input.value = ''; return; }
            input.form.submit();
        });
    });

    // 2) فلتر كروت Products
    const seg = document.querySelectorAll('.fg-seg button');
    const cards = document.querySelectorAll('#productGrid .fg-product');
    const none = document.getElementById('noMatch');
    seg.forEach(btn => btn.addEventListener('click', () => {
        seg.forEach(b => b.classList.toggle('on', b === btn));
        const f = btn.dataset.filter;
        let shown = 0;
        cards.forEach(c => { const ok = f === 'all' || c.dataset.state === f; c.hidden = !ok; if (ok) shown++; });
        if (none) none.hidden = shown !== 0;
    }));

    // 3) معاينة الصورة في فورم Add/Edit Product
    document.querySelectorAll('[data-imgpick]').forEach(box => {
        const input = box.querySelector('input[type=file]');
        const img = box.querySelector('[data-preview]');
        const ph = box.querySelector('[data-placeholder]');
        input?.addEventListener('change', () => {
            const file = input.files[0];
            if (!file) return;
            if (file.size > 3 * 1024 * 1024) { alert('Image is too large. Maximum size is 3 MB.'); input.value = ''; return; }
            img.src = URL.createObjectURL(file);
            img.hidden = false;
            if (ph) ph.hidden = true;
        });
    });

    // 4) QR page: نسخ اللينك / مشاركة / طباعة
    const flash = (el, text) => {
        const old = el.innerHTML; el.innerHTML = '<i class="bi bi-check2"></i> ' + text;
        setTimeout(() => { el.innerHTML = old; }, 1600);
    };
    document.querySelectorAll('[data-copy]').forEach(btn => btn.addEventListener('click', async () => {
        try { await navigator.clipboard.writeText(btn.dataset.copy); flash(btn, 'COPIED'); }
        catch { window.prompt('Copy this link:', btn.dataset.copy); }
    }));
    const share = document.getElementById('shareLink');
    share?.addEventListener('click', async () => {
        const url = share.dataset.shareUrl, title = share.dataset.shareTitle;
        try {
            if (navigator.share) await navigator.share({ title, url });
            else { await navigator.clipboard.writeText(url); flash(share, ''); }
        } catch { /* المستخدم لغى المشاركة */ }
    });
    document.getElementById('printLabel')?.addEventListener('click', () => {
        document.body.classList.add('printing-qr');
        window.print();
    });
    window.addEventListener('afterprint', () => document.body.classList.remove('printing-qr'));
})();
