let productosCache = [];    // productos con su composición adentro


//PRODUCTOS--trae los diferentes productos
async function getProductos() {
    const response = await fetch(`${API}Productos`);
    const productos = await response.json();
    productosCache = productos;


    const tbody = document.getElementById("tbody-productos");
    tbody.innerHTML = ""; // Limpia el contenido previo de la tabla

    productos.forEach(producto => {
        tbody.innerHTML += `
            <tr>
                 <td class="text-center">${producto.productoID}</td>
                 <td>${producto.descripcion ?? ""}</td>
                 <td class="text-end">$${producto.costoTotal.toFixed(2)}</td>
                 <td class="text-end">$${producto.precioVenta.toFixed(2)}</td>
                 <td class="text-end">${producto.porcentajeGanancia}%</td>
                 <td class="text-center">
                    <button class="btn btn-sm btn-warning" onclick="editarProducto(${producto.productoID})">
                        <i class="bi bi-pencil"></i>
                    </button>
                    <button class="btn btn-sm btn-danger" onclick="eliminarProducto(${producto.productoID})">
                        <i class="bi bi-trash"></i>
                    </button>
                     <button class="btn btn-sm btn-info" onclick="abrirComposicion(${producto.productoID})">
                        <i class="bi bi-list"></i>
                    </button>
                </td>
            </tr>`;
    });
}

// Deja el modal de producto en blanco
function limpiarModalProducto() {
    document.getElementById("producto-id").value = "";
    document.getElementById("producto-descripcion").value = "";
    document.getElementById("producto-costo").value = "";
    document.getElementById("producto-ganancia").value = "";
    document.getElementById("producto-precioVenta").value = "";

    limpiarError("producto-descripcion");
    limpiarError("producto-ganancia");
    limpiarError("producto-precioVenta");
}


//referencia al modal en este caso modal-producto
const modalProducto = new bootstrap.Modal(document.getElementById("modal-producto"));

//Boton Agregar producto (crear producto)
document.getElementById("btn-nuevo-producto").addEventListener("click", () => {
    limpiarModalProducto();
    document.getElementById("bloque-calculos").classList.add("d-none");
    // document.getElementById("producto-costo").value = "";
    document.getElementById("titulo-modal-producto").textContent = "Nuevo Producto";
    modalProducto.show();
});

async function editarProducto(id) {

    limpiarModalProducto();
    const response = await fetch(`${API}Productos/${id}`);   // GET api/Productos/5
    const producto = await response.json();

    document.getElementById("producto-id").value = producto.productoID;
    document.getElementById("producto-descripcion").value = producto.descripcion ?? "";
    document.getElementById("producto-costo").value = producto.costoTotal.toFixed(2);
    document.getElementById("producto-ganancia").value = producto.porcentajeGanancia;
    document.getElementById("producto-precioVenta").value = producto.precioVenta.toFixed(2);
    document.getElementById("titulo-modal-producto").textContent = "Editar Producto";
    document.getElementById("bloque-calculos").classList.remove("d-none");
    modalProducto.show();
}

//boton Guardar Producto (crear o editar producto)
document.getElementById("btn-guardar-producto").addEventListener("click", async () => {
    const id = document.getElementById("producto-id").value;
    const descripcion = document.getElementById("producto-descripcion").value.trim();
    // const costoTotal = parseFloat(document.getElementById("producto-costo").value);

    // Validación: descripción no puede estar vacía
    if (descripcion === "") {
        marcarError("producto-descripcion", "La descripción es obligatoria");
        return;
    }


    const producto = {
        descripcion: descripcion,
        porcentajeGanancia: parseFloat(document.getElementById("producto-ganancia").value) || 0,
        precioVenta: parseFloat(document.getElementById("producto-precioVenta").value) || 0,
        eliminado: false
    };
    let response;
    if (id === "") {
        //Crear nuevo producto
        response = await fetch(`${API}Productos`, {
            method: "POST",
            headers: { "content-type": "application/json" },
            body: JSON.stringify(producto)
        });
    } else {
        //Editar producto existente
        producto.productoID = parseInt(id); // Convertir el id a entero, SI NO ES ENTERO Y ES 0 ENTONCES NO SE PUEDE EDITAR PORQUE NO EXISTE
        response = await fetch(`${API}Productos/${id}`, {
            method: "PUT",
            headers: { "content-type": "application/json" },
            body: JSON.stringify(producto)
        });
    }

    if (!response.ok) {
        const mensaje = await response.text();
        marcarError("producto-descripcion", mensaje.replaceAll('"', ''));
        return;   // el modal queda abierto para que corrija
    }

    modalProducto.hide();
    getProductos();// Actualiza la lista de productos después de guardar
});

// Función para calcular el precio de venta basado en el costo y la ganancia
function calcularPrecioVenta() {
    const costo = parseFloat(document.getElementById("producto-costo").value) || 0;
    const ganancia = parseFloat(document.getElementById("producto-ganancia").value) || 0;
    
    const precio = costo + (costo * ganancia / 100);
      //validacion que ganancia no puede ser negativa ni NaN
    if (ganancia < 0) {
        document.getElementById("producto-ganancia").value = 0;
        return;
    }
    //validacion que el precio no puede ser negativo ni NaN
    if (precio < 0) {
        document.getElementById("producto-precioVenta").value = 0;
        return;
    }
    document.getElementById("producto-precioVenta").value = precio.toFixed(2);
}

//calcular el porcentaje de ganancia basado en el costo y el precio de venta
function calcularPorcentajeGanancia() {
    const precio = parseFloat(document.getElementById("producto-precioVenta").value) || 0;
    const costo = parseFloat(document.getElementById("producto-costo").value) || 0;

    if (costo === 0) {
        document.getElementById("producto-ganancia").value = 0;
        return;   // no se puede sacar un % sobre un costo de cero
    }
    if(precio < costo){
        document.getElementById("producto-ganancia").value = 0;
        return; // no se puede tener un precio de venta menor al costo
    }

    const ganancia = ((precio - costo) / costo) * 100;
   
    document.getElementById("producto-ganancia").value = ganancia.toFixed(2);
}
document.getElementById("producto-ganancia").addEventListener("input", calcularPrecioVenta);
document.getElementById("producto-precioVenta").addEventListener("input", calcularPorcentajeGanancia);

function eliminarProducto(id) {
    confirmarEliminar("¿Está seguro de eliminar este producto?", async () => {
        await fetch(`${API}Productos/${id}`, { method: "DELETE" });
        getProductos();
    });
}


// Recargar los datos cada vez que se abre una pestaña
getProductos(); // Cargar productos al inicio

