# Changelog

All notable changes to this package are documented here. The format follows [Keep a Changelog](https://keepachangelog.com/en/1.1.0/) and this package adheres to Semantic Versioning.

## [4.4.0]

### Removed

- **Breaking:** `[LocalizedKey]`.

## [4.3.0]

### Added

- `TextFormat`, a base asset for text formats, with `ITextFormat<T>` and `IRangeTextFormat<T>` for the value types a format handles. `TextFormat.Apply` and `ApplyRange` format a value, or show it unchanged when there is no format or the format does not handle its type.
- `FormattedUniText`, a `UniText` with an optional `TextFormat` that `SetValue` and `SetRange` write through, with its inspector and a **Convert to FormattedUniText** tool.
- `SetFormatted` and `SetFormattedRange` on `UniTextBase` route through a `FormattedUniText`'s format and write the value unchanged on other UniText components.
- `TextCulture` holds the culture text formats use. It starts as the device culture; `Set` changes it and raises `Changed`. `ForLanguage(code)` returns the device culture when its language matches the code, keeping the device's regional settings, and otherwise the culture for the code.
- `FormattedTextValue` remembers the last value or range written to a text so it can be formatted again. `FormattedUniText` and `StyleLinkedTMP` use it to re-render when `TextCulture` changes, including while they were disabled.

### Changed

- **Breaking:** `NumericTextPreset` is renamed to `NumericTextFormat` and derives from `TextFormat`. Existing assets keep working.
- **Breaking:** `ITextFormat<T>.Format` and `IRangeTextFormat<T>.Format` take an `IFormatProvider`. `TextFormat.Apply` and `ApplyRange` pass `TextCulture.Current` unless a provider is given, and values without a format are written with it too. `NumericTextFormat` formats numbers with that culture instead of the device culture.
- **Breaking:** `StyleLinkedTMP` carries an optional `TextFormat` instead of a `NumericTextPreset`, applied to every value: `SetValue` and `SetRange` replace `SetNumericValue` and `SetNumericRange`. Reassign existing numeric presets to the new **Format** field.

## [4.2.0]

### Added

- `[Range]` float and int fields drawn by `PropertyField` inside `InspectorLayout` inspectors use the styled range slider automatically; outside them they keep Unity's default slider.
- `InspectorLayout.RangeInt` creates the styled range slider for integer properties.
- `SafeArea.Bounds` exposes the normalized inset rectangle. A root screen-space Canvas retains its full dimensions while child containers continue to fit their anchors.
- Safe Area supports **Follow Device Rotation** to apply portrait-relative edge selections in the current screen orientation.

### Fixed

- The Safe Area inspector displays a multiplication sign between dimensions and a readable Device Simulator menu path.
- Safe Area reads the simulated device's safe rectangle and screen dimensions together when calculating anchors and displaying the Inspector readout. Changing an edge toggle also refreshes the anchors.
- Icons inside `InspectorLayout` toggle buttons marked with the `zagora-toggle__icon` class use the toggle label colours, including the checked state.

## [4.1.5]

### Fixed

- Keep the inspector foldout background distinct when hovering, focusing, or pressing its header.

## [4.1.4]

### Fixed

- Animate all inspector foldouts and use the shared spacing without Unity’s extra outer margins.

## [4.1.3]

### Fixed

- Finish the shared inspector styling for collection controls, tooltips, dropdowns and resizable settings pages.
- Restyle Safe Area, text presets and the TMP font atlas and conversion tools.

## [4.1.2]

### Fixed

- Center the text within shared inspector toggles and align the checkmarks on the right.

## [4.1.1]

### Fixed

- Bring the shared inspectors closer to LightSide's layout with vertical section labels, neutral panels and compact green-highlighted controls.

## [4.1.0]

### Added

- Shared editor-only UI Toolkit layout for Zagora inspectors and settings, with themed sections, actions and toggles.

## [4.0.1]

### Fixed
- Added direct LightSide Core references to the optional UniText assemblies.

## [4.0.0]

### Added
- Optional UniText 3 clear extensions and reusable editor conversion infrastructure.

### Changed
- **BREAKING:** The installed packages now select one text backend automatically. When `media.lightside.unitext` is present, Commons compiles its UniText integration; otherwise it compiles the existing TextMesh Pro integration. No project scripting symbols are required.
- UniText uses its native style/preset system; Commons does not duplicate `StyleLinkedTMP` or `FontPreset` for UniText.
- Asset-bundle material refresh now processes every `Graphic`, covering TextMesh Pro, UniText, Images, and other UI graphics without an engine-specific dependency.

## [3.1.0]

### Added
- Optional `NumericTextPreset` assets for reusable number, percentage and fraction formatting on `StyleLinkedTMP`, including precision and prefix/suffix settings.
- Lossless plain `TextMeshProUGUI` to `StyleLinkedTMP` conversion from a dedicated inspector panel or the component context menu; Localization is not required.
- `TMPInspectorToolRegistry`, allowing optional Editor packages to add their own separate panels beneath Commons' Style-Linked tools without replacing the TMP inspector.

## [3.0.0]

### Changed
- **BREAKING:** The Editor code (`EditorHelper`, the inspector editors and drawers, `TextBakerCJK`) is now its own
  Editor-only assembly, `Commons.Editor`, instead of compiling into `Commons` behind `#if UNITY_EDITOR`. Editor code
  can no longer reach player builds. Assemblies that use these types (e.g. `Commons.Editor.EditorHelper`) must add a
  reference to `Commons.Editor`; the namespaces are unchanged.
- **BREAKING:** `AssetBundleMaterialsRefresher` moved from `Commons.Editor` to the `Commons` namespace in the runtime
  assembly, since runtime code calls it (it does nothing outside the Editor).
- `StrongHeaderAttribute` nicifies its text with `ObjectNames.NicifyVariableName` directly (same result).

## [2.1.7]

### Fixed
- Player builds failed to compile: `StyleLinkedTMP.OnValidate` overrides a method TextMeshPro only declares in the
  Editor, and `TextBakerCJK` (an `EditorWindow`) was compiled into players. Both are now Editor-only, and
  `StrongHeaderAttribute` no longer calls the Editor-only `GetInspectorDisplayName` in players.

## [2.1.6]

### Changed
- Re-signed under the renamed Unity organization: the package signature now names **zagora.dev** (previously p_zagora). No code changes.

## [2.1.5]

### Changed
- Published packages are signed with the zagora.dev Unity organization (Unity Package Manager CLI in the publish workflow), so Unity 6.3+ no longer warns that the package has no signature.

## [2.1.4]

### Changed
- First version published to the zagora.dev UPM registry (2.1.3 was tagged but never published). The publish workflow takes its target from the `UPM_PUBLISH_REGISTRY` repo variable, so CI publishes through the Worker's workers.dev address, which zagora.dev's Bot Fight Mode doesn't challenge.

## [2.1.3]

### Changed
- Dependencies are declared as versions instead of git URLs, so they resolve from the zagora.dev UPM registry (`https://upm.zagora.dev`) and install automatically; UniTask comes from OpenUPM.
- Declared dependencies the assemblies already relied on: `com.cysharp.unitask`, `com.unity.ugui`.
- Installation instructions use the registry.

## [2.1.2]

### Added
- `documentationUrl`, `changelogUrl` and `licensesUrl` in `package.json`, so Package Manager links to the README, CHANGELOG and LICENSE on GitHub.

## [2.1.1]

### Changed
- `TextBakerCJK` logs through `CommonsLog` (Reporter when installed) instead of `Debug.Log*`.

## [2.1.0]

### Added
- `CommonsLog` — internal logging for the Commons packages (exposed only to Commons-family assemblies via `InternalsVisibleTo`). Calls [Unity Reporter](https://github.com/pzagora/Unity-Reporter) (`Report.Event/Warning/Error/Exception` with the package as source) when `PACKAGE_REPORTER` is defined — set automatically by a version define on `com.zagoradev.unity.reporter` — and `Debug.Log*` otherwise, so Reporter stays optional.

### Changed
- `ValidatedMonoBehaviour` reports missing references through `CommonsLog`.

## [2.0.1]

### Added
- Author metadata in `package.json`.

## [2.0.0]

### Changed
- **BREAKING:** Dependency injection, pooling, services and logging were extracted into separate packages, so Commons no longer bundles them. Dependency injection moved to the standalone [Unity Dependency Injection](https://github.com/pzagora/Unity-DependencyInjection) package (Commons no longer references it); `GenericObjectPool`/`PoolSettings` to [Commons.Pooling](https://github.com/pzagora/Unity-Commons.Pooling); `CoroutineService` to [Commons.Services](https://github.com/pzagora/Unity-Commons.Services); the `Report` logging façade to [Unity Reporter](https://github.com/pzagora/Unity-Reporter). Pooling and Services compile back into the `Commons` assembly via `.asmref`, so their types stay in namespace `Commons`.

### Removed
- **BREAKING:** `DependentMonoBehaviour` — binding is now handled automatically by the Dependency Injection weaver. Derive from `ValidatedMonoBehaviour` (or `MonoBehaviour`) and mark fields `[Inject]`.
- **BREAKING:** `IDestroyable` — unified on `System.IDisposable`. Types that implemented `IDestroyable.Destroy()` now implement `IDisposable.Dispose()`.

## [1.2.0]

### Added
- `PoolSettings` — a ScriptableObject holding `GenericObjectPool` sizing (time-to-live, initial size, max size) so several pools can share one configuration asset instead of repeating the numbers inline.

## [1.1.0]

### Added
- `SafeArea` component — insets the `RectTransform` it is on to `Screen.safeArea` via anchors, re-applying on resolution/orientation changes. A `RectEdge` flags field selects which edges conform, so content can bleed under an edge (e.g. the home indicator) while respecting another (e.g. the notch); backgrounds placed outside it stay full-bleed, so no letterbox bars. `[ExecuteAlways]` so it previews live in the Scene view under the Device Simulator, with a custom inspector that draws the edges as a spatial toggle selector and shows the current safe area plus a Simulator hint.

## [1.0.4]

### Added
- `RectTransformExtensions` — `SetAnchored(Vector2)`, `SetAnchoredX` and `SetAnchoredY` on `anchoredPosition`.
- `InspectorIconAttribute` — names a built-in editor icon (`EditorGUIUtility.IconContent`) a custom inspector can use to represent a field in compact, width-constrained layouts.

## [1.0.3]

### Fixed
- `TryFind` and `TryFindLast` on `ListExtensions` and `ArrayExtensions` no longer report a match when nothing matches. They previously compared the found value against a `null` sentinel, which for value-type collections always reported success; existence is now determined by index.

### Added
- EditMode tests for the collection, numeric and generic extensions and `Hash`.
- README and LICENSE (MIT).
