// Week 8 (#38, step 8c, written by Claude, Jiya's choice): draws the belt lines of the manifold (Spec.md, Web Page, belt lines).
// For every main belt card (one lane each, in card order):
//   - a line from under the card down to its lane,
//   - the lane from its left-most point to its right-most point,
//   - a "Splitter n" box on the lane right above every input, but not above the last input (the end of the belt),
//   - a line with an arrow from the lane down into every "From ..." box of the flows.
// A splitter line of a card and the "From ..." box of its input have the same data-from text: that is how a pair is found.
// Everything is drawn in <svg class="belt-lines">, which lies on top of .flow-content (app.css), so the lines scroll
// with the flows. Home.razor imports this file one time, then calls draw(.flow-area) after every render that has a flow.
// With "One flow only" (or only fluids) there is no <svg>, so nothing is drawn.

const SVG = "http://www.w3.org/2000/svg";

// The height of one lane, the same as .belt-lanes in app.css (36px per lane, plus 12px room at the top).
const LANE = 36;
const LANE_TOP = 6;

// The size of a "Splitter n" box around its text.
const BOX_PAD_X = 8;
const BOX_H = 22;

// The flow area that is drawn now (there is only one flow on the page), or null.
let current = null;

export function draw(area) {
    // A new area (Blazor drew a new one): forget the old one first.
    if (current !== null && current.area !== area) {
        stop();
    }
    if (current === null) {
        current = watch(area);
    }
    current.redraw();
}

// Stops watching, so nothing keeps drawing for a flow that is not on the page anymore.
export function stop() {
    if (current !== null) {
        current.observer.disconnect();
        current = null;
    }
}

// Draws again when the flows change size (a wider window, a new amount, the fonts are loaded).
// Only a NEW .flow-content is observed: observing one starts with a call, so observing on every draw would never stop.
function watch(area) {
    const state = { area, watched: null };
    state.observer = new ResizeObserver(() => paint(area));
    state.redraw = () => {
        const content = area.querySelector(".flow-content");
        if (content !== null && content !== state.watched) {
            state.observer.observe(content);
            state.watched = content;
        }
        paint(area);
    };
    return state;
}

// Clears the layer and draws all belt lines again.
function paint(area) {
    const svg = area.querySelector(".belt-lines");
    const lanes = area.querySelector(".belt-lanes");
    if (svg === null || lanes === null) {
        return;
    }
    svg.replaceChildren(arrowHead());

    // All places are measured from the top left corner of .flow-content (the layer lies exactly on it).
    const origin = svg.parentElement.getBoundingClientRect();
    const lanesTop = lanes.getBoundingClientRect().top - origin.top;
    const boxes = [...area.querySelectorAll(".flow-tree .from-belt")];

    [...area.querySelectorAll(".main-belt-card")].forEach((card, lane) => {
        const laneY = lanesTop + LANE_TOP + LANE * lane + LANE / 2;
        const cardBox = card.getBoundingClientRect();
        const startX = cardBox.left + cardBox.width / 2 - origin.left;
        const startY = cardBox.bottom - origin.top;

        // The inputs of this belt, in belt order: where its "From ..." box is, and the name of its splitter.
        const inputs = [];
        for (const line of card.querySelectorAll(".splitter[data-from]")) {
            const box = boxes.find(b => b.dataset.from === line.dataset.from);
            if (box === undefined) {
                continue;
            }
            const place = box.getBoundingClientRect();
            inputs.push({
                x: place.left + place.width / 2 - origin.left,
                y: place.top - origin.top,
                name: line.querySelector(".splitter-name")?.textContent.trim() ?? ""
            });
        }
        if (inputs.length === 0) {
            return;
        }

        const group = element("g", { class: "belt-line" });
        svg.appendChild(group);

        // From under the card down to the lane, then along the lane.
        const xs = [startX, ...inputs.map(input => input.x)];
        group.appendChild(element("path", { class: "belt-path", d: `M ${startX} ${startY} V ${laneY}` }));
        group.appendChild(element("path", { class: "belt-path", d: `M ${Math.min(...xs)} ${laneY} H ${Math.max(...xs)}` }));

        // Down into every input; a splitter box on the lane above every input but the last one.
        inputs.forEach((input, index) => {
            group.appendChild(element("path", {
                class: "belt-path belt-drop",
                d: `M ${input.x} ${laneY} V ${input.y - 3}`,
                "marker-end": "url(#belt-arrow)"
            }));
            if (index < inputs.length - 1) {
                splitterBox(group, input.x, laneY, input.name);
            }
        });
    });
}

// One "Splitter n" box with its text in the middle, centered on (x, y).
function splitterBox(group, x, y, name) {
    const box = element("g", { class: "belt-splitter" });
    group.appendChild(box);
    const text = element("text", { x, y, "text-anchor": "middle", "dominant-baseline": "central" });
    text.textContent = name;
    box.appendChild(text);
    // The text must be on the page before it can be measured; then the box goes behind it.
    const width = text.getBBox().width + 2 * BOX_PAD_X;
    const rect = element("rect", { x: x - width / 2, y: y - BOX_H / 2, width, height: BOX_H, rx: 6 });
    box.insertBefore(rect, text);
}

// The arrow head at the end of every line into an input box.
function arrowHead() {
    const defs = element("defs", {});
    const marker = element("marker", {
        id: "belt-arrow", viewBox: "0 0 10 10", refX: "8", refY: "5",
        markerWidth: "7", markerHeight: "7", orient: "auto-start-reverse"
    });
    marker.appendChild(element("path", { class: "belt-arrow-head", d: "M 0 0 L 10 5 L 0 10 z" }));
    defs.appendChild(marker);
    return defs;
}

// A new SVG element with these attributes.
function element(name, attributes) {
    const node = document.createElementNS(SVG, name);
    for (const [key, value] of Object.entries(attributes)) {
        node.setAttribute(key, value);
    }
    return node;
}
