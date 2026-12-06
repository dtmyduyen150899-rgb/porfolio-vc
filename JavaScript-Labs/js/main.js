document.addEventListener("DOMContentLoaded", function () {
    // 1. Dark / Light Theme Toggle
    const themeBtn = document.getElementById("themeToggle");
    if (themeBtn) {
        if (localStorage.getItem("jslabs-theme") === "dark") {
            document.body.classList.add("dark");
            themeBtn.textContent = "Chế độ Sáng";
        }
        themeBtn.addEventListener("click", function () {
            document.body.classList.toggle("dark");
            const isDark = document.body.classList.contains("dark");
            themeBtn.textContent = isDark ? "Chế độ Sáng" : "Chế độ Tối";
            localStorage.setItem("jslabs-theme", isDark ? "dark" : "light");
        });
    }

    // 2. Interactive Knowledge Tabs
    const tabBtns = document.querySelectorAll(".tab-btn");
    const panels = document.querySelectorAll(".knowledge-panel");
    tabBtns.forEach(function (btn) {
        btn.addEventListener("click", function () {
            const target = btn.getAttribute("data-target");
            tabBtns.forEach(function (b) { b.classList.remove("active"); });
            panels.forEach(function (p) { p.classList.remove("active"); });
            btn.classList.add("active");
            const activePanel = document.getElementById(target);
            if (activePanel) {
                activePanel.classList.add("active");
            }
        });
    });
});
