document.addEventListener('DOMContentLoaded', () => {
    const selectMarca = document.getElementById('marca');
    const selectModelo = document.getElementById('modelo');
    const formulario = document.getElementById('formulario');

    async function cargarMarcas() {
        try {
            const respuesta = await fetch('/api/Catalogos/marcas');
            if (!respuesta.ok) throw new Error('Error al obtener la lista de marcas');

            const marcas = await respuesta.json();
            selectMarca.innerHTML = '<option value="">Selecciona la marca</option>';

            marcas.forEach(marca => {
                const option = document.createElement('option');
                option.value = marca;
                option.textContent = marca;
                selectMarca.appendChild(option);
            });
        } catch (error) {
            console.error('Error al cargar las marcas:', error);
        }
    }

    selectMarca.addEventListener('change', async () => {
        const marcaSeleccionada = selectMarca.value;
        selectModelo.innerHTML = '<option value="">Selecciona el modelo</option>';

        if (!marcaSeleccionada) {
            selectModelo.disabled = true;
            return;
        }

        try {
            const respuesta = await fetch(`/api/Catalogos/modelos/${encodeURIComponent(marcaSeleccionada)}`);
            if (!respuesta.ok) throw new Error('Error al obtener los modelos');

            const modelos = await respuesta.json();
            modelos.forEach(modelo => {
                const option = document.createElement('option');
                option.value = modelo;
                option.textContent = modelo;
                selectModelo.appendChild(option);
            });

            selectModelo.disabled = false;
        } catch (error) {
            console.error('Error al cargar los modelos:', error);
            selectModelo.disabled = true;
        }
    });

    if (formulario) {
        formulario.addEventListener('submit', async (e) => {
            e.preventDefault();

            const usuarioGuardado = JSON.parse(localStorage.getItem('usuario') || '{}');

            const costoRaw = formulario.querySelector('[name="costo"]').value;
            const costoValor = costoRaw === '' ? 0 : parseFloat(costoRaw);

            const datosOrden = {
                nombre: formulario.querySelector('[name="nombre"]').value.trim(),
                apellido: formulario.querySelector('[name="apellido"]')?.value.trim() || 'S/A',
                telefono: formulario.querySelector('[name="telefono"]').value.trim(),
                marca: selectMarca.value,
                modelo: selectModelo.value,
                color: formulario.querySelector('[name="color"]')?.value.trim() || 'No especificado',
                imei: formulario.querySelector('[name="imei"]').value.trim(),
                estado: formulario.querySelector('[name="estado"]').value,
                falla: formulario.querySelector('[name="falla"]').value.trim(),
                servicio: formulario.querySelector('[name="servicio"]').value.trim(),
                costo: costoValor,
                refaccion: formulario.querySelector('[name="refaccion"]').value,
                firma: formulario.querySelector('[name="firma"]').value.trim(),
                idUsuario: usuarioGuardado.idUsuario || 1
            };

            // Validaciones antes de enviar a la API
            if (isNaN(datosOrden.costo) || datosOrden.costo < 0) {
                alert('El costo no puede ser negativo.');
                return;
            }
            if (!/^\d{10}$/.test(datosOrden.telefono)) {
                alert('El teléfono debe tener exactamente 10 dígitos numéricos.');
                return;
            }
            if (!datosOrden.imei || datosOrden.imei.length < 10 || datosOrden.imei.toUpperCase() === 'N/A') {
                alert('Ingresa un IMEI válido (mínimo 10 caracteres).');
                return;
            }

            try {
                const respuesta = await fetch('/api/Orden', {
                    method: 'POST',
                    headers: { 'Content-Type': 'application/json' },
                    body: JSON.stringify(datosOrden)
                });

                const resultado = await respuesta.json();

                if (respuesta.ok && resultado.exito) {
                    alert(`¡Orden registrada correctamente!\nFolio asignado: ${resultado.folio}`);
                    formulario.reset();
                    selectModelo.disabled = true;
                    selectModelo.innerHTML = '<option value="">Selecciona el modelo</option>';
                } else {
                    alert('Error: ' + (resultado.mensaje || 'No se pudo guardar la orden'));
                }
            } catch (error) {
                console.error('Error de red al guardar la orden:', error);
                alert('Error de conexión con el servidor.');
            }
        });
    }

    cargarMarcas();
});