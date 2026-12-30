# Vive tracker receiver

**Spatial Experience Design Lab** · Unity template

Drive up to four cubes in the MM127 room from a separate tracker application. Unity receives positions and rotations over UDP. You can test the entire receiving side with one local packet before connecting trackers.

## First run

1. Add the repository root to Unity Hub using Unity **6000.0.65f1**. Open [Spatial Experience Lab](Assets/Scenes/Spatial%20Experience%20Lab.unity).
2. Find **UDP Receiver** and **Vive Streamer Manager**. The manager maps four player slots to four cube transforms. Press Play and look for `Receiver Started!` in the Console.
3. Send the test packet below or start the tracker application. Inspect **Player 1 Cube** to verify that its world position changes.

## Test without trackers

With Unity in Play mode and the live sender stopped, run this Python 3 example on the Unity computer. It sends one UTF-8 JSON datagram to the default port. Player 1 should move to **(1, 1, 2)**. The other three cubes should stay where they were.

```python
import json
import socket

packet = {}
for slot in range(1, 5):
    packet[f"player{slot}"] = {
        "name": "Test" if slot == 1 else "None",
        "position": {"x": 1, "y": 1, "z": 2},
        "rotation": {"x": 0, "y": 0, "z": 0, "w": 1},
    }

with socket.socket(socket.AF_INET, socket.SOCK_DGRAM) as udp:
    udp.sendto(json.dumps(packet).encode("utf-8"), ("127.0.0.1", 9000))
```

## Connect real trackers

1. On the Windows tracking PC, verify tracking in SteamVR. Extract the entire [streamer ZIP](Unity%20Vive%20Tracker%20Streamer.zip) and keep the executable beside its data folder.
2. Run `Unity-Vive-Tracker-Streamer.exe`. Direct the stream to the Unity computer's IP and UDP port **9000**. Use loopback only if both applications run on the same computer.
3. Move one device at a time to identify its slot. Check that the same cube follows both position and rotation before replacing it with your model.

## Packet behavior and troubleshooting

- **No packets.** [UDPReceiver](Assets/Scripts/UDPReceiver.cs) reads the saved `ReceivePort` preference at startup, falling back to 9000. Check the runtime value, destination address and whether another receiver is using that port.
- **Packet arrives but a cube stays still.** Follow the [data schema](Assets/Scripts/MultiplayerSteamDeviceData.cs) exactly. Supply all four objects. [ViveInput](Assets/Scripts/ViveInput.cs) skips the literal name `"None"` and applies active poses in FixedUpdate. Rotation uses quaternion components.
- **Motion looks uneven.** The receiver closes the socket and waits 50 ms after each packet. Packets sent in that interval can be lost.
- **Cube freezes when tracking stops.** The last pose remains visible. A useful extension is to record the last update time for each slot and dim stale objects so a lost signal is visible.
