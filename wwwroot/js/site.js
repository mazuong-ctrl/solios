// =========================================================
// SOLIOS SUNCARE — site.js (vanilla JS, không cần thư viện)
// =========================================================
(function () {
    "use strict";

    document.documentElement.classList.add("js");

    const header = document.querySelector(".site-header");
    const toggle = document.querySelector(".nav-toggle");
    const nav = document.getElementById("site-nav");

    // 1) Header đổ bóng khi cuộn + hiện nút "lên đầu trang" sau khi cuộn xuống
    const toTop = document.querySelector(".to-top");
    const onScroll = () => {
        if (header) header.classList.toggle("is-scrolled", window.scrollY > 8);
        if (toTop) toTop.classList.toggle("is-visible", window.scrollY > 400);
    };
    onScroll();
    window.addEventListener("scroll", onScroll, { passive: true });

    // 2) Menu mobile
    if (toggle && nav) {
        const setOpen = (open) => {
            toggle.setAttribute("aria-expanded", String(open));
            toggle.setAttribute("aria-label", open ? "Close menu" : "Open menu");
            nav.classList.toggle("is-open", open);
        };
        toggle.addEventListener("click", () => setOpen(toggle.getAttribute("aria-expanded") !== "true"));
        nav.querySelectorAll("a").forEach((a) => a.addEventListener("click", () => setOpen(false)));
        document.addEventListener("keydown", (e) => { if (e.key === "Escape") setOpen(false); });
    }

    // 3) Hiệu ứng xuất hiện khi cuộn tới
    const revealEls = document.querySelectorAll(".reveal");
    if ("IntersectionObserver" in window) {
        const io = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                const el = entry.target;
                // So le nhẹ các phần tử anh em cho mượt
                const siblings = Array.from(el.parentElement ? el.parentElement.children : []).filter((n) => n.classList.contains("reveal"));
                el.style.transitionDelay = Math.min(siblings.indexOf(el), 5) * 80 + "ms";
                el.classList.add("is-visible");
                io.unobserve(el);
            });
        }, { threshold: 0.12, rootMargin: "0px 0px -40px 0px" });
        revealEls.forEach((el) => io.observe(el));
    } else {
        revealEls.forEach((el) => el.classList.add("is-visible"));
    }

    // 4) Đánh dấu mục menu đang xem (scroll spy)
    const spyLinks = document.querySelectorAll(".site-nav a[data-spy]");
    const sections = Array.from(spyLinks)
        .map((a) => document.getElementById(a.dataset.spy))
        .filter(Boolean);
    if (sections.length && "IntersectionObserver" in window) {
        const spy = new IntersectionObserver((entries) => {
            entries.forEach((entry) => {
                if (!entry.isIntersecting) return;
                spyLinks.forEach((a) => a.classList.toggle("is-active", a.dataset.spy === entry.target.id));
            });
        }, { rootMargin: "-45% 0px -50% 0px" });
        sections.forEach((s) => spy.observe(s));
    }

    // 5) Đếm số giá tiền 0 → 329,000 VND
    const formatVnd = (n) => Math.round(n).toLocaleString("en-US") + " VND";
    document.querySelectorAll("[data-count]").forEach((el) => {
        const target = Number(el.dataset.count);
        if (!target || !("IntersectionObserver" in window)) return;
        const obs = new IntersectionObserver((entries) => {
            if (!entries[0].isIntersecting) return;
            obs.disconnect();
            const duration = 1400;
            const start = performance.now();
            const tick = (now) => {
                const t = Math.min((now - start) / duration, 1);
                const eased = 1 - Math.pow(1 - t, 3);
                el.textContent = formatVnd(target * eased);
                if (t < 1) requestAnimationFrame(tick);
            };
            requestAnimationFrame(tick);
        }, { threshold: 0.6 });
        obs.observe(el);
    });

    // 6) Tooltip cho thang định vị giá
    document.querySelectorAll(".scale-track").forEach((track) => {
        const tip = track.querySelector(".scale-tip");
        if (!tip) return;
        const show = (dot) => {
            tip.textContent = dot.dataset.tip || "";
            tip.style.left = dot.style.left;
            tip.classList.add("is-visible");
        };
        const hide = () => tip.classList.remove("is-visible");
        track.querySelectorAll(".scale-dot").forEach((dot) => {
            dot.addEventListener("mouseenter", () => show(dot));
            dot.addEventListener("focus", () => show(dot));
            dot.addEventListener("click", () => show(dot));
            dot.addEventListener("mouseleave", hide);
            dot.addEventListener("blur", hide);
        });
    });

    // 7) Kiểm tra email phía client trước khi gửi form (server vẫn kiểm tra lại)
    const form = document.querySelector(".subscribe");
    if (form) {
        const input = form.querySelector("input[type=email]");
        const err = document.querySelector(".js-error");
        form.addEventListener("submit", (e) => {
            const value = (input.value || "").trim();
            const ok = /^[^\s@]+@[^\s@]+\.[^\s@]+$/.test(value);
            if (!ok) {
                e.preventDefault();
                if (err) { err.textContent = "Please enter a valid email address."; err.hidden = false; }
                input.focus();
                return;
            }
            // Static version (GitHub Pages) has no server: show the thank-you message here
            if (form.hasAttribute("data-static")) {
                e.preventDefault();
                let msg = form.parentElement.querySelector(".js-success");
                if (!msg) {
                    msg = document.createElement("p");
                    msg.className = "form-msg success js-success";
                    msg.setAttribute("role", "status");
                    form.insertAdjacentElement("afterend", msg);
                }
                msg.textContent = "Thank you! We'll let you know when Solios launches near you.";
                form.reset();
            }
        });
        input.addEventListener("input", () => { if (err) err.hidden = true; });
    }

    // 8) Năm hiện tại ở footer
    document.querySelectorAll("[data-year]").forEach((el) => { el.textContent = new Date().getFullYear(); });
})();
