// Small browser helpers called from Blazor through IJSRuntime.
window.pt = {
    get: key => { try { return localStorage.getItem(key); } catch { return null; } },
    set: (key, value) => localStorage.setItem(key, value),
    vibrate: () => { try { navigator.vibrate && navigator.vibrate([200, 100, 200]); } catch { } },
    scrollTo: id => document.getElementById(id)?.scrollIntoView({ block: 'start', behavior: 'smooth' }),
    // Ask the browser not to evict our data under storage pressure.
    persist: async () => {
        if (!navigator.storage || !navigator.storage.persist) return false;
        return (await navigator.storage.persisted()) || (await navigator.storage.persist());
    },
    download: (fileName, text) => {
        const url = URL.createObjectURL(new Blob([text], { type: 'application/json' }));
        const a = Object.assign(document.createElement('a'), { href: url, download: fileName });
        document.body.appendChild(a); a.click(); a.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    }
};
