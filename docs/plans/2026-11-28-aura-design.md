# Aura Component Design

## Overview

`BlazyAura` wraps daisyUI 5.6+'s `aura`. It is an animated border light (or glow) placed around one
element you want to highlight, such as a primary button or a pricing card. It is pure CSS, with no
JavaScript.

## daisyUI markup

```html
<div class="aura aura-rainbow aura-lg text-primary">
  <div class="card bg-base-100 text-base-content">…</div>
</div>
```

How the CSS works (`node_modules/daisyui/components/aura.css`, plus `@keyframes aura`,
`aura-glow`, `aura-glow-after` and `@property --aura-angle` from daisyUI's base properties):

- The wrapper's **background** is a conic gradient rotated by the animated `--aura-angle`. Its
  **padding** (`--aura-padding`, set by the size classes) is the visible ring. `::before` and
  `::after` repeat the gradient with blur, which makes the halo.
- `&>*` lifts the child above the halo. `:has(>.btn,>.input,>.select)`, `:has(>.card,>.alert)` and
  `:has(>.checkbox,>.toggle,>.badge)` match the ring's radius to the child, so **the wrapped
  component must be a direct child**. It also needs an opaque background, or the gradient shows
  through.
- The light colour is **`currentColor`**: a `text-*` class on the wrapper sets it, and children
  inherit it.
- Speed comes from `--tw-duration`, which is what Tailwind's `duration-*` classes set. The default
  is 6s (20s for holo). With `prefers-reduced-motion: reduce`, daisyUI slows the animation 4×.

## Decisions

| Decision | Choice |
|----------|--------|
| Base class | `BlazyComponentBase` (not an input) |
| Element | single `<div>`; `Class` and `AdditionalAttributes` land on it |
| Style | `BlazyAuraVariant` enum. The styles replace each other's background, so they are mutually exclusive |
| Colour | `BlazyAuraColor` enum → `text-primary` etc. on the wrapper. It only affects the colour-driven variants (Default, Dual, Glow); Rainbow, Holo, Gold and Silver use fixed colours. Arbitrary colours: `Class="text-orange-600"` |
| Size | `BlazyAuraSize` enum, `Default` = no class (md) |
| Duration | `TimeSpan? Duration`. When set, it renders `style="--tw-duration:<ms>ms"` (invariant culture), merged with any consumer `style`. When null nothing is emitted, so the per-variant defaults (6s / 20s) apply. `Class="duration-2000"` works too |

Because colour comes from `currentColor`, text inside the wrapper inherits the aura colour unless
the child sets its own. `btn` does; for a plain card, add `text-base-content` (the demo does this).

## Enums

```csharp
public enum BlazyAuraVariant { Default, Dual, Rainbow, Holo, Gold, Silver, Glow }      // aura-dual … aura-glow
public enum BlazyAuraColor   { Default, Neutral, Primary, Secondary, Accent, Info, Success, Warning, Error } // text-*
public enum BlazyAuraSize    { Default, ExtraSmall, Small, Medium, Large, ExtraLarge } // aura-xs … aura-xl
```

Switch expressions throw `ArgumentOutOfRangeException` for unhandled values.

## Parameters

```csharp
[Parameter] public BlazyAuraVariant Variant { get; set; }
[Parameter] public BlazyAuraColor Color { get; set; }
[Parameter] public BlazyAuraSize Size { get; set; }
[Parameter] public TimeSpan? Duration { get; set; }
[Parameter] public RenderFragment? ChildContent { get; set; }
```

## Usage

```razor
<BlazyAura Color="BlazyAuraColor.Primary">
    <BlazyButton Color="BlazyButtonColor.Primary">Upgrade</BlazyButton>
</BlazyAura>

<BlazyAura Variant="BlazyAuraVariant.Rainbow" Duration="TimeSpan.FromSeconds(2)">
    <BlazyCard Class="text-base-content">…</BlazyCard>
</BlazyAura>
```

## Notes

- The halo blurs up to about 1rem outside the wrapper, so leave room around it.
- daisyUI suggests using it sparingly, on the one element you most want to highlight.
