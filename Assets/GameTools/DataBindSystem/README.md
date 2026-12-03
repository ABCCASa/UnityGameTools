# DataBindSystem

Bind a value in your game to one or more Unity components. A `BindableSource<T>` holds the value or wraps an existing getter and setter. A `BindingTarget<T>` receives the current value as soon as it binds and refreshes when the source changes. If your scripts use an assembly definition, reference `DataBindSystem` and import `GameTools.DataBindSystem`.

## One-way binding: display a status label

Add `StringTextBinding` to a TextMesh Pro label. Attach the following script to a GameObject and assign the binding component to **Label** in the Inspector.

```csharp
using GameTools.DataBindSystem;
using UnityEngine;

public sealed class StatusPanel : MonoBehaviour
{
    [SerializeField] private StringTextBinding label;
    private readonly BindableSource<string> status = new("Ready");
    private bool bound;

    private void OnEnable() => bound = status.Bind(label);

    private void OnDisable()
    {
        if (bound) status.Unbind(label);
    }

    public void ShowSaving() => status.Value = "Saving...";
}
```

The label displays `Ready` on first bind. Calling `ShowSaving()` updates it to `Saving...`. One source can drive several targets. Each target binds to one source at a time. Here the panel unbinds on disable so it can bind again on enable and receive the latest value.

## Two-way binding: edit a player name

Add [StringInputFieldBinding](Scripts/String/StringInputFieldBinding.cs) to a TextMesh Pro input field. Assign the binding component to **Name Input** on the following script.

```csharp
using GameTools.DataBindSystem;
using UnityEngine;

public sealed class PlayerNamePanel : MonoBehaviour
{
    [SerializeField] private StringInputFieldBinding nameInput;
    private readonly BindableSource<string> playerName = new("Guest");
    private bool bound;

    private void OnEnable() => bound = playerName.Bind(nameInput);

    private void OnDisable()
    {
        if (bound) playerName.Unbind(nameInput);
    }

    public string PlayerName => playerName.Value;
    public void ResetName() => playerName.Value = "Guest";
}
```

The field initially displays `Guest`. Type `Ada` and finish editing. The input field's `onEndEdit` event writes the text back to the source, so `PlayerName` now returns `Ada`. Calling `ResetName()` sends a change in the other direction: the source updates the field to `Guest` through `SetTextWithoutNotify`.

Other built-in examples include [ToggleBinding](Scripts/Bool/ToggleBinding.cs) for a boolean setting and [IntSliderBinding](Scripts/RangedInt/IntSliderBinding.cs) for a ranged integer.

## Use an existing value

Supply a getter and setter when a model already owns the data. For example, a settings panel can wrap a model property with `new BindableSource<bool>(() => settings.Muted, value => settings.Muted = value)`. Make changes through the source's `Value` property to notify its targets. Direct assignments to the model bypass the binding.

For a callback without a target component, use `source.AddListener(callback)`. It invokes the callback immediately with the current value and again on subsequent changes. Use `source.RemoveListener(callback)` with the same delegate to unsubscribe.

## Create a custom binding target

Derive from `BindingTarget<TComponent, T>` to adapt an existing Unity component. The protected `component` property uses the component assigned in the Inspector or finds one on the same GameObject. Use `BindingTarget<T>` when your target manages its own references, for example when one value updates several child components.

The following two-way target binds a uGUI Slider directly to a `float`. Save it as `NormalizedSliderBinding.cs`, attach it to a Slider configured with a range of 0 to 1, and bind it to a `BindableSource<float>` using values in that range.

```csharp
using GameTools.DataBindSystem;
using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Slider))]
public sealed class NormalizedSliderBinding : BindingTarget<Slider, float>
{
    protected override void OnBind() =>
        component.onValueChanged.AddListener(OnSliderChanged);

    protected override void OnSourceChange(float value) =>
        component.SetValueWithoutNotify(value);

    private void OnSliderChanged(float value) => sourceValue = value;

    protected override void OnUnbind() =>
        component.onValueChanged.RemoveListener(OnSliderChanged);
}
```

- **Bind.** Use `OnBind()` to subscribe to input events. The base class calls `OnSourceChange` with the current value immediately afterward, so the first refresh is already handled.
- **Refresh.** Render the supplied value in `OnSourceChange(T value)`. A silent update such as `SetValueWithoutNotify` prevents a refresh from firing the control's input callback. Write to `sourceValue` in the user-input handler.
- **Unbind.** Remove the same input callback in `OnUnbind()`. The source reference is already cleared when this hook runs. For a display-only target, leave both subscription hooks empty and implement the refresh alone.
