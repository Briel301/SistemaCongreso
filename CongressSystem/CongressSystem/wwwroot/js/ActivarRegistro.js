document.querySelectorAll('form[id^="ConfirmAct-"]').forEach(form => {
    form.addEventListener('submit', function (e) {
        e.preventDefault();

        Swal.fire({
            title: "¿Está seguro que desea activar este registro?",
            text: "Al activar este registro, este quedará disponible para realizar ciertas acciones dentro del sistema.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Sí, activar",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                this.submit();
            }
        });
    });
});
