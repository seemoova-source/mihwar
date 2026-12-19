# مِحور (Mihwar)

مُشغّل تطبيقات دائري عربي بالكامل — بديل للـStart menu والتاسك بار على ويندوز، ونسخة أندرويد بكورة عايمة.

- أسود وذهبي، RTL كامل، ٣٠ ثيم كل واحد بشكل حلقة وحركة مختلفة.
- ويندوز: فتحة بـCtrl+Alt، بحث، تبديل نوافذ، صوت، إعدادات.
- أندرويد: كورة عايمة → حلقة فئات → حلقة برامج، كاش على الجهاز، ٥٠ إعداد.

## البنية

```
android/    كود الأندرويد (Java خام، بدون Gradle)
windows/    كود الويندوز (C# + Avalonia 11)
```

## بناء الأندرويد

```bash
bash android/setup-sdk.sh          # ينزّل aapt2/d8/apksigner في /tmp/asdk
cd android && bash build.sh        # الناتج: /tmp/mihwar-build/Mihwar-<ver>.apk
```
محتاج JDK 17 (متغير `JDK`) وAndroid SDK build-tools 34 (متغير `SDK`).

## بناء الويندوز

```bash
dotnet publish windows/src/Mihwar/Mihwar.csproj -c Release -r win-x64 \
  -p:PublishSingleFile=true -p:SelfContained=true -p:PublishTrimmed=true -o out
```

## التحميل

كل نسخة بتترفع كـrelease هنا مع ملف APK أو زيب ويندوز.

| النسخة | اللينك | الملف |
|---|---|---|
| أندرويد 1.2.0 | https://github.com/seemoova-source/mihwar/releases/tag/v1.2.0 | `Mihwar-1.2.0.apk` |
| ويندوز 0.7.0 | https://github.com/seemoova-source/mihwar/releases/tag/v1.2.0 | `mihwar-0.7.0-win-x64.zip` |
| أندرويد 1.0.1 | https://github.com/seemoova-source/mihwar/releases/tag/v1.0.1 | `Mihwar-1.0.1.apk` |
| ويندوز 0.6.1 | https://github.com/seemoova-source/mihwar/releases/tag/v1.0.1 | `mihwar-0.6.1-win-x64.zip` |
| أندرويد 1.0.0 | https://github.com/seemoova-source/mihwar/releases/tag/v1.0.0 | `Mihwar-1.0.0.apk` |
| أندرويد 0.9.1 | https://github.com/seemoova-source/mihwar/releases/tag/v0.9.1 | `Mihwar-0.9.1.apk` |
| ويندوز 0.6.0 | https://github.com/seemoova-source/mihwar/releases/tag/v0.6.0 | `mihwar-0.6.0-win-x64.zip` |
| كل الإصدارات | https://github.com/seemoova-source/mihwar/releases | — |

- ويندوز: فك الضغط وشغّل `Mihwar/Mihwar.exe`.
- أندرويد: نزّل الـAPK وثبّته، وبعدين فعّل «الرسم فوق التطبيقات» عشان الكورة تشتغل فوق أي برنامج.
- الكود المصدري الكامل كمان في ملف `mihwar-source.zip` مع إصدار الأندرويد، وفي الريبو نفسه.

## آخر نسخة

آخر نسخة منشورة: **أندرويد 1.2.0** و**ويندوز 0.7.0** — https://github.com/seemoova-source/mihwar/releases/latest
