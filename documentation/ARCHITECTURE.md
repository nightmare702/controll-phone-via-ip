# PhoneLink Architecture

## Current milestone

Milestone 1 establishes the WPF desktop shell and discovers active IPv4 interfaces. It does not start a listener or accept connections yet.

## Target components

### Windows desktop
- WPF user interface.
- Network-interface discovery and selection.
- Local pairing/session service.
- QR pairing display.
- WebRTC video viewer and input forwarding.

### Android companion
- Kotlin Android application.
- QR scanning and local connection.
- Explicit pairing approval and PIN display.
- MediaProjection screen capture.
- Optional Accessibility Service for remote input, enabled manually by the owner.

## Connection topology

The Windows host advertises an address on the selected active network interface. The Android device connects directly to that private LAN address. The same topology supports shared Wi-Fi and either device acting as the hotspot host, subject to hotspot client isolation and Windows firewall configuration.

## Session lifecycle

1. Windows starts a local pairing listener.
2. Windows creates a short-lived, single-use pairing challenge.
3. Android scans the QR and requests pairing.
4. The phone owner approves and confirms the session.
5. A one-time PIN is verified by Windows.
6. The authenticated session negotiates encrypted media transport.
7. Either endpoint can terminate the session.

The listener, challenge, PIN exchange, and transport are future milestone work; the current UI must not imply they are already operational.
