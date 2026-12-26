# Light Wars AR — Arxitektura

## Asosiy qatlamlar

- `Core`: GameState, score, timer, health, drone lifecycle
- `AR`: camera permission, AR tracking, plane detection, world anchor
- `Networking`: lobby, join code, transport, host-authoritative state
- `UI`: main menu, lobby, HUD, result screen

## MVP oqimi

`Boot -> Permission -> Main Menu -> Game Mode -> Lobby/AR Session -> Game -> Results`

## Keyingi versiya uchun qo'shilishi kerak

- Unity Netcode/Relay transport paketlari qo'shildi
- Lobby Relay transport adapteri qurildi
- To'liq real internet sinxronizatsiyasi server provisioning bilan yakunlanadi
- AR world origin sinxronizatsiyasi
- Player transform va attack reconciliation
- Addressables
- Remote Config
- Analytics
- Ad/RevenueCat keyin

