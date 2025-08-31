document.addEventListener("DOMContentLoaded", function () {

    // Botón de envío
    const btnSubmit = $('#btnSubmit');

    // Evitar doble envío de formulario solo si es válido (jQuery Validation)
    $('form').on('submit', function (e) {
        if ($(this).valid()) {
            btnSubmit.prop('disabled', true);
            btnSubmit.text('Registrando...');
        } else {
            e.preventDefault(); // evita envío si hay errores
        }
    });

    // Selects
    const facultadSelect = document.getElementById('facultadSelect');
    const carreraSelect = document.getElementById('carreraSelect');
    const jornadaSelect = document.getElementById('jornadaSelect');

    // Cargar las carreras según facultad
    if (facultadSelect && carreraSelect) {
        facultadSelect.addEventListener('change', function () {
            const facultadId = this.value;

            if (!facultadId) {
                carreraSelect.innerHTML = '<option value="" disabled selected>Seleccione una carrera</option>';
                jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>';
                return;
            }

            fetch(`${getCarrerasUrl}?facultadId=${facultadId}`)
                .then(response => response.json())
                .then(data => {
                    carreraSelect.innerHTML = '<option value="" disabled selected>Seleccione una carrera</option>';
                    jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>'; // limpiar jornadas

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

    // Cargar las jornadas según carrera
    if (carreraSelect && jornadaSelect) {
        carreraSelect.addEventListener('change', function () {
            const carreraId = this.value;

            if (!carreraId) {
                jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>';
                return;
            }

            fetch(`${getJornadasUrl}?carreraId=${carreraId}`)
                .then(response => response.json())
                .then(data => {
                    jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>';

                    data.forEach(jornada => {
                        const option = document.createElement('option');
                        option.value = jornada.idJornada;
                        option.text = jornada.nombreJornada;
                        jornadaSelect.appendChild(option);
                    });
                })
                .catch(error => console.error('Error al cargar jornadas:', error));
        });
    }

});
