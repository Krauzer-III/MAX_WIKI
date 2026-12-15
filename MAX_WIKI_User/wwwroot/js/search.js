(function () {
    const input = document.getElementById('searchInput');
    const results = document.getElementById('searchResults');
    const count = document.getElementById('resultCount');
    const heading = document.getElementById('listHeading');

    if (!input || !results) return;

    let timer = null;
    let controller = null;

    async function run() {
        const query = input.value.trim();

        if (controller) controller.abort();
        controller = new AbortController();

        try {
            const response = await fetch('/Home/Search?q=' + encodeURIComponent(query), {
                signal: controller.signal,
                headers: { 'X-Requested-With': 'fetch' }
            });

            if (!response.ok) return;

            results.innerHTML = await response.text();

            const cards = results.querySelectorAll('.article-card').length;
            if (count) count.textContent = String(cards);
            if (heading) heading.textContent = query ? 'Результаты поиска' : 'Все статьи';
        } catch (error) {
            if (error.name !== 'AbortError') console.error(error);
        }
    }

    input.addEventListener('input', function () {
        clearTimeout(timer);
        timer = setTimeout(run, 220);
    });
})();
