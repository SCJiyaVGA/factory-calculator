namespace FactoryCalculator.Core.Models;

// Week 8 (#39, shape added by Claude for the page): the user picked a colour for one splitter in the palette of its
// main belt card. MainBeltCard sends it up to Home, like MinerPick does for a Miner.
//   Flow and StepNumber  which input the splitter feeds: the same two numbers as in its BeltFeed, and the key of
//                        splitterColors on the page (Spec.md, Colours: a colour belongs to the input it feeds)
//   Color                the new colour, a palette number from 1 to Palette.Count
// Example: new SplitterColorPick(1, 3, 5) = the splitter that feeds step 3 of flow 2 is now colour 5.
// Tests: MainBeltCardTests (Color_...)
public record SplitterColorPick(int Flow, int StepNumber, int Color);
