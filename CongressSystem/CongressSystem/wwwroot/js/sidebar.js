const menuBtn = document.querySelector('.menu-container');
const sidebar = document.querySelector('.sidebar');
const sidebarLinks = document.querySelectorAll('.sidebar a');

// Toggle del sidebar
menuBtn.addEventListener('click', function () {
    sidebar.classList.toggle('collapsed');
});

window.addEventListener('load', function () {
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