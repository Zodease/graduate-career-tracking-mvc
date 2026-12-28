document.addEventListener("DOMContentLoaded", function () {
    // 1. İlk Kez Gelenler İçin Hızlı Başlangıç Rehberi (localStorage)
    const onboardingBanner = document.getElementById("adminOnboardingBanner");
    const dismissOnboardingBtn = document.getElementById("dismissAdminOnboardingBtn");
    const onboardingKey = "mezunTakip.hideAdminOnboarding";

    if (onboardingBanner) {
        if (localStorage.getItem(onboardingKey) !== "true") {
            onboardingBanner.classList.remove("d-none");
        }
        if (dismissOnboardingBtn) {
            dismissOnboardingBtn.addEventListener("click", function () {
                onboardingBanner.classList.add("d-none");
                localStorage.setItem(onboardingKey, "true");
                if (window.showBentoToast) {
                    window.showBentoToast("Hızlı başlangıç gizlendi. Üst menüdeki Rehber'den tekrar açabilirsiniz.");
                }
            });
        }
    }

    // 2. Yıllara Göre Mezun Akışı (Smooth Area Chart)
    const dataScript = document.getElementById("dashboardChartData");
    const flowCanvas = document.getElementById("flowChart");
    let flowChartInstance = null;

    if (dataScript && flowCanvas && typeof Chart !== "undefined") {
        const chartData = JSON.parse(dataScript.textContent);
        const allLabels = chartData.yearLabels || [];
        const allCounts = chartData.yearCounts || [];

        function renderFlowChart(range) {
            const labels = range === "recent" && allLabels.length > 3 ? allLabels.slice(-3) : allLabels;
            const counts = range === "recent" && allCounts.length > 3 ? allCounts.slice(-3) : allCounts;

            if (flowChartInstance) {
                flowChartInstance.destroy();
            }

            if (!labels.length) {
                flowCanvas.parentElement.innerHTML = '<div class="d-flex align-items-center justify-content-center h-100 text-muted small">Henüz mezuniyet yılı verisi bulunmuyor.</div>';
                return;
            }

            const ctx = flowCanvas.getContext("2d");
            const gradient = ctx.createLinearGradient(0, 0, 0, 220);
            gradient.addColorStop(0, "rgba(16, 185, 129, 0.28)");
            gradient.addColorStop(1, "rgba(16, 185, 129, 0.0)");

            flowChartInstance = new Chart(flowCanvas, {
                type: "line",
                data: {
                    labels: labels,
                    datasets: [{
                        label: "Mezun Sayısı",
                        data: counts,
                        borderColor: "#059669",
                        borderWidth: 3,
                        backgroundColor: gradient,
                        fill: true,
                        tension: 0.42,
                        pointBackgroundColor: "#0A2E23",
                        pointBorderColor: "#ffffff",
                        pointBorderWidth: 2,
                        pointRadius: 5,
                        pointHoverRadius: 7
                    }]
                },
                options: {
                    responsive: true,
                    maintainAspectRatio: false,
                    plugins: {
                        legend: { display: false },
                        tooltip: {
                            backgroundColor: "#0A2E23",
                            titleFont: { family: "Space Grotesk" },
                            bodyFont: { family: "Plus Jakarta Sans" },
                            padding: 10,
                            cornerRadius: 12
                        }
                    },
                    scales: {
                        y: {
                            beginAtZero: true,
                            ticks: { precision: 0, color: "#5C6B64" },
                            grid: { color: "rgba(10, 46, 35, 0.06)" },
                            border: { display: false }
                        },
                        x: {
                            ticks: { color: "#5C6B64" },
                            grid: { display: false },
                            border: { display: false }
                        }
                    }
                }
            });
        }

        renderFlowChart("all");

        document.querySelectorAll("[data-flow-range]").forEach(function (btn) {
            btn.addEventListener("click", function () {
                document.querySelectorAll("[data-flow-range]").forEach(function (b) {
                    b.classList.remove("active");
                });
                btn.classList.add("active");
                renderFlowChart(btn.getAttribute("data-flow-range"));
            });
        });
    }

    // 3. Şehir Nabzı & Canlı Arama ile Mezun Akışını Filtreleme
    let activeCity = "";
    const searchInput = document.getElementById("dashboardLiveSearch");
    const gradCols = document.querySelectorAll(".graduate-feed-col");
    const emptyFilterMsg = document.getElementById("liveGraduatesEmptyFilter");
    const cityTiles = document.querySelectorAll(".city-pulse-tile");
    const resetCityBtn = document.getElementById("resetCityFilterBtn");

    function filterLiveGraduates() {
        const query = (searchInput ? searchInput.value : "").trim().toLocaleLowerCase("tr-TR");
        let visibleCount = 0;

        gradCols.forEach(function (col) {
            const name = (col.getAttribute("data-name") || "").toLocaleLowerCase("tr-TR");
            const company = (col.getAttribute("data-company") || "").toLocaleLowerCase("tr-TR");
            const city = (col.getAttribute("data-city") || "").toLocaleLowerCase("tr-TR");

            const matchesCity = !activeCity || city === activeCity.toLocaleLowerCase("tr-TR");
            const matchesQuery = !query || name.includes(query) || company.includes(query) || city.includes(query);
            const show = matchesCity && matchesQuery;

            col.classList.toggle("d-none", !show);
            if (show) visibleCount++;
        });

        if (emptyFilterMsg) {
            emptyFilterMsg.classList.toggle("d-none", visibleCount > 0 || gradCols.length === 0);
        }
    }

    if (searchInput) {
        searchInput.addEventListener("input", filterLiveGraduates);
    }

    cityTiles.forEach(function (tile) {
        tile.addEventListener("click", function () {
            const city = tile.getAttribute("data-city") || "";
            if (activeCity === city) {
                activeCity = "";
                tile.classList.remove("active");
            } else {
                activeCity = city;
                cityTiles.forEach(function (t) { t.classList.remove("active"); });
                tile.classList.add("active");
                if (window.showBentoToast) {
                    window.showBentoToast(city + " mezunu filtrelendi");
                }
            }
            filterLiveGraduates();
        });
    });

    if (resetCityBtn) {
        resetCityBtn.addEventListener("click", function () {
            activeCity = "";
            cityTiles.forEach(function (t) { t.classList.remove("active"); });
            filterLiveGraduates();
        });
    }

    // 4. Bölüm Kapsül Bar Toast
    document.querySelectorAll("[data-dept-toast]").forEach(function (bar) {
        bar.addEventListener("click", function () {
            if (window.showBentoToast) {
                window.showBentoToast(bar.getAttribute("data-dept-toast"));
            }
        });
    });

    // 5. Slide-Over Mezun Profil Kartı (Drawer)
    const drawer = document.getElementById("detailDrawer");
    const backdrop = document.getElementById("detailDrawerBackdrop");
    const closeDrawerBtn = document.getElementById("closeDrawerBtn");

    function closeDrawer() {
        if (drawer) drawer.classList.remove("open");
        if (backdrop) backdrop.classList.remove("open");
    }

    if (closeDrawerBtn) closeDrawerBtn.addEventListener("click", closeDrawer);
    if (backdrop) backdrop.addEventListener("click", closeDrawer);

    document.querySelectorAll(".graduate-feed-card").forEach(function (card) {
        card.addEventListener("click", function () {
            const id = card.getAttribute("data-grad-id");
            const avatar = document.getElementById("drawerAvatar");
            if (avatar) {
                avatar.textContent = card.getAttribute("data-grad-initials") || "M";
                avatar.style.backgroundColor = card.getAttribute("data-grad-bg") || "#0A2E23";
                avatar.style.color = card.getAttribute("data-grad-fg") || "#FFFFFF";
            }
            document.getElementById("drawerName").textContent = card.getAttribute("data-grad-name") || "";
            document.getElementById("drawerDeptYear").textContent =
                (card.getAttribute("data-grad-dept") || "") + " • " + (card.getAttribute("data-grad-year") || "") + " Mezunu";
            document.getElementById("drawerStatus").textContent = card.getAttribute("data-grad-status") || "-";
            document.getElementById("drawerCompany").textContent = card.getAttribute("data-grad-company") || "-";
            document.getElementById("drawerTitle").textContent = card.getAttribute("data-grad-title") || "-";
            document.getElementById("drawerSector").textContent = card.getAttribute("data-grad-sector") || "-";
            document.getElementById("drawerCity").textContent = card.getAttribute("data-grad-city") || "-";
            document.getElementById("drawerEmail").textContent = card.getAttribute("data-grad-email") || "-";

            document.getElementById("drawerDetailsLink").href = "/Graduates/Details/" + id;
            document.getElementById("drawerEditLink").href = "/Graduates/Edit/" + id;

            if (drawer) drawer.classList.add("open");
            if (backdrop) backdrop.classList.add("open");
        });
    });
});
