// Fallback for browsers without the HTML Popover API (Safari < 17, i.e. iOS 16 and older).
// Loaded lazily by BlazyDropdown / BlazyMegamenu via `import("./_content/BlazyUI/blazyui-popover.js")`.
//
// Without native support nothing hides a [popover] element: the UA rule `[popover]:not(:popover-open)
// { display: none }` does not exist, and daisyUI's own hide rule uses `:popover-open`, which old Safari
// cannot parse, so the whole rule is dropped. This module supplies hide/show/position itself.
//
// Open state lives in a data attribute (not class/style, which Blazor owns), and all listeners are
// delegated on `document`, so it survives Blazor re-renders and re-created elements.

const OPEN = "data-blazy-open";
let installed = false;

// Set `window.blazyForcePopoverFallback = true` before Blazor starts to exercise this path in a
// browser that does support popovers (for testing).
export function ensure() {
    if (installed) {
        return;
    }
    if (!window.blazyForcePopoverFallback && "popover" in HTMLElement.prototype) {
        return; // native support: nothing to do
    }
    installed = true;

    const style = document.createElement("style");
    style.setAttribute("data-blazy-popover-fallback", "");
    style.textContent = `
[popover]:not([${OPEN}], .dropdown-open), .dropdown-close[popover] { display: none !important; transition: none !important; }
.dropdown[popover][${OPEN}] { display: block !important; opacity: 1 !important; scale: 1 !important;
  position: fixed !important; position-area: none !important; margin: 0 !important; inset: auto; z-index: 999; }`;
    document.head.appendChild(style);

    document.addEventListener("click", onClick, true);
    document.addEventListener("keydown", onKeyDown);
    window.addEventListener("resize", repositionAll);
    window.addEventListener("scroll", repositionAll, true);
}

function openPopovers() {
    return Array.from(document.querySelectorAll(`[popover][${OPEN}]`));
}

function invokerOf(popover) {
    return popover.id ? document.querySelector(`[popovertarget="${CSS.escape(popover.id)}"]`) : null;
}

function show(popover) {
    // popover="auto" semantics: opening one closes the others, except the ones it is nested in.
    for (const other of openPopovers()) {
        if (other !== popover && !other.contains(popover)) {
            hide(other);
        }
    }
    popover.setAttribute(OPEN, "");
    position(popover);
}

function hide(popover) {
    popover.removeAttribute(OPEN);
    if (popover.classList.contains("dropdown")) {
        popover.style.removeProperty("top");
        popover.style.removeProperty("left");
    }
}

// Only dropdowns are positioned here (below the trigger, start- or end-aligned, kept on screen).
// Other popovers (megamenu sheet/panels) keep whatever their own CSS gives them.
function position(popover) {
    if (!popover.classList.contains("dropdown")) {
        return;
    }
    const invoker = invokerOf(popover);
    if (!invoker) {
        return;
    }
    const gap = 4;
    const r = invoker.getBoundingClientRect();
    const w = popover.offsetWidth;
    const h = popover.offsetHeight;
    const vw = document.documentElement.clientWidth;
    const vh = document.documentElement.clientHeight;

    let left = popover.classList.contains("dropdown-end") ? r.right - w : r.left;
    left = Math.max(gap, Math.min(left, vw - w - gap));

    let top = popover.classList.contains("dropdown-top") ? r.top - h - gap : r.bottom + gap;
    if (top + h > vh && r.top - h - gap >= 0) {
        top = r.top - h - gap; // flip above when there is no room below
    }

    popover.style.setProperty("top", `${Math.max(gap, top)}px`);
    popover.style.setProperty("left", `${left}px`);
}

function repositionAll() {
    openPopovers().forEach(position);
}

function onClick(e) {
    const invoker = e.target instanceof Element ? e.target.closest("[popovertarget]") : null;
    if (invoker) {
        const target = document.getElementById(invoker.getAttribute("popovertarget"));
        if (target && target.hasAttribute("popover")) {
            e.preventDefault(); // suppress native activation where it partially exists
            const action = invoker.getAttribute("popovertargetaction") || "toggle";
            const isOpen = target.hasAttribute(OPEN);
            if (action === "hide" || (action === "toggle" && isOpen)) {
                hide(target);
            } else if (!isOpen) {
                show(target);
            }
            return;
        }
    }

    // Light dismiss: a click outside an open popover (and outside its trigger) closes it.
    for (const popover of openPopovers()) {
        if (popover.contains(e.target)) {
            continue;
        }
        const own = invokerOf(popover);
        if (own && own.contains(e.target)) {
            continue;
        }
        hide(popover);
    }
}

function onKeyDown(e) {
    if (e.key !== "Escape") {
        return;
    }
    const open = openPopovers();
    const last = open[open.length - 1];
    if (last) {
        hide(last);
        invokerOf(last)?.focus();
    }
}
