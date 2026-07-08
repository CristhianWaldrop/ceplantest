// ---------- Toggle DNI / CE ----------
document.addEventListener('DOMContentLoaded', function () {
    var toggleButtons = document.querySelectorAll('.doc-toggle .btn-toggle');
    var tipoDocumentoInput = document.getElementById('TipoDocumento');

    toggleButtons.forEach(function (btn) {
        btn.addEventListener('click', function () {
            toggleButtons.forEach(function (b) { b.classList.remove('active'); });
            btn.classList.add('active');
            if (tipoDocumentoInput) {
                tipoDocumentoInput.value = btn.dataset.value;
            }
        });
    });

    // ---------- Mostrar / ocultar contraseña ----------
    var togglePasswordBtn = document.getElementById('togglePassword');
    var passwordInput = document.getElementById('Password');

    if (togglePasswordBtn && passwordInput) {
        togglePasswordBtn.addEventListener('click', function () {
            var isPassword = passwordInput.type === 'password';
            passwordInput.type = isPassword ? 'text' : 'password';
            togglePasswordBtn.classList.toggle('bi-eye');
            togglePasswordBtn.classList.toggle('bi-eye-slash');
        });
    }

    // ---------- Habilitar botón "Ingresar" solo si hay usuario y contraseña ----------
    var usuarioInput = document.getElementById('NombreUsuario');
    var btnIngresar = document.getElementById('btnIngresar');

    function actualizarEstadoBoton() {
        if (!usuarioInput || !passwordInput || !btnIngresar) return;
        var listo = usuarioInput.value.trim().length > 0 && passwordInput.value.trim().length > 0;
        btnIngresar.classList.toggle('enabled', listo);
    }

    if (usuarioInput) usuarioInput.addEventListener('input', actualizarEstadoBoton);
    if (passwordInput) passwordInput.addEventListener('input', actualizarEstadoBoton);
    actualizarEstadoBoton();

    // ---------- Aviso de sesión por expirar (inactividad) ----------
    var sessionDialog = document.getElementById('sessionDialog');
    if (sessionDialog) {
        var sessionMinutes = parseInt(document.body.dataset.sessionMinutes || '20', 10);
        var warningSeconds = parseInt(document.body.dataset.warningSeconds || '60', 10);
        var totalSeconds = sessionMinutes * 60;
        var countdownEl = document.getElementById('sessionCountdown');
        var btnExtender = document.getElementById('btnExtenderSesion');

        var secondsIdle = 0;
        var warningTimer = null;

        function mostrarAviso() {
            var restante = warningSeconds;
            countdownEl.textContent = restante;
            sessionDialog.style.display = 'flex';
            warningTimer = setInterval(function () {
                restante--;
                countdownEl.textContent = restante;
                if (restante <= 0) {
                    clearInterval(warningTimer);
                    window.location.href = '/Account/LogoutPorInactividad';
                }
            }, 1000);
        }

        function ocultarAviso() {
            sessionDialog.style.display = 'none';
            if (warningTimer) clearInterval(warningTimer);
        }

        function reiniciarInactividad() {
            secondsIdle = 0;
        }

        ['mousemove', 'mousedown', 'keydown', 'scroll', 'touchstart'].forEach(function (evt) {
            document.addEventListener(evt, reiniciarInactividad, { passive: true });
        });

        setInterval(function () {
            if (sessionDialog.style.display === 'flex') return;
            secondsIdle++;
            if (secondsIdle >= (totalSeconds - warningSeconds)) {
                mostrarAviso();
            }
        }, 1000);

        if (btnExtender) {
            btnExtender.addEventListener('click', function () {
                fetch('/Account/ExtendSession', { method: 'POST' })
                    .finally(function () {
                        reiniciarInactividad();
                        ocultarAviso();
                    });
            });
        }
    }
});
