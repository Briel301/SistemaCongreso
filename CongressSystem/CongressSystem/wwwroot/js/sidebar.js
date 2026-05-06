document.addEventListener('DOMContentLoaded', function () {
    const menuBtn = document.querySelector('.menu-container');
    const sidebar = document.querySelector('.sidebar');
    const overlay = document.querySelector('.overlay');
    const sidebarLinks = document.querySelectorAll('.sidebar a');
    const vistaCompartida = document.querySelector('.vistaCompartida');

    // Función para manejar el estado del sidebar
    function toggleSidebar() {
        const isMobile = window.innerWidth <= 768;

        if (isMobile) {
            sidebar.classList.toggle('open');
            overlay.classList.toggle('active');
            vistaCompartida.classList.toggle('activo');
        } else {
            // En desktop, simplemente colapsa/expande
            sidebar.classList.toggle('collapsed');
        }
    }

    // Nueva función para manejar el redimensionamiento de la ventana
    function handleResize() {
        const isMobile = window.innerWidth <= 768;

        if (!isMobile) {
            // Si la vista es de escritorio, nos aseguramos de que el overlay esté oculto
            overlay.classList.remove('active');
            // También nos aseguramos de que el sidebar no tenga la clase 'open'
            sidebar.classList.remove('open');
        } else {
            // Si la vista es móvil, nos aseguramos de que la clase 'collapsed' se elimine,
            // ya que no se usa en móvil para la funcionalidad principal
            sidebar.classList.remove('collapsed');
        }
    }

    // Eventos
    menuBtn.addEventListener('click', toggleSidebar);
    overlay.addEventListener('click', toggleSidebar);
    window.addEventListener('resize', handleResize);

    // Ejecutar al cargar la página para establecer el estado inicial correcto
    handleResize();

    // Código para marcar el link activo
    const currentPath = window.location.pathname.toLowerCase();

    // ... [El resto de tu código para marcar el enlace activo, que no necesita cambios] ...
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