# Light Wars AR — MVP

## Birinchi versiya

1. Kamera AR Foundation sessionini ishga tushiradi.
2. Foydalanuvchi ekranning bir nuqtasiga bosib dron yoki nishonni qo'yadi.
3. Dronlar vertikal tekislikda uchadi.
4. Qoshnini kamera yo'nalishi bilan nishonga olish va laser/qurol effekti ishlatish.
5. Daraja, ball, vaqt va qayta o'ynash.

## Multiplayer MVP

1. Host lobby ochadi va 6 belgili lobby kodi hosil qiladi.
2. 1-3 nafar o'yinchi kod orqali ulanishadi.
3. Eng ko'pi bilan 4 o'yinchi qo'llaniladi.
4. Host dronlar va o'yin holatini boshqaradi.
5. Keyingi iteratsiyada dedicated relay/real multiplayer serverlar qo'shiladi.

## UX

- Yangi o'yin
- Solo AR
- Friend Lobby
- Lobby kodini kiriting
- O'yin boshida kamera ruxsati tekshiriladi
- Kamera ishlamasa tushunarli xato ekrani chiqadi

## Sifat talablari

- 30 FPS nishoni
- Dronlar kamera va oldingi plan fonida barqaror ko'rinadi
- Kamera ruxsati, tracking yo'qolishi va noqulay internet holatlarida xato holati
- Mobil grafik sifatida hafif assetlar, batched materiallar va optimallashtirilgan shadowlar

## Uchta o'yin bo'limi

1. **Solo AR:** dronlarni kamera maydonida yo'q qilish.
2. **Do'stlar jangi:** 6 belgili kod orqali 2-4 o'yinchi; barcha o'yinchilar kamera ko'rinishida aniqlanadi.
3. **Jamoaviy o'yin:** o'yinchilar jamoaga bo'linadi, `PLAYER` yorlig'i ustida o'yinchi identifikatori ko'rsatiladi.

