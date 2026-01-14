# Fidelity.TUI

High-level TUI library for Fidelity applications using WebView.

## Overview

Fidelity.TUI provides a native F# API for creating desktop applications with HTML/CSS/JS user interfaces powered by the system's webview (WebKitGTK on Linux, WebView2 on Windows, WKWebView on macOS).

It bridges the gap between your native F# backend (compiled via Firefly) and your reactive frontend (built with Partas.Solid and compiled via Fable).

## Usage

1.  **Add Dependencies**:
    Ensure your `project.fidproj` depends on `Fidelity.TUI`.

    ```toml
    [dependencies]
    fidelity_tui = { path = "../Fidelity.TUI/src" }
    ```

2.  **Initialize WebView**:
    In your native backend code:

    ```fsharp
    open Fidelity.TUI

    let main () =
        let w = TUI.create true 0n // debug=true, window=0 (new window)
        TUI.setTitle w "My Fidelity App"
        TUI.setSize w 800 600 TUI.WebViewHint.None
        
        // Load your UI (embedded or URL)
        TUI.setHtml w "<h1>Hello from Fidelity!</h1>" 
        
        TUI.run w // Blocks until window is closed
        TUI.destroy w
    ```

## Architecture

*   **Fidelity.TUI**: High-level F# wrapper.
*   **Fidelity.Platform**: Low-level platform bindings (conduits).
*   **Alex**: Firefly component that generates platform-specific machine code (e.g., calling `webkit_web_view_new`).
*   **Partas.Solid**: F# DSL for writing SolidJS components (your frontend).

## Building

This library is intended to be compiled with **Firefly**.

```bash
firefly compile src/Fidelity.TUI.fidproj
```
