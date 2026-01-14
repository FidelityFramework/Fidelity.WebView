# Fidelity.WebView

High-level WebView library for Fidelity applications using WebView.

## Overview

Fidelity.WebView provides a native F# API for creating desktop applications with HTML/CSS/JS user interfaces powered by the system's webview (WebKitGTK on Linux, WebView2 on Windows, WKWebView on macOS).

It bridges the gap between your native F# backend (compiled via Firefly) and your reactive frontend (built with Partas.Solid and compiled via Fable).

## Usage

1.  **Add Dependencies**:
    Ensure your `project.fidproj` depends on `Fidelity.WebView`.

    ```toml
    [dependencies]
    fidelity_WebView = { path = "../Fidelity.WebView/src" }
    ```

2.  **Initialize WebView**:
    In your native backend code:

    ```fsharp
    open Fidelity.WebView

    let main () =
        let w = WebView.create true 0n // debug=true, window=0 (new window)
        WebView.setTitle w "My Fidelity App"
        WebView.setSize w 800 600 WebView.WebViewHint.None
        
        // Load your UI (embedded or URL)
        WebView.setHtml w "<h1>Hello from Fidelity!</h1>" 
        
        WebView.run w // Blocks until window is closed
        WebView.destroy w
    ```

## Architecture

*   **Fidelity.WebView**: High-level F# wrapper.
*   **Fidelity.Platform**: Low-level platform bindings (conduits).
*   **Alex**: Firefly component that generates platform-specific machine code (e.g., calling `webkit_web_view_new`).
*   **Partas.Solid**: F# DSL for writing SolidJS components (your frontend).

## Building

This library is intended to be compiled with **Firefly**.

```bash
firefly compile src/Fidelity.WebView.fidproj
```
