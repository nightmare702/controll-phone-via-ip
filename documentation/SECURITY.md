# PhoneLink Security Requirements

- Pairing must require an explicit approval action on the Android device.
- QR payloads must contain only a private-network endpoint and short-lived, high-entropy session material.
- Pairing material must be single-use, expire quickly, and be rate-limited.
- PIN verification must resist brute-force attempts and must not be logged.
- Session transport must be encrypted and authenticated.
- The user must be able to revoke or end a session from either device.
- Remote input must only be enabled after explicit Android-side setup and consent.
- Never expose a public IP address or create an internet-accessible listener for the initial local-only release.
- Do not persist pairing secrets after a session ends.
- Treat Android capture restrictions and secure-window blackouts as platform limitations, not as bypass targets.
