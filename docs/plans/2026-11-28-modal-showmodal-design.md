# BlazyModal: open dialogs with `showModal()`

**Date:** 2026-11-28
**Status:** Implemented
**Supersedes (in part):** `2026-01-19-modal-design.md` (rendering only; the service API is unchanged)

## Problem

`BlazyModalProvider` rendered `<dialog class="modal modal-open">` and showed it only through the
`modal-open` class. daisyUI's recommended method is the native `<dialog>` opened with
`showModal()`. Showing it by class alone looks the same but skips everything the browser does for
a modal dialog:

- Escape does nothing (the library had no keyboard handling).
- Focus stays on the page behind; Tab reaches background controls.
- The dialog is not `[open]`, so assistive technology does not announce a modal.
- It is stacked by z-index, so top-layer elements (popover dropdowns, tooltips) can render above it.

## Design

### JS module

The library ships `wwwroot/blazyui-modal.js` (served at `_content/BlazyUI/blazyui-modal.js`),
loaded lazily through `IJSRuntime.InvokeAsync<IJSObjectReference>("import", ...)` the first time
a modal is shown. It exports:

- `show(dialog, dotNetRef, id)` calls `dialog.showModal()` and wires up:
  - `cancel` (Escape): `preventDefault()`, then `dotNetRef.invokeMethodAsync("OnDialogCancel", id)`.
    .NET decides whether to close, so the closing animation and result handling stay in one place.
  - `close`: if the dialog closed without .NET asking (e.g. Chrome's close-watcher forcing a close
    on a repeated Escape), it reports `OnDialogCancel` too, so the service state cannot drift.
- `close(dialog)` marks the close as intentional and calls `dialog.close()`.

### Provider

- `@key="modal.Id"` on each `<dialog>` so Blazor never reuses one dialog element for another
  modal when the list changes (the JS state is bound to the element).
- `OnAfterRenderAsync` calls `show` once for each modal not yet shown.
- Closing (buttons, backdrop, Escape, or `BlazyModalInstance.Close` from custom content) removes
  `modal-open`, calls JS `close`, waits 300 ms for daisyUI's exit transition, then removes the
  modal from the service.
- The `modal-open` class is kept while open, so the dialog still shows if JS is unavailable
  (prerendering, or the import fails). In that case it falls back to the old behaviour.
- `JSDisconnectedException` / `JSException` are caught (Blazor Server circuit loss, prerendering).

### Options

`BlazyModalOptions.CloseOnEscape` (default `true`). Escape closes with `Confirmed = false`.
Built-in Info/Warning/Error/Confirm dialogs all close on Escape; for Confirm that means "cancel",
matching the native dialog semantics.

## Non-goals

- The popover-based modal (`[popover]`, daisyUI 5.6+). `showModal()` gives the same top layer plus
  inert background and focus handling, which popover does not.
