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

    // Función para adaptar el ancho del sidebar dinámicamente al texto más largo
    function adjustSidebarWidth() {
        if (!sidebar) return;

        const isMobile = window.innerWidth <= 768;
        if (isMobile) {
            document.documentElement.style.removeProperty('--sidebar-width');
            return;
        }

        // Medir el texto más grande entre todas las opciones del sidebar
        const measureSpan = document.createElement('span');
        measureSpan.style.position = 'absolute';
        measureSpan.style.visibility = 'hidden';
        measureSpan.style.whiteSpace = 'nowrap';
        measureSpan.style.pointerEvents = 'none';
        measureSpan.style.left = '-9999px';
        measureSpan.style.top = '-9999px';
        document.body.appendChild(measureSpan);

        let maxRequiredWidth = 0;

        // 1. Medir cada opción del menú (enlaces a)
        const links = sidebar.querySelectorAll('ul > li > a');
        links.forEach(link => {
            const textSpan = link.querySelector('span');
            if (!textSpan) return;

            const text = textSpan.textContent.trim();
            if (!text) return;

            const computedStyle = window.getComputedStyle(link);
            measureSpan.style.font = computedStyle.font;
            measureSpan.style.fontSize = computedStyle.fontSize;
            measureSpan.style.fontWeight = computedStyle.fontWeight;
            measureSpan.style.fontFamily = computedStyle.fontFamily;
            measureSpan.style.letterSpacing = computedStyle.letterSpacing;
            measureSpan.textContent = text;

            const textWidth = measureSpan.getBoundingClientRect().width;
            // 24px (icono) + 20px (gap) + 24px (padding horizontal) + 16px (margen horizontal) + 16px (scrollbar) + 20px (holgura)
            const itemNeededWidth = textWidth + 120;
            if (itemNeededWidth > maxRequiredWidth) {
                maxRequiredWidth = itemNeededWidth;
            }
        });

        // 2. Medir encabezados y textos de rol (p)
        const headers = sidebar.querySelectorAll('ul > li > p');
        headers.forEach(p => {
            const clone = p.cloneNode(true);
            const hiddenSpans = clone.querySelectorAll('.mostrarNombre');
            hiddenSpans.forEach(s => s.remove());
            const text = clone.textContent.trim();
            if (!text) return;

            const computedStyle = window.getComputedStyle(p);
            measureSpan.style.font = computedStyle.font;
            measureSpan.style.fontSize = computedStyle.fontSize;
            measureSpan.style.fontWeight = computedStyle.fontWeight;
            measureSpan.style.fontFamily = computedStyle.fontFamily;
            measureSpan.style.letterSpacing = computedStyle.letterSpacing;
            measureSpan.textContent = text;

            const textWidth = measureSpan.getBoundingClientRect().width;
            // 16px (ms-3) + 16px (scrollbar) + 32px (holgura)
            const itemNeededWidth = textWidth + 64;
            if (itemNeededWidth > maxRequiredWidth) {
                maxRequiredWidth = itemNeededWidth;
            }
        });

        document.body.removeChild(measureSpan);

        // Ancho base mínimo (al menos 310px ~19.5rem)
        const minBaseWidth = 310;
        const finalWidth = Math.max(minBaseWidth, Math.ceil(maxRequiredWidth));

        document.documentElement.style.setProperty('--sidebar-width', `${finalWidth}px`);
    }

    // Nueva función para manejar el redimensionamiento de la ventana
    function handleResize() {
        const isMobile = window.innerWidth <= 768;

        if (!isMobile) {
            // Si la vista es de escritorio, nos aseguramos de que el overlay esté oculto
            overlay.classList.remove('active');
            // También nos aseguramos de que el sidebar no tenga la clase 'open'
            sidebar.classList.remove('open');
            adjustSidebarWidth();
        } else {
            // Si la vista es móvil, nos aseguramos de que la clase 'collapsed' se elimine,
            // ya que no se usa en móvil para la funcionalidad principal
            sidebar.classList.remove('collapsed');
            document.documentElement.style.removeProperty('--sidebar-width');
        }
    }

    // Eventos
    menuBtn.addEventListener('click', toggleSidebar);
    overlay.addEventListener('click', toggleSidebar);
    window.addEventListener('resize', handleResize);

    // Ejecutar al cargar la página para establecer el estado inicial correcto
    handleResize();
    adjustSidebarWidth();
    if (document.fonts && document.fonts.ready) {
        document.fonts.ready.then(adjustSidebarWidth);
    }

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