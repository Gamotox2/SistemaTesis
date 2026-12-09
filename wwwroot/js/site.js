// SistemaTesis - Funciones de Interfaz de Usuario y Usabilidad
document.addEventListener('DOMContentLoaded', function () {
    // 1. Inicialización automática SOLO de Toasts globales (TempData en _Layout)
    var toastElements = document.querySelectorAll('.toast-container-global .toast');
    toastElements.forEach(function (toastEl) {
        var toast = new bootstrap.Toast(toastEl);
        toast.show();
    });

    // 2. Inicialización de tooltips de Bootstrap
    var tooltipTriggerList = [].slice.call(document.querySelectorAll('[data-bs-toggle="tooltip"], [title]'));
    tooltipTriggerList.forEach(function (tooltipTriggerEl) {
        var title = tooltipTriggerEl.getAttribute('title');
        if (title && title.trim().length > 0 && !tooltipTriggerEl.classList.contains('select2-selection__rendered')) {
            if (tooltipTriggerEl.getAttribute('data-bs-toggle') === 'tooltip') {
                new bootstrap.Tooltip(tooltipTriggerEl);
            }
        }
    });
});