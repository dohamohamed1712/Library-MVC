// Bibliotheca — small progressive enhancements on top of Bootstrap.

(function () {
    "use strict";

    /* -------------------- Active navigation link -------------------- */
    const path = window.location.pathname.toLowerCase();
    document.querySelectorAll(".app-navbar .nav-link").forEach(function (link) {
        const href = (link.getAttribute("href") || "").toLowerCase();
        if (href !== "/" && path.startsWith(href)) {
            link.classList.add("active");
            link.setAttribute("aria-current", "page");
        }
    });

    /* -------------------- Live search suggestions -------------------- */
    const searchForm = document.querySelector('.app-navbar form[role="search"]');

    if (searchForm) {
        const input = searchForm.querySelector('input[name="Search"]');
        const group = input ? input.closest(".input-group") : null;

        if (input && group) {
            group.classList.add("position-relative");

            const box = document.createElement("div");
            box.className = "search-suggestions d-none";
            box.setAttribute("role", "listbox");
            group.appendChild(box);

            let timer = null;
            let controller = null;

            const hide = function () {
                box.classList.add("d-none");
                box.innerHTML = "";
            };

            const escapeHtml = function (value) {
                return String(value || "")
                    .replace(/&/g, "&amp;")
                    .replace(/</g, "&lt;")
                    .replace(/>/g, "&gt;")
                    .replace(/"/g, "&quot;");
            };

            const render = function (items, term) {
                if (!items.length) {
                    box.innerHTML =
                        '<div class="suggestion-empty">No matches for “' + escapeHtml(term) + '”</div>';
                } else {
                    box.innerHTML = items
                        .map(function (book) {
                            return (
                                '<a class="suggestion" href="/Books/Details/' + book.id + '">' +
                                '<span class="suggestion-title">' + escapeHtml(book.title) + "</span>" +
                                '<span class="suggestion-meta">' + escapeHtml(book.authors) +
                                (book.categoryName ? " · " + escapeHtml(book.categoryName) : "") +
                                "</span></a>"
                            );
                        })
                        .join("");
                }

                box.classList.remove("d-none");
            };

            input.addEventListener("input", function () {
                const term = input.value.trim();
                window.clearTimeout(timer);

                if (term.length < 2) {
                    hide();
                    return;
                }

                timer = window.setTimeout(async function () {
                    if (controller) controller.abort();
                    controller = new AbortController();

                    try {
                        const response = await fetch(
                            "/Books/Search?term=" + encodeURIComponent(term) + "&count=6",
                            { signal: controller.signal, headers: { "X-Requested-With": "XMLHttpRequest" } }
                        );

                        if (!response.ok) return;
                        render(await response.json(), term);
                    } catch (error) {
                        if (error.name !== "AbortError") hide();
                    }
                }, 250);
            });

            input.addEventListener("keydown", function (event) {
                if (event.key === "Escape") hide();
            });

            document.addEventListener("click", function (event) {
                if (!searchForm.contains(event.target)) hide();
            });
        }
    }

    /* -------------------- Confirm destructive forms -------------------- */
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
        form.addEventListener("submit", function (event) {
            if (!window.confirm(form.dataset.confirm)) event.preventDefault();
        });
    });

    /* -------------------- Cover image preview -------------------- */
    const fileInput = document.querySelector('input[type="file"]');

    if (fileInput) {
        const preview = document.createElement("img");
        preview.className = "cover-live-preview d-none";
        preview.alt = "Selected cover preview";
        fileInput.insertAdjacentElement("afterend", preview);

        fileInput.addEventListener("change", function () {
            const file = fileInput.files && fileInput.files[0];

            if (!file) {
                preview.classList.add("d-none");
                return;
            }

            preview.src = URL.createObjectURL(file);
            preview.classList.remove("d-none");
        });
    }

    /* -------------------- Auto-dismiss flash messages -------------------- */
    document.querySelectorAll(".app-alert").forEach(function (alert) {
        window.setTimeout(function () {
            if (window.bootstrap && window.bootstrap.Alert) {
                window.bootstrap.Alert.getOrCreateInstance(alert).close();
            }
        }, 6000);
    });
})();
