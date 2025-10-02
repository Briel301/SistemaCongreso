document.querySelectorAll('form[id^="ConfirmDes-"]').forEach(form => {
    form.addEventListener('submit', function (e) {
        e.preventDefault();

        Swal.fire({
            title: "¿Está seguro que desea desactivar este registro?",
            text: "Al desactivar este registro, ya no podrá interactuar con él y si lo necesita activar deberá comunicarse con un rol superior",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Sí, desactivar",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                this.submit();
            }
        });
    });
});
