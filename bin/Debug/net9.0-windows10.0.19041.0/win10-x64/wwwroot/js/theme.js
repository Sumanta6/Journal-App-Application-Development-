window.theme = {
    set: function (mode) {
        document.documentElement.classList.remove("light-theme", "dark-theme");
        document.documentElement.classList.add(mode + "-theme");
        localStorage.setItem("theme", mode);
    },

    load: function () {
        // DEFAULT = LIGHT (no auto dark)
        const saved = localStorage.getItem("theme") || "light";
        document.documentElement.classList.add(saved + "-theme");
        return saved;
    }
};
