/*
 * https://davidwalsh.name/browser-camera
 Once it's been established that the browser supports navigator.mediaDevices.getUserMedia, a simple method sets the video element's src to the user's live camera/webcam.  
 Calling the play method of the video then starts the element's live streaming video connection.  That's all that's required to connect your camera to the browser
 */

//Get access to the camera!
function initiallySnapshop() {

    if (document.getElementById("video") != null) {
        // Grab elements, create settings, etc.
        var video = document.getElementById('video');

        // Get access to the camera!
        if (navigator.mediaDevices && navigator.mediaDevices.getUserMedia) {
            // Not adding `{ audio: true }` since we only want video now
            navigator.mediaDevices.getUserMedia({ video: true }).then(function (stream) {
                //video.src = window.URL.createObjectURL(stream);
                video.srcObject = stream;
                video.play();
            });
        }
    }   
}


/*
    Once it's been established that the browser supports navigator.mediaDevices.getUserMedia, a simple method sets the video element's src to the user's live camera/webcam.
    Calling the play method of the video then starts the element's live streaming video connection.  That's all that's required to connect your camera to the browser!

   Taking a photo is only marginally more difficult.  Simply add a click listener to a generic button and and draw an image from video!
    */

function takingSnapshop() {

    if (document.getElementById("canvas") != null && document.getElementById("video") != null && document.getElementById("snap") != null) {
        var canvas = document.getElementById('canvas');
        var context = canvas.getContext('2d');
        var video = document.getElementById('video');

        // Trigger photo take
        document.getElementById("snap").addEventListener("click", function () {
            context.drawImage(video, 0, 0, 640, 480);
        });
    }
}