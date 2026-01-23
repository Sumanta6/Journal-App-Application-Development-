window.setTheme = function (mode) {
    if (mode === "dark") {
        document.body.classList.add("dark");
        localStorage.setItem("journalix-theme", "dark");
    } else {
        document.body.classList.remove("dark");
        localStorage.setItem("journalix-theme", "light");
    }
};

window.loadTheme = function () {
    const theme = localStorage.getItem("journalix-theme");
    if (theme === "dark") {
        document.body.classList.add("dark");
    } else {
        document.body.classList.remove("dark");
    }
};
