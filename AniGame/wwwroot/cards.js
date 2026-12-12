// Восстановление выбранных фильтров
for (const select of document.querySelectorAll('select[data-selected]')) {
    const selected = select.dataset.selected.toLowerCase();

    const option = Array.from(select.options).find(
        item => item.value.toLowerCase() === selected
    );

    if (option) {
        select.value = option.value;
    }
}

// Сброс фильтров
const reset = document.querySelector('.reset-filters');

if (reset) {
    reset.addEventListener('click', () => {
        window.location.href = '/cards';
    });
}

// Копирование ссылки
for (const button of document.querySelectorAll(
    '.copy-link-filters:not([type="submit"]), .character-copy-link'
)) {
    button.addEventListener('click', async () => {
        try {
            await navigator.clipboard.writeText(window.location.href);
            alert('Link copied!');
        } catch {
            window.prompt('Copy this link:', window.location.href);
        }
    });
}