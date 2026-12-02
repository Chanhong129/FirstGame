// localStorage 래퍼 + 탭이 숨겨질 때 자동 저장 훅
window.firstGameStorage = {
    get: (key) => window.localStorage.getItem(key),
    set: (key, value) => window.localStorage.setItem(key, value),
    registerSaveOnHide: (dotNetRef) => {
        const save = () => dotNetRef.invokeMethodAsync('SaveFromJs');
        document.addEventListener('visibilitychange', () => {
            if (document.visibilityState === 'hidden') save();
        });
        window.addEventListener('pagehide', save);
    }
};