function validarLibro() {
    const fields = [
        { input: document.querySelector('.js-titulo'), error: document.querySelector('.js-error-titulo') },
        { input: document.querySelector('.js-precio'), error: document.querySelector('.js-error-precio') },
        { input: document.querySelector('.js-stock'), error: document.querySelector('.js-error-stock') },
        { input: document.querySelector('.js-fecha'), error: document.querySelector('.js-error-fecha') },
        { input: document.querySelector('.js-categoria'), error: document.querySelector('.js-error-categoria') },
        { input: document.querySelector('.js-autor'), error: document.querySelector('.js-error-autor') }
    ];

    let esValido = true;

    fields.forEach(f => {
        if (f.input) f.input.classList.remove('is-invalid');
        if (f.error) f.error.classList.add('d-none');
    });

    fields.forEach(f => {
        const val = f.input.value.trim();

        if (val === "" || val === "0") {
            f.input.classList.add('is-invalid'); 
            f.error.classList.remove('d-none'); 
            esValido = false;
        }
    });

    return esValido;
}

function abrirModalEliminar(id) {
    const hiddenField = document.querySelector('[id$="hfIdEliminar"]');
    if (hiddenField) {
        hiddenField.value = id;
        var myModal = new bootstrap.Modal(document.getElementById('confirmDeleteModal'));
        myModal.show();
    }
}