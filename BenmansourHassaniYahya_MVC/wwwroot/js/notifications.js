(() => {
    const menu = document.getElementById("notificationMenu");
    const toggle = document.getElementById("notificationToggle");
    const dropdown = document.getElementById("notificationDropdown");
    const badge = document.getElementById("notificationBadge");
    const list = document.getElementById("notificationList");
    const status = document.getElementById("notificationStatus");
    const markAllButton = document.getElementById("notificationMarkAll");
    const token = document.querySelector("#notificationAntiForgery input[name='__RequestVerificationToken']")?.value;

    if (!menu || !toggle || !dropdown || !badge || !list || !markAllButton) return;

    let refreshInProgress = false;

    const sameOriginUrl = (value) => {
        const url = new URL(value, window.location.origin);
        if (url.origin !== window.location.origin) throw new Error("Notification URL must be local.");
        return url;
    };

    const setStatus = (message) => {
        if (!status) return;
        status.textContent = message;
        status.hidden = !message;
    };

    const updateBadge = (count) => {
        const unreadCount = Number.isFinite(count) ? Math.max(0, count) : 0;
        badge.textContent = unreadCount > 99 ? "99+" : unreadCount.toString();
        badge.hidden = unreadCount === 0;
        toggle.setAttribute("aria-label", unreadCount ? `Notifications, ${unreadCount} non lue(s)` : "Notifications");
        markAllButton.disabled = unreadCount === 0;
    };

    const formatDate = (value) => {
        const date = new Date(value);
        return Number.isNaN(date.getTime()) ? "" : date.toLocaleString("fr-MA", { dateStyle: "short", timeStyle: "short" });
    };

    const iconForType = (type) => {
        if (type === "out-of-stock") return "fa-circle-exclamation";
        if (type === "expiry") return "fa-hourglass-half";
        return "fa-box-open";
    };

    const renderNotifications = (notifications) => {
        list.replaceChildren();
        if (!notifications.length) {
            const empty = document.createElement("li");
            empty.className = "notification-empty";
            empty.textContent = "Aucune notification";
            list.append(empty);
            return;
        }

        notifications.forEach((notification) => {
            const item = document.createElement("li");
            item.className = `notification-item${notification.isRead ? " is-read" : " is-unread"}`;

            const link = document.createElement("a");
            link.className = "notification-link";
            link.href = sameOriginUrl(notification.url).href;
            const icon = document.createElement("span");
            icon.className = `notification-type-icon ${notification.type || ""}`;
            const iconElement = document.createElement("i");
            iconElement.className = `fa-solid ${iconForType(notification.type)}`;
            iconElement.setAttribute("aria-hidden", "true");
            icon.append(iconElement);

            const content = document.createElement("span");
            content.className = "notification-content";
            const title = document.createElement("strong");
            title.textContent = notification.title || "Notification";
            const message = document.createElement("span");
            message.textContent = notification.message || "";
            const date = document.createElement("small");
            date.textContent = formatDate(notification.createdAt);
            content.append(title, message, date);
            link.append(icon, content);
            link.addEventListener("click", async (event) => {
                if (notification.isRead) return;
                event.preventDefault();
                try {
                    await markRead(notification.id);
                    window.location.assign(link.href);
                } catch {
                    setStatus("Impossible de marquer cette notification comme lue. Réessayez.");
                }
            });
            item.append(link);

            if (!notification.isRead) {
                const readButton = document.createElement("button");
                readButton.type = "button";
                readButton.className = "notification-read-button";
                readButton.setAttribute("aria-label", "Marquer comme lue");
                readButton.title = "Marquer comme lue";
                const checkIcon = document.createElement("i");
                checkIcon.className = "fa-solid fa-check";
                checkIcon.setAttribute("aria-hidden", "true");
                readButton.append(checkIcon);
                readButton.addEventListener("click", async () => {
                    readButton.disabled = true;
                    try {
                        await markRead(notification.id);
                    } catch {
                        readButton.disabled = false;
                        setStatus("Impossible de marquer cette notification comme lue. Réessayez.");
                    }
                });
                item.append(readButton);
            }
            list.append(item);
        });
    };

    const refreshNotifications = async () => {
        if (refreshInProgress || document.visibilityState === "hidden") return;
        refreshInProgress = true;
        list.setAttribute("aria-busy", "true");
        try {
            const response = await fetch(sameOriginUrl(menu.dataset.listUrl), {
                headers: { Accept: "application/json" },
                credentials: "same-origin",
                cache: "no-store"
            });
            if (!response.ok) throw new Error("Unable to load notifications.");
            const data = await response.json();
            updateBadge(data.unreadCount);
            renderNotifications(Array.isArray(data.notifications) ? data.notifications : []);
            setStatus("");
        } catch (error) {
            setStatus("Les notifications sont temporairement indisponibles.");
            console.error("Notification refresh failed.", error);
        } finally {
            list.setAttribute("aria-busy", "false");
            refreshInProgress = false;
        }
    };

    const post = async (value, id) => {
        if (!token) throw new Error("Missing anti-forgery token.");
        const url = sameOriginUrl(value);
        if (id !== undefined) url.searchParams.set("id", id.toString());
        const response = await fetch(url, {
            method: "POST",
            headers: { Accept: "application/json", RequestVerificationToken: token },
            credentials: "same-origin",
            cache: "no-store"
        });
        if (!response.ok) throw new Error("Notification update failed.");
        return response.json();
    };

    const markRead = async (id) => {
        const result = await post(menu.dataset.markReadUrl, id);
        updateBadge(result.unreadCount);
        await refreshNotifications();
    };

    toggle.addEventListener("click", async () => {
        const open = dropdown.hidden;
        dropdown.hidden = !open;
        toggle.setAttribute("aria-expanded", open.toString());
        if (open) await refreshNotifications();
    });

    markAllButton.addEventListener("click", async () => {
        markAllButton.disabled = true;
        try {
            await post(menu.dataset.markAllReadUrl);
            await refreshNotifications();
        } catch (error) {
            setStatus("Impossible de mettre à jour les notifications. Réessayez.");
            console.error("Mark-all-read failed.", error);
            markAllButton.disabled = false;
        }
    });

    document.addEventListener("pointerdown", (event) => {
        if (!menu.contains(event.target)) {
            dropdown.hidden = true;
            toggle.setAttribute("aria-expanded", "false");
        }
    });

    document.addEventListener("keydown", (event) => {
        if (event.key === "Escape" && !dropdown.hidden) {
            dropdown.hidden = true;
            toggle.setAttribute("aria-expanded", "false");
            toggle.focus();
        }
    });

    document.addEventListener("visibilitychange", () => {
        if (document.visibilityState === "visible") refreshNotifications();
    });

    refreshNotifications();
    window.setInterval(refreshNotifications, 30000);
})();
