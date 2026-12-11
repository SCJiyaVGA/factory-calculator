// Week 8 (#38, step 8c, written by Claude, Jiya's choice): draws the belt lines of the manifold (Spec.md, Web Page, belt lines).
// For every main belt card (one lane each, in card order):
//   - a line from under the card down to its lane,
//   - the lane from its left-most point to its right-most point,
//   - a "Splitter n" box on the lane right above every input, but not above the last input (the end of the belt),
//   - a line with an arrow from the lane down into every "From ..." box of the flows.
// A splitter line of a card and the "From ..." box of its input have the same data-from text: that is how a pair is found.
// Everything is drawn in <svg class="belt-lines">, which lies on top of .flow-content (app.css), so the lines scroll
// with the flows. Home.razor imports this file one time, then calls draw(.flow-area) after every render that has a flow.
// With only fluids there is no <svg>, so nothing is drawn.
// Week 8 (#39, Claude): colours (Spec.md, Web Page, Colours).
// The belt itself (card to lane, and along the lane) has the colour of its End of belt, the last input of the belt.
// Every input gets its own group <g class="belt-feed palette-N"> with its line down, its arrow and its splitter box,
// so they all take the colour of its splitter: N comes from data-color on the splitter line of the card.
// An arrow head (an SVG marker) can not take the colour of its line, so there is one arrow head per palette colour.

const SVG = "http://www.w3.org/2000/svg";

// The number of palette colours: the same as Palette.Count in Core (and --palette-1 ... --palette-8 in app.css).
const PALETTE = 8;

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
    svg.replaceChildren(arrowHeads());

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
                name: line.querySelector(".splitter-name")?.textContent.trim() ?? "",
                // Week 8 (#39): the palette number of this splitter, or "" when the page gave no colour
                color: line.dataset.color ?? ""
            });
        }
        if (inputs.length === 0) {
            return;
        }

        const group = element("g", { class: "belt-line" });
        svg.appendChild(group);

        // From under the card down to the lane, then along the lane: the belt itself (belt-trunk).
        // It has the colour of the End of belt (the last input), so one colour goes from the card to the last "From ..." box.
        const endOfBelt = inputs[inputs.length - 1];
        const trunk = withColor("belt-path belt-trunk", endOfBelt.color);
        const xs = [startX, ...inputs.map(input => input.x)];
        group.appendChild(element("path", { class: trunk, d: `M ${startX} ${startY} V ${laneY}` }));
        group.appendChild(element("path", { class: trunk, d: `M ${Math.min(...xs)} ${laneY} H ${Math.max(...xs)}` }));

        // Down into every input; a splitter box on the lane above every input but the last one.
        // Week 8 (#39): each input in its own group with its colour, drawn after the belt so it lies on top of it.
        inputs.forEach((input, index) => {
            const feed = element("g", { class: withColor("belt-feed", input.color) });
            group.appendChild(feed);
            feed.appendChild(element("path", {
                class: "belt-path belt-drop",
                d: `M ${input.x} ${laneY} V ${input.y - 3}`,
                "marker-end": `url(#${arrowId(input.color)})`
            }));
            if (index < inputs.length - 1) {
                splitterBox(feed, input.x, laneY, input.name);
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

// The arrow heads at the end of the lines into the input boxes (week 8, #39): "belt-arrow" for a line with no colour,
// and "belt-arrow-1" ... "belt-arrow-8", one per palette colour (each head has the class palette-N for its colour).
function arrowHeads() {
    const defs = element("defs", {});
    for (let number = 0; number <= PALETTE; number++) {
        const color = number === 0 ? "" : String(number);
        const marker = element("marker", {
            id: arrowId(color), viewBox: "0 0 10 10", refX: "8", refY: "5",
            markerWidth: "7", markerHeight: "7", orient: "auto-start-reverse"
        });
        marker.appendChild(element("path", {
            class: withColor("belt-arrow-head", color),
            d: "M 0 0 L 10 5 L 0 10 z"
        }));
        defs.appendChild(marker);
    }
    return defs;
}

// The id of the arrow head for this palette number ("" = no colour).
function arrowId(color) {
    return color === "" ? "belt-arrow" : `belt-arrow-${color}`;
}

// These CSS classes, plus the class palette-N for this palette number ("" = no colour, so no extra class).
function withColor(classes, color) {
    return color === "" ? classes : `${classes} palette-${color}`;
}

// A new SVG element with these attributes.
function element(name, attributes) {
    const node = document.createElementNS(SVG, name);
    for (const [key, value] of Object.entries(attributes)) {
        node.setAttribute(key, value);
    }
    return node;
}
