# Light Wars AR

Android uchun Unity + AR Foundation asosida yaratiladigan real-vaqt AR o'yin loyihasi.

## MVP maqsadi

- Kameradan reallik fonini ko'rsatish
- Dronlarni AR sahnasiga joylashtirish
- Birinchi MVP rejimi: yakkalik o'yin
- Keyingi bosqich: 2-4 kishilik mahalliy/relay o'yin

## Tavsiya etilgan Unity versiyasi

- Unity 2022.3 LTS
- Android Build Support
- Android SDK & NDK Tools
- OpenJDK

## Zarur Unity paketlari

- AR Foundation
- ARCore XR Plugin
- TextMeshPro
- Input System

Paketlar `Packages/manifest.json` orqali asosiy paketlar bilan bog'langan.

## Loyihani ochish

1. Unity Hub'da **Add** tugmasini bosing.
2. Ushbu loyiha papkasini tanlang.
3. Unity mos Editor versiyasini o'rnating.
4. Birinchi ochishda paketlar yuklanishini kuting.
5. `Assets/Scenes/` ichidagi sahnani Unity'da oching.

## Rasm va logo

- Rasmiy loyiha logosi: `Assets/Textures/LightWarsLogo.png`
- Android application identifier: `com.lightwars.ar`

## Papka tuzilmasi

- `Assets/Scenes`: Unity sahnalari
- `Assets/Scripts/Core`: o'yin holati va asosiy logika
- `Assets/Scripts/AR`: kamera va AR Foundation integratsiyasi
- `Assets/Scripts/Networking`: lobby va tarmoq uchun kelajak interfeyslari
- `Assets/Scripts/UI`: menyu va lobby interfeysi
- `Assets/Prefabs`: dron, to'p/laser, UI prefablari
- `Assets/Materials`: o'yin materiallari
- `Assets/Models`: 3D model
- `Assets/Textures`: 2D tekstura
- `Assets/Audio`: musiqa va effekt
- `Assets/Plugins/Android`: Android sozlamalari
- `Docs`: MVP va keyingi bosqich hujjatlar

## O'yin rejimlari

- **Solo AR:** bitta o'yinchi dronlarni yakka ushlab yo'q qiladi.
- **Do'stlar jangi:** bitta 6 belgili kod bilan 2-4 o'yinchi ulanadi.
- **Jamoaviy o'yin:** o'yinchilar ikki jamoaga bo'linadi; kamera real o'yinchilar ustida `PLAYER` belgisi ko'rsatadi.

## Texnik holat

- AR Foundation va ARCore bazasi
- Runtime menyu va lobby UI
- Procedural dron visuali va laser nishonlash
- 2-4 o'yinchi lobby modeli
- Real internet multiplayer uchun host/relay transport keyingi server bosqichi hisoblanadi

# Light-wars-ar-
