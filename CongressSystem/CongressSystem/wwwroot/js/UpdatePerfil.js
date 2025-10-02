document.getElementById("UpdatePerfil").addEventListener('submit', function (e) {
    e.preventDefault();

    const form = this;
    const rol = form.dataset.rol;

    let mensaje = "";

    if (rol == "4") {
        mensaje = "⚠ Atención:\n\n" +
            "- Si cambia de carrera, sus cursos asignados se eliminarán y deberá reasignarlos nuevamente.\n" +
            "- Se realizarán asignaciones automáticas a sus conferencias correspondientes.\n\n" +
            "¿Desea continuar?";
    } else {
        mensaje = "¡Atención! Está a punto de actualizar su perfil. Asegúrese de que toda la información sea correcta antes de continuar."
    }

    Swal.fire({
        title: "¿Desea actualizar su perfil?",
        text: mensaje,
        icon: "question",
        showCancelButton: true,
        confirmButtonColor: "#3085d6",
        cancelButtonColor: "#d33",
        confirmButtonText: "Sí, actualizar mi perfil",
        cancelButtonText : "Cancelar"
    }).then((result) => {
        if (result.isConfirmed) {
            form.submit();
        }
    });
});

