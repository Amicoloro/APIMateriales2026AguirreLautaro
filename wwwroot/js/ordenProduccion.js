const modalOrden = new bootstrap.Modal(document.getElementById("modal-orden"));

async function getOrdenes() {
    const response = await fetch(`${API}OrdenProduccion`);   // ojo: la ruta es en singular
    const ordenes = await response.json();

    const tbody = document.getElementById("tbody-ordenes");
    tbody.innerHTML = "";

    ordenes.forEach(orden => {
        tbody.innerHTML += `
            <tr>
                <td class="text-center">${orden.ordenProduccionID}</td>
                <td>${orden.producto?.descripcion}</td>
                <td class="text-end">${orden.cantidad}</td>
                <td class="text-end">${new Date(orden.fechaProduccion).toLocaleDateString("es-AR")}</td>
                <td class="text-end">$${orden.costoEstimado.toFixed(2)}</td>
            </tr>`;
    });
}
let productosCache = [];   // guardamos los productos para usarlos en el cálculo

async function cargarSelectProductos() {
    const response = await fetch(`${API}Productos`);
    productosCache = await response.json();

    const select = document.getElementById("orden-producto");
    select.innerHTML = `<option value="">Seleccione un producto</option>`;
    productosCache.forEach(producto => {
        select.innerHTML += `<option value="${producto.productoID}">${producto.descripcion}</option>`;
    });
}

getOrdenes();

document.getElementById("btn-nuevo-orden").addEventListener("click", async () => {
    await cargarSelectProductos();
    document.getElementById("orden-cantidad").value = "";
    document.getElementById("orden-fecha").value = new Date().toISOString().slice(0, 10); // hoy
    document.getElementById("orden-costo").value = "";
    limpiarError("orden-producto");
    limpiarError("orden-cantidad");
    limpiarError("orden-fecha");
    modalOrden.show();
});

function calcularCostoEstimado() {
    const productoID = parseInt(document.getElementById("orden-producto").value);
    const cantidad = parseInt(document.getElementById("orden-cantidad").value) || 0;

    // Buscar el producto elegido dentro del cache
    const producto = productosCache.find(p => p.productoID === productoID);

    if (!producto || cantidad <= 0) {
        document.getElementById("orden-costo").value = "";
        return;
    }

    document.getElementById("orden-costo").value = (cantidad * producto.costoTotal).toFixed(2);
}

document.getElementById("orden-producto").addEventListener("change", calcularCostoEstimado);
document.getElementById("orden-cantidad").addEventListener("input", calcularCostoEstimado);


document.getElementById("btn-generar-orden").addEventListener("click", async () => {
    const productoID = document.getElementById("orden-producto").value;
    const cantidad = parseInt(document.getElementById("orden-cantidad").value);
    const fecha = document.getElementById("orden-fecha").value;

    // Validaciones
    if (productoID === "") {
        marcarError("orden-producto", "Seleccioná un producto");
        return;
    }
    if (cantidad <= 0 || isNaN(cantidad)) {
        marcarError("orden-cantidad", "La cantidad debe ser mayor a cero");
        return;
    }
    if (fecha === "") {
        marcarError("orden-fecha", "Seleccioná una fecha");
        return;
    }

    // Solo lo que elige el usuario: el costo lo calcula el servidor
    const orden = {
        productoID: parseInt(productoID),
        cantidad: cantidad,
        fechaProduccion: fecha
    };

    const response = await fetch(`${API}OrdenProduccion`, {
        method: "POST",
        headers: { "content-type": "application/json" },
        body: JSON.stringify(orden)
    });

    if (!response.ok) {
        const mensaje = await response.text();
        marcarError("orden-producto", mensaje.replaceAll('"', ''));
        return;
    }

    modalOrden.hide();
    getOrdenes();
});