# Datflow-Unity 0.1.0

Implementation of [Datflow dialogue format](https://github.com/maximryzhov/datflow) for Unity 3D

## Requirements

- com.unity.localization
- TextMesh Pro (for the example project)
- [YamlDotNet](https://github.com/aaubry/YamlDotNet) (included in project)
- [DatExpr](https://github.com/maximryzhov/datexpr) (included in project)

## How to use

### Classes

Datflow-unity provides the following essential classes:

- `DialogueContext`: keeps track of dialogue variables and registered methods
- `DialogueComponent`: use directly or extend this component to trigger your dialogue with `StartDialogue` method
- `DialogueController`: an abstract class that should be implemented to start, update and end the dialogue

### Registering methods

You can register methods in the DialogueContext inspector or in the code:

```cs
// Add script to your DialogueContext GameObject
DialogueContext dc = GetComponent<DialogueContext>();
dc.evalContext.RegisterMethod("Log", new Action<object>(Debug.Log));
dc.evalContext.RegisterMethod("Add", new Func<int, int, int>(example.Add));
// or
dc.evalContext.RegisterLibrary("MyLib");
dc.evalContext.RegisterLibraryMethod("MyLib", "Add", new Func<int, int, int>(example.Add));

```
- Methods regisrered through the inspector are available through the gameobject name, e.g. `MainMenu.StartGame()`
- Methods registered in the code won't be visible in the inspector (similar to Unity events).
-Methods registered through the inspector may be stripped in IL2CPP builds.

### Registering variables
You can register variables of primitive types: strings, booleans and numbers, using the inspector of the `DialogueContext` object or through the code.

These variables become available in the dialogue script with "$" symbol:
`$playerScore += 100`.

This is a simple way to add flags/variables to your dialogue logic.

If you need to use more complex types or modify your actual object variables, better write a dedicated getter and setter method for it, e.g. `GetPlayerScore` and `SetPlayerScore`.

## Samples

A very basic main menu sample is included in the Examples folder. It shows an implementation of a dialogue controller with UI and a way to register methods.

## Roadmap

- [ ] implement save/load
- [ ] add actual game example