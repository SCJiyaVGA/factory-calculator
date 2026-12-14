namespace FactoryCalculator.Core.Models;

// Week 9 (#44, shape added by Claude for the page): the user picked a colour for one splitter (or End of belt) in the
// palette of its main line card. MainLineCard sends it up to the page, like SplitterColorPick does for the old card.
//   Item           the item on the line, for example Iron Ingot
//   Makes          the item the user machine makes, for example Iron Plate (LineUser.Makes)
//   MachineNumber  the number of that machine, for example 3 for Constructor 3 (LineUser.MachineNumber)
//   Color          the new colour, a palette number from 1 to Palette.Count
// (Item, Makes, MachineNumber) is the key of a splitter colour (Spec.md, Colours: the colour belongs to the machine it
// feeds, not to the splitter's name), so the colour stays when that machine moves to another line.
// Example: new LineColorPick(ironIngot, ironPlate, 3, 5) = the splitter that feeds Constructor 3 of Iron Plate is now colour 5.
// Tests: MainLineCardTests (Color_...)
public record LineColorPick(Item Item, Item Makes, int MachineNumber, int Color);
