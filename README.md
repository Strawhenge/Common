# Strawhenge Common

Shared C# and Unity utilities used by the Strawhenge packages: logging, inspector-friendly serialized types, ScriptableObject events, animator helpers, extension methods and editor wizards.

The repository contains two projects:

| Project | Description | Published as |
| --- | --- | --- |
| [`Strawhenge.Common`](Strawhenge.Common) | .NET Standard 2.0 library with no Unity dependency | NuGet package `Strawhenge.Common`, on GitHub Packages |
| [`Strawhenge.Common.Unity`](Strawhenge.Common.Unity) | Unity package, which includes the library above | Unity package `com.strawhenge.common`, on the `release` branch |

## Installation

### Unity

Requires Unity 2021.3 or later (developed with 2021.3.17f1).

Add both packages to the `dependencies` in your project's `Packages/manifest.json`:

```json
"com.strawhenge.functionalutilities": "https://github.com/Strawhenge/FunctionalUtilities.git?path=/Package#release",
"com.strawhenge.common": "https://github.com/Strawhenge/Common.git?path=/Strawhenge.Common.Unity/Assets/Package#release"
```

Or add each URL in the Package Manager window with **+ > Add package from git URL**, starting with FunctionalUtilities. It has to be added separately, as Unity doesn't resolve Git dependencies between packages.

The runtime assembly isn't referenced automatically, so your code needs an assembly definition that references `Strawhenge.Common.Unity`. Editor code also needs `Strawhenge.Common.Unity.Editor`.

### .NET

The NuGet package is hosted on [GitHub Packages](https://docs.github.com/en/packages/working-with-a-github-packages-registry/working-with-the-nuget-registry), which needs a personal access token with the `read:packages` scope:

```shell
dotnet nuget add source "https://nuget.pkg.github.com/Strawhenge/index.json" --name strawhenge --username <github-username> --password <token>
dotnet add package Strawhenge.Common
```

## .NET library

| Namespace | Contents |
| --- | --- |
| `Strawhenge.Common.Collections` | `Cycle<T>` steps forwards and backwards through a fixed set of items, wrapping around. `CycleList<T>` can be added to, and skips items that don't match a predicate. |
| `Strawhenge.Common.Extensions` | `ForEach`, `ExcludeNull` and `ToArray(selector)` for enumerables, `GetOrAddValue` for dictionaries, `DequeueAll` for queues. |
| `Strawhenge.Common.Logging` | `ILogger`, `LogLevel` and `NullLogger`. |
| `Strawhenge.Common.Logging.Files` | Log file writing and rotation, and parsing of `logging.ini`. |
| `Strawhenge.Common.Ranges` | `FloatRange` and `IntRange`: inclusive ranges with `IsInRange` and `Clamp`. |
| `Strawhenge.Common.Updateables` | `Updateable<T>`: a value that raises `Changed` when it changes. `Fixed<T>` never changes. |
| `Strawhenge.Common.Updateables.Bool` | `And`, `Or` and `Not`, to combine `Updateable<bool>` values. |

```csharp
var weapons = new Cycle<string>("Sword", "Bow", "Staff");
weapons.Next();     // "Bow"
weapons.Previous(); // "Sword"
weapons.Previous(); // "Staff"

var range = new FloatRange(0, 10);
range.IsInRange(12); // false
range.Clamp(12);     // 10
```

## Unity package

### Logging

Loggers implement `ILogger` from `Strawhenge.Common.Logging`, and there's one for each situation:

| Logger | Use | Log level |
| --- | --- | --- |
| `LoggerScript` | Component; use its `Logger` property | Its Log Settings asset, or uncategorized without one |
| `GlobalUnityLogger.Instance` | Code without a GameObject | The global Log Settings asset |
| `UnityLogger` | Created in code with a context object | Uncategorized, the same as `Debug.Log` |

Create Log Settings assets with **Assets > Create > Strawhenge > Common > Log Settings**. The asset's name is its category.

```csharp
using Strawhenge.Common.Unity.Logging;
using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    [SerializeField] LoggerScript _logger;

    void Start() => _logger.Logger.LogInformation("Player started.");
}
```

`UnityEngine` has its own `ILogger`, so files that use both namespaces need `using ILogger = Strawhenge.Common.Logging.ILogger;`.

#### Setup

Setup is optional. Without it, Unity's logging is unchanged, `LoggerScript` uses its settings asset, and everything else logs at every level.

To set the global and uncategorized levels, put a Log Settings asset for each in a `Resources` folder, and call `LoggingSetup.Configure` once at startup:

```csharp
using Strawhenge.Common.Unity.Logging;
using UnityEngine;

static class LoggingInitializer
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Initialize() =>
        LoggingSetup.Configure(
            globalSettingResourcePath: "Global",
            uncategorizedSettingResourcePath: "Uncategorized",
            enableBuildFileLogs: true);
}
```

Direct `Debug.Log` calls are then filtered by the uncategorized level. Exceptions logged with `Debug.LogException`, or never caught, are always kept.

#### Log files in builds

With `enableBuildFileLogs` on, a build reads `logging.ini` from the folder containing the executable (on macOS, from inside the `.app` bundle). Log files are only written if it sets `Enabled = true`:

```ini
Enabled = true

# Relative to the game's folder, or absolute.
# Not set: a Logs folder in Application.persistentDataPath.
Directory = Logs

# Number of log files to keep, including the current run's.
MaxFiles = 10

[Levels]
# Categories without their own entry, and Global if it isn't set.
Default = Warning, Error
Global = All
Uncategorized = Error

[Categories]
# The names of Log Settings assets.
Player = All
```

Levels are a comma separated list of `Information`, `Warning` and `Error`, or `All` / `None`. When file logging is enabled, they override the levels set in the game. Comments must be on their own line.

To write a template listing the project's categories next to each Windows, Linux or macOS build, add a build processor to an editor assembly. It never overwrites an existing `logging.ini`:

```csharp
using Strawhenge.Common.Unity.Editor.Logging;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;

class LoggingBuildProcessor : IPostprocessBuildWithReport
{
    public int callbackOrder => 0;

    public void OnPostprocessBuild(BuildReport report) =>
        LogFileTemplate.WriteIfMissing(report, excludedCategories: new[] { "Global", "Uncategorized" });
}
```

### Serialized types

Field types with their own inspector drawers, in `Strawhenge.Common.Unity.Serialization` and the namespaces below it:

| Type | Inspector |
| --- | --- |
| `SerializedSource<T, TSerialized, TScriptableObject>` | Choose between values entered in place and a ScriptableObject, both read through the interface `T` |
| `ValueToggle<T>` | An optional struct value, read with `TryGetValue` |
| `SerializedFloatRange` | Min and max on one line, with a warning if max is less than min |
| `SerializedList<T>` | A list of components, with a menu to find them in the hierarchy, root hierarchy or scene |
| `Layer` | Layer dropdown |
| `NavMeshAreaMask` | NavMesh area mask dropdown |
| `AnimatorLayerList` | Checkboxes for an animator controller's layers |
| `[Flatten]` | Attribute that draws a nested object's fields in its place, without a foldout |

For example, `SerializedSource` lets each component either share data from an asset or define its own:

```csharp
using System;
using Strawhenge.Common.Unity.Serialization;
using Strawhenge.Common.Unity.Serialization.SerializedSource;
using UnityEngine;

public interface IWeaponData
{
    int Damage { get; }
}

[Serializable]
public class SerializedWeaponData : IWeaponData
{
    [SerializeField] int _damage;

    public int Damage => _damage;
}

// In its own file, WeaponDataScriptableObject.cs.
[CreateAssetMenu(menuName = "Weapon Data")]
public class WeaponDataScriptableObject : ScriptableObject, IWeaponData
{
    [SerializeField, Flatten] SerializedWeaponData _data;

    public int Damage => _data.Damage;
}

// In its own file, WeaponScript.cs.
public class WeaponScript : MonoBehaviour
{
    [SerializeField] SerializedSource<IWeaponData, SerializedWeaponData, WeaponDataScriptableObject> _data;

    void Start() => Debug.Log(_data.GetValue().Damage);
}
```

`GetValue` returns a new `TSerialized` when nothing is set. Use `TryGetValue` or `GetValueOrDefault` to handle that yourself.

### Events

Actions as assets, to assign in the inspector and run with `Invoke(gameObject)`. Create them with **Assets > Create > Strawhenge > Common > Events**:

- Log a message
- Set a GameObject active or inactive, or set its layer
- Set a Rigidbody's kinematic state or collision detection mode
- Enable or disable a NavMeshObstacle
- Pause or resume time
- Pause or resume the AudioListener

Inherit from `EventScriptableObject` to add your own. Use an `EventContainer` field instead of a direct reference to optionally target a different GameObject.

### Animation

- `AnimatorParameter` holds a parameter's name and hashed ID, and works with the `SetBool`, `SetFloat`, `SetInteger`, `SetTrigger` and `ResetTrigger` extensions.
- `AnimatorComponentCache<T>` lets a `StateMachineBehaviour` find and cache a component on its Animator's GameObject. It keeps working when Unity recreates the behaviour.

```csharp
using Strawhenge.Common.Unity.Animation;
using UnityEngine;

public class AttackStateMachine : StateMachineBehaviour
{
    readonly AnimatorComponentCache<WeaponScript> _weapon = new();

    public override void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        if (_weapon.TryGet(animator, out var weapon))
            Debug.Log($"Attacking with {weapon.name}.");
    }
}
```

### Extensions and helpers

| Extends | Methods |
| --- | --- |
| `Camera` | `IsVisible` |
| `Component` | `AddComponent`, `GetOrAddComponent` |
| `GameObject` | `SetLayerIncludingChildren` |
| `IList<T>` | `RemoveDestroyed` |
| `LayerMask` | `ContainsLayer` |
| `MonoBehaviour` | `InvokeAsSoonAs`: runs an action now if a condition is met, or once it is |
| `Transform` | `GetPositionAndRotation`, `SetPositionAndRotation`, using a `PositionAndRotation` struct |

`ComponentRefHelper` finds a component for a serialized field that wasn't assigned, logging a warning, or an error if there isn't one. It can search the hierarchy, root hierarchy, parents or scene.

### Editor wizards

In the **Strawhenge > Common** menu:

| Wizard | Description |
| --- | --- |
| Auto Assign Fields | Finds unassigned component fields on the selected GameObjects and their children, and proposes matching components from the same hierarchy to assign |
| Migrate To Nested Field | Copies the fields of every asset of a ScriptableObject type into one of its nested serialized fields, matching by name |
| Prefab Replacer | Replaces instances of prefabs with other prefabs, keeping their parent, position, rotation and scale |
| Remove Missing Scripts | Removes missing scripts from every prefab in the selected folder |

### Editor helpers

For writing editor tools, in `Strawhenge.Common.Unity.Editor.Helpers`:

- `AnimatorControllerExtensions` adds missing parameters (`EnsureParameters`), creates layers, and finds the layers containing a behaviour.
- `AnimatorControllerWalker` goes through every state machine, state and transition in a controller, including nested ones.
- `AnimatorConditions` and `ParameterIdHelper` read transition conditions, and find used and available IDs.
- `PrivateFieldInspector<T>` shows a target's private fields in a custom inspector.

## Development

### Building

The Unity project needs `Strawhenge.Common.dll`, which isn't committed. Build the .NET solution before opening the Unity project, and again after changing the library:

```shell
dotnet build Strawhenge.Common
```

This copies the DLL into `Strawhenge.Common.Unity/Assets/Package/Runtime`. The copy uses `xcopy`, so it only works on Windows. Restoring needs access to GitHub Packages, as described in [.NET installation](#net).

The package itself is in `Strawhenge.Common.Unity/Assets/Package`. Example scenes and scripts for most features are in `Strawhenge.Common.Unity/Assets/Development`, and aren't part of the package.

### Tests

- .NET: `dotnet test Strawhenge.Common`
- Unity: open `Strawhenge.Common.Unity` and use **Window > General > Test Runner**

### Releasing

Run the [Release workflow](.github/workflows/release.yml) manually from the repository's Actions tab. It builds and tests the .NET library, publishes the NuGet package, then replaces the `release` branch with the Unity package, including the built DLL. The version is set in the workflow, with the run number as the patch version.
