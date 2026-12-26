document.addEventListener("DOMContentLoaded", function () {
    const dataScript = document.getElementById("dashboardChartData");
    if (!dataScript || typeof Chart === "undefined") return;

    const chartData = JSON.parse(dataScript.textContent);

    const navyPalette = [
        "#344B40", "#496653", "#718B78", "#8FA995",
        "#B8C9B8", "#607D68", "#A3B8A5", "#D1DDD0"
    ];

    function renderChart(canvasId, type, labels, values, datasetLabel, useSingleColor, horizontal) {
        const canvas = document.getElementById(canvasId);
        if (!canvas) return;

        if (!labels || labels.length === 0) {
            const parent = canvas.parentElement;
            if (parent) {
                parent.innerHTML = '<div class="d-flex align-items-center justify-content-center h-100 text-muted small">Henüz görüntülenecek veri bulunmuyor.</div>';
            }
            return;
        }

        const bgColors = useSingleColor
            ? "#496653"
            : labels.map((_, idx) => navyPalette[idx % navyPalette.length]);

        const isCartesian = type === "bar" || type === "line";
        const isHorizontal = Boolean(horizontal && type === "bar");

        new Chart(canvas, {
            type: type,
            data: {
                labels: labels,
                datasets: [{
                    label: datasetLabel,
                    data: values,
                    backgroundColor: type === "line" ? "rgba(113, 139, 120, 0.18)" : bgColors,
                    borderColor: type === "line" ? "#344B40" : "#ffffff",
                    borderWidth: type === "line" ? 2.5 : 1.5,
                    tension: 0.3,
                    fill: type === "line",
                    borderRadius: type === "bar" ? 6 : 0
                }]
            },
            options: {
                indexAxis: isHorizontal ? "y" : "x",
                responsive: true,
                maintainAspectRatio: false,
                plugins: {
                    legend: {
                        display: !isCartesian,
                        position: "bottom",
                        labels: {
                            boxWidth: 12,
                            padding: 14,
                            font: { size: 12 }
                        }
                    }
                },
                scales: isCartesian ? {
                    y: isHorizontal ? {
                        grid: { display: false }
                    } : {
                        beginAtZero: true,
                        ticks: { precision: 0 },
                        grid: { color: "rgba(0,0,0,0.05)" }
                    },
                    x: isHorizontal ? {
                        beginAtZero: true,
                        ticks: { precision: 0 },
                        grid: { color: "rgba(0,0,0,0.05)" }
                    } : {
                        grid: { display: false }
                    }
                } : {}
            }
        });
    }

    renderChart("departmentChart", "bar", chartData.departmentLabels, chartData.departmentCounts, "Mezun Sayısı", true, false);
    renderChart("sectorChart", "doughnut", chartData.sectorLabels, chartData.sectorCounts, "Çalışan Mezun", false, false);
    renderChart("yearChart", "line", chartData.yearLabels, chartData.yearCounts, "Mezun Sayısı", true, false);
    renderChart("statusChart", "pie", chartData.statusLabels, chartData.statusCounts, "Mezun Sayısı", false, false);
    renderChart("cityChart", "bar", chartData.cityLabels, chartData.cityCounts, "Mezun Sayısı", false, false);
    renderChart("topCompanyChart", "bar", chartData.topCompanyLabels, chartData.topCompanyCounts, "Aktif Çalışan Mezun", true, true);
});
