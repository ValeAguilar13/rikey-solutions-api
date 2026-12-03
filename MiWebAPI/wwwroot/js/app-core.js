(function protegerRuta() {
    const ruta = window.location.pathname.toLowerCase();
    const esLogin = ruta.endsWith('/login.html') || ruta.endsWith('login.html');
    const sesion = sessionStorage.getItem('rikey_sesion');

    if (!sesion && !esLogin) {
        window.location.replace('login.html');
        return;
    }

    if (sesion && esLogin) {
        window.location.replace('menu.html');
    }
})();

const RikeyApp = {
    obtenerSesion() {
        const raw = sessionStorage.getItem('rikey_sesion');
        if (!raw) return null;
        try {
            return JSON.parse(raw);
        } catch {
            sessionStorage.removeItem('rikey_sesion');
            return null;
        }
    },

    guardarSesion(datosUsuario) {
        sessionStorage.setItem('rikey_sesion', JSON.stringify(datosUsuario));
    },

    cerrarSesion() {
        sessionStorage.removeItem('rikey_sesion');
        sessionStorage.clear();
        window.location.replace('login.html');
    },

    notificar(tipo, titulo, mensaje) {
        let contenedor = document.getElementById('rikeyToastContainer');
        if (!contenedor) {
            contenedor = document.createElement('div');
            contenedor.id = 'rikeyToastContainer';
            contenedor.className = 'toast-container position-fixed top-0 end-0 p-3';
            contenedor.style.zIndex = '1090';
            document.body.appendChild(contenedor);
        }

        const colores = {
            exito: 'border-success text-bg-dark',
            error: 'border-danger text-bg-dark',
            advertencia: 'border-warning text-bg-dark',
            info: 'border-info text-bg-dark'
        };
        const iconos = {
            exito: 'bi-check-circle-fill text-success',
            error: 'bi-x-octagon-fill text-danger',
            advertencia: 'bi-exclamation-triangle-fill text-warning',
            info: 'bi-info-circle-fill text-info'
        };

        const toastEl = document.createElement('div');
        toastEl.className = `toast align-items-center border ${colores[tipo] || colores.info} shadow-lg`;
        toastEl.setAttribute('role', 'alert');
        toastEl.innerHTML = `
            <div class="d-flex">
                <div class="toast-body">
                    <div class="fw-bold mb-1"><i class="bi ${iconos[tipo] || iconos.info} me-1"></i> ${titulo}</div>
                    <div class="small opacity-90">${mensaje}</div>
                </div>
                <button type="button" class="btn-close btn-close-white me-2 m-auto" data-bs-dismiss="toast"></button>
            </div>
        `;

        contenedor.appendChild(toastEl);
        const toast = new bootstrap.Toast(toastEl, { delay: 4500 });
        toast.show();
        toastEl.addEventListener('hidden.bs.toast', () => toastEl.remove());
    },

    async ejecutarConBoton(boton, textoCarga, tareaAsync) {
        if (!boton) return await tareaAsync();
        const htmlOriginal = boton.innerHTML;
        boton.disabled = true;
        boton.innerHTML = `<span class="spinner-border spinner-border-sm me-2" role="status"></span>${textoCarga}`;
        try {
            return await tareaAsync();
        } finally {
            boton.disabled = false;
            boton.innerHTML = htmlOriginal;
        }
    },

    async apiFetch(url, opciones = {}) {
        let respuesta;
        try {
            respuesta = await fetch(url, {
                headers: { 'Content-Type': 'application/json', ...(opciones.headers || {}) },
                ...opciones
            });
        } catch {
            throw new Error('API no disponible. Verifica tu conexión o el estado del servidor.');
        }

        let data = null;
        const texto = await respuesta.text();
        if (texto) {
            try {
                data = JSON.parse(texto);
            } catch {
                data = { mensaje: texto };
            }
        }

        if (!respuesta.ok) {
            throw new Error(data?.mensaje || `Error regresado por la API (Código ${respuesta.status}).`);
        }

        return data;
    }
};