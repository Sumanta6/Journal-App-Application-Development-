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

window.inactivity = {
    dotNetHelper: null,
    init: function (helper) {
        this.dotNetHelper = helper;
        const reset = () => {
            if (this.dotNetHelper) {
                this.dotNetHelper.invokeMethodAsync('ResetTimer');
            }
        };

        // Events to track activity
        window.addEventListener('mousemove', reset);
        window.addEventListener('mousedown', reset);
        window.addEventListener('keypress', reset);
        window.addEventListener('scroll', reset);
        window.addEventListener('touchstart', reset);
    }
};
