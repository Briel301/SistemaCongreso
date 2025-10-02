document.querySelectorAll('form[id^="ConfirmRes-"]').forEach(form => {
    form.addEventListener('submit', function (e) {
        e.preventDefault();

        Swal.fire({
            title: "¿Está seguro que desea restablecer la contraseña de este usuario?",
            text: "Después de realizar esta acción, se enviarán las nuevas credenciales al usuario por correo electrónico.",
            icon: "warning",
            showCancelButton: true,
            confirmButtonColor: "#3085d6",
            cancelButtonColor: "#d33",
            confirmButtonText: "Sí, restablecer",
            cancelButtonText: "Cancelar"
        }).then((result) => {
            if (result.isConfirmed) {
                this.submit();
            }
        });
    });
});
