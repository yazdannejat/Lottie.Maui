# Lottie.Maui

A .NET MAUI Java Binding Library for Airbnb Lottie on Android.

This project provides native Android Lottie support for .NET MAUI using Java bindings and MAUI handlers.

---

# What is Lottie?

[Lottie](https://airbnb.io/lottie/) is an animation library created by Airbnb that renders JSON Animation created by usually lottie web animation builder and Adobe After Effects animations exported as JSON using the Bodymovin plugin.

---

# Why Use the Native Android Lottie Library Instead of Skia-Based Rendering?

This project uses the official native Android Lottie implementation through Java bindings instead of rendering animations with Skia.

## Benefits of Native Lottie

### Better Compatibility

### Higher Rendering Accuracy

### Better Performance

### Faster Feature Updates

New Lottie features released by Airbnb can be integrated more easily through updated bindings.


---

# Project Structure

This solution contains three projects:

## 1. Java Binding Library: Lottie.Android

Provides Java bindings for the native Android Lottie library.

## 2. MAUI Handler Library: Lottie.Maui

Implements MAUI handlers and controls for integrating Lottie into .NET MAUI applications.

## 3. Sample Project: Lottie.Maui

Demonstrates how to use the library in a MAUI application.

---

# Dependencies

This binding library depends on:

- `com.airbnb.android:lottie`
- `androidx.appcompat:appcompat`

Additional AndroidX dependencies may be pulled transitively.

---

# Important MAUI Compatibility Note

.NET MAUI already depends on AndroidX AppCompat internally. If you encounter dependency resolution issues, align your AndroidX package versions with the versions used by your installed MAUI SDK.

---

# Usage

## Step 1 — Add the Projects

Add both projects to your MAUI application:

- Binding Library
- MAUI Handler Library

---

## Step 2 — Register the Handler

In `MauiProgram.cs`:
```csharp
#if ANDROID
using Lottie.Maui.Platforms.Android;
#endif
```
then register :
```csharp
builder.ConfigureMauiHandlers(handlers =>
{
#if ANDROID
handlers.AddHandler(typeof(AnimationView), typeof(AnimationViewRenderer));
#endif
});
```
---
# Future Plans

- iOS implementation
- NuGet package publishing

---
# License
This project uses the official Airbnb Lottie Android library.
Please review the licenses of all included dependencies before production use.
