# Headset login

The Login scene now sets up the existing hands/controllers rig on Android or when a PC headset is active. It creates a world-space login panel and an on-screen keyboard. Desktop mouse/keyboard login remains available without a headset. The login rig belongs to this scene and is destroyed when the existing lab scene opens.

Build a fresh APK with Login first and ChemistryVRLab_Expanded included (the existing scene order already does this), then reinstall it on the headset. An older installed APK will not contain these fixes.

In the login panel, select Server Address and enter the computer's reachable network address, for example http://192.168.1.10:8080. This is an example, not a configured server. Run the partner's backend on that computer, listen on its network interface, allow port 8080 through its firewall, and connect the headset to a network that can reach it. Localhost on a standalone headset means the headset itself and is rejected with an explanation. The address is saved on that device and used for login, teacher configuration and grade submission.

Use the on-screen keys to enter the server address and student ID; a/A changes letter case. Enter lab still requires successful server login. Connection requests time out after 15 seconds. No backend implementation was present in this repository, so this change does not provide one. HTTP is enabled to support the existing local development backend; use HTTPS when deploying outside that development network.

## Verification

The runtime sources compiled successfully, and the login presentation was inspected in desktop Unity Play Mode. The expanded-lab and element-model previews also passed. Backend authentication, APK startup, headset tracking and physical controller input have not been verified. Complete these integration checks before treating the headset startup issue as resolved:

1. Open Login in Play Mode without a headset: check panel, keyboard, server validation and login.
2. Build/install on Quest: check tracked view, controller pointer, keyboard entry and readable connection failures.
3. With the backend running, log in, confirm the lab opens with one active lab rig, load teacher configuration, and finish a quiz to verify its grade reaches the same server.
4. If startup still hangs before the panel appears, capture Android logcat from the headset; the original black-screen cause has not been reproduced here.
