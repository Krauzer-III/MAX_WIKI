(function () {
    const button = document.getElementById('installButton');
    const status = document.getElementById('installStatus');
    if (!button || !status) return;

    function showStatus(type, message) {
        status.className = 'alert alert-' + type + ' border-0';
        status.textContent = message;
        status.classList.remove('d-none');
    }

    const userAgent = navigator.userAgent || '';
    const isIos = /iPad|iPhone|iPod/.test(userAgent) ||
        (navigator.platform === 'MacIntel' && navigator.maxTouchPoints > 1);
    const isAndroid = /Android/.test(userAgent);
    const isWindows = /Windows/.test(userAgent);
    const platform = isIos ? 'ios' : isAndroid ? 'android' : isWindows ? 'windows' : null;

    document.querySelectorAll('[data-platform-hint]').forEach(function (hint) {
        if (hint.getAttribute('data-platform-hint') === platform) {
            hint.classList.remove('d-none');
        }
    });

    const collapseIds = {
        android: 'collapseAndroid',
        ios: 'collapseIos',
        windows: 'collapseWindows'
    };

    if (platform && collapseIds[platform] && window.bootstrap && bootstrap.Collapse) {
        const element = document.getElementById(collapseIds[platform]);
        if (element) bootstrap.Collapse.getOrCreateInstance(element).show();
    }

    const standalone = window.matchMedia('(display-mode: standalone)').matches ||
        window.navigator.standalone === true;

    if (standalone) {
        button.disabled = true;
        button.textContent = 'Приложение уже установлено';
        showStatus('success', 'Вы открыли приложение в отдельном окне — установка не требуется.');
    } else if (isIos) {
        showStatus('info', 'На iPhone и iPad установка выполняется через Safari: «Поделиться» → «На экран „Домой“».');
    }

    let deferredPrompt = null;

    window.addEventListener('beforeinstallprompt', function (event) {
        event.preventDefault();
        deferredPrompt = event;
        button.disabled = false;
        showStatus('info', 'Браузер готов установить приложение — нажмите кнопку «Установить приложение».');
    });

    button.addEventListener('click', async function () {
        if (!deferredPrompt) {
            showStatus('warning', 'Браузер не предложил установку автоматически. Воспользуйтесь инструкцией ниже или меню браузера.');
            return;
        }

        deferredPrompt.prompt();
        const choice = await deferredPrompt.userChoice;
        deferredPrompt = null;
        button.disabled = true;

        if (choice.outcome === 'accepted') {
            showStatus('success', 'Приложение установлено. Откройте его с рабочего стола, из меню «Пуск» или с главного экрана.');
        } else {
            showStatus('info', 'Установка отменена. Вы можете повторить её позже.');
        }
    });

    window.addEventListener('appinstalled', function () {
        button.disabled = true;
        button.textContent = 'Приложение уже установлено';
        showStatus('success', 'Приложение установлено.');
    });
})();
