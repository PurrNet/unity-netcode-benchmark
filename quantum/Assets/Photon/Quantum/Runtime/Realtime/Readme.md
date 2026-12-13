# Quantum Realtime

The Quantum SDK ships its own copy of Photon Realtime and the Photon libraries, so it has no dependency
on the Photon Realtime UPM package (`com.photonengine.realtime`).

| Folder | Assembly | Content |
|---|---|---|
| `Code` | `Quantum.Realtime` | Photon Realtime sources (namespace `Photon.Realtime`) |
| `PhotonLibs/netstandard2.0` | - | `PhotonClient.dll` (debug and release, selected by `PHOTON_LIBS_RELEASE`) |
| `PhotonLibs/WebSocket` | `Quantum.Realtime.WebSocket` | WebSocket transport, WebGL only |

## Using the Photon Realtime package instead

1. Add the scripting define `QUANTUM_DISABLE_REALTIME`. This excludes both assemblies and the Photon dlls in this folder.
2. Install the Photon Realtime package.

The code namespaces are the same, so code using `Photon.Realtime` keeps compiling.

## MonoBehaviours on prefabs and scenes

The scripts in this folder have different GUIDs from the ones in the Photon Realtime package.
If a Realtime MonoBehaviour (e.g. `ConnectionHandler`) is saved directly on a prefab or in a scene, the
reference breaks when switching between the two. Save a class derived from it in your own assembly instead.