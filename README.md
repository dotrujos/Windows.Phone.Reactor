# Windows.Phone.Reactor

[![Status](https://img.shields.io/badge/status-early%20prototype-orange)]()
[![Build](https://img.shields.io/badge/build-not%20set%20up-lightgrey)]()
[![License](https://img.shields.io/badge/license-GPLv3-blue)]()
[![Platform](https://img.shields.io/badge/platform-Windows%20Phone%208.1%20%2F%20WinRT-9B4F96)]()
[![NuGet](https://img.shields.io/badge/nuget-not%20published-lightgrey)]()

A declarative UI framework for building native Windows Phone and Windows RT apps in pure C#, inspired by [Microsoft.UI.Reactor](https://github.com/microsoft/microsoft-ui-reactor). No XAML, no data binding, no view models — you describe your UI as a function of state, and Reactor keeps the screen in sync.

## Status

This project is at a very early stage. There is little to no working code yet. APIs, structure, and even the overall approach are subject to change without notice. Contributions, ideas, and discussion are welcome, but expect breaking changes at every turn.

## Motivation

Microsoft.UI.Reactor brought a React-style, declarative, hooks-based programming model to modern WinUI desktop apps. WindowsPhone.Reactor explores whether that same model — components, `Render()`, `UseState`, reconciliation against a virtual element tree — can be adapted to target native WinRT UI (`Windows.UI.Xaml`) controls, instead of hand-written XAML and MVVM.

The goal is the same spirit, aimed at the Windows Phone 8.1 (Runtime) / Windows RT generation of the platform — including devices like Surface RT — mostly as an experiment.

## Planned goals

- Describe UI as a function of state, in pure C#, with no XAML markup.
- A virtual element tree with a reconciler that patches only what changed on real `Windows.UI.Xaml` controls.
- Hooks-based state management (`UseState`, `UseEffect`, and similar).
- Shared codebase targeting both Windows Phone 8.1 and Windows RT (Surface RT) via a Shared Project.
- Interop with existing WinRT / XAML controls where practical.

None of the above is implemented yet. This section describes intent, not current functionality.

## Getting started

There is no installable package and no working sample yet. Once an initial prototype exists, setup instructions will be added here.

## Contributing

Issues and pull requests are welcome, especially around scoping what a first usable prototype should look like. Please open an issue before submitting larger changes, since the design is still unsettled.

## License

Licensed under the GNU General Public License v3.0. See [LICENSE](LICENSE) for details.
