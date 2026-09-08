async function ObtenerMaterialesPorProducto() {

    const res = await fetch(`${API}Informes/MaterialesPorProducto`, {
        method: "GET",
        headers: {
            "Content-Type": "application/json"
        }
    });

    const productos = await res.json();
    const tbody = document.querySelector("#tablaProducto tbody");
    tbody.innerHTML = "";

    // console.log(productos);

    productos.forEach(producto => {

        const rowInsertar = document.createElement("tr");
        rowInsertar.innerHTML = `          
            <td class='table-primary'>${producto.descripcion}</td>   
            <td class="table-primary">$${producto.costoTotal}</td>
            <td class="table-primary">${producto.porcentajeGanancia}%</td>
            <td class="table-primary">$${producto.precioVenta}</td>       
        `;
        tbody.appendChild(rowInsertar);

        //LUEGO DE HABER INSERTADO LA FILA DEL PRODUCTO
        //DEBEMOS RECORRER QUE MATERIALES TIENE DICHO PRODUCTO
        producto.listadoMateriales.forEach(material => {
            const rowInsertar = document.createElement("tr");
            rowInsertar.innerHTML = `               
            <td colspan='3'>${material.descripcion}</td>
            <td>$${material.precioCostoUnitario}</td>                  
        `;
            tbody.appendChild(rowInsertar);
        });

    });
}

ObtenerMaterialesPorProducto();