# Performance fixes: measured comparison

![Before and after performance](before-after.png)

All five findings from the performance review were addressed. The implementation was driven by failing regression tests, followed by fixes and passing checks. No packages were added.

| Measure | Before (median) | After (median) | Unit | Improvement |
| --- | ---: | ---: | --- | ---: |
| First drawing ready | 5,252.800 | 817.100 | ms | 6.4x |
| Full SVG redraw | 4,231.100 | 216.600 | ms | 19.5x |
| Horizontal scroll | 4,647.400 | 28.900 | ms | 160.8x |
| Theme change | 7,435.900 | 484.300 | ms | 15.4x |
| Forced layout passes | 29,975.000 | 3.000 | count | 9,991.7x |
| Merger label generation | 545.490 | 0.477 | ms | 1,143.6x |

The raw samples are in [before-browser.json](before-browser.json), [after-browser.json](after-browser.json), [before-labels.json](before-labels.json) and [after-labels.json](after-labels.json). [summary.json](summary.json) contains the chart values. The vector chart is [before-after.svg](before-after.svg).

## What changed

1. SVG text and card measurements are batched. All paths and labels are built off the page and committed together. Text widths and machine target positions are reused.
2. Scrolling retains SVG nodes and adjusts pixel alignment. Color changes update classes on retained nodes. Pending animation frames and font listeners are cleaned up on disposal.
3. A request-local budget covers every item and line: at most 10,000 machines and 2,000 main lines. Oversized requests show an error and can be corrected. Non-finite rates are rejected before construction.
4. Home caches production plans by item, parsed amount, belt/pipe levels and node-pick revision. Theme changes reuse the diagram. Color changes do not request new geometry; Show details still updates geometry. Updated event callbacks continue to reach existing cards.
5. Render loops pass known positions to label formatters instead of repeatedly searching machine and user lists.

## Method

- Before: original source at commit `df35360035ffe3e8acc11aa7719d9d2ac57e3a26`, archived before the fixes. After: the current working tree with these changes.
- Both browser versions used Debug builds, .NET 11.0.100, the same installed headless Edge 159.0.4402.55, a 1400x1000 viewport and device scale 1.
- Each browser run used a fresh page/context, Plutonium Fuel Rod at 10/min, Mk.6 belts, Mk.2 pipes and default node picks. Every sample contained exactly 3,034 machine cards.
- Three runs per version were executed separately, with no other benchmark or test running concurrently. The chart shows medians. These are local observations, not guarantees for other devices.
- First drawing ready measures from the first machine card appearing to two completed animation frames after arrows appear. It excludes earlier recipe loading and plan calculation.
- Full SVG redraw times an explicit call to the drawing module. Layout counts come from the browser's CDP Performance metrics around that call.
- Scroll timing includes the event and two animation frames. Every before sample replaced SVG nodes; every after sample retained them.
- Theme timing starts at the click and ends two animation frames after the theme class changes. Browser style/paint work is included.
- The label probe uses native C# Release, tiered compilation disabled, one warm-up and three measured runs. Both versions produce the same label-length checksum. Before uses the former rendering loop's list lookup; after uses the indexed rendering loop. It is a separate 8,000-label workload, not the browser plan.
- The potentially exhausting original `int.MaxValue` plan was never run. The fixed version is covered by bounded-construction and UI recovery tests.

## Validation

- 676 unit and component tests pass, including plan limits, cache invalidation, label naming, callback updates and oversized-input recovery.
- 14 browser and pixel tests pass: 9 drawing/lifecycle/error regressions, 4 existing alignment tests at all tested display positions and window widths, and the existing two-second drawing test. The explicit measurement is separate from the pass/fail suite.
- Browser regressions cover batched layout counts, retained paths during scrolling at four display scales, color updates, font changes, disposal and oversized-input recovery.
- Application builds retain existing nullable/JS-interop analyzer warnings. No commits or pushes were made.

## Repeating the browser measurement

Build `FactoryCalculator.PixelTests` in V9. Its explicit benchmark does not run in the normal suite. Set `FACTORY_BENCHMARK_OUTPUT` to a result JSON path and run:

```powershell
$env:FACTORY_BENCHMARK_OUTPUT = 'D:\temp\after-browser.json'
.\FactoryCalculator.PixelTests\bin\Debug\net11.0\FactoryCalculator.PixelTests.exe -class '*PerformanceBenchmarks' -explicit only
```

To measure a separately built baseline with the same runner, set `FACTORY_BENCHMARK_WEB_DIR` to that version's `FactoryCalculator.Web` folder. Both versions must be built in the runner's configuration. Run each version separately for comparable results.
