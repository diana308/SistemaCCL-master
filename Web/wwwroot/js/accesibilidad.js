var iTextActive = false;
$(document).ready(function () {
    //OCULTAR MOSTRAR BARRA DE ACCESIBILIDAD
    var buttonHide = document.querySelector('#cerrarAccesibleT');
    var buttonShow = document.querySelector('#button-show');
    var menu = document.querySelector('#moduloAccesibilidad2');
    buttonShow.addEventListener('click', function (event) {
        if (menu.style.display == "none") {
            menu.style.display = "";
        }
    });
    buttonHide.addEventListener('click', function (event) {
        if (menu.style.display == "block" || menu.style.display == "") {
            menu.style.display = "none";
        }
    }
    );
    //LECTURA
    $("#lecturaSeleccionV2").click(function () {
        if ($(this).hasClass("active-accesibil")) {
            $(this).removeClass("active-accesibil");
            iTextActive = false;
        }
        else {
            $(this).addClass("active-accesibil");
            iTextActive = true;
        }
    });
    $("a").on("mouseover", function () {
        if (iTextActive) {
            if (responsiveVoice.isPlaying()) {
                responsiveVoice.cancel();
            }
            responsiveVoice.speak($(this).text(), "Spanish Female");
        }
    });
    $("a").on("mouseout", function () {
        if (iTextActive) {
            if (responsiveVoice.isPlaying()) {
                responsiveVoice.cancel();
            }
        }
    });

    $("#tabla-test").DataTable({
        JQueryUI: true,
        processing: true,
        bAutoWidth: true,
        dom: '<"header-datatable" <"col-12" l>><"table-responsive" <"position-relative" tr>><"foot-datatable" <"container-fluid" <"row" <"col-12 col-sm-12 col-md-6" i><"col-12 col-sm-12 col-md-6" p>>>>'
    });
    obj_tabla = $("#tabla-test").DataTable();
    //SE CREA OPCION DE FILTRADO
    obj_tabla.columns().eq(0).each(function (colIdx) {
        //INPUT
        $('input', obj_tabla.column(colIdx).footer()).on('keydown', function (e) {
            var iCode = e.which;
            if (e.keyCode == 13 || iCode == 9) {
                obj_tabla.column(colIdx).search(this.value).draw();
                //return false;
            }
        });
    });

});


