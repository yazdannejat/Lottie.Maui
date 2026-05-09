# Changelog

All notable changes to this project will be documented in this file.

The format is inspired by **Keep a Changelog** and follows **Semantic Versioning** where possible.

---

# [0.1.0] - Initial Development

## Added

- Android Java binding for **Airbnb Lottie**
- MAUI handler implementation for `AnimationView`
- Integration between MAUI controls and native Android Lottie view
- Sample MAUI application demonstrating usage
- Handler registration through `ConfigureMauiHandlers`
- Android-specific implementation using MAUI handler architecture

## Dependencies

- `com.airbnb.android:lottie`
- `androidx.appcompat`

## Notes

- AndroidX dependency versions must remain compatible with the versions used by the installed .NET MAUI SDK.
- Mismatched AndroidX versions may cause dependency conflicts during NuGet restore.

---

# Planned

## iOS Support

- Native iOS implementation using the official Lottie iOS library

## NuGet Package

- Package the MAUI handler and binding library for distribution via NuGet

## Improvements

- Additional animation configuration APIs
- Better MAUI control integration
- Improved documentation and usage samples
