// Draw the manifold in batches: text measurements, slot widths, final geometry, then one SVG commit.
// Scrolling only aligns the retained layer. Colors use retained nodes and never rebuild geometry.
const SVG = "http://www.w3.org/2000/svg";
const LINE = 2;
const LANE = 3;
const BOX_PAD_X = 8;
const BOX_H = 22;
const BOX_GAP = 14;
const ARROW_HALF = 5;
const ARROW_H = 8;
const STRAIGHT = 6;
// One row of a lane (app.css, .line-lane 36px). A belt with splitter boxes has two rows (.line-lane--two, 72px):
// the merger line in the middle of the top row, the splitter line in the middle of the bottom row.
const ROW = 36;
let current = null;

export function draw(box, geometryChanged = true) {
    if (current !== null && current.box !== box) stop();
    if (current === null) {
        const state = {
            box, svg: box.querySelector(":scope > .manifold-lines"),
            scroller: box.closest(".flow-scroll"), widths: new Map(), font: "",
            paintedSize: "", colors: [], frame: null
        };
        const schedule = repaint => {
            state.repaint = state.repaint || repaint;
            if (state.frame !== null) return;
            state.frame = requestAnimationFrame(() => {
                state.frame = null;
                if (current !== state) return;
                const repaint = state.repaint;
                state.repaint = false;
                if (repaint) paint(state);
                else alignLayer(state);
            });
        };
        state.onScroll = () => schedule(false);
        state.onResize = () => schedule(true);
        state.onFonts = () => { state.widths.clear(); schedule(true); };
        state.observer = new ResizeObserver(() => {
            if (current === state && sizeOf(box) !== state.paintedSize) schedule(true);
        });
        current = state;
        state.observer.observe(box);
        state.scroller?.addEventListener("scroll", state.onScroll, { passive: true });
        window.addEventListener("resize", state.onResize);
        document.fonts?.addEventListener("loadingdone", state.onFonts);
        geometryChanged = true;
    }
    if (geometryChanged) {
        if (current.frame !== null) cancelAnimationFrame(current.frame);
        current.frame = null;
        current.repaint = false;
        paint(current);
    } else {
        current.colors.forEach(update => update());
    }
}

export function stop() {
    if (current === null) return;
    const state = current;
    current = null;
    if (state.frame !== null) cancelAnimationFrame(state.frame);
    state.observer.disconnect();
    state.scroller?.removeEventListener("scroll", state.onScroll);
    window.removeEventListener("resize", state.onResize);
    document.fonts?.removeEventListener("loadingdone", state.onFonts);
}

function alignLayer(state, place = state.box.getBoundingClientRect()) {
    const ratio = window.devicePixelRatio || 1;
    const left = Math.floor(place.left * ratio) / ratio;
    const top = Math.floor(place.top * ratio) / ratio;
    state.svg.style.left = `${left - place.left}px`;
    state.svg.style.top = `${top - place.top}px`;
    return { left, top };
}

function sizeOf(box) {
    const place = box.getBoundingClientRect();
    return `${place.width}x${place.height}`;
}

function lineParts(slot) {
    const card = slot.querySelector(".line-card");
    const names = new Map([...card.querySelectorAll(".merger")].map(merger =>
        [merger.dataset.maker, merger.querySelector(".merger-name").textContent.trim()]));
    const makers = [...card.querySelectorAll(".line-maker")].map(maker => ({
        element: maker, tile: maker.querySelector(".machine-tile"),
        merger: names.get(maker.dataset.machine) ?? null
    }));
    const splitters = [...card.querySelectorAll(".line-splitter")].map(line => ({
        element: line, user: line.dataset.user,
        name: line.querySelector(".line-splitter-name")?.textContent.trim() ?? ""
    }));
    return { slot, card, makers, splitters, itemId: slot.dataset.line.split("/")[0] };
}

// Append all text probes together and read all their widths before removing any.
// The cache is per drawing and is invalidated when the font changes or finishes loading.
function measureWidths(state, parts) {
    const names = new Set();
    parts.forEach(part => {
        part.makers.forEach(maker => { if (maker.merger !== null) names.add(maker.merger); });
        part.splitters.slice(0, -1).forEach(splitter => names.add(splitter.name));
    });
    if (names.size === 0) return;
    const probe = element("g", { class: "ml-box", visibility: "hidden", "aria-hidden": "true" });
    const sample = element("text", {});
    probe.appendChild(sample);
    state.svg.appendChild(probe);
    const style = getComputedStyle(sample);
    const font = [style.fontFamily, style.fontSize, style.fontWeight, style.fontStyle,
        style.fontStretch, style.letterSpacing, style.wordSpacing].join("/");
    if (state.font !== font) {
        state.font = font;
        state.widths.clear();
    }
    const pending = [];
    names.forEach(name => {
        if (state.widths.has(name)) return;
        const text = element("text", {});
        text.textContent = name;
        probe.appendChild(text);
        pending.push({ name, text });
    });
    pending.forEach(({ name, text }) => state.widths.set(name, text.getBBox().width + 2 * BOX_PAD_X));
    probe.remove();
}

function paint(state) {
    const { box, svg } = state;
    if (svg === null) return;
    const parts = [...box.querySelectorAll(".line-slot")].map(lineParts);
    measureWidths(state, parts);
    const widthOf = name => state.widths.get(name);

    parts.forEach(part => part.slot.style.minWidth = "");
    // Read every natural slot width and maker position before changing any widths.
    // A belt with splitter boxes needs room for the wider of its two lines: the mergers on the top line, or the
    // splitter boxes on the bottom line (with a gap between them and at both ends).
    const widths = parts.map(part => {
        if (part.makers.length === 0 || part.splitters.length <= 1) return 0;
        const slot = part.slot.getBoundingClientRect();
        let end = -Infinity;
        part.makers.forEach(maker => {
            const tile = maker.tile.getBoundingClientRect();
            end = Math.max(end, tile.left + tile.width / 2 + (maker.merger === null ? 0 : widthOf(maker.merger) / 2));
        });
        const boxes = part.splitters.slice(0, -1);
        const mergerLine = end - slot.left + 2 * BOX_GAP;
        const splitterLine = boxes.reduce((sum, splitter) => sum + widthOf(splitter.name), 0) + (boxes.length + 3) * BOX_GAP;
        const needed = Math.max(mergerLine, splitterLine);
        return needed > slot.width ? Math.ceil(needed) : 0;
    });
    parts.forEach((part, index) => {
        if (widths[index] > 0) part.slot.style.minWidth = `${widths[index]}px`;
    });

    const place = box.getBoundingClientRect();
    const grid = pixelGrid(alignLayer(state, place));
    svg.style.setProperty("--ml-line", `${screenWidth(LINE)}px`);
    svg.style.setProperty("--ml-lane", `${screenWidth(LANE)}px`);
    const output = box.querySelector(".output-box");
    const outputRect = output?.getBoundingClientRect();
    const targets = new Map();
    // Final geometry is read once, with no DOM writes between these reads.
    parts.forEach(part => {
        part.rect = part.card.getBoundingClientRect();
        part.lane = part.slot.querySelector(".line-lane").getBoundingClientRect();
        part.makers.forEach(maker => {
            maker.rect = maker.tile.getBoundingClientRect();
            const inputs = [...maker.element.querySelectorAll(".tile-in-line")];
            const ports = new Map(inputs.map((input, index) => [input.dataset.item,
                maker.rect.left + maker.rect.width * (index + 1) / (inputs.length + 1)]));
            targets.set(maker.element.dataset.machine, { ports, rect: maker.rect, top: part.rect.top });
        });
    });

    const fragment = document.createDocumentFragment();
    const boxes = [];
    state.colors = [];
    const colorOf = source => source?.dataset.color ?? "";
    const colored = (node, classes, source) => {
        const update = () => node.setAttribute("class", withColor(classes, colorOf(source)));
        state.colors.push(update);
        update();
        return node;
    };
    parts.forEach(part => {
        const { makers, splitters, lane, rect, itemId } = part;
        if (makers.length === 0) return;
        const isOutput = splitters.length === 0;
        if (isOutput && (output === null || output.dataset.output !== itemId)) return;
        // Jiya's "U on the left" (2026-12-17): with splitter boxes the belt runs left (from its last maker, on its own
        // return line), goes down at the left end, and runs to the right along the splitter line. Without them it stays
        // one line. (Not "U on the right": there Splitter 1 was on the right and its line crossed the others.)
        const twoLines = splitters.length > 1;
        const laneY = grid.y(lane.top + ROW / 2, LANE);
        const splitterY = grid.y(lane.top + ROW + ROW / 2, LANE);
        // Jiya's "own return line" (2026-12-18, found by Sol): the belt runs back to the left on its own height, between
        // the merger boxes and the splitter boxes (the border of the two rows), never over the merger line again.
        const returnY = grid.y(lane.top + ROW, LANE);
        const cardBottom = grid.y(rect.bottom, 0);
        const middle = maker => maker.rect.left + maker.rect.width / 2;
        const startX = grid.x(middle(makers[0]), LANE);
        const endX = grid.x(lane.right - BOX_GAP, LANE);
        const leftX = grid.x(lane.left + BOX_GAP, LANE);
        const endSource = isOutput ? output : splitters[splitters.length - 1].element;
        const group = element("g", { class: "ml-line" });
        fragment.appendChild(group);
        // Two lines: down from the first maker, right to the last maker (the mergers sit on it), down to the return
        // line, left to the corner, down to the splitter line and right to its end. One line: down from the first
        // maker and right.
        const lastX = grid.x(middle(makers[makers.length - 1]), LANE);
        const trunk = twoLines
            ? `M ${startX} ${cardBottom} V ${laneY} H ${lastX} V ${returnY} H ${leftX} V ${splitterY} H ${endX}`
            : `M ${startX} ${cardBottom} V ${laneY} H ${endX}`;
        group.appendChild(colored(element("path", { d: trunk }), "ml-path ml-trunk", endSource));
        makers.slice(1).forEach(maker => {
            const x = grid.x(middle(maker), LINE);
            const merger = element("g", { class: "ml-merger" });
            group.appendChild(merger);
            merger.appendChild(element("path", { class: "ml-path ml-merge", d: `M ${x} ${cardBottom} V ${laneY}` }));
            if (maker.merger !== null) boxes.push({ classes: "ml-merger", x, y: laneY, name: maker.merger });
        });
        if (isOutput) {
            const feed = colored(element("g", {}), "ml-feed", output);
            group.appendChild(feed);
            drop(feed, endX, laneY, grid.x(outputRect.left + outputRect.width / 2, LINE), grid.y(outputRect.top, 0));
            return;
        }
        // The splitter boxes spread over the splitter line with the same space between them and at both ends.
        // Splitter 1 is on the left (where the belt comes down), the next ones go to the right, and the End of belt
        // goes down at the right end, like the one line of a belt with one user only.
        const labelWidths = splitters.slice(0, -1).map(splitter => widthOf(splitter.name));
        const right = lane.right - BOX_GAP;
        const left = lane.left + BOX_GAP;
        const free = Math.max(0, right - left - labelWidths.reduce((sum, width) => sum + width, 0));
        const space = free / (labelWidths.length + 1);
        let x = left + space;
        splitters.forEach((splitter, index) => {
            const last = index === splitters.length - 1;
            const fromX = last ? endX : grid.x(x + labelWidths[index] / 2, LINE);
            const fromY = !last ? splitterY + BOX_H / 2 : twoLines ? splitterY : laneY;
            const feed = colored(element("g", {}), "ml-feed", splitter.element);
            group.appendChild(feed);
            const target = targets.get(splitter.user);
            if (target !== undefined) {
                const targetX = target.ports.get(itemId) ?? (target.rect.left + target.rect.width / 2);
                drop(feed, fromX, fromY, grid.x(targetX, LINE), grid.y(target.top, 0));
            }
            if (!last) {
                boxes.push({ classes: "ml-feed", source: splitter.element, x: fromX, y: splitterY, name: splitter.name });
                x += labelWidths[index] + space;
            }
        });
    });
    boxes.forEach(place => {
        const group = element("g", { class: place.classes });
        if (place.source) colored(group, place.classes, place.source);
        fragment.appendChild(group);
        label(group, place.x, place.y, place.name, widthOf(place.name));
    });
    svg.replaceChildren(fragment);
    state.paintedSize = `${place.width}x${place.height}`;
}

function drop(group, x1, y1, x2, top) {
    const tipY = top - 1;
    const baseY = tipY - ARROW_H;
    const bend = baseY - STRAIGHT;
    const middle = (y1 + bend) / 2;
    const d = x1 === x2 || bend <= y1 ? `M ${x1} ${y1} V ${baseY}`
        : `M ${x1} ${y1} C ${x1} ${middle} ${x2} ${middle} ${x2} ${bend} V ${baseY}`;
    group.appendChild(element("path", { class: "ml-path ml-drop", d }));
    group.appendChild(element("path", { class: "ml-arrow", d: `M ${x2 - ARROW_HALF} ${baseY} L ${x2 + ARROW_HALF} ${baseY} L ${x2} ${tipY} Z` }));
}

function label(group, x, y, name, width) {
    const box = element("g", { class: "ml-box" });
    group.appendChild(box);
    box.appendChild(element("rect", { x: x - width / 2, y: y - BOX_H / 2, width, height: BOX_H, rx: 6 }));
    const text = element("text", { x, y, "text-anchor": "middle", "dominant-baseline": "central" });
    text.textContent = name;
    box.appendChild(text);
}

function screenWidth(width) {
    const ratio = window.devicePixelRatio || 1;
    return Math.max(1, Math.round(width * ratio)) / ratio;
}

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

function withColor(classes, color) {
    return color === "" ? classes : `${classes} palette-${color}`;
}

function element(name, attributes) {
    const node = document.createElementNS(SVG, name);
    for (const [key, value] of Object.entries(attributes)) node.setAttribute(key, value);
    return node;
}
