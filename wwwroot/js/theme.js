window.theme = {
    set: function (mode) {
        document.body.classList.remove("light-theme", "dark-theme");
        document.body.classList.add(
            mode === "dark" ? "dark-theme" : "light-theme"
        );
        localStorage.setItem("theme", mode);
    },

    load: function () {
        const saved = localStorage.getItem("theme") || "light";
        document.body.classList.add(
            saved === "dark" ? "dark-theme" : "light-theme"
        );
    }
};
