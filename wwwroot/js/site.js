/* =========================================================
   CrudApp – Main JS
   ========================================================= */
document.addEventListener('DOMContentLoaded', function () {

    // ── SIDEBAR TOGGLE ──────────────────────────────────────
    const sidebar       = document.getElementById('sidebar');
    const sidebarToggle = document.getElementById('sidebarToggle');
    const sidebarClose  = document.getElementById('sidebarClose');
    const overlay       = document.getElementById('sidebarOverlay');

    function openSidebar() {
        sidebar?.classList.add('open');
        overlay?.classList.add('show');
    }
    function closeSidebar() {
        sidebar?.classList.remove('open');
        overlay?.classList.remove('show');
    }

    sidebarToggle?.addEventListener('click', openSidebar);
    sidebarClose?.addEventListener('click', closeSidebar);
    overlay?.addEventListener('click', closeSidebar);

    // ── PASSWORD TOGGLE ─────────────────────────────────────
    // Called inline via onclick attribute
    window.togglePwd = function (inputId, btn) {
        const input = document.getElementById(inputId);
        if (!input) return;
        const isText = input.type === 'text';
        input.type = isText ? 'password' : 'text';
        const icon = btn.querySelector('i');
        if (icon) {
            icon.className = isText ? 'bi bi-eye' : 'bi bi-eye-slash';
        }
    };

    // ── AUTO-DISMISS ALERTS ─────────────────────────────────
    const alerts = document.querySelectorAll('.alert-toast');
    alerts.forEach(function (alert) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alert);
            bsAlert?.close();
        }, 4500);
    });

    // ── ACTIVE NAV HIGHLIGHT (fallback) ────────────────────
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll('.sidebar-link').forEach(function (link) {
        const href = link.getAttribute('href');
        if (href && path.startsWith(href.toLowerCase()) && href !== '/') {
            link.classList.add('active');
        }
    });

    // ── FORM SUBMIT LOADING STATE ──────────────────────────
    document.querySelectorAll('form[method="post"]').forEach(function (form) {
        form.addEventListener('submit', function () {
            const btn = form.querySelector('button[type="submit"]');
            if (btn && !btn.dataset.noLoading) {
                btn.disabled = true;
                const orig = btn.innerHTML;
                btn.innerHTML = '<span class="spinner-border spinner-border-sm me-2" role="status"></span>Processing…';
                // Re-enable after 8s as failsafe
                setTimeout(function () {
                    btn.disabled = false;
                    btn.innerHTML = orig;
                }, 8000);
            }
        });
    });
});
