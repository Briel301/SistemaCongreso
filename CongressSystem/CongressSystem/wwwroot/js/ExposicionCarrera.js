document.addEventListener('DOMContentLoaded', function () {
    const facultadSelect = document.getElementById('facultadSelect');
    const carreraSelect = document.getElementById('carreraSelect');
    const url = getCarrerasUrl;

    facultadSelect.addEventListener('change', function () {
        const facultadId = this.value;

        if (facultadId && facultadId != 0) {
            fetch(`${url}?facultadId=${facultadId}&idConferencia=${idConferencia}`)

                .then(response => response.json())
                .then(data => {
                    carreraSelect.innerHTML = '<option selected disabled value="0">Seleccione una carrera</option>';
                    data.forEach(c => {
                        const option = document.createElement('option');
                        option.value = c.idCarrera;
                        option.textContent = c.nombreCarrera;
                        carreraSelect.appendChild(option);
                    });
                })
                .catch(err => console.error('Error al cargar carreras:', err));
        } else {

            carreraSelect.innerHTML = '<option selected disabled value="0">Seleccione una carrera</option>';
        }
    });
});
