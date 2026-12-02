const commentsPanel = document.querySelector("[data-project-comments]");

if (commentsPanel) {
    const form = commentsPanel.querySelector("[data-comment-form]");
    const list = commentsPanel.querySelector("[data-comment-list]");
    const empty = commentsPanel.querySelector("[data-comment-empty]");
    const status = commentsPanel.querySelector("[data-comment-status]");
    const submit = form.querySelector('button[type="submit"]');
    const message = form.elements.namedItem("content");
    const dateFormat = new Intl.DateTimeFormat(undefined, { dateStyle: "medium", timeStyle: "short" });

    function showStatus(text, isError = false) {
        status.textContent = text;
        status.classList.toggle("field-validation-error", isError);
    }

    async function readJson(response) {
        const isJson = response.headers.get("Content-Type")?.includes("application/json");
        const value = isJson ? await response.json() : null;
        if (!response.ok || !isJson) {
            throw new Error(value?.error ?? "Could not complete the request.");
        }
        return value;
    }

    async function loadComments() {
        const comments = await readJson(await fetch(commentsPanel.dataset.getUrl));
        list.replaceChildren();
        empty.hidden = comments.length > 0;

        for (const comment of comments) {
            const item = document.createElement("li");
            const content = document.createElement("p");
            content.textContent = comment.content;
            const posted = document.createElement("time");
            posted.dateTime = comment.createdDate;
            posted.textContent = dateFormat.format(new Date(comment.createdDate));
            item.append(content, posted);
            list.append(item);
        }
    }

    submit.disabled = true;
    loadComments()
        .catch(() => showStatus("Could not load comments. Refresh the page to try again.", true))
        .finally(() => { submit.disabled = false; });

    form.addEventListener("submit", async (event) => {
        event.preventDefault();
        if (submit.disabled) return;
        if (!message.value.trim()) {
            showStatus("Enter a comment.", true);
            message.focus();
            return;
        }

        submit.disabled = true;
        showStatus("Posting comment…");
        try {
            await readJson(await fetch(form.action, {
                method: "POST",
                body: new FormData(form)
            }));
            message.value = "";
            try {
                await loadComments();
                showStatus("Comment added successfully.");
            } catch {
                showStatus("Comment added. Refresh the page to view the updated list.", true);
            }
        } catch (error) {
            showStatus(error.message, true);
        } finally {
            submit.disabled = false;
        }
    });
}
