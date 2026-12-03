document.addEventListener('DOMContentLoaded', () => {
    // Referencias a los elementos del DOM
    const loginForm = document.getElementById('loginForm');
    const registroForm = document.getElementById('registroForm');
    const linkMostrarRegistro = document.getElementById('linkMostrarRegistro');
    const linkMostrarLogin = document.getElementById('linkMostrarLogin');
    const tituloCard = document.getElementById('tituloCard');
    const mensaje = document.getElementById('mensaje');

    // 1. Alternar entre el formulario de Login y Registro
    if (linkMostrarRegistro) {
        linkMostrarRegistro.addEventListener('click', (e) => {
            e.preventDefault();
            loginForm.classList.add('d-none');
            registroForm.classList.remove('d-none');
            tituloCard.textContent = 'Crear Cuenta';
            mensaje.textContent = '';
        });
    }

    if (linkMostrarLogin) {
        linkMostrarLogin.addEventListener('click', (e) => {
            e.preventDefault();
            registroForm.classList.add('d-none');
            loginForm.classList.remove('d-none');
            tituloCard.textContent = 'Iniciar Sesión';
            mensaje.textContent = '';
        });
    }

    // 2. Procesar el Registro (Guardar Usuario en la BD)
    if (registroForm) {
        registroForm.addEventListener('submit', async (e) => {
            e.preventDefault();

            mensaje.textContent = 'Conectando con el servidor...';
            mensaje.className = 'mb-3 text-center small text-info';

            const datosUsuario = {
                nombre: document.getElementById('regNombre').value.trim(),
                correo: document.getElementById('regCorreo').value.trim(),
                contrasena: document.getElementById('regPassword').value
            };

            try {
                const respuesta = await fetch('/api/Usuario', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(datosUsuario)
                });

                const resultado = await respuesta.json().catch(() => null);

                if (respuesta.ok && resultado?.exito !== false) {
                    mensaje.textContent = resultado?.mensaje || '¡Cuenta creada con éxito! Inicia sesión.';
                    mensaje.className = 'mb-3 text-center small text-success';
                    registroForm.reset();

                    // Regresar automáticamente a la vista de login tras 1.5 segundos
                    setTimeout(() => {
                        if (linkMostrarLogin) linkMostrarLogin.click();
                    }, 1500);
                } else {
                    mensaje.textContent = resultado?.mensaje || 'No se pudo crear la cuenta.';
                    mensaje.className = 'mb-3 text-center small text-danger';
                }
            } catch (error) {
                console.error('Error de red:', error);
                mensaje.textContent = 'Error de conexión con el servidor.';
                mensaje.className = 'mb-3 text-center small text-danger';
            }
        });
    }

    // 3. Procesar el Inicio de Sesión
    if (loginForm) {
        loginForm.addEventListener('submit', async (e) => {
            e.preventDefault();

            mensaje.textContent = 'Verificando datos...';
            mensaje.className = 'mb-3 text-center small text-info';

            const credenciales = {
                correo: document.getElementById('correo').value.trim(),
                contrasena: document.getElementById('password').value
            };

            try {
                const respuesta = await fetch('/api/Auth/login', {
                    method: 'POST',
                    headers: {
                        'Content-Type': 'application/json'
                    },
                    body: JSON.stringify(credenciales)
                });

                const data = await respuesta.json().catch(() => null);

                if (respuesta.ok && data?.exito) {
                    // Guardar el usuario en localStorage para obtener su idUsuario al registrar órdenes
                    if (data.usuario) {
                        localStorage.setItem('usuario', JSON.stringify(data.usuario));
                    }

                    mensaje.textContent = `¡Bienvenido${data.usuario?.nombre ? ', ' + data.usuario.nombre : ''}! Redirigiendo...`;
                    mensaje.className = 'mb-3 text-center small text-success';

                    // Redirigir al menú principal
                    setTimeout(() => {
                        window.location.href = 'menu.html';
                    }, 1000);
                } else {
                    mensaje.textContent = data?.mensaje || 'Correo o contraseña incorrectos.';
                    mensaje.className = 'mb-3 text-center small text-danger';
                }
            } catch (error) {
                console.error('Error de red:', error);
                mensaje.textContent = 'Error de conexión con el servidor.';
                mensaje.className = 'mb-3 text-center small text-danger';
            }
        });
    }
});