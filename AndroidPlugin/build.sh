#!/bin/bash
# 一键编译 Android Java 插件(FrameAssetLoader.jar)
# 用法: 在工程根目录执行  bash AndroidPlugin/build.sh
# 依赖: Unity 自带 OpenJDK + android.jar(路径与 Unity 2022.3.33f1c1 对应)

set -e
cd "$(dirname "$0")"

UNITY_PLAYER="/d/Program Files/Unity Hub/UnityVersion/2022.3.33f1c1/Editor/Data/PlaybackEngines/AndroidPlayer"
JAVAC="$UNITY_PLAYER/OpenJDK/bin/javac.exe"
JAR="$UNITY_PLAYER/OpenJDK/bin/jar.exe"
ANDROID_JAR="$UNITY_PLAYER/SDK/platforms/android-32/android.jar"

OUT_JAR="../Assets/Plugins/Android/FrameAndroidPlugin.jar"

rm -rf build
mkdir -p build/classes

"$JAVAC" -encoding UTF-8 -source 8 -target 8 -bootclasspath "$ANDROID_JAR" \
	-d build/classes src/com/DefaultCompany/UnityGameDev/*.java

"$JAR" cf "$OUT_JAR" -C build/classes .

echo "build done: $OUT_JAR"
echo "注意: Unity 中需 Refresh 后重新打 Android 包才会包含新 jar"
