window.gasTracker = {
    // Browsers only allow this on HTTPS or localhost. Never rejects.
    getPosition: function () {
        return new Promise(function (resolve) {
            const fail = function (message) {
                resolve({ success: false, latitude: 0, longitude: 0, accuracy: 0, error: message });
            };

            if (!window.isSecureContext) {
                fail("Location needs an https:// address.");
                return;
            }
            if (!navigator.geolocation) {
                fail("This browser does not support location.");
                return;
            }

            navigator.geolocation.getCurrentPosition(
                function (position) {
                    resolve({
                        success: true,
                        latitude: position.coords.latitude,
                        longitude: position.coords.longitude,
                        accuracy: position.coords.accuracy,
                        error: null
                    });
                },
                function (error) {
                    fail(error.code === error.PERMISSION_DENIED
                        ? "Location permission was denied."
                        : "Your location could not be found.");
                },
                { enableHighAccuracy: true, timeout: 15000, maximumAge: 30000 });
        });
    },

    // The phone's own date and time, as yyyy-MM-ddTHH:mm.
    getLocalNow: function () {
        const now = new Date();
        now.setMinutes(now.getMinutes() - now.getTimezoneOffset());
        return now.toISOString().slice(0, 16);
    }
};
