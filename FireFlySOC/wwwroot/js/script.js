// El CSS de ".sidebar.collapsed" ya existía por completo (íconos centrados,
// texto oculto, etc.), pero esta función nunca se escribió — por eso el botón
// del logo no hacía nada al hacer clic. Como la app recarga la página completa
// en cada navegación (no es una SPA), guardamos la preferencia en localStorage
// para que el sidebar no "salte" de vuelta a expandido en cada clic de menú.

function toggleSidebar(event) {
    if (event) event.stopPropagation();

    const sidebar = document.getElementById("sidebarMenu");
    if (!sidebar) return;

    sidebar.classList.toggle("collapsed");
    localStorage.setItem("firelysoc_sidebar_collapsed", sidebar.classList.contains("collapsed") ? "1" : "0");
}

// Restaurar el estado guardado apenas carga la página, antes de que el usuario
// note el "salto" de expandido a colapsado.
document.addEventListener("DOMContentLoaded", function () {
    const sidebar = document.getElementById("sidebarMenu");
    if (sidebar && localStorage.getItem("firelysoc_sidebar_collapsed") === "1") {
        sidebar.classList.add("collapsed");
    }
});
