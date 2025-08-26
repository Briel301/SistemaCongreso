const ticketInput = document.getElementById('ticket');

ticketInput.addEventListener('input', function () {
    // eliminar guiones
    let value = this.value.replace(/-/g, '').toUpperCase();

    // insertar guin despues de 6 caracteres
    if (value.length > 6) {
        value = value.slice(0, 6) + '-' + value.slice(6, 12);
    }

    this.value = value;
});
