function Print(_pdfContent, _filename, _orientation, _margin) {
    //$(".hideOnPrint").hide();
    //window.print();
    //$(".hideOnPrint").show();

    //try {
        var element = document.getElementById(_pdfContent);
        var opt = {
            margin: _margin,
            filename: _filename,
            image: { type: 'jpeg', quality: 0.98 },
            html2canvas: { scale: 2 },
            jsPDF: { unit: 'in', format: 'letter', orientation: _orientation }
        };

        // New Promise-based usage:
        html2pdf().set(opt).from(element).save();
   // }
   // catch (ex) {
   //     console.print(ex.message);
   // }

}
