````md
# CueWeave

CueWeave is an experimental audio behavior format and lightweight runtime for Unity.

It is intended to separate audio behavior authoring from game logic while allowing sound designers to configure audio behavior without directly editing Unity project code.

## Status

CueWeave is in the early prototype stage and is not ready for production use.

No stable project format or public API has been defined yet.

## Planned Workflow

```text
CueWeave Studio
    ↓ CueWeave project data
CueWeave Runtime
    ↓
Unity AudioSource / AudioMixer
```

CueWeave Studio creates project data that describes audio events and playback behavior.

The CueWeave Unity runtime reads that data and executes it using Unity's standard audio features.

## Design Goals

CueWeave aims to provide:

- A lightweight alternative for projects that do not need a full audio middleware solution
- Separation between game logic and audio behavior
- A safe boundary between programmers and sound designers
- Browser-based audio authoring
- A small Unity runtime
- Support for Unity's standard `AudioSource` and `AudioMixer`
- Human-readable project data during early development
- Minimal setup for small teams and independent game projects

CueWeave does not currently aim to replace full audio middleware such as FMOD Studio, Wwise, or CRI ADX.

## Planned Responsibility Boundaries

The game programmer defines which events and parameters are available to the audio system.

The sound designer can use those exposed values to control audio behavior.

Audio behavior should not be able to:

- Modify player health
- Change scene state
- Create or destroy arbitrary GameObjects
- Access arbitrary Unity components
- Call unrestricted game code

The runtime should only perform explicitly supported audio-related operations.

## Repository Structure

```text
cueweave/
├─ Runtime/
│  ├─ CueWeave.Runtime.asmdef
│  └─ CueWeaveRuntime.cs
├─ Specification/
│  └─ README.md
├─ Documentation~/
├─ package.json
├─ LICENSE.md
└─ README.md
```

### `Runtime/`

Contains the Unity runtime implementation.

The runtime will eventually be responsible for:

- Reading CueWeave project data
- Receiving game events and parameters
- Managing audio playback
- Executing supported audio instructions
- Interacting with `AudioSource` and `AudioMixer`

### `Specification/`

Contains the authoritative CueWeave data format specification.

The first prototype will use JSON.

The format has not yet been finalized.

### `Documentation~/`

Contains documentation intended to be included with the Unity package.

The tilde prevents Unity from importing the directory as ordinary package assets.

## Unity Installation

During local development, open Unity's Package Manager and select:

```text
Add package from disk...
```

Then select the following file:

```text
C:\dev\cueweave\package.json
```

The exact path depends on where the repository is stored.

## Package Information

```text
Package name:
com.shiratama1529.cueweave

Display name:
CueWeave

Initial version:
0.1.0

Minimum planned Unity version:
Unity 6
```

## Initial Prototype

The first prototype should support the following data flow:

```text
CueWeave Studio
    ↓ exports JSON
CueWeave Runtime
    ↓ reads JSON
Unity Console
```

Example project data:

```json
{
  "formatVersion": 1,
  "events": [
    {
      "name": "PlayerDamaged"
    }
  ]
}
```

The first Unity implementation only needs to read the event name and output it to the Unity Console.

Audio playback, conditions, parameters, and binary formats will be added later.

## Related Repository

The browser-based authoring application is maintained in the `cueweave-studio` repository.

## License

CueWeave is licensed under the Zero-Clause BSD License (`0BSD`).
````