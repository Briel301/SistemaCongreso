document.getElementById("ConfirmDelet").addEventListener('submit', function (e) {
    e.preventDefault();

    const form = this;

    Swal.fire({
        title: "¿Está seguro de eliminar este registro?",
        text: "Esta acción es irreversible y no podrá deshacerse.",
        icon: "warning",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sí, eliminar",
        cancelButtonText: "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            form.submit();
        }
    });
});
