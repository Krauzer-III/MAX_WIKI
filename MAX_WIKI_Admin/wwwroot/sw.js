const CACHE_NAME = 'upc-admin-v1';

const PRECACHE = [
    '/',
    '/manifest.webmanifest',
    '/css/site.css',
    '/js/pwa.js',
    '/js/taginput.js',
    '/js/editor.js',
    '/lib/bootstrap/dist/css/bootstrap.min.css',
    '/lib/bootstrap/dist/js/bootstrap.bundle.min.js',
    '/lib/quill/quill.snow.css',
    '/lib/quill/quill.js',
    '/icons/icon-192.png',
    '/icons/icon-512.png'
];

self.addEventListener('install', function (event) {
    event.waitUntil(
        caches.open(CACHE_NAME)
            .then(function (cache) { return cache.addAll(PRECACHE); })
            .then(function () { return self.skipWaiting(); })
    );
});

self.addEventListener('activate', function (event) {
    event.waitUntil(
        caches.keys()
            .then(function (keys) {
                return Promise.all(keys
                    .filter(function (key) { return key !== CACHE_NAME; })
                    .map(function (key) { return caches.delete(key); }));
            })
            .then(function () { return self.clients.claim(); })
    );
});

self.addEventListener('fetch', function (event) {
    const request = event.request;

    if (request.method !== 'GET') return;

    const url = new URL(request.url);
    if (url.origin !== self.location.origin) return;

    // Страницы и данные всегда сначала из сети (админка не должна показывать устаревшее).
    if (request.mode === 'navigate' || url.pathname.startsWith('/Articles') || url.pathname.startsWith('/Admins')) {
        event.respondWith(
            fetch(request).catch(function () {
                return caches.match(request).then(function (hit) {
                    return hit || caches.match('/');
                });
            })
        );
        return;
    }

    event.respondWith(
        caches.match(request).then(function (hit) {
            if (hit) return hit;
            return fetch(request).then(function (response) {
                if (response.ok) {
                    const copy = response.clone();
                    caches.open(CACHE_NAME).then(function (cache) { cache.put(request, copy); });
                }
                return response;
            });
        })
    );
});
