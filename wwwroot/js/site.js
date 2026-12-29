document.addEventListener("DOMContentLoaded", function () {
    // 1. Mobil Sidebar Açma / Kapama
    const sidebar = document.getElementById("appSidebar");
    const overlay = document.getElementById("sidebarOverlay");
    const toggleBtn = document.getElementById("sidebarToggleBtn");
    const closeBtn = document.getElementById("sidebarCloseBtn");

    function openSidebar() {
        if (sidebar) sidebar.classList.add("show");
        if (overlay) overlay.classList.add("show");
    }

    function closeSidebar() {
        if (sidebar) sidebar.classList.remove("show");
        if (overlay) overlay.classList.remove("show");
    }

    if (toggleBtn) toggleBtn.addEventListener("click", openSidebar);
    if (closeBtn) closeBtn.addEventListener("click", closeSidebar);
    if (overlay) overlay.addEventListener("click", closeSidebar);

    // 2. Ortak Silme Onay Modalı
    const deleteModalEl = document.getElementById("deleteConfirmModal");
    if (deleteModalEl) {
        const deleteModal = new bootstrap.Modal(deleteModalEl);
        const deleteForm = document.getElementById("deleteConfirmForm");
        const deleteMessage = document.getElementById("deleteConfirmMessage");

        document.addEventListener("click", function (event) {
            const button = event.target.closest("[data-delete-url]");
            if (!button) return;

            const url = button.getAttribute("data-delete-url");
            const message = button.getAttribute("data-delete-message") ||
                "Bu kaydı silmek istediğinizden emin misiniz? Bu işlem geri alınamaz.";

            if (deleteForm && url) {
                deleteForm.setAttribute("action", url);
            }
            if (deleteMessage) {
                deleteMessage.textContent = message;
            }
            deleteModal.show();
        });
    }

    // 3. Kariyer Formu: "Halen Çalışıyor" & Tarih Doğrulama
    const isCurrentCheckbox = document.getElementById("IsCurrentJob");
    const endDateInput = document.getElementById("EndDate");
    const startDateInput = document.getElementById("StartDate");

    function syncEndDateState() {
        if (!isCurrentCheckbox || !endDateInput) return;
        if (isCurrentCheckbox.checked) {
            endDateInput.value = "";
            endDateInput.setAttribute("disabled", "disabled");
        } else {
            endDateInput.removeAttribute("disabled");
        }
    }

    if (isCurrentCheckbox && endDateInput) {
        syncEndDateState();
        isCurrentCheckbox.addEventListener("change", syncEndDateState);
    }

    function validateCareerDates() {
        if (!startDateInput || !endDateInput) return true;
        if (isCurrentCheckbox && isCurrentCheckbox.checked) {
            endDateInput.setCustomValidity("");
            return true;
        }
        if (startDateInput.value && endDateInput.value && endDateInput.value < startDateInput.value) {
            endDateInput.setCustomValidity("Bitiş tarihi, başlangıç tarihinden önce olamaz.");
            return false;
        }
        endDateInput.setCustomValidity("");
        return true;
    }

    if (startDateInput && endDateInput) {
        startDateInput.addEventListener("change", validateCareerDates);
        endDateInput.addEventListener("change", validateCareerDates);
    }

    // 4. Başarı mesajlarını 6 saniye sonra yumuşak kapat
    document.querySelectorAll(".alert-success.alert-dismissible").forEach(function (alertEl) {
        setTimeout(function () {
            const bsAlert = bootstrap.Alert.getOrCreateInstance(alertEl);
            if (bsAlert) bsAlert.close();
        }, 6000);
    });

    // 5. Masaustu sidebar daraltma / genisletme
    const appWrapper = document.querySelector(".app-wrapper");
    const collapseBtn = document.getElementById("sidebarCollapseBtn");

    if (appWrapper && collapseBtn) {
        const storageKey = "mezunTakip.sidebarCollapsed";

        function setSidebarCollapsed(collapsed) {
            appWrapper.classList.toggle("sidebar-collapsed", collapsed);
            collapseBtn.innerHTML = collapsed
                ? '<i class="bi bi-chevron-right"></i>'
                : '<i class="bi bi-chevron-left"></i>';
            collapseBtn.setAttribute("aria-expanded", String(!collapsed));
            collapseBtn.setAttribute("aria-label", collapsed ? "Menüyü genişlet" : "Menüyü daralt");
            collapseBtn.title = collapsed ? "Menüyü genişlet" : "Menüyü daralt";
        }

        const savedState = localStorage.getItem(storageKey) === "true";
        setSidebarCollapsed(savedState && window.innerWidth >= 992);

        collapseBtn.addEventListener("click", function () {
            const collapsed = !appWrapper.classList.contains("sidebar-collapsed");
            setSidebarCollapsed(collapsed);
            localStorage.setItem(storageKey, String(collapsed));
        });

        // Mobil gorunume gecince masaustu daraltma durumunu koru, mobil paneli etkileme.
        window.addEventListener("resize", function () {
            if (window.innerWidth < 992) {
                appWrapper.classList.remove("sidebar-collapsed");
            } else {
                setSidebarCollapsed(localStorage.getItem(storageKey) === "true");
            }
        });
    }

    // 6. Tüm tarayıcılarda yumuşak sayfa geçişi (Admin & Mezun Portalı)
    const contentArea = document.querySelector(".content-area");
    const prefersReducedMotion =
        window.matchMedia &&
        window.matchMedia("(prefers-reduced-motion: reduce)").matches;

    if (contentArea && !prefersReducedMotion) {
        window.addEventListener("pageshow", function (event) {
            if (event.persisted) {
                contentArea.classList.remove("page-leaving");
            }
        });

        document.addEventListener("click", function (event) {
            if (event.defaultPrevented || event.button !== 0 || event.metaKey || event.ctrlKey || event.shiftKey || event.altKey) {
                return;
            }

            const link = event.target.closest("a[href]");
            if (!link) return;

            const href = link.getAttribute("href");
            if (!href || href.startsWith("#") || href.startsWith("javascript:") || link.hasAttribute("download")) {
                return;
            }

            const target = link.getAttribute("target");
            if (target && target !== "_self") return;

            if (link.origin !== window.location.origin) return;
            if (link.href === window.location.href) return;

            event.preventDefault();

            if (link.classList.contains("sidebar-link")) {
                document.querySelectorAll(".sidebar-link.active").forEach(function (el) {
                    el.classList.remove("active");
                });
                link.classList.add("active");
            }

            contentArea.classList.add("page-leaving");

            setTimeout(function () {
                window.location.href = link.href;
            }, 190);
        });
    }

    // 7. Hızlı Arama & Komut Paleti (Ctrl+K / Cmd+K)
    const quickNavModalEl = document.getElementById("quickNavModal");
    const quickNavInput = document.getElementById("quickNavInput");
    const quickNavItems = document.querySelectorAll("#quickNavList .quick-nav-item");

    if (quickNavModalEl) {
        const quickNavModal = new bootstrap.Modal(quickNavModalEl);

        document.addEventListener("keydown", function (event) {
            if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === "k") {
                event.preventDefault();
                quickNavModal.show();
            }
        });

        quickNavModalEl.addEventListener("shown.bs.modal", function () {
            if (quickNavInput) {
                quickNavInput.value = "";
                quickNavItems.forEach(function (item) {
                    item.classList.remove("d-none");
                });
                quickNavInput.focus();
            }
        });

        if (quickNavInput) {
            quickNavInput.addEventListener("input", function () {
                const term = quickNavInput.value.trim().toLocaleLowerCase("tr-TR");
                quickNavItems.forEach(function (item) {
                    const text = (item.textContent + " " + (item.getAttribute("data-keywords") || "")).toLocaleLowerCase("tr-TR");
                    item.classList.toggle("d-none", term.length > 0 && !text.includes(term));
                });
            });
        }
    }
});

// 8. Global Bento Toast Bildirimi
window.showBentoToast = function (message) {
    let toastEl = document.getElementById("bentoGlobalToast");
    if (!toastEl) {
        toastEl = document.createElement("div");
        toastEl.id = "bentoGlobalToast";
        toastEl.className = "bento-toast";
        toastEl.innerHTML = '<span class="bento-toast-dot"></span><span class="bento-toast-msg"></span>';
        document.body.appendChild(toastEl);
    }
    const msgEl = toastEl.querySelector(".bento-toast-msg");
    if (msgEl) msgEl.textContent = message;
    toastEl.classList.add("show");
    clearTimeout(window.__bentoToastTimer);
    window.__bentoToastTimer = setTimeout(function () {
        toastEl.classList.remove("show");
    }, 3200);
};
