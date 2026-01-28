function validarAutor() {
    const inputNombre = document.querySelector('.js-nombre');
    const inputEdad = document.querySelector('.js-edad');
    const inputNacionalidad = document.querySelector('.js-nacionalidad');
    const errorNombre = document.querySelector('.js-error-nombre');
    const errorNacionalidad = document.querySelector('.js-error-nacionalidad');
    const errorEdad = document.querySelector('.js-error-edad');

    let esValido = true;

    errorNombre.classList.add('d-none');
    errorNacionalidad.classList.add('d-none');
    inputNombre.classList.remove('is-invalid');
    inputEdad.classList.remove('is-invalid');
    inputNacionalidad.classList.remove('is-invalid');
    errorEdad.classList.remove('is-invalid');

    if (inputNombre.value.trim() === "") {
        errorNombre.classList.remove('d-none');
        inputNombre.classList.add('is-invalid');
        esValido = false;
    }

    if (inputNacionalidad.value.trim() === "") {
        errorNacionalidad.classList.remove('d-none');
        inputNacionalidad.classList.add('is-invalid');
        esValido = false;
    }

    return esValido;
}

function abrirModalEliminar(id) {

    document.querySelector('[id$="hfIdEliminar"]').value = id;

    var myModal = new bootstrap.Modal(document.getElementById('confirmDeleteModal'));
    myModal.show();
}

function pageLoad() {

    console.log("UpdatePanel actualizado y JS listo.");
}