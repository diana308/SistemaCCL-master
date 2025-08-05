// This example creates a simple polygon representing the Bermuda Triangle.

//{ lat: 24.886, lng: -70.268 }
function initMap() {
    if (document.getElementById("map") != null) {

    const mapa = new google.maps.Map(document.getElementById("map"), {
        zoom: 7,
        center: { lat: 20.879342971957897, lng: -100.96984863281251} ,
        //mapTypeId: "terrain",
        mapTypeId: google.maps.MapTypeId.ROADMAP
    });
    // Define the LatLng coordinates for the polygon's path.
    const triangleCoords = [
        { lat: 25.774, lng: -80.19 },
        { lat: 18.466, lng: -66.118 },
        { lat: 32.321, lng: -64.757 },
        { lat: 25.774, lng: -80.19 },
        
    ];
    // Construct the polygon.
    const bermudaTriangle = new google.maps.Polygon({
        paths: triangleCoords,       
        strokeColor: "#0000FF",
        strokeOpacity: 0.8,
        strokeWeight: 2,
        fillColor: "#0000FF",
        fillOpacity: 0.35,
    });

    var cityCircle = new google.maps.Circle({
        strokeColor: '#0000FF',
        strokeOpacity: 0.8,
        strokeWeight: 2,
        fillColor: '#5882FA',
        fillOpacity: 0.35,
        map: map,
        center: { lat: 20.879342971957897, lng: -100.96984863281251 },
        radius: 136727.4464611996
    });

    //bermudaTriangle.setMap(map);
        cityCircle.setMap(mapa);

    }
}

function marcarNuevoPoligono(poligono ) {
    const map = new google.maps.Map(document.getElementById("map"), {
        zoom: 4,
        center: { lat: 21.0900306, lng: -101.6606109 },
        mapTypeId: "terrain",
    });
    // Define the LatLng coordinates for the polygon's path.
    const triangleCoords = [
        { lat: poligono[0, 0], lng: poligono[0,1] },
        { lat: poligono[1, 0], lng: poligono[1, 1] },
        { lat: poligono[2, 0], lng: poligono[2, 1] },
        { lat: poligono[3, 0], lng: poligono[3, 1] },
    ];
    // Construct the polygon.
    const bermudaTriangle = new google.maps.Polygon({
        paths: triangleCoords,
        strokeColor: "#F1F1F1",
        strokeOpacity: 0.8,
        strokeWeight: 2,
        fillColor: "#F1F1F1",
        fillOpacity: 0.35,
    });

    bermudaTriangle.setMap(map);
}

function marcarPunto(Latitud, Longitud, Url) {
    const map = new google.maps.Map(document.getElementById("map"), {
        zoom: 11,
        center: { lat: 21.0900306, lng: -101.6606109 },
        mapTypeId: "terrain",
    });
    // Define the LatLng coordinates for the polygon's path.
    const pointCoords = [
        { lat: 21.0900306, lng: -101.6606109 }
    ];
    // Construct the marker.
    var marker = new google.maps.Marker({
        position: { lat: 21.0900306, lng: -101.6606109 },
        map: map,
        title: 'CCL',
        icon: {
            url: Url
        }
        
    });    

    marker.setMap(map);
    
}


function marcarListaPuntos(ListLatitud, ListLongitud, ListUrl) {
    const map = new google.maps.Map(document.getElementById("map"), {
        zoom: 11,
        center: { lat: 21.0900306, lng: -101.6606109 },
        mapTypeId: "terrain",
    });
    // Define the LatLng coordinates for the polygon's path.
    const pointCoords = [
        { lat: 21.0900306, lng: -101.6606109 }
    ];
    // Construct the marker.

    for (let i = 0; i <= ListLatitud.length - 1; i++)
    {

        var marker = new google.maps.Marker({
            position: { lat: ListLatitud[i], lng: ListLongitud[i] },
            map: map,
            title: 'CCL',
            icon: {
                url: ListUrl[i]
            }

        });

        marker.setMap(map);

    }
    
}

function marcarListaCoord(ListCoordenadas, ListUrl) {
    const map = new google.maps.Map(document.getElementById("map"), {
        zoom: 12,
        center: { lat: 21.0900306, lng: -101.6606109 },
        mapTypeId: "terrain",
    });
    // Define the LatLng coordinates for the polygon's path.
    const pointCoords = [
        { lat: 21.0900306, lng: -101.6606109 }
    ];
    // Construct the marker.

    for (let i = 0; i <= (ListCoordenadas.length/2) - 1; i++) {

        var j = 0;
        var marker = new google.maps.Marker({
            position: { lat: ListCoordenadas[i][j], lng: ListCoordenadas[i][j +1] },
            map: map,
            title: 'CCL',
            icon: {
                url: ListUrl[i]
            }

        });

        marker.setMap(map);

    }

}


//function createAlert() {
//    alert("Hey this is an alert");
//}
//function createPrompt(question) {
//    return prompt(question);
//}

//function setElementTextById(id, text) {
//    document.getElementById(id).innerText = text;
//}
