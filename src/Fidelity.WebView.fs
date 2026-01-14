namespace Fidelity.WebView

open Fidelity.Platform.Bindings
open Fidelity.Platform.WebView // Access the wrapper

/// High-level Native F# integration for WebView-based applications.
/// This module provides the 'Brain' half of the WREN stack.
module Native =
    
    /// Spawns a background logic thread and handles UI-thread dispatching.
    let start (debug: bool) (init: WebView -> unit) =
        // Thread 0 belongs to the WebView
        let w = new WebView(debug)
        
        // Setup initial bindings/html
        init w
        
        // Run blocks the main thread
        w.Run()

#if FABLE
/// Frontend F# integration for WebView-based applications (Fable-only).
/// This module provides the 'Face' half of the WREN stack.
module Fable =
    open global.Fable.Core
    
    /// Low-level IPC hook injected by the native host.
    type IIpc =
        [<Emit("window.ipc.call($1, $2)")>]
        abstract call: name: string * payload: string -> JS.Promise<string>

    /// Access to the native IPC bridge.
    [<Emit("window.ipc")>]
    let ipc: IIpc = jsNative
#endif
