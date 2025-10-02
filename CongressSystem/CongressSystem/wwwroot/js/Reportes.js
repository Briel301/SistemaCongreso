document.addEventListener("DOMContentLoaded", function () {
    const facultadSelect = document.getElementById('facultadSelect');
    const carreraSelect = document.getElementById('carreraSelect');
    const jornadaSelect = document.getElementById('jornadaSelect');
    const semestreSelect = document.getElementById('semestreSelect');
    const cursoSelect = document.getElementById('cursoSelect'); 

    // Facultades → Carreras
    if (facultadSelect && carreraSelect) {
        facultadSelect.addEventListener('change', function () {
            const facultadId = this.value;

            carreraSelect.innerHTML = '<option value="" disabled selected>Seleccione una carrera</option>';
            jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>';
            semestreSelect.innerHTML = '<option value="" disabled selected>Seleccione un semestre</option>';
            cursoSelect.innerHTML = '<option value="" disabled selected>Seleccione un curso</option>'; 

            if (!facultadId) return;

            fetch(`${getCarrerasUrl}?facultadId=${facultadId}`)
                .then(r => r.json())
                .then(data => {
                    data.forEach(carrera => {
                        const option = document.createElement('option');
                        option.value = carrera.idCarrera;
                        option.text = carrera.nombreCarrera;
                        carreraSelect.appendChild(option);
                    });
                });
        });
    }

    // Carreras → Jornadas
    if (carreraSelect && jornadaSelect) {
        carreraSelect.addEventListener('change', function () {
            const carreraId = this.value;

            jornadaSelect.innerHTML = '<option value="" disabled selected>Seleccione una jornada</option>';
            semestreSelect.innerHTML = '<option value="" disabled selected>Seleccione un semestre</option>';
            cursoSelect.innerHTML = '<option value="" disabled selected>Seleccione un curso</option>';

            if (!carreraId) return;

            fetch(`${getJornadasUrl}?carreraId=${carreraId}`)
                .then(r => r.json())
                .then(data => {
                    data.forEach(jornada => {
                        const option = document.createElement('option');
                        option.value = jornada.idJornada;
                        option.text = jornada.nombreJornada;
                        jornadaSelect.appendChild(option);
                    });
                });
        });
    }

    // Jornadas y Carreras → Semestres
    if (jornadaSelect && semestreSelect) {
        jornadaSelect.addEventListener('change', function () {
            const carreraId = carreraSelect.value;
            const jornadaId = this.value;

            semestreSelect.innerHTML = '<option value="" disabled selected>Seleccione un semestre</option>';
            cursoSelect.innerHTML = '<option value="" disabled selected>Seleccione un curso</option>';

            if (!carreraId || !jornadaId) return;

            fetch(`${getSemestresUrl}?carreraId=${carreraId}&jornadaId=${jornadaId}`)
                .then(r => r.json())
                .then(data => {
                    data.forEach(semestre => {
                        const option = document.createElement('option');
                        option.value = semestre.idSemestre; 
                        option.text = semestre.nombreSemestre;
                        semestreSelect.appendChild(option);
                    });
                });
        });
    }

    // Semestre → Cursos
    if (semestreSelect && cursoSelect) {
        semestreSelect.addEventListener('change', function () {
            const pensumId = this.value;

            cursoSelect.innerHTML = '<option value="" disabled selected>Seleccione un curso</option>';

            if (!pensumId) return;

            fetch(`${getCursosUrl}?pensumId=${pensumId}`)
                .then(r => r.json())
                .then(data => {
                    console.log("Cursos recibidos:", data);
                    data.forEach(curso => {
                        const option = document.createElement('option');
                        option.value = curso.idCurso;
                        option.text = curso.nombreCurso;
                        cursoSelect.appendChild(option);
                    });
                });
        });
    }
});
