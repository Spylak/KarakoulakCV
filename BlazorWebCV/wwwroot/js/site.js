window.site = {
    getTheme: function () {
        try { return localStorage.getItem('theme'); } catch (e) { return null; }
    },

    setTheme: function (value) {
        try { localStorage.setItem('theme', value); } catch (e) { /* private mode etc. */ }
        document.documentElement.setAttribute('data-theme', value);
    },

    systemPrefersDark: function () {
        return window.matchMedia('(prefers-color-scheme: dark)').matches;
    },

    // Waits for stylesheets, web fonts and images so the printed CV is complete.
    printWhenReady: async function () {
        const sheets = [...document.querySelectorAll('link[rel="stylesheet"]')]
            .filter(l => !l.sheet)
            .map(l => new Promise(r => { l.addEventListener('load', r, { once: true }); l.addEventListener('error', r, { once: true }); }));
        const images = [...document.images]
            .filter(i => !i.complete)
            .map(i => new Promise(r => { i.addEventListener('load', r, { once: true }); i.addEventListener('error', r, { once: true }); }));
        const timeout = new Promise(r => setTimeout(r, 4000));
        await Promise.race([Promise.all([...sheets, ...images, document.fonts ? document.fonts.ready : null]), timeout]);
        window.print();
    }
};

// Close the Blazor error bar.
document.addEventListener('click', function (e) {
    if (e.target && e.target.matches && e.target.matches('#blazor-error-ui .dismiss')) {
        document.getElementById('blazor-error-ui').style.display = 'none';
    }
});
