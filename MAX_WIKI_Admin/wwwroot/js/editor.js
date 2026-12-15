(function () {
    const holder = document.getElementById('editor');
    const hidden = document.getElementById('HtmlContent');

    if (!holder || !hidden || typeof Quill === 'undefined') return;

    const quill = new Quill('#editor', {
        theme: 'snow',
        placeholder: 'Напишите текст статьи…',
        modules: {
            toolbar: [
                [{ header: [1, 2, 3, false] }],
                ['bold', 'italic', 'underline', 'strike'],
                [{ color: [] }, { background: [] }],
                [{ list: 'ordered' }, { list: 'bullet' }],
                [{ align: [] }],
                ['blockquote', 'code-block'],
                ['link', 'image'],
                ['clean']
            ]
        }
    });

    if (hidden.value) {
        quill.root.innerHTML = hidden.value;
    }

    const form = holder.closest('form');
    if (form) {
        form.addEventListener('submit', function () {
            const empty = quill.getText().trim().length === 0 && !quill.root.querySelector('img');
            hidden.value = empty ? '' : quill.root.innerHTML;
        });
    }
})();
