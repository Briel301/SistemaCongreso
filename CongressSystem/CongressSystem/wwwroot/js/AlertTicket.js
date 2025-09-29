document.getElementById("CreateTicket").addEventListener('submit', function (e) {
    e.preventDefault();

    const form = this;

    Swal.fire({
        title: "¿Desea crear estos tickets?",
        text: "Después puede agregar más tickets si los necesita",
        icon: "question",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Si, Crear!"
    }).then((result) => {
        if (result.isConfirmed) {
            form.submit();
        }
    });
});