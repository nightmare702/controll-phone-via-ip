# PhoneLink Test Plan

## Milestone 1 — Windows foundation
- Build the WPF project with the .NET 10 SDK on Windows.
- Launch the application and confirm the window renders.
- Confirm active IPv4 interfaces are listed.
- Switch between available interfaces and confirm the displayed address updates.
- Disconnect networking and confirm the empty-network state is clear.

## Later milestones
- Pair over shared Wi-Fi.
- Pair with Windows connected to the phone hotspot.
- Pair with the phone connected to Windows Mobile Hotspot.
- Reject expired, reused, and incorrect pairing credentials.
- Verify phone-side capture consent and session revocation.
- Verify screen streaming, reconnection, and remote input permissions.
- Confirm either endpoint can terminate the session.
