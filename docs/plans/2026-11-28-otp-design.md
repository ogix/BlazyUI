# OTP Component Design

## Overview

`BlazyOtp` is a one-time-code input (2FA codes, passwordless login) wrapping daisyUI 5.6+'s
`otp` component. It derives from `BlazyInputBase<string>` so it binds with `@bind-Value` and
participates in `EditForm` validation like the other BlazyUI inputs.

## daisyUI markup

daisyUI's OTP is **one real `<input>`** inside a `<label>`, with one empty `<span>` per character
drawn behind it as the boxes:

```html
<label class="otp otp-joined otp-primary otp-lg">
  <span></span><span></span><span></span><span></span>
  <input type="text" autocomplete="one-time-code" inputmode="numeric"
         maxlength="4" pattern="[0-9]{4}" required />
</label>
```

How the CSS (`node_modules/daisyui/components/otp.css`) works, and why each attribute matters:

- The input is monospace, `field-sizing: content`, with `letter-spacing` equal to the box stride,
  so each typed character lands centred in its box.
- The label's width comes from `:has(>span:nth-child(N))`, and each span is absolutely positioned
  by `nth-child`. **Rules exist for 1–8 spans only**, so `Length` is limited to 1–8.
- A `::after` pseudo-element follows the text and outlines the *next* box while typing.
- `:has(input:valid:focus)` outlines all boxes and hides the cursor box once the code is
  complete. That only works if the input is **invalid until full**, so `required` and
  `pattern="[0-9]{N}"` are always rendered. Without `required` an empty input is `:valid`.
- `:has(>input:disabled)` gives the disabled look.

## Decisions

| Decision | Choice |
|----------|--------|
| Base class | `BlazyInputBase<string>` |
| Root element | `<label>`; carries `otp` + modifier classes (via `MergeClasses`, so `Class` and the validation `otp-error` land there) |
| Input element | gets `id`, `name`, `AdditionalAttributes` |
| Length | `int Length = 6`, validated 1–8 in `OnParametersSet` (throws `ArgumentOutOfRangeException`); span count, `maxlength` and `pattern` all derive from it |
| Character set | `bool Alphanumeric` (default `false`): numeric → `inputmode="numeric"`, `pattern="[0-9]{N}"`; alphanumeric → `inputmode="text"`, `pattern="[A-Za-z0-9]{N}"` |
| Binding event | `oninput`, so the bound value updates per keystroke (an OTP is short and users expect immediate feedback) |
| Completion | `EventCallback<string> OnComplete`, raised when the value reaches `Length` characters |
| Sanitising | None in C#. Stripping characters in the handler would leave the DOM out of sync with the bound value. Non-matching characters are a validation error instead (see below) |
| Validation | `TryParseValueFromString` rejects non-digit characters when numeric, giving an `EditForm` message and `otp-error` on the label |
| Error class | `otp-error` |

### Attribute order

`pattern`, `inputmode`, `autocomplete` are rendered **before** `@attributes`, so consumers can
override them (e.g. a custom pattern). `maxlength` and `required` are rendered **after**, so they
can't be overridden into a state where the box count and the input disagree.

### Native validation vs. EditForm

`required` + `pattern` make the browser's own constraint validation block form submission on an
incomplete code, which pre-empts Blazor's `OnValidSubmit` / `ValidationMessage`. When using
`BlazyOtp` in an `EditForm`, add `novalidate` to the form; `:valid` still matches for styling, and
Blazor's validation takes over. The demo shows this.

## Enums

```csharp
public enum BlazyOtpSize  { Default, ExtraSmall, Small, Medium, Large, ExtraLarge }   // otp-xs … otp-xl, Default = no class (md)
public enum BlazyOtpColor { Default, Neutral, Primary, Secondary, Accent, Info, Success, Warning, Error }
```

Switch expressions throw `ArgumentOutOfRangeException` for unhandled values.

## Parameters

```csharp
[Parameter] public int Length { get; set; } = 6;
[Parameter] public BlazyOtpSize Size { get; set; } = BlazyOtpSize.Default;
[Parameter] public BlazyOtpColor Color { get; set; } = BlazyOtpColor.Default;
[Parameter] public bool Joined { get; set; }                 // otp-joined
[Parameter] public bool Alphanumeric { get; set; }
[Parameter] public EventCallback<string> OnComplete { get; set; }
// Inherited: Value / ValueChanged / ValueExpression, Class, Disabled, AdditionalAttributes
```

## Usage

```razor
<BlazyOtp @bind-Value="code" Length="6" OnComplete="Verify" />
<BlazyOtp @bind-Value="code" Length="4" Joined Color="BlazyOtpColor.Primary" Size="BlazyOtpSize.Large" />
```

## Known limitations

- Inside `BlazyFieldValidator` the base class adds `validator` to the root, which here is the
  label rather than the input; daisyUI's `validator` styling targets inputs, so it has no effect.
- Don't wrap `BlazyOtp` in another `<label>` (the root is already one).
