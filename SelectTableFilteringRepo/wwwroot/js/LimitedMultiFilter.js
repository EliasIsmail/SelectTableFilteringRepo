const filterState = {};

export function init(options) {
    const { id, callback, alwaysTrigger, invoker } = options;

    if (!invoker || typeof invoker.invokeMethodAsync !== "function") {
        console.error("DotNetObjectReference is invalid:", invoker);
        return;
    }

    filterState[id] = { Invoker: invoker, Callback: callback, Always: !!alwaysTrigger };

    if (!filterState._listenerAttached) {
        document.body.addEventListener("shown.bs.popover", onPopoverShown, true);
        filterState._listenerAttached = true;
    }
}

function onPopoverShown(evt) {
    const popovers = document.querySelectorAll(".popover.show");

    for (const popover of popovers) {
        for (const [id, state] of Object.entries(filterState)) {
            if (id === "_listenerAttached") continue;

            const el = document.getElementById(id);
            if (el && popover.contains(el)) {
                // Defensive: skip if reference looks gone
                if (!state?.Invoker || typeof state.Invoker.invokeMethodAsync !== "function") continue;
                state.Invoker.invokeMethodAsync(state.Callback);
            }
        }
    }
}

export function dispose(id) {
    delete filterState[id];

    // If no tracked components remain, remove the global listener
    const hasAny = Object.keys(filterState).some(k => k !== "_listenerAttached");
    if (!hasAny && filterState._listenerAttached) {
        document.body.removeEventListener("shown.bs.popover", onPopoverShown, true);
        delete filterState._listenerAttached;
    }
}
