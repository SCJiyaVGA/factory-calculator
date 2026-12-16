// Week 9 (#44, step 7a part 2, written by Claude): draws the lines of the manifold for every item (Spec.md, Web Page,
// Manifold for every item, the lines). It took the place of belt-lines.js (week 8, the lines of the flows).
// ManifoldView.razor imports this file one time, calls draw(.manifold) after every render and stop() when it closes.
//
// For every main line card (.line-slot), on its lane (.line-lane, the empty room under the card):
//   - the first maker: a line from under its card straight down into the start of the lane,
//   - every other maker: a grey line down into its "Merger n" box on the lane (mergers have no colour),
//   - the lane itself, from the first maker to the End of belt (End of pipe),
//   - a "Splitter n" box on the lane for every user but the last, after the makers, in belt order,
//   - from every splitter a line with an arrow down to the card of the machine it feeds (in a band below),
//   - at the End of belt the lane turns down into the last user,
//   - the output line: the lane turns down into the output box.
// Pairs are found by data tags: a splitter's data-user is the data-machine of the maker it feeds
// ("item id/machine number"), a merger's data-maker is the data-machine of its maker.
// Colours (Spec.md, Colours): every splitter line has the class palette-N of its splitter (data-color). The lane and the
// End of belt line have the colour of the End of belt (the last splitter line); the output lane has the output's colour.
// Mergers stay grey.
// The layer (<svg class="manifold-lines">) lies BEHIND the cards (app.css): a line that crosses a card on its way down
// goes under it. So a line ends with its arrow on the top edge of the card it feeds, right above that machine.
//
// #43 (never 1 screen pixel off): every line gets its x one time, and ALL parts of that line use it: the line down and
// its arrow head. That x is put on the screen pixel grid (see pixelGrid), so the browser does not have to round it, and
// the arrow head is a triangle built around that same x (not an SVG marker that is placed on its own).

const SVG = "http://www.w3.org/2000/svg";

// The width of a line and of the lane in CSS pixels (app.css: .ml-path and .ml-trunk have the same numbers).
const LINE = 2;
const LANE = 3;

// The size of a "Splitter n" / "Merger n" box around its text, and the room between two boxes.
const BOX_PAD_X = 8;
const BOX_H = 22;
const BOX_GAP = 14;

// The arrow head: half its width and its height, in CSS pixels.
const ARROW_HALF = 5;
const ARROW_H = 8;

// Step 7c (#43): the straight piece at the end of every line into a card, right above its arrow head, in CSS pixels.
// A curve is only straight at its very end; just above the arrow head it was still a little to the side
// (the pixel tests found it 0.5 to 3.6 screen pixels beside the arrow head). Now the last 6px go straight down.
const STRAIGHT = 6;

// The box that is drawn now (there is only one manifold on the page), or null.
let current = null;

export function draw(box) {
    // A new box (Blazor drew a new one): forget the old one first.
    if (current !== null && current.box !== box) {
        stop();
    }
    if (current === null) {
        // Draws again when the box changes size (a new amount, the fonts are loaded), and when the window changes size.
        // Step 7c (#43): a wider window can move the box by a part of a pixel without changing its size; the lines
        // must then be put on the screen pixel grid again.
        // Step 7c (#43): sideways scrolling also moves the layer by a part of a pixel, so it draws again then too
        // (at most once per frame).
        let waiting = false;
        const onScroll = () => {
            if (!waiting) {
                waiting = true;
                requestAnimationFrame(() => { waiting = false; paint(box); });
            }
        };
        // Step 3d of the slow lines (#44): the ResizeObserver also fires right after observe() and after paint made
        // a slot wider, and then drew everything a second time (Plutonium Fuel Rod 10/min: 2 × 3.5 s). Now it only
        // draws again when the box has another size than at the end of the last paint (paintedSize).
        const onBoxResize = () => {
            if (current !== null && sizeOf(box) !== current.paintedSize) {
                paint(box);
            }
        };
        current = {
            box, observer: new ResizeObserver(onBoxResize), onResize: () => paint(box),
            scroller: box.closest(".flow-scroll"), onScroll, paintedSize: ""
        };
        current.observer.observe(box);
        window.addEventListener("resize", current.onResize);
        current.scroller?.addEventListener("scroll", onScroll, { passive: true });
    }
    paint(box);
}

// Stops watching, so nothing keeps drawing for a manifold that is not on the page anymore.
export function stop() {
    if (current !== null) {
        current.observer.disconnect();
        window.removeEventListener("resize", current.onResize);
        current.scroller?.removeEventListener("scroll", current.onScroll);
        current = null;
    }
}

// Clears the layer and draws all lines again.
// All places are measured on the page (getBoundingClientRect) and only turned into the layer's own places at the end.
function paint(box) {
    const svg = box.querySelector(":scope > .manifold-lines");
    if (svg === null) {
        return;
    }
    svg.replaceChildren();
    lineWidths(svg);
    const slots = [...box.querySelectorAll(".line-slot")];

    // First make every slot wide enough for the boxes on its lane (this can make a card wider), then draw.
    // All widths first, so the page is laid out again only one time before the drawing.
    slots.forEach(slot => slot.style.minWidth = "");
    const widths = slots.map(slot => neededWidth(svg, slot));
    slots.forEach((slot, index) => {
        if (widths[index] > slot.getBoundingClientRect().width) {
            slot.style.minWidth = `${Math.ceil(widths[index])}px`;
        }
    });

    const grid = pixelGrid(layerOnWholePixels(svg, box));
    const output = box.querySelector(".output-box");
    const boxes = [];
    slots.forEach(slot => drawLine(svg, box, slot, grid, output, boxes));

    // The "Splitter n" and "Merger n" boxes last, so they lie on top of every line (a line that turns down at the end
    // of a lane may pass under a box of its own lane).
    boxes.forEach(place => {
        const group = element("g", { class: place.classes });
        svg.appendChild(group);
        label(group, place.x, place.y, place.name);
    });

    // Step 3d (#44): the size the box has now, with every slot as wide as it needs. The ResizeObserver compares with it.
    if (current !== null && current.box === box) {
        current.paintedSize = sizeOf(box);
    }
}

// Step 3d (#44): the size of the box on the page as one text, like "1384x5120.5", so two sizes are easy to compare.
function sizeOf(box) {
    const place = box.getBoundingClientRect();
    return `${place.width}x${place.height}`;
}

// The parts of one line card: its makers (with their merger names) and its splitter lines, in order.
function lineParts(slot) {
    const card = slot.querySelector(".line-card");
    const makers = [...card.querySelectorAll(".line-maker")].map(maker => ({
        tile: maker.querySelector(".machine-tile"),
        merger: card.querySelector(`.merger[data-maker="${maker.dataset.machine}"] .merger-name`)?.textContent.trim() ?? null
    }));
    const splitters = [...card.querySelectorAll(".line-splitter")].map(line => ({
        user: line.dataset.user,
        name: line.querySelector(".line-splitter-name")?.textContent.trim() ?? "",
        color: line.dataset.color ?? ""
    }));
    return { card, makers, splitters };
}

// Where the boxes of the splitters may start on the page: right of the last maker and its merger box.
function afterMakers(svg, makers) {
    return Math.max(...makers.map(maker => middleX(maker.tile) + (maker.merger === null ? 0 : boxWidth(svg, maker.merger) / 2))) + BOX_GAP;
}

// How wide one slot must be so that its splitter boxes fit on the lane after the makers and their mergers.
function neededWidth(svg, slot) {
    const { makers, splitters } = lineParts(slot);
    if (makers.length === 0 || splitters.length <= 1) {
        return 0;
    }
    const boxes = splitters.slice(0, -1).reduce((sum, splitter) => sum + boxWidth(svg, splitter.name) + BOX_GAP, 0);
    return afterMakers(svg, makers) - slot.getBoundingClientRect().left + boxes + 2 * BOX_GAP;
}

// Draws one main line: the makers into the lane, the lane, the splitters and the lines down to the users.
// The boxes on the lane are not drawn here: they are added to boxes, and paint draws them after all lines.
function drawLine(svg, box, slot, grid, output, boxes) {
    const { card, makers, splitters } = lineParts(slot);
    if (makers.length === 0) {
        return;
    }
    const itemId = slot.dataset.line.split("/")[0];
    const isOutput = splitters.length === 0;
    if (isOutput && (output === null || output.dataset.output !== itemId)) {
        return;
    }

    // The places of this line, on the grid, in the layer's own coordinates.
    const lane = slot.querySelector(".line-lane").getBoundingClientRect();
    const laneY = grid.y(lane.top + lane.height / 2, LANE);
    const cardBottom = grid.y(card.getBoundingClientRect().bottom, 0);
    const startX = grid.x(middleX(makers[0].tile), LANE);
    const endX = grid.x(lane.right - BOX_GAP, LANE);
    const endColor = isOutput ? (output.dataset.color ?? "") : splitters[splitters.length - 1].color;

    const group = element("g", { class: "ml-line" });
    svg.appendChild(group);
    const trunk = withColor("ml-path ml-trunk", endColor);

    // The first maker goes straight into the start of the lane, then the lane runs to its end.
    group.appendChild(element("path", { class: trunk, d: `M ${startX} ${cardBottom} V ${laneY} H ${endX}` }));

    // Every other maker: a grey line down into its merger box on the lane.
    makers.slice(1).forEach(maker => {
        const x = grid.x(middleX(maker.tile), LINE);
        const merger = element("g", { class: "ml-merger" });
        group.appendChild(merger);
        merger.appendChild(element("path", { class: "ml-path ml-merge", d: `M ${x} ${cardBottom} V ${laneY}` }));
        if (maker.merger !== null) {
            boxes.push({ classes: "ml-merger", x, y: laneY, name: maker.merger });
        }
    });

    // The output line: the lane turns down into the output box.
    if (isOutput) {
        drop(group, endX, laneY, grid.x(middleX(output), LINE), grid.y(output.getBoundingClientRect().top, 0), endColor);
        return;
    }

    // Every user: a splitter box with its line down. The End of belt has no box: the lane itself turns down.
    const boxXs = splitterBoxes(svg, makers, splitters, lane.right - BOX_GAP).map(x => grid.x(x, LINE));
    splitters.forEach((splitter, index) => {
        const last = index === splitters.length - 1;
        const color = last ? endColor : splitter.color;
        const feed = element("g", { class: withColor("ml-feed", color) });
        group.appendChild(feed);
        const target = userTarget(box, splitter.user, itemId);
        if (target !== null) {
            const fromX = last ? endX : boxXs[index];
            const fromY = last ? laneY : laneY + BOX_H / 2;
            drop(feed, fromX, fromY, grid.x(target.x, LINE), grid.y(target.top, 0), color);
        }
        if (!last) {
            boxes.push({ classes: withColor("ml-feed", color), x: boxXs[index], y: laneY, name: splitter.name });
        }
    });
}

// The middle of every splitter box (all users but the last) on the page, spread evenly between the makers and the end.
function splitterBoxes(svg, makers, splitters, end) {
    const widths = splitters.slice(0, -1).map(splitter => boxWidth(svg, splitter.name));
    if (widths.length === 0) {
        return [];
    }
    const start = afterMakers(svg, makers);
    const free = Math.max(0, end - start - widths.reduce((sum, width) => sum + width, 0));
    const space = free / (widths.length + 1);
    const xs = [];
    let x = start + space;
    widths.forEach(width => {
        xs.push(x + width / 2);
        x += width + space;
    });
    return xs;
}

// Where a line into the machine card of one user ends, on the page: the top edge of its card, right above that machine.
// A machine with two inputs gets two lines: they are spread over the machine, in the order of its input lines.
function userTarget(box, userKey, itemId) {
    const maker = box.querySelector(`.line-maker[data-machine="${userKey}"]`);
    if (maker === null) {
        return null;
    }
    const tile = maker.querySelector(".machine-tile").getBoundingClientRect();
    const inputs = [...maker.querySelectorAll(".tile-in-line")];
    const place = Math.max(0, inputs.findIndex(input => input.dataset.item === itemId));
    return {
        x: tile.left + tile.width * (place + 1) / (Math.max(1, inputs.length) + 1),
        top: maker.closest(".line-card").getBoundingClientRect().top
    };
}

// A line from (x1, y1) down to the top of a card at (x2, top), ending in an arrow head (layer coordinates).
// The curve ends in a straight piece (STRAIGHT) at x2, and the arrow head is built around the same x2 (#43).
function drop(group, x1, y1, x2, top, color) {
    const tipY = top - 1;
    const baseY = tipY - ARROW_H;
    const bend = baseY - STRAIGHT;
    const middle = (y1 + bend) / 2;
    const d = x1 === x2 || bend <= y1
        ? `M ${x1} ${y1} V ${baseY}`
        : `M ${x1} ${y1} C ${x1} ${middle} ${x2} ${middle} ${x2} ${bend} V ${baseY}`;
    group.appendChild(element("path", { class: withColor("ml-path ml-drop", color), d }));
    group.appendChild(element("path", {
        class: withColor("ml-arrow", color),
        d: `M ${x2 - ARROW_HALF} ${baseY} L ${x2 + ARROW_HALF} ${baseY} L ${x2} ${tipY} Z`
    }));
}

// A "Splitter n" or "Merger n" box with its text in the middle, centered on (x, y) (layer coordinates).
function label(group, x, y, name) {
    const box = element("g", { class: "ml-box" });
    group.appendChild(box);
    const text = element("text", { x, y, "text-anchor": "middle", "dominant-baseline": "central" });
    text.textContent = name;
    box.appendChild(text);
    // The text must be on the page before it can be measured; then the box goes behind it.
    const width = text.getBBox().width + 2 * BOX_PAD_X;
    box.insertBefore(element("rect", { x: x - width / 2, y: y - BOX_H / 2, width, height: BOX_H, rx: 6 }), text);
}

// The width of a box with this text (measured with a hidden text in the layer, in the same font as the boxes).
function boxWidth(svg, name) {
    const box = element("g", { class: "ml-box" });
    const text = element("text", { x: 0, y: 0 });
    text.textContent = name;
    box.appendChild(text);
    svg.appendChild(box);
    const width = text.getBBox().width + 2 * BOX_PAD_X;
    box.remove();
    return width;
}

// The middle of an element, left to right, on the page.
function middleX(element) {
    const place = element.getBoundingClientRect();
    return place.left + place.width / 2;
}

// Step 7c (#43): the widths of the lines, as a whole number of screen pixels (at least 1). A line of 2 CSS pixels is
// 2.5 screen pixels at Scale 125%: the browser would draw its edges half-coloured. 3 screen pixels (2.4 CSS pixels)
// has sharp edges, like the old lines (boxes) that the browser rounded itself. app.css reads --ml-line and --ml-lane.
function lineWidths(svg) {
    const ratio = window.devicePixelRatio || 1;
    svg.style.setProperty("--ml-line", `${Math.max(1, Math.round(LINE * ratio)) / ratio}px`);
    svg.style.setProperty("--ml-lane", `${Math.max(1, Math.round(LANE * ratio)) / ratio}px`);
}

// Step 7c (#43): the browser always draws the <svg> layer from a whole screen pixel. When the box starts on a part of
// a pixel, the whole drawing would slide by that part, and every line would get soft edges (the pixel tests found it
// from 1/8 of a pixel on). So the layer is moved left and up by that part itself: then it starts on a whole screen
// pixel, and what the script puts on the grid is also on the grid on the screen. Gives back the place of the layer.
function layerOnWholePixels(svg, box) {
    const ratio = window.devicePixelRatio || 1;
    const place = box.getBoundingClientRect();
    svg.style.left = `${(Math.floor(place.left * ratio) - place.left * ratio) / ratio}px`;
    svg.style.top = `${(Math.floor(place.top * ratio) - place.top * ratio) / ratio}px`;
    return svg.getBoundingClientRect();
}

// #43: the screen pixel grid. A line of w CSS pixels covers w * devicePixelRatio screen pixels. When that is an odd
// number, its middle must be in the middle of a screen pixel; when it is even, on the edge between two. Then the browser
// has nothing to round, and every part of one line (they all use the same x) lands on the same screen pixels.
// x and y take a place on the page and give it back on the grid, in the layer's own coordinates: the layer starts at
// origin, so a place in the layer is drawn at origin + place = exactly the place on the grid.
// width 0 = only on the grid (for the end of a line, where nothing is drawn around the middle).
function pixelGrid(origin) {
    const ratio = window.devicePixelRatio || 1;
    const onGrid = (value, width) => {
        const screen = value * ratio;
        const odd = Math.max(1, Math.round(width * ratio)) % 2 === 1;
        return (odd ? Math.floor(screen) + 0.5 : Math.round(screen)) / ratio;
    };
    return {
        x: (value, width) => onGrid(value, width) - origin.left,
        y: (value, width) => onGrid(value, width) - origin.top
    };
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
