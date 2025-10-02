$(document).ready(function () {
    $('#OrdenTabla').DataTable({
        paging: false,
        ordering: true,
        searching: false,
        info: false,
        lengthChange: false,
        autoWidth: false,
        ordering: true,
        columnDefs: [
            { targets: -1, orderable: false }
        ],
        dom: 't'
    });
});