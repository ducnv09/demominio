window.startCamera = async (videoElementId) => {
    try {
        const video = document.getElementById(videoElementId);
        if (!video) {
            console.error("Video element not found: " + videoElementId);
            return;
        }

        // Request camera without specific width/height constraints to avoid OverconstrainedError
        const stream = await navigator.mediaDevices.getUserMedia({ video: true });
        video.srcObject = stream;
    } catch (err) {
        console.error("Error accessing the camera: ", err);
        alert("Không thể kết nối với camera. Lỗi: " + err.name + ": " + err.message);
    }
};
