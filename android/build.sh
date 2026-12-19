#!/usr/bin/env bash
set -e
SDK=${SDK:-/tmp/asdk}
BT=$SDK/build-tools/34.0.0
PLATFORM=$SDK/platforms/android-34/android.jar
JDK=${JDK:-/tmp/jdk17}
SRC=$(cd "$(dirname "$0")" && pwd)
OUT=${OUT:-/tmp/mihwar-build}

rm -rf "$OUT"; mkdir -p "$OUT/flat" "$OUT/classes" "$OUT/dex"

"$BT/aapt2" compile --dir "$SRC/res" -o "$OUT/flat/res.zip"
"$BT/aapt2" link -o "$OUT/base.apk" -I "$PLATFORM" \
  --manifest "$SRC/AndroidManifest.xml" \
  --min-sdk-version 24 --target-sdk-version 34 \
  "$OUT/flat/res.zip" --auto-add-overlay --java "$OUT/gen"

find "$SRC/java" "$OUT/gen" -name '*.java' > "$OUT/sources.txt"
"$JDK/bin/javac" -encoding UTF-8 -source 8 -target 8 -nowarn -bootclasspath "$PLATFORM" -d "$OUT/classes" @"$OUT/sources.txt" 2>&1 | grep -v "bootstrap class path"
"$JDK/bin/jar" cf "$OUT/classes.jar" -C "$OUT/classes" .
"$BT/d8" --lib "$PLATFORM" --min-api 24 --output "$OUT/dex" "$OUT/classes.jar"
cd "$OUT" && cp base.apk unaligned.apk && "$JDK/bin/jar" uf unaligned.apk -C "$OUT/dex" classes.dex
"$BT/zipalign" -f 4 unaligned.apk aligned.apk

KS="$SRC/mihwar.keystore"
if [ ! -f "$KS" ]; then
  "$JDK/bin/keytool" -genkeypair -keystore "$KS" -alias mihwar -keyalg RSA -keysize 2048 \
    -validity 10000 -storepass mihwar123 -keypass mihwar123 -dname "CN=Mihwar, O=Mihwar, C=EG" >/dev/null 2>&1
fi
"$BT/apksigner" sign --ks "$KS" --ks-pass pass:mihwar123 --key-pass pass:mihwar123 \
  --out "$OUT/Mihwar-0.9.1.apk" aligned.apk
"$BT/apksigner" verify --print-certs "$OUT/Mihwar-0.9.1.apk" | head -3
ls -la "$OUT/Mihwar-0.9.1.apk"
