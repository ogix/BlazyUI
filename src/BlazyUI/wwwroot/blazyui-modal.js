// Opens BlazyUI modals as native modal dialogs (top layer, focus trap, inert background, Escape).
// Loaded lazily by BlazyModalProvider via `import("./_content/BlazyUI/blazyui-modal.js")`.

const state = new WeakMap();

export function show(dialog, dotNetRef, id) {
    if (!dialog || state.has(dialog)) {
        return;
    }

    const entry = { closingByApp: false };
    state.set(dialog, entry);

    // Escape: let .NET decide (CloseOnEscape, closing animation, result).
    dialog.addEventListener("cancel", (e) => {
        e.preventDefault();
        dotNetRef.invokeMethodAsync("OnDialogCancel", id);
    });

    // The browser can still close the dialog on its own (e.g. Chrome's close watcher
    // forces a close on a repeated Escape). Tell .NET so its state does not drift.
    dialog.addEventListener("close", () => {
        if (!entry.closingByApp) {
            dotNetRef.invokeMethodAsync("OnDialogClosed", id);
        }
    });

    if (!dialog.open) {
        dialog.showModal();
    }
}

export function close(dialog) {
    if (!dialog) {
        return;
    }

    const entry = state.get(dialog);
    if (entry) {
        entry.closingByApp = true;
    }

    if (dialog.open) {
        dialog.close();
    }
}
