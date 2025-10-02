document.addEventListener('DOMContentLoaded', function () {
    const menuBtn = document.querySelector('.menu-container');
    const sidebar = document.querySelector('.sidebar');
    const sidebarLinks = document.querySelectorAll('.sidebar a');
    const overlay = document.querySelector('.overlay'); // Seleccionamos el overlay

    function toggleSidebar() {
        const isMobile = window.innerWidth <= 768;

        if (isMobile) {
            // En móvil, usamos la clase 'open' para mostrar/ocultar
            sidebar.classList.remove('collapsed'); // Quitamos collapsed por si acaso
            sidebar.classList.toggle('open');
            overlay.classList.toggle('active');
        } else {
            // En desktop, usamos la clase 'collapsed'
            sidebar.classList.remove('open'); // Quitamos open por si acaso
            sidebar.classList.toggle('collapsed');
        }
    }

    // Evento para el botón del menú
    menuBtn.addEventListener('click', toggleSidebar);

    // Evento para cerrar el menú al hacer clic en el overlay
    overlay.addEventListener('click', toggleSidebar);


    // ---- TU CÓDIGO PARA MARCAR EL LINK ACTIVO (sin cambios) ---- //

    const currentPath = window.location.pathname.toLowerCase();

    sidebarLinks.forEach(link => {
        link.classList.remove('selected');
    });

    let selectedLink = null;

    sidebarLinks.forEach(link => {
        const linkHref = link.getAttribute('href').toLowerCase();

        if (linkHref !== '#' && linkHref !== '') {
            if (currentPath === linkHref) {
                selectedLink = link;
            } else if (currentPath.startsWith(linkHref)) {
                if (selectedLink === null || linkHref.length > selectedLink.getAttribute('href').length) {
                    selectedLink = link;
                }
            }
        }
    });

    if (currentPath === '/' || currentPath === '/home' || currentPath === '/home/index') {
        sidebarLinks.forEach(link => {
            const linkHref = link.getAttribute('href').toLowerCase();
            if (linkHref === '/' || linkHref === '/home/index') {
                selectedLink = link;
            }
        });
    }

    if (selectedLink) {
        selectedLink.classList.add('selected');
    }
});