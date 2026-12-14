# PhoneLink

PhoneLink is a local-network Android-to-Windows companion. The goal is to mirror an Android screen to a Windows desktop and provide user-authorized remote input.

## Project status

**Milestone 1 — Windows foundation: in progress**

The first desktop shell is being established with active Windows IPv4 network-interface discovery. Pairing, authentication, screen streaming, and remote input are not implemented yet.

## Planned architecture

- Windows desktop: C# / .NET 10 / WPF
- Android companion: Kotlin
- Pairing and local session messaging: WebSocket
- Screen transport: WebRTC
- Android screen capture: MediaProjection
- Remote input: Android Accessibility Service, explicitly enabled by the device owner
- QR generation: QRCoder
- Initial operation: local network only; no cloud dependency

## Network modes

1. Both devices on the same Wi-Fi.
2. Windows laptop connected to the Android phone's hotspot.
3. Android phone connected to the Windows Mobile Hotspot.

## Security principles

- Explicit phone-side authorization before sharing or control.
- Short-lived pairing credentials and PIN verification.
- Encrypted transport and revocable sessions.
- No public-IP exposure or cloud relay in the initial scope.
- Android permissions remain under the phone owner's control.

## Repository layout

- `desktop/PhoneLink.Desktop` — Windows WPF application
- `android/` — Android companion (planned)
- `shared/Protocol/` — shared protocol documentation (planned)
- `documentation/` — architecture, security, and testing notes
- `tests/` — automated tests (planned)

## Build

On Windows with the .NET 10 SDK:

```powershell
dotnet build .\desktop\PhoneLink.Desktop\PhoneLink.Desktop.csproj
dotnet run --project .\desktop\PhoneLink.Desktop\PhoneLink.Desktop.csproj
```

This initial shell is not yet a working pairing or mirroring application.
