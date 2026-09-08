function imprimir() {


    const { jsPDF } = window.jspdf;
    const pdf = new jsPDF('p', 'mm', 'a4');

    // ============================
    // ENCABEZADO
    // ============================

    pdf.setFontSize(16);

    pdf.setFont("Garamond", "Black");

    pdf.text(
        'INFORME DE MATERIALES POR PRODUCTO',
        100,
        15,
        { align: 'center' }
    );

    pdf.setFont("Garamond", "Expanded");
    pdf.setFontSize(12);

    pdf.text(
        'Listado de productos con sus respectivos materiales',
        100,
        27,
        { align: 'center' }
    );

    pdf.setFontSize(10);

    pdf.text(
        'Curso: 3° AÑO',
        15,
        38
    );

    pdf.text(
        'Fecha: 03/09/2026',
        195,
        38,
        { align: 'right' }
    );


    // Línea debajo del encabezado
    pdf.setLineWidth(0.5);

    pdf.line(
        15,
        41,
        195,
        42,
        style = 'DF'
    );


    // ============================
    // TABLA
    // ============================

    pdf.autoTable({

        html: '#tablaProducto',

        startY: 46,
        margin: { left: 15, right: 15 },

        theme: 'grid',

        styles: {
            font: 'helvetica',
            fontSize: 8,
            cellPadding: 3,
            lineWidth: 0.1,
            valign: 'middle'
        },

        // CABECERA
        headStyles: {
            fillColor: [31, 78, 121],
            textColor: [255, 255, 255],
            fontStyle: 'bold',
            // halign: 'center',
            valign: 'middle'
        },

        didParseCell: function (data) {

            if (data.section === 'head') {

                if (data.column.index === 0) {
                    data.cell.styles.halign = 'left';
                }

                if (data.column.index === 1) {
                    data.cell.styles.halign = 'right';
                }

                if (data.column.index === 2) {
                    data.cell.styles.halign = 'right';
                }
                if (data.column.index === 3) {
                    data.cell.styles.halign = 'right';
                }
            }
            if (data.section === 'body') {

                const celdaHtml = data.cell.raw;   // el <td> del HTML original

                // Si la celda venía con la clase de producto, la pintamos más oscura
                if (celdaHtml && celdaHtml.classList.contains('table-primary')) {
                    data.cell.styles.fillColor = [205, 220, 240];
                    data.cell.styles.fontStyle = 'bold';
                    data.cell.styles.textColor = [20, 40, 70];
                }
            }
        },
    

        // CUERPO
        bodyStyles: {
        textColor: [50, 50, 50]
    },

        // // Filas alternadas
        // alternateRowStyles: {
        //     fillColor: [245, 247, 250]
        // },

        // Bordes
        tableLineColor: [200, 200, 200],
        tableLineWidth: 0.1,

        // Columnas
        columnStyles: {
        0: {
            halign: 'left',
            cellWidth: 90
        },

        1: {
            halign: 'right',
            cellWidth: 30
        },

        2: {
            halign: 'right',
            cellWidth: 30
        },
        3: {
            halign: 'right',
            cellWidth: 30
        }


    },

        // Repetir encabezado en cada página
        showHead: 'everyPage',

        // Evitar cortar una fila
        rowPageBreak: 'avoid'
        });


// ============================
// PIE DE PÁGINA
// ============================

const paginas = pdf.internal.getNumberOfPages();

for (let i = 1; i <= paginas; i++) {

    pdf.setPage(i);

    pdf.setFont("helvetica", "normal");
    pdf.setFontSize(8);

    pdf.setTextColor(100, 100, 100);

    pdf.text(
        'API Materiales 2026 - Aguirre Lautaro',
        15,
        290
    );

    pdf.text(
        'Página ' + i + ' de ' + paginas,
        195,
        290,
        { align: 'right' }
    );
}


// ============================
// GUARDAR
// ============================

pdf.save('InformeMaterialesPorProducto.pdf');
    }