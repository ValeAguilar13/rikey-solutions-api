// Usamos "usuario" como clave para coincidir con el login y localStorage para mantener sesión al abrir nuevas pestañas
const SESSION_KEY = "usuario";

function obtenerUsuario() {
    const valor = localStorage.getItem(SESSION_KEY);
    try {
        return valor ? JSON.parse(valor) : null;
    } catch {
        localStorage.removeItem(SESSION_KEY);
        return null;
    }
}

function protegerPagina() {
    if (!obtenerUsuario()) {
        window.location.replace("login.html");
    }
}

function mostrarUsuario(elementId) {
    const usuario = obtenerUsuario();
    const elemento = document.getElementById(elementId);
    if (usuario && elemento) {
        // Muestra el nombre devuelto por tu API C# (idUsuario, nombre, correo)
        elemento.textContent = usuario.nombre || usuario.correo;
    }
}

function cerrarSesion() {
    localStorage.removeItem(SESSION_KEY);
    window.location.replace("login.html");
}