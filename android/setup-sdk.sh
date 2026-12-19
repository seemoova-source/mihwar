#!/usr/bin/env bash
# Rebuilds the Android toolchain in /tmp (lost when the sandbox restarts).
set -e
mkdir -p /tmp/asdk && cd /tmp/asdk
[ -f cmdline.zip ] || curl -sSL -o cmdline.zip https://dl.google.com/android/repository/commandlinetools-linux-11076708_latest.zip
[ -d cmdline-tools/latest/bin ] || { unzip -q cmdline.zip && mkdir -p cmdline-tools/latest && cp -r cmdline-tools/bin cmdline-tools/lib cmdline-tools/source.properties cmdline-tools/latest/; }
if [ ! -x /tmp/jdk17/bin/java ]; then
  cd /tmp && curl -sSL -o jdk17.tar.gz "https://api.adoptium.net/v3/binary/latest/17/ga/linux/x64/jdk/hotspot/normal/eclipse"
  mkdir -p /tmp/jdk17 && tar xzf jdk17.tar.gz -C /tmp/jdk17 --strip-components=1
fi
export JAVA_HOME=/tmp/jdk17
yes | /tmp/asdk/cmdline-tools/latest/bin/sdkmanager --sdk_root=/tmp/asdk "platforms;android-34" "build-tools;34.0.0" >/dev/null
echo "SDK ready: /tmp/asdk  (build with: bash build.sh)"
