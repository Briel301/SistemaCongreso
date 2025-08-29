// ConfirmDelete.js
document.querySelectorAll('form[id^="ConfirmDelet-"]').forEach(form => {
    form.addEventListener('submit', function (e) {
        e.preventDefault();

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
                this.submit();
            }
        });
    });
});