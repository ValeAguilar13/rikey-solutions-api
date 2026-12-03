// URL de la API de Usuarios (asegúrate de incluir config.js en tu HTML si usas URL absoluta, o usa la relativa '/api/Usuario')
const API_URL = typeof API_URL !== "undefined" ? `${API_URL}/Usuario` : "/api/Usuario";

// Elementos del DOM
const formulario = document.getElementById("formUsuario") || document.getElementById("formEmpleado");
const tabla = document.getElementById("tablaUsuarios") || document.getElementById("tablaEmpleados");
const filtro = document.getElementById("txtFiltro");
const mensaje = document.getElementById("mensaje");
const sinResultados = document.getElementById("sinResultados");
const tituloFormulario = document.getElementById("tituloFormulario");
const btnGuardar = document.getElementById("btnGuardar");
const btnCancelar = document.getElementById("btnCancelar");
const btnRecargar = document.getElementById("btnRecargar");

let usuarios = [];

// Eventos iniciales
document.addEventListener("DOMContentLoaded", obtenerUsuarios);
formulario.addEventListener("submit", guardarUsuario);
if (filtro) filtro.addEventListener("input", aplicarFiltro);
if (btnCancelar) btnCancelar.addEventListener("click", limpiarFormulario);
if (btnRecargar) btnRecargar.addEventListener("click", obtenerUsuarios);

// Helper para realizar peticiones HTTP
async function solicitar(url, opciones = {}) {
    const respuesta = await fetch(url, opciones);

    if (!respuesta.ok) {
        const detalle = await respuesta.text();
        throw new Error(detalle || `Error HTTP ${respuesta.status}`);
    }

    if (respuesta.status === 204) {
        return null;
    }

    return respuesta.json();
}

// ==========================================
// 1. OBTENER Y LISTAR USUARIOS (GET)
// ==========================================
async function obtenerUsuarios() {
    cambiarEstadoCarga(true);

    try {
        const data = await solicitar(API_URL);
        // Soporta si la API responde una lista directa o envuelta en RespuestaOperacion
        usuarios = Array.isArray(data) ? data : (data.objeto || []);
        aplicarFiltro();
    } catch (error) {
        mostrarMensaje(
            "No fue posible consultar la API. Confirma que el proyecto .NET se encuentre ejecutándose.",
            "danger"
        );
        console.error(error);
    } finally {
        cambiarEstadoCarga(false);
    }
}

function mostrarUsuarios(lista) {
    tabla.innerHTML = "";
    if (sinResultados) sinResultados.classList.toggle("d-none", lista.length > 0);

    lista.forEach((usuario) => {
        const id = usuario.idUsuario || usuario.id;
        const fila = document.createElement("tr");
        fila.innerHTML = `
      <td>${id}</td>
      <td>${escaparHtml(usuario.nombre)}</td>
      <td>${escaparHtml(usuario.correo)}</td>
      <td class="text-center acciones">
        <button class="btn btn-sm btn-outline-primary" data-accion="editar" data-id="${id}">Editar</button>
        <button class="btn btn-sm btn-outline-danger" data-accion="eliminar" data-id="${id}">Eliminar</button>
      </td>`;
        tabla.appendChild(fila);
    });
}

// Evento delegado para botones de Editar y Eliminar en la tabla
tabla.addEventListener("click", (evento) => {
    const boton = evento.target.closest("button[data-accion]");
    if (!boton) return;

    const id = Number(boton.dataset.id);
    if (boton.dataset.accion === "editar") cargarUsuario(id);
    if (boton.dataset.accion === "eliminar") eliminarUsuario(id);
});

// ==========================================
// 2. CARGAR USUARIO PARA EDICIÓN
// ==========================================
async function cargarUsuario(id) {
    try {
        const usuario = await solicitar(`${API_URL}/${id}`);

        document.getElementById("idUsuario").value = usuario.idUsuario || usuario.id;
        document.getElementById("nombre").value = usuario.nombre ?? "";
        document.getElementById("correo").value = usuario.correo ?? "";
        document.getElementById("contrasena").value = usuario.contrasena ?? "";

        tituloFormulario.textContent = "Editar usuario";
        btnGuardar.textContent = "Actualizar";
        if (btnCancelar) btnCancelar.classList.remove("d-none");
        formulario.scrollIntoView({ behavior: "smooth", block: "start" });
    } catch (error) {
        mostrarMensaje("No fue posible obtener la información del usuario.", "danger");
        console.error(error);
    }
}

// ==========================================
// 3. GUARDAR / ACTUALIZAR USUARIO (POST / PUT)
// ==========================================
async function guardarUsuario(evento) {
    evento.preventDefault();

    if (!formulario.checkValidity()) {
        formulario.classList.add("was-validated");
        return;
    }

    const usuario = leerFormulario();
    const esNuevo = usuario.idUsuario === 0;

    try {
        btnGuardar.disabled = true;
        btnGuardar.textContent = esNuevo ? "Guardando..." : "Actualizando...";

        const urlEndpoint = esNuevo ? API_URL : `${API_URL}/${usuario.idUsuario}`;
        const resultado = await solicitar(urlEndpoint, {
            method: esNuevo ? "POST" : "PUT",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify(usuario)
        });

        if (resultado && resultado.isSuccess === false) {
            throw new Error(`Error ${resultado.numeroError}: ${resultado.respuesta}`);
        }

        const msj = resultado?.respuesta || (esNuevo ? "Usuario creado con éxito" : "Usuario actualizado con éxito");
        mostrarMensaje(msj, "success");
        limpiarFormulario();
        await obtenerUsuarios();
    } catch (error) {
        mostrarMensaje(error.message || "No fue posible guardar la información.", "danger");
        console.error(error);
    } finally {
        btnGuardar.disabled = false;
        btnGuardar.textContent = document.getElementById("idUsuario").value === "0" ? "Guardar" : "Actualizar";
    }
}

// ==========================================
// 4. ELIMINAR USUARIO (DELETE)
// ==========================================
async function eliminarUsuario(id) {
    const usuario = usuarios.find((item) => (item.idUsuario || item.id) === id);
    const nombre = usuario?.nombre ?? "seleccionado";

    if (!confirm(`¿Deseas eliminar al usuario ${nombre}?`)) return;

    try {
        const resultado = await solicitar(`${API_URL}/${id}`, { method: "DELETE" });

        if (resultado && resultado.isSuccess === false) {
            throw new Error(`Error ${resultado.numeroError}: ${resultado.respuesta}`);
        }

        const msj = resultado?.respuesta || "Usuario eliminado con éxito";
        mostrarMensaje(msj, "success");
        await obtenerUsuarios();
    } catch (error) {
        mostrarMensaje(error.message || "No fue posible eliminar el usuario.", "danger");
        console.error(error);
    }
}

// ==========================================
// FUNCIONES AUXILIARES
// ==========================================
function leerFormulario() {
    return {
        idUsuario: Number(document.getElementById("idUsuario").value),
        nombre: document.getElementById("nombre").value.trim(),
        correo: document.getElementById("correo").value.trim(),
        contrasena: document.getElementById("contrasena").value
    };
}

function limpiarFormulario() {
    formulario.reset();
    formulario.classList.remove("was-validated");
    document.getElementById("idUsuario").value = "0";
    tituloFormulario.textContent = "Nuevo usuario";
    btnGuardar.textContent = "Guardar";
    if (btnCancelar) btnCancelar.classList.add("d-none");
}

function aplicarFiltro() {
    const texto = filtro ? filtro.value.trim().toLowerCase() : "";
    const resultados = usuarios.filter(
        (u) =>
            (u.nombre ?? "").toLowerCase().includes(texto) ||
            (u.correo ?? "").toLowerCase().includes(texto)
    );
    mostrarUsuarios(resultados);
}

function cambiarEstadoCarga(cargando) {
    if (btnRecargar) {
        btnRecargar.disabled = cargando;
        btnRecargar.textContent = cargando ? "Cargando..." : "Recargar";
    }
}

function mostrarMensaje(texto, tipo) {
    if (!mensaje) return;
    mensaje.textContent = texto;
    mensaje.className = `alert alert-${tipo}`;

    window.clearTimeout(mostrarMensaje.temporizador);
    mostrarMensaje.temporizador = window.setTimeout(() => {
        mensaje.classList.add("d-none");
    }, 4500);
}

function escaparHtml(valor) {
    return String(valor ?? "")
        .replaceAll("&", "&amp;")
        .replaceAll("<", "&lt;")
        .replaceAll(">", "&gt;")
        .replaceAll('"', "&quot;")
        .replaceAll("'", "&#039;");
}