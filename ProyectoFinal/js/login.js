// mostrar u ocultar la clave
(function () {
    'use strict';
    document.querySelectorAll('[data-pw-toggle]').forEach(function (btn) {
        var input = document.getElementById(btn.getAttribute('aria-controls'));
        if (!input) return;
        btn.addEventListener('click', function () {
            var mostrar = input.type === 'password';
            input.type = mostrar ? 'text' : 'password';
            btn.setAttribute('aria-pressed', String(mostrar));
            btn.setAttribute('aria-label', mostrar ? 'Ocultar clave' : 'Mostrar clave');
        });
    });
})();
