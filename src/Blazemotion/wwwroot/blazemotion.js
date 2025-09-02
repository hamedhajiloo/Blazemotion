// Blazemotion JavaScript utilities
window.blazemotion = {
    // Video asset utilities
    setVideoTime: function (videoElement, time) {
        if (videoElement && !isNaN(time)) {
            videoElement.currentTime = time;
        }
    },

    getVideoDuration: function (videoElement) {
        return videoElement ? videoElement.duration || 0 : 0;
    },

    setVideoVolume: function (videoElement, volume) {
        if (videoElement && !isNaN(volume)) {
            videoElement.volume = Math.max(0, Math.min(1, volume));
        }
    },

    setVideoPlaybackRate: function (videoElement, rate) {
        if (videoElement && !isNaN(rate)) {
            videoElement.playbackRate = rate;
        }
    },

    pauseVideo: function (videoElement) {
        if (videoElement) {
            videoElement.pause();
        }
    },

    playVideo: function (videoElement) {
        if (videoElement) {
            return videoElement.play();
        }
    },

    // Audio asset utilities
    setAudioTime: function (audioElement, time) {
        if (audioElement && !isNaN(time)) {
            audioElement.currentTime = time;
        }
    },

    getAudioDuration: function (audioElement) {
        return audioElement ? audioElement.duration || 0 : 0;
    },

    setAudioVolume: function (audioElement, volume) {
        if (audioElement && !isNaN(volume)) {
            audioElement.volume = Math.max(0, Math.min(1, volume));
        }
    },

    pauseAudio: function (audioElement) {
        if (audioElement) {
            audioElement.pause();
        }
    },

    playAudio: function (audioElement) {
        if (audioElement) {
            return audioElement.play();
        }
    },

    // Canvas utilities for rendering
    getCanvas2DContext: function (canvasElement) {
        return canvasElement ? canvasElement.getContext('2d') : null;
    },

    clearCanvas: function (canvasElement) {
        if (canvasElement) {
            const ctx = canvasElement.getContext('2d');
            if (ctx) {
                ctx.clearRect(0, 0, canvasElement.width, canvasElement.height);
            }
        }
    },

    drawImageOnCanvas: function (canvasElement, imageElement, x, y, width, height) {
        if (canvasElement && imageElement) {
            const ctx = canvasElement.getContext('2d');
            if (ctx) {
                if (width !== undefined && height !== undefined) {
                    ctx.drawImage(imageElement, x || 0, y || 0, width, height);
                } else {
                    ctx.drawImage(imageElement, x || 0, y || 0);
                }
            }
        }
    },

    // Frame capture utilities
    captureCanvasAsBlob: function (canvasElement, mimeType, quality) {
        return new Promise((resolve, reject) => {
            if (!canvasElement) {
                reject(new Error('Canvas element is required'));
                return;
            }

            canvasElement.toBlob((blob) => {
                if (blob) {
                    resolve(blob);
                } else {
                    reject(new Error('Failed to capture canvas as blob'));
                }
            }, mimeType || 'image/png', quality);
        });
    },

    captureCanvasAsDataURL: function (canvasElement, mimeType, quality) {
        if (!canvasElement) {
            throw new Error('Canvas element is required');
        }
        return canvasElement.toDataURL(mimeType || 'image/png', quality);
    },

    // DOM element to canvas conversion
    captureElementAsCanvas: function (element, width, height) {
        return new Promise((resolve, reject) => {
            if (!element) {
                reject(new Error('Element is required'));
                return;
            }

            // This would typically use html2canvas or similar library
            // For now, we'll create a basic implementation
            const canvas = document.createElement('canvas');
            canvas.width = width || element.offsetWidth;
            canvas.height = height || element.offsetHeight;
            
            const ctx = canvas.getContext('2d');
            if (!ctx) {
                reject(new Error('Failed to get canvas context'));
                return;
            }

            // Basic text and style capture (would need enhancement for full DOM capture)
            ctx.fillStyle = getComputedStyle(element).backgroundColor || '#000000';
            ctx.fillRect(0, 0, canvas.width, canvas.height);
            
            resolve(canvas);
        });
    },

    // Download utilities
    downloadBlob: function (blob, filename) {
        const url = URL.createObjectURL(blob);
        const a = document.createElement('a');
        a.href = url;
        a.download = filename || 'download';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
        URL.revokeObjectURL(url);
    },

    downloadDataURL: function (dataURL, filename) {
        const a = document.createElement('a');
        a.href = dataURL;
        a.download = filename || 'download';
        document.body.appendChild(a);
        a.click();
        document.body.removeChild(a);
    },

    // Performance utilities
    requestAnimationFrame: function (callback) {
        return window.requestAnimationFrame(callback);
    },

    cancelAnimationFrame: function (id) {
        return window.cancelAnimationFrame(id);
    },

    // WebCodecs utilities (when available)
    isWebCodecsSupported: function () {
        return typeof VideoEncoder !== 'undefined' && typeof VideoDecoder !== 'undefined';
    },

    // Initialize any required resources
    initialize: function () {
        console.log('Blazemotion JavaScript utilities initialized');
        return true;
    }
};

// Auto-initialize when loaded
if (document.readyState === 'loading') {
    document.addEventListener('DOMContentLoaded', function() {
        window.blazemotion.initialize();
    });
} else {
    window.blazemotion.initialize();
}
