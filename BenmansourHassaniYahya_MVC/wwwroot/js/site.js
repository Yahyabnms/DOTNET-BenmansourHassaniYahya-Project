const sidebarToggle = document.getElementById("sidebarToggle");
const sidebar = document.getElementById("pharmaSidebar");
const sidebarBackdrop = document.getElementById("sidebarBackdrop");

const setMobileSidebar = (open) => {
    sidebar?.classList.toggle("sidebar-open", open);
    sidebarToggle?.setAttribute("aria-expanded", open.toString());
    sidebarToggle?.setAttribute("aria-label", open ? "Masquer le menu" : "Afficher le menu");
};

sidebarToggle?.addEventListener("click", () => {
    if (window.matchMedia("(max-width: 991px)").matches) {
        setMobileSidebar(!sidebar?.classList.contains("sidebar-open"));
        return;
    }

    const collapsed = document.body.classList.toggle("sidebar-collapsed");
    localStorage.setItem("pharmaSidebarCollapsed", collapsed.toString());
    sidebarToggle.setAttribute("aria-expanded", (!collapsed).toString());
    sidebarToggle.setAttribute("aria-label", collapsed ? "Afficher le menu" : "Masquer le menu");
});

sidebarBackdrop?.addEventListener("click", () => setMobileSidebar(false));

sidebar?.querySelectorAll(".nav-link").forEach((link) => {
    link.addEventListener("click", () => {
        if (window.matchMedia("(max-width: 991px)").matches) {
            setMobileSidebar(false);
        }
    });
});

document.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
        setMobileSidebar(false);
    }
});

window.addEventListener("resize", () => {
    if (!window.matchMedia("(max-width: 991px)").matches) {
        setMobileSidebar(false);
    }
});

const sidebarPreference = localStorage.getItem("pharmaSidebarCollapsed");
if (sidebarPreference !== null) {
    document.body.classList.toggle("sidebar-collapsed", sidebarPreference === "true");
}

const collapsedOnLoad = document.body.classList.contains("sidebar-collapsed");
sidebarToggle?.setAttribute("aria-expanded", (!collapsedOnLoad).toString());

const globalSearch = document.getElementById("globalSearch");
const globalSearchInput = document.getElementById("globalSearchInput");
const globalSearchResults = document.getElementById("globalSearchResults");
let searchTimer;
let searchController;
let activeSearchOption = -1;

const hideGlobalSearch = () => {
    if (!globalSearchResults || !globalSearchInput) return;
    globalSearchResults.hidden = true;
    globalSearchInput.setAttribute("aria-expanded", "false");
    globalSearchInput.removeAttribute("aria-activedescendant");
    activeSearchOption = -1;
};

const showSearchMessage = (message) => {
    if (!globalSearchResults || !globalSearchInput) return;
    globalSearchResults.replaceChildren();
    const item = document.createElement("p");
    item.className = "global-search-message";
    item.textContent = message;
    globalSearchResults.append(item);
    globalSearchResults.hidden = false;
    globalSearchInput.setAttribute("aria-expanded", "true");
};

const renderGlobalSearch = (groups) => {
    if (!globalSearchResults || !globalSearchInput) return;
    globalSearchResults.replaceChildren();
    activeSearchOption = -1;

    if (!groups.length) {
        showSearchMessage("Aucun résultat trouvé.");
        return;
    }

    let optionIndex = 0;
    groups.forEach((group) => {
        const section = document.createElement("section");
        section.className = "global-search-group";
        section.setAttribute("role", "group");
        section.setAttribute("aria-label", group.category || "Résultats");
        const heading = document.createElement("h2");
        heading.textContent = group.category || "Résultats";
        section.append(heading);

        (group.results || []).forEach((result) => {
            if (!result.url) return;
            const destination = new URL(result.url, window.location.origin);
            if (destination.origin !== window.location.origin) return;
            const link = document.createElement("a");
            link.className = "global-search-option";
            link.id = `global-search-option-${optionIndex}`;
            link.href = destination.href;
            link.setAttribute("role", "option");
            link.setAttribute("aria-selected", "false");
            link.tabIndex = -1;
            link.dataset.searchOption = optionIndex.toString();
            const label = document.createElement("span");
            label.className = "global-search-label";
            label.textContent = result.label || "";
            const detail = document.createElement("small");
            detail.textContent = result.detail || "";
            link.append(label, detail);
            section.append(link);
            optionIndex++;
        });
        if (section.querySelector(".global-search-option")) globalSearchResults.append(section);
    });

    if (!optionIndex) {
        showSearchMessage("Aucun résultat trouvé.");
        return;
    }
    globalSearchResults.hidden = false;
    globalSearchInput.setAttribute("aria-expanded", "true");
};

const selectSearchOption = (index) => {
    if (!globalSearchResults || !globalSearchInput) return;
    const options = Array.from(globalSearchResults.querySelectorAll(".global-search-option"));
    if (!options.length) return;
    activeSearchOption = ((index % options.length) + options.length) % options.length;
    options.forEach((option, optionIndex) => option.setAttribute("aria-selected", (optionIndex === activeSearchOption).toString()));
    globalSearchInput.setAttribute("aria-activedescendant", options[activeSearchOption].id);
};

globalSearchInput?.addEventListener("input", () => {
    window.clearTimeout(searchTimer);
    searchController?.abort();
    const term = globalSearchInput.value.trim();
    if (term.length < 2) {
        hideGlobalSearch();
        return;
    }
    hideGlobalSearch();

    searchTimer = window.setTimeout(async () => {
        searchController = new AbortController();
        try {
            const url = new URL(globalSearchInput.dataset.suggestUrl, window.location.origin);
            url.searchParams.set("term", term);
            const response = await fetch(url, { signal: searchController.signal, headers: { Accept: "application/json" } });
            if (!response.ok) throw new Error("Search request failed.");
            const data = await response.json();
            renderGlobalSearch(Array.isArray(data.groups) ? data.groups : []);
        } catch (error) {
            if (error.name !== "AbortError") showSearchMessage("La recherche est momentanément indisponible.");
        }
    }, 220);
});

globalSearchInput?.addEventListener("keydown", (event) => {
    if (event.key === "Escape") {
        hideGlobalSearch();
        return;
    }
    if (event.key === "ArrowDown" || event.key === "ArrowUp") {
        const options = globalSearchResults?.querySelectorAll(".global-search-option") || [];
        if (options.length) {
            event.preventDefault();
            selectSearchOption(activeSearchOption + (event.key === "ArrowDown" ? 1 : -1));
        }
    }
    if (event.key === "Enter" && activeSearchOption >= 0) {
        globalSearchResults?.querySelectorAll(".global-search-option")[activeSearchOption]?.click();
    }
});

document.addEventListener("pointerdown", (event) => {
    if (globalSearch && !globalSearch.contains(event.target)) hideGlobalSearch();
});
