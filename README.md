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

- ويندوز: `mihwar-<ver>-win-x64.zip` (فك الضغط وشغّل `Mihwar/Mihwar.exe`).
- أندرويد: `Mihwar-<ver>.apk` (لازم تفعيل «الرسم فوق التطبيقات»).
