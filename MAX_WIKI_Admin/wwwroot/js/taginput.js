(function () {
    const root = document.querySelector('[data-tag-input]');
    if (!root) return;

    const container = root.querySelector('[data-tag-container]');
    const field = root.querySelector('[data-tag-input-field]');
    const hidden = document.querySelector('[data-tags-hidden]');
    const form = root.closest('form');

    if (!container || !field || !hidden) return;

    let tags = (hidden.value || '')
        .split(',')
        .map(function (tag) { return tag.trim(); })
        .filter(Boolean);

    function render() {
        container.querySelectorAll('.tag-chip').forEach(function (chip) { chip.remove(); });

        tags.forEach(function (tag, index) {
            const chip = document.createElement('span');
            chip.className = 'tag-chip tag-chip-removable';
            chip.textContent = tag;

            const remove = document.createElement('button');
            remove.type = 'button';
            remove.className = 'tag-chip-remove';
            remove.setAttribute('aria-label', 'Удалить тег ' + tag);
            remove.textContent = '×';
            remove.addEventListener('click', function () {
                tags.splice(index, 1);
                render();
            });

            chip.appendChild(remove);
            container.insertBefore(chip, field);
        });

        hidden.value = tags.join(', ');
    }

    function addTag(value) {
        const tag = value.trim().replace(/,$/, '').trim();
        field.value = '';
        if (!tag) return;
        if (tags.length >= 20) return;
        if (tags.some(function (existing) { return existing.toLowerCase() === tag.toLowerCase(); })) return;

        tags.push(tag);
        render();
    }

    field.addEventListener('keydown', function (event) {
        if (event.key === 'Tab' || event.key === 'Enter' || event.key === ',') {
            event.preventDefault();
            addTag(field.value);
            return;
        }

        if (event.key === 'Backspace' && field.value === '' && tags.length > 0) {
            event.preventDefault();
            tags.pop();
            render();
        }
    });

    field.addEventListener('blur', function () {
        if (field.value.trim()) addTag(field.value);
    });

    if (form) {
        form.addEventListener('submit', function () {
            if (field.value.trim()) addTag(field.value);
            hidden.value = tags.join(', ');
        });
    }

    render();
})();
