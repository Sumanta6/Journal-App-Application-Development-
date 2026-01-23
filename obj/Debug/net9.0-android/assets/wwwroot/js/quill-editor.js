window.quillEditor = {
    quill: null,

    init: function (elementId) {
        if (this.quill) {
            return; // ✅ PREVENT DOUBLE INIT
        }

        const el = document.getElementById(elementId);
        if (!el) return;

        this.quill = new Quill(el, {
            theme: "snow",
            placeholder: "What's on your mind today? Start writing..."
        });
    },

    getContent: function () {
        if (!this.quill) return "";
        return this.quill.root.innerHTML;
    },

    setContent: function (html) {
        if (!this.quill) return;
        this.quill.root.innerHTML = html;
    },

    clear: function () {
        if (!this.quill) return;
        this.quill.setText("");
    }
};
