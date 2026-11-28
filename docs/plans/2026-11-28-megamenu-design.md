# Megamenu Component Design

## Overview

`BlazyMegamenu` wraps daisyUI 5.6+'s `megamenu`. It is a large horizontal top-of-page menu where
each top-level item opens a panel (a native HTML popover) with links or any custom content. It uses
**no JavaScript**: opening, closing and light-dismiss all come from the Popover API
(`popover` + `popovertarget`), and positioning comes from CSS anchor positioning.

## daisyUI markup

```html
<!-- optional: opens the whole menu on small screens -->
<button class="btn sm:hidden" popovertarget="mm">Menu</button>

<div class="megamenu max-sm:megamenu-vertical megamenu-wide" id="mm" popover>
  <span class="megamenu-active"></span>          <!-- sliding hover/open indicator -->
  <button popovertarget="a1">Services</button>   <!-- trigger -->
  <div id="a1" popover> …panel… </div>          <!-- panel: MUST directly follow its trigger -->
  <button popovertarget="a2">AI</button>
  <div id="a2" popover> … </div>
  <a href="/pricing">Pricing</a>                 <!-- plain link: direct child -->
</div>
```

### Why the DOM must stay flat

The CSS in `node_modules/daisyui/components/megamenu.css` keys off sibling and child structure:

- `[popovertarget]:has(+[popover]:popover-open)` rotates the arrow, so the panel must be the
  **immediate next sibling** of its trigger.
- `:nth-child(N of [popovertarget])` / `:nth-child(N of [popover])` give trigger N anchor name
  `--mmN`; the `.megamenu-active` span moves to `anchor(--mmN)`.
- `>:is(a,button):not([popovertarget])` styles plain links, so they must be **direct children**.

So the components render **no wrapper elements**. `BlazyMegamenuItem` renders two root nodes
(trigger + panel). The CSS has rules for **up to 10 items and 10 plain links** per menu.

## Components

| Component | Renders | Notes |
|-----------|---------|-------|
| `BlazyMegamenu` | `<div class="megamenu …">` + `<span class="megamenu-active">` + `ChildContent` | container |
| `BlazyMegamenuItem` | `<button popovertarget=id>` + `<div id popover>` | one top-level item with a panel |
| `BlazyMegamenuToggle` | `<button class="btn sm:hidden" popovertarget=For>` | small-screen opener for a `Responsive` menu; can be placed anywhere (e.g. `navbar-end`) |

Plain links are written directly as children: `<a href="…">` or `<NavLink>` (renders an `<a>`).

## Parameters

```csharp
// BlazyMegamenu : BlazyComponentBase
[Parameter] public string Id { get; set; }                       // auto-generated if not set; needed by BlazyMegamenuToggle
[Parameter] public BlazyMegamenuSize Size { get; set; }          // Default, ExtraSmall … ExtraLarge → megamenu-xs … -xl
[Parameter] public BlazyMegamenuWidth Width { get; set; }        // Default (panel sized to content), Wide (megamenu-wide), Full (megamenu-full)
[Parameter] public bool Responsive { get; set; }                 // adds popover + max-sm:megamenu-vertical
[Parameter] public bool CloseOnNavigation { get; set; } = true;
[Parameter] public RenderFragment? ChildContent { get; set; }

// BlazyMegamenuItem : BlazyComponentBase
[Parameter] public string? Title { get; set; }
[Parameter] public RenderFragment? TitleContent { get; set; }    // wins over Title
[Parameter] public string Id { get; set; }                       // panel id, auto-generated
[Parameter] public bool HideArrow { get; set; }                  // after:content-none on the trigger
[Parameter] public string? PanelClass { get; set; }
[Parameter] public RenderFragment? ChildContent { get; set; }     // panel content
// Class + AdditionalAttributes land on the trigger <button>.

// BlazyMegamenuToggle : BlazyComponentBase
[Parameter, EditorRequired] public string For { get; set; }      // the BlazyMegamenu Id
[Parameter] public RenderFragment? ChildContent { get; set; }     // defaults to "Menu"
```

Enums follow the conventions: a `Default` member, and switches throw `ArgumentOutOfRangeException`.

IDs are generated once per instance (`blazy-mm-xxxxxxxx`) and kept in a field, so they stay stable
across renders.

## Responsive behavior

With `Responsive`, the container gets `popover` and `max-sm:megamenu-vertical`:

- **≥ sm**: `.megamenu { display:flex }` overrides the UA's hidden-popover rule, so the menu shows
  inline as normal.
- **< sm**: `megamenu-vertical` hides the container until it is opened as a popover by
  `BlazyMegamenuToggle`. It then shows as a vertical sheet listing every item's panel.

## Close on client-side navigation

Popovers light-dismiss on outside clicks, but a link **inside** an open panel is an inside click.
With Blazor's client-side routing the page never reloads, so the panel (or the mobile sheet) would
stay open after navigating. When `CloseOnNavigation` is true, the container subscribes to
`NavigationManager.LocationChanged` and bumps a render key on the container element. Blazor then
re-creates the menu's DOM, and a freshly created popover is closed. This avoids shipping a JS file.
The trade-off is that state held by components inside the panels is reset on navigation.

## Multiple menus per page

daisyUI's anchor names are global: `--megamenu` for Wide/Full, and `--mm1…10` / `--mml1…10` for
items. With two Wide/Full menus on a page, the first menu's panels anchored to the **last** menu
(verified in the browser). The container therefore always carries `[anchor-scope:all]`, which
limits every anchor name to the menu's own subtree. Verified: Wide panel width = its own menu, Full
panel = page width, and the indicator matches its trigger, with 10 menus on one page.

## Known limitations

- At most 10 items and 10 plain links per menu (CSS rule limit).
- Relies on the Popover API and CSS anchor positioning (current evergreen browsers).
