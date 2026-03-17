// Simple toast utility (can replace with sonner or react-hot-toast)
type ToastType = 'success' | 'error' | 'warning' | 'info';

function showToast(message: string, type: ToastType = 'info') {
    const colors: Record<ToastType, string> = {
        success: '#10b981',
        error: '#ef4444',
        warning: '#f59e0b',
        info: '#3b82f6',
    };

    const el = document.createElement('div');
    el.textContent = message;
    el.style.cssText = `
    position:fixed;bottom:24px;right:24px;z-index:9999;
    padding:12px 20px;border-radius:8px;font-size:14px;font-family:Inter,sans-serif;
    background:${colors[type]};color:#fff;box-shadow:0 4px 20px rgba(0,0,0,0.4);
    animation:fadeIn 0.25s ease-out;max-width:400px;
  `;
    document.body.appendChild(el);
    setTimeout(() => el.remove(), 4000);
}

export const toast = {
    success: (msg: string) => showToast(msg, 'success'),
    error: (msg: string) => showToast(msg, 'error'),
    warning: (msg: string) => showToast(msg, 'warning'),
    info: (msg: string) => showToast(msg, 'info'),
};
