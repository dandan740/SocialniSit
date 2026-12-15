document.addEventListener('DOMContentLoaded', function () {
    const themeToggle = document.querySelector('[data-theme-toggle]');
    if (!themeToggle) {
        return;
    }

    const rootElement = document.documentElement;

    function updateTheme(theme) {
        const isDark = theme === 'dark';
        rootElement.setAttribute('data-bs-theme', theme);
        themeToggle.setAttribute('aria-pressed', String(isDark));
        themeToggle.setAttribute('aria-label', isDark ? 'Svetlý režim' : 'Tmavý režim');
    }

    updateTheme(rootElement.getAttribute('data-bs-theme') === 'dark' ? 'dark' : 'light');

    themeToggle.addEventListener('click', function () {
        const nextTheme = rootElement.getAttribute('data-bs-theme') === 'dark' ? 'light' : 'dark';
        updateTheme(nextTheme);
        try {
            window.localStorage.setItem('socialnisit-theme', nextTheme);
        } catch (error) {
            console.warn('Motiv se nepodařilo uložit do úložiště.', error);
        }
    });
});
