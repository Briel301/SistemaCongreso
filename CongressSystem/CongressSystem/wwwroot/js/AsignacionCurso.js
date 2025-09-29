document.getElementById("semestre").addEventListener("change", function () {
    var idSemestre = this.value;

    fetch('/Alumno/ObtenerJornadas?idSemestre=' + idSemestre)
        .then(response => response.json())
        .then(data => {
            var selectJornada = document.getElementById("jornada");
            selectJornada.innerHTML = '<option selected disabled>Seleccione una jornada</option>';

            document.getElementById("curso").innerHTML = '<option selected disabled>Seleccione un curso</option>';

            data.forEach(c => {
                var option = document.createElement("option");
                option.value = c.idPensum;
                option.text = c.nombreJornada;
                selectJornada.add(option);
            });
        });
});

document.getElementById("jornada").addEventListener("change", function () {
    var idPensum = this.value;

    fetch('/Alumno/ObtenerCursos?idPensum=' + idPensum)
        .then(response => response.json())
        .then(data => {
            var selectCurso = document.getElementById("curso");
            selectCurso.innerHTML = '<option selected disabled>Seleccione un curso</option>';

            data.forEach(c => {
                var option = document.createElement("option");
                option.value = c.idDetallePensum;
                option.text = c.nombreCurso;
                selectCurso.add(option);
            });
        });
});