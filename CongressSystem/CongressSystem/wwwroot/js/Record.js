document.addEventListener("DOMContentLoaded", function () {

    // Evitar doble envío de formulario
    const form = document.querySelector("form");
    const btnSubmit = document.getElementById("btnSubmit");

    if (form && btnSubmit) {
        form.addEventListener("submit", function () {
            btnSubmit.disabled = true;
            btnSubmit.innerText = "Registrando...";
        });
    }

    // Cargar las carreras según facultad
    const facultadSelect = document.getElementById('facultadSelect');
    const carreraSelect = document.getElementById('carreraSelect');

    if (facultadSelect && carreraSelect) {
        facultadSelect.addEventListener('change', function () {
            const facultadId = this.value;

            if (!facultadId) {
                carreraSelect.innerHTML = '<option value="" disabled selected>Seleccione una carrera</option>';
                return;
            }

            fetch(`${getCarrerasUrl}?facultadId=${facultadId}`)
                .then(response => response.json())
                .then(data => {
                    carreraSelect.innerHTML = '<option value="" disabled selected>Seleccione una carrera</option>';
                    data.forEach(carrera => {
                        const option = document.createElement('option');
                        option.value = carrera.idCarrera;
                        option.text = carrera.nombreCarrera;
                        carreraSelect.appendChild(option);
                    });
                })
                .catch(error => console.error('Error al cargar carreras:', error));
        });
    }
});
