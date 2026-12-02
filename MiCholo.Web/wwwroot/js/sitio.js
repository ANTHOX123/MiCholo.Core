// Utilidades comunes a todas las pantallas
(function ($) {
    'use strict';

    // Token anti-CSRF en cada llamada AJAX (RNF-06)
    $.ajaxSetup({
        beforeSend: function (xhr) {
            xhr.setRequestHeader('RequestVerificationToken', $('#frmToken input[name=__RequestVerificationToken]').val());
        }
    });

    // Insignia de alertas de stock minimo (RF-12)
    var badge = $('#badgeAlertas');
    if (badge.length) {
        $.getJSON('/Home/AlertasStock', function (r) {
            if (r && r.cantidad > 0) { badge.text(r.cantidad).show(); }
        });
    }

    // Filtro rapido de tablas: <input data-filtro="#idTabla">
    $(document).on('input', 'input[data-filtro]', function () {
        var texto = $(this).val().toLowerCase();
        $($(this).data('filtro') + ' tbody tr').each(function () {
            $(this).toggle($(this).text().toLowerCase().indexOf(texto) !== -1);
        });
    });

    // Confirmacion antes de enviar formularios marcados con data-confirmar
    $(document).on('submit', 'form[data-confirmar]', function () {
        return window.confirm($(this).data('confirmar'));
    });

    window.MiCholo = {
        dinero: function (n) { return 'S/ ' + (Math.round(n * 100) / 100).toFixed(2); },
        mostrarMensaje: function (contenedor, texto, tipo) {
            $(contenedor).html('<div class="alert alert-' + tipo + '" role="alert"></div>').find('div').text(texto);
        }
    };
})(jQuery);
