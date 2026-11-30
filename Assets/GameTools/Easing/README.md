# Easing

Evaluate easing curves and their definite integrals in Unity. The module includes linear, polynomial, sine, circular, exponential, elastic, back, and bounce curves.

## Evaluate a curve

Pass normalized progress to `Lerp` to get the eased progress. `Lerp` clamps the input to `[0, 1]`. Back and elastic curves can return values outside that range.

```csharp
using GameTools.Easing;
using Ease = GameTools.Easing.Easing;

float easedProgress = Ease.Lerp(EasingMode.CubicEaseInOut, 0.25f);
```

## Integrate a curve

`IntegratedEasing.Lerp` returns the area under the selected curve from `0` to the supplied progress. Subtract two results to get the area over an interval. For a rate that changes over a fixed duration, multiply this normalized area by the duration to get the accumulated change.

```csharp
using GameTools.Easing;

float area = IntegratedEasing.Lerp(EasingMode.CubicEaseIn, 0.75f)
           - IntegratedEasing.Lerp(EasingMode.CubicEaseIn, 0.25f);
```

## Credits

This module uses easing code adapted from `acron0/Easings`, a C# port of Warren Moore's AHEasing. The three exponential curves were modified to reach their endpoints continuously. [acron0/Easings](https://github.com/acron0/Easings) · [AHEasing](https://github.com/warrenm/AHEasing)
