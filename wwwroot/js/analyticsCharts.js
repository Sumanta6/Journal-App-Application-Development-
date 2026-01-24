window.analyticsCharts = {
    charts: {},

    destroy(id) {
        if (this.charts[id]) {
            this.charts[id].destroy();
            this.charts[id] = null;
        }
    },

    mood(data) {
        const ctx = document.getElementById("moodChart");
        if (!ctx) return;

        this.destroy("mood");

        this.charts.mood = new Chart(ctx, {
            type: "doughnut",
            data: {
                labels: Object.keys(data),
                datasets: [{
                    data: Object.values(data),
                    backgroundColor: ["#22c55e", "#38bdf8", "#ef4444"]
                }]
            },
            options: {
                responsive: true,
                plugins: {
                    legend: { position: "bottom" }
                }
            }
        });
    },

    tags(data) {
        const ctx = document.getElementById("tagChart");
        if (!ctx) return;

        this.destroy("tags");

        this.charts.tags = new Chart(ctx, {
            type: "bar",
            data: {
                labels: Object.keys(data),
                datasets: [{
                    data: Object.values(data),
                    backgroundColor: "#2563eb"
                }]
            },
            options: {
                indexAxis: "y",
                plugins: { legend: { display: false } }
            }
        });
    },

    words(labels, values) {
        const ctx = document.getElementById("wordChart");
        if (!ctx) return;

        this.destroy("words");

        this.charts.words = new Chart(ctx, {
            type: "line",
            data: {
                labels,
                datasets: [{
                    label: "Words",
                    data: values,
                    borderColor: "#f59e0b",
                    tension: 0.35
                }]
            },
            options: {
                responsive: true
            }
        });
    }
};
