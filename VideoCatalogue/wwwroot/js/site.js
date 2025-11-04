
(function () {
    const sel = (q) => document.querySelector(q);

    function setStatus(message, kind = 'muted') {
        const status = sel('#statusMessage');
        if (!status) return;
        status.className = kind === 'error' ? 'ms-auto text-danger' : kind === 'success' ? 'ms-auto text-success' : 'ms-auto text-muted';
        status.textContent = message || '';
    }

    function toggleView(view) {
        const catalogue = sel('#catalogueSection');
        const upload = sel('#uploadSection');

        const btnCatalogue = sel('#btnCatalogue');
        const btnUpload = sel('#btnUpload');

        if (!catalogue || !upload) return;
        
        if (view === 'catalogue') {
            catalogue.classList.remove('d-none');
            upload.classList.add('d-none');

            btnCatalogue.classList.add('btn-primary');
            btnCatalogue.classList.remove('btn-outline-primary');
            btnUpload.classList.add('btn-outline-primary');
            btnUpload.classList.remove('btn-primary');
            loadMedia();
        } else {
            upload.classList.remove('d-none');
            catalogue.classList.add('d-none');

            btnUpload.classList.add('btn-primary');
            btnUpload.classList.remove('btn-outline-primary');
            btnCatalogue.classList.add('btn-outline-primary');
            btnCatalogue.classList.remove('btn-primary');
        }
    }

    async function loadMedia() {
        try {
            setStatus('Loading catalogue...');
            const res = await fetch('/api/media');
            if (!res.ok) throw new Error('Failed to load media');
            /** @type {{name:string,sizeBytes:number,url:string}[]} */
            const items = await res.json();
            console.log(items);
            renderMedia(items);
            setStatus('');
        } catch (e) {
            setStatus('Error loading catalogue', 'error');
        }
    }

    function formatBytes(bytes) {
        return `${(bytes / 1024).toFixed(2)} KB`;
    }

    function renderMedia(items) {
        const tbody = sel('#mediaTable tbody');
        if (!tbody) return;
        tbody.innerHTML = '';
        items.forEach(item => {
            const tr = document.createElement('tr');
            tr.innerHTML = `<td class="text-break">${item.name}</td><td class="text-end">${formatBytes(item.sizeBytes)}</td>`;
            tr.style.cursor = 'pointer';
            tr.addEventListener('click', () => play(item.url));
            tbody.appendChild(tr);
        });
    }

    function play(url) {
        const player = sel('#videoPlayer');
        if (!player) return;
        player.pause();
        player.src = url;
        player.load();
        player.play().catch(() => {});
    }

    async function doUpload() {
        const input = sel('#fileInput');
        const feedback = sel('#uploadFeedback');
        if (!input || !input.files || input.files.length === 0) {
            if (feedback) feedback.textContent = 'Please choose one or more files.';
            return;
        }

        const form = new FormData();
        for (const file of input.files) {
            if (!file.name.toLowerCase().endsWith('.mp4')) {
                if (feedback) feedback.textContent = 'Only .mp4 files are allowed.';
                return;
            }
            if (file.size > 209715200) { // 200MB
                if (feedback) feedback.textContent = `${file.name} exceeds 200MB limit.`;
                return;
            }
            form.append('files', file, file.name);
        }

        setStatus('Uploading...');
        if (feedback) feedback.textContent = '';
        try {
            const res = await fetch('/api/media', { method: 'POST', body: form });
            if (!res.ok) {
                const err = await safeJson(res);
                throw new Error(err?.message || 'Upload failed');
            }
            setStatus('Upload successful', 'success');
            input.value = '';
        } catch (e) {
            setStatus('Upload error', 'error');
            if (feedback) feedback.textContent = e.message || 'An error occurred.';
        }
    }

    async function safeJson(res) {
        try { return await res.json(); } catch { return null; }
    }

    function wireUp() {
        const btnCatalogue = sel('#btnCatalogue');
        const btnUpload = sel('#btnUpload');
        const btnDoUpload = sel('#btnDoUpload');
        if (btnCatalogue) btnCatalogue.addEventListener('click', () => toggleView('catalogue'));
        if (btnUpload) btnUpload.addEventListener('click', () => toggleView('upload'));
        if (btnDoUpload) btnDoUpload.addEventListener('click', doUpload);
        const initial = (window.VideoCatalogue && window.VideoCatalogue.initialView) || 'catalogue';
        toggleView(initial);
    }

    if (document.readyState === 'loading') {
        document.addEventListener('DOMContentLoaded', wireUp);
    } else {
        wireUp();
    }
})();
