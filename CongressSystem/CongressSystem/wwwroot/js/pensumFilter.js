    document.getElementById("Facultad").addEventListener("change", function () {
        const idFacultad = this.value;
        fetch(`/Home/GetCarreras?idFacultad=${idFacultad}`)
            .then(res => res.json())
            .then(data => {
                   let carreraSelect = document.getElementById("Carrera");
                   carreraSelect.innerHTML = "<option disabled selected>Seleccione una carrera</option>";
                   data.forEach(c => {
                        carreraSelect.innerHTML += `<option value="${c.idCarrera}">${c.nombreCarrera}</option>`;
                   });
                carreraSelect.dispatchEvent(new Event("change"));
            });
    });

    document.getElementById("Carrera").addEventListener("change", function () {
        const idCarrera = this.value;
        fetch(`/Home/GetJornadas?idCarrera=${idCarrera}`)
            .then(res => res.json())
            .then(data => {
                    let jornadaSelect = document.getElementById("Jornada");
                    jornadaSelect.innerHTML = "<option disabled selected>Seleccione una jornada</option>";
                    data.forEach(j => {
                        jornadaSelect.innerHTML += `<option value="${j.idJornada}">${j.nombre}</option>`;
                    });
            });
    });