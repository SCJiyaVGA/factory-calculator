// Week 6 (sticky bar, written by Claude, Jiya's choice): the side scroll bar of the production flow.
// The tree box (.flow-scroll) hides its own side bar (app.css). Under it is .flow-scrollbar, a bar that
// sticks to the bottom of the screen (position: sticky in app.css), so it is on the screen at all times.
// This file keeps the two together: move the bar and the tree moves, move the tree (touchpad) and the bar moves.
// Home.razor imports this file one time, then calls link(.flow-area) after every render that has a flow.

// The flow area that is linked now (there is only one flow on the page), or null.
let current = null;

export function link(area) {
    // Same area as last time: only the size of the tree may have changed (a new amount).
    if (current !== null && current.area === area) {
        current.update();
        return;
    }

    // A new area (Blazor drew a new one): forget the old one first.
    unlink();

    const box = area.querySelector(".flow-scroll");
    const bar = area.querySelector(".flow-scrollbar");
    const track = bar.querySelector(".flow-scrollbar-track");

    // Tells us when the window gets wider or smaller, or the tree changes size.
    const observer = new ResizeObserver(() => update());

    // Makes the track as wide as the tree, so the bar can scroll as far as the tree.
    // Hides the bar when the tree fits in the box (then there is nothing to scroll).
    const update = () => {
        // Blazor may draw a new tree inside the box, so watch the tree that is there now
        // (watching the same one again does nothing).
        if (box.firstElementChild !== null) {
            observer.observe(box.firstElementChild);
        }
        const fits = box.scrollWidth <= box.clientWidth;
        bar.style.display = fits ? "none" : "";
        track.style.width = box.scrollWidth + "px";
        bar.scrollLeft = box.scrollLeft;
    };

    // Each one copies its place to the other. Only when they are not the same yet,
    // or the two scroll events would call each other again and again.
    const fromBar = () => {
        if (Math.abs(box.scrollLeft - bar.scrollLeft) > 0.5) {
            box.scrollLeft = bar.scrollLeft;
        }
    };
    const fromBox = () => {
        if (Math.abs(bar.scrollLeft - box.scrollLeft) > 0.5) {
            bar.scrollLeft = box.scrollLeft;
        }
    };
    bar.addEventListener("scroll", fromBar, { passive: true });
    box.addEventListener("scroll", fromBox, { passive: true });

    observer.observe(box);

    current = {
        area,
        update,
        stop: () => {
            observer.disconnect();
            bar.removeEventListener("scroll", fromBar);
            box.removeEventListener("scroll", fromBox);
        }
    };
    update();
}

// Stops the old link, so nothing keeps listening to a flow that is not on the page anymore.
export function unlink() {
    if (current !== null) {
        current.stop();
        current = null;
    }
}
