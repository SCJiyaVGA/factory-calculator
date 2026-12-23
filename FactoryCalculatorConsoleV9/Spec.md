**Factory Calculator Spec**

**1.What the app does:**  
 This app will tell you how to setup your factory by showing User the list of item it can calculate then the user will need to specify what output they wanted then the app will show how many machines and ores you need to achieve that desired output. Every recipes per minute based on Satisfactory Wiki.  
**2\. Input Rules**  
- Expanded plans are limited to 10,000 machines and 2,000 main lines across all items. A larger request shows an error asking the user to lower the amount. The next valid request must still work.
 \-Item Number must be a whole number.  
 \-If the input is raw resources then show Miners.  
 \-If the input isn’t a whole number OR a 0, negative, or letter show error message then ask the user again.  
 \-Recipe comes from a JSON file in the web that the page download for the page.
\-JSON file is the numbers from Satisfactory Wiki.  
 \-The table number is deprecated from this point on.
\-Fluid are treated as an item and shown with m³.
\-Raw fluid came from it's own extractor machine and the extractor "needs nothing".
\-Miner, Oil Extractor and Resource Well Extractor have quality that decide their output
\-Qualites for Miner are Impure(30/min), Normal(60/min), Pure(120/min)
\-Qualites for Oil Extractor are Impure(60 m³/min), Normal(120 m³/min), Pure(240 m³/min)
\-Qualites for Resource Well Extractor (Nitrogen Gas) are Impure(30 m³/min), Normal(60 m³/min), Pure(120 m³/min)
\-Water Extractor has no quality, it always makes 120 m³/min
\-Miners have levels: Mk.1, Mk.2 and Mk.3. The user picks one Miner level for all Miners of one calculation. The rates above for the Miner are the Mk.1 rates.
\-Miner Mk.2 are Impure(60/min), Normal(120/min), Pure(240/min)
\-Miner Mk.3 are Impure(120/min), Normal(240/min), Pure(480/min)
\-The Miner level is only for Miners. The Oil Extractor, the Resource Well Extractor and the Water Extractor have no level.
\-enum Item goes away and every item is an object because there are way too many items in the game.
\-An item knows and has its own type (Solid or Fluid), has it's own name, knows its group in the recipes.json.
\-Every item has its own id (a GUID) in recipes.json. The id never changes, even when the name changes.
\-Every recipe has its own id (a GUID) in recipes.json too.
\-A recipe points to its input and output items by their id, not by their name.
\-No two items and no two recipes have the same id.
\-A duplicate recipe id stops loading with an error that says the duplicate id. Different recipe ids may produce the same item.
\-The items in recipes.json are in dropdown order.
\-New items only added in the recipes.json so the web doesn't have to download two separate files.
\-More information per item will be a new property of the item.
\-Every item id in a recipe must be in the item list, or loading stops with an error that says the id.
\-Belts and pipes have levels. The user picks one belt level for all belts and one pipe level for all pipes of one calculation.
\-The belt level and the pipe level are picked apart, for example Mk.3 belts with Mk.1 pipes.
\-Belt levels are Mk.1(60/min), Mk.2(120/min), Mk.3(270/min), Mk.4(480/min), Mk.5(780/min), Mk.6(1200/min)
\-Pipe levels are Mk.1(300 m³/min), Mk.2(600 m³/min)
\-A solid item goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
\-A machine has only one input port per input item and one output port per output item, so one port is one line.
\-One line can not carry more than its line speed. More belts on one machine are not possible.
\-A merger puts several lines into one line. Its output is still one line, so all lines going into a merger together can not be more than the line speed.
\-A splitter makes several lines from one line. Its input is one line, so all lines coming out of a splitter together can not be more than the line speed.
\-A machine has one output port for its item and one port for each by-product. So a machine puts all of its item on one line, never on two.
\-The page always uses the manifold for every item (#44). There are no flows any more (see Manifold for every item).
**3\. Calculation Rules**  
 \-If the machines is going to be decimal round it up.  
 \-If the machines needed two input then use the Needed formula for each input.  
 \-Only the machines count is rounded.  
 \-Items needed will be shown as is in 2 decimal.  
 \-If the same item is needed in two places in the chain, it is made once for both places, on the same main belts (#44, see Manifold for every item).
\-Raw Materials that are the same are added into one total
\-Recipes can have two inputs and the calculator follows every input down to the ores on each branch
\-Recipes can have a list of outputs the one the user ask and the byproducts of that calculations.
\-By-products aren't used only shown.
\-By-product amount follows the wanted amount, like Needed (not the rounded machines).
\-`MakerOf` looks for a recipe that has the item in any of it's outputs.
\-If more than one recipe has the item in it's outputs, `MakerOf` uses the first one in the JSON.
\-If the recipe is null then throw an InvalidOperationException with a message "The JSON needs to contain recipes!"
An Oil Extractor makes 60 m³ Crude Oil per minute (impure node, the same quality as the Miner's 30)
A Resource Well Extractor makes 30 m³ Nitrogen Gas per minute (impure node, the same quality as the Miner's 30)
\-Impure Quality are 1x the JSON rate
\-Normal Quality are 2 x the JSON rate
\-Pure Quality are 4 x the JSON rate
\-Miner level multiplier: Mk.1 is 1 x, Mk.2 is 2 x, Mk.3 is 4 x. Every other machine has 1 x.
\-The quality multiplier and the Miner level multiplier go together: Mk.2 on Pure is 2 \* 4 \= 8 x the JSON rate.
\-When there is no Miner level, the Calculator uses Mk.1.
\-Only the Miners, the Oil Extractor and the Resource Well Extractor changes other machines keep their number.
\-Each Miner, each Oil Extractor and each Resource Well Extractor has its own quality (one per machine on its main belt or main pipe)
\-When a step gets no quality, the Calculator uses Impure. The page always gives one (it starts on Normal).
\-The formula used will be:  
Machines \= roundUP(wanted / Machine Output)  
Needed \= wanted \* (Machine input /Machine Output)
By-product = wanted \* (By-product Output / Machine Output)
\-Belt rules (only when there is a belt level and a pipe level, the page always has both):
\-Machine cap: one machine can not use more than one line on each port (every input, output and by-product).
Port amount \= the recipe amount of that port \* the quality multiplier \* the Miner level multiplier
Speed factor \= the smallest of 1 and (Line speed / Port amount) for every port of one machine
Machine Output \= recipe output \* quality multiplier \* Miner level multiplier \* Speed factor
\-Machines then uses this Machine Output. Needed and By-product do not change.
\-A main belt is never over its line speed: when the next user does not fit, a new main belt starts (see Manifold for every item). Only the output can be over its line speed: then the page shows a warning.
\-Manifold for every item (#44). In Jiya's words (#38): a manifold is a line of output going into a bunch of splitters, one for each input. Since #44 every item on the way has it, not only the ores.
\-Words in these rules:
\-An item on the way is every item from the ores to the item you asked for, for example 100 Screw: Iron Ore, Iron Ingot, Iron Rod and Screw.
\-A maker of an item is one machine that makes it. A user of an item is one machine that needs it as an input.
\-Ore is everything a Miner makes, also Limestone and Coal. A raw fluid is what an Oil Extractor, a Resource Well Extractor or a Water Extractor makes.
\-Main belts:
\-Every item on the way has its own main belts. Two items never share a main belt.
\-A fluid has main pipes instead of main belts, with the pipe speed as its line speed. Every rule about main belts is also for main pipes.
\-The same item is made once for everything that needs it. Example Rotor: the Iron Rod for the Rotor Assemblers and the Iron Rod for the Screw Constructors are on the same Iron Rod main belts.
\-A maker puts all of its item on one main belt (one output port). A user takes each input from one main belt (one input port per input item).
\-One machine never needs more than one line (Machine cap), so one machine always fits on an empty main belt.
\-Splitters and mergers:
\-Every user has its own splitter on the main belt. The splitter takes the input of that user off the belt, and the rest goes on to the next splitter.
\-The last user of a main belt takes the End of belt (End of pipe for a main pipe), so it needs no splitter.
\-The first maker of a main belt starts the belt, so it needs no merger. Every other maker has its own merger.
\-A machine with two inputs (for example the Rotor Assembler: Iron Rod and Screw) is a user of two items, so it has a splitter (or End of belt) on a main belt of each item.
\-The order of the items:
\-The items are planned from the item you asked for down to the ores.
\-An item is planned only when every item that uses it is planned, so all its users are known. Example Rotor: Rotor, then Screw, then Iron Rod (Iron Rod is used by Rotor and by Screw).
\-Two items that can come at the same place keep the order of the recipe inputs. Example Reinforced Iron Plate: Reinforced Iron Plate, Iron Plate, Screw, Iron Rod, Iron Ingot, Iron Ore (Iron Ingot comes after Iron Rod, because Iron Rod uses it).
\-The users of one item, in order: for every item that uses it (in the order above), machine 1, 2, 3, ... of that item.
\-The input of one user is what that one machine needs: the input on its machine card (Use \* the recipe input per machine).
\-Which user goes on which main belt (the users decide, like #38):
Main belt load \= the sum of the inputs of all its users
\-The users go on main belt 1 in order. When the next user does not fit (Main belt load \+ its input is more than the line speed), a new main belt for that item starts (main belt 2, 3, ...).
\-Every user takes all of that input from one main belt.
\-The makers of one main belt:
\-Every main belt has its own makers, only as many as its load needs (not more, so no maker makes items that nobody uses).
\-Go through the makers in order and add up their Machine Output until it is at least the Main belt load.
\-A remaining gap of at most 0.000000000001 times the Main belt load is treated as floating-point rounding and does not add another maker. The same rule applies to the output line. Keep the rates at full precision; do not round them to two decimals for this check.
\-Every maker is used 100 % except the last one of the belt:
Use of the last maker \= (Main belt load \- Machine Output of all other makers of the belt) / its Machine Output
\-Because every main belt has its own makers, an item on 2 or more main belts can have 1 machine more than roundUP(whole amount / Machine Output). A maker can not split its output over two belts.
\-The machine numbers count all makers of one item, over all its main belts: for example Constructor 1 and 2 on Iron Ingot main belt 1, Constructor 3 on Iron Ingot main belt 2.
\-The inputs of the makers of an item are the users of the next items.
\-Miners and Extractors (the makers of an ore or a raw fluid):
\-They stand at the start, on the main belts of their ore (Miners) or the main pipes of their fluid (Oil Extractors, Resource Well Extractors, Water Extractors).
\-Every Miner, Oil Extractor and Resource Well Extractor has its own node quality. The Machine cap stays:
Miner Output \= recipe output \* quality multiplier \* Miner level multiplier \* Speed factor (for example a Pure Mk.1 Miner on a Mk.1 belt makes 60, not 120)
\-Go through the picked machines in order and add up their output until it is at least the Main belt load.
\-Picked machines that are not needed any more are not used (they go away from the end).
\-When the picked machines are not enough, add new ones until it is enough. A new one gets the quality of the last pick in the "Node quality" dropdown at the top (#45). That is Normal when nobody picked there yet.
\-A Water Extractor has no quality: it always makes 120 m³/min.
\-The output (the item you asked for):
\-It has no users. All its makers put it on one main belt that ends in the output. A maker has only one output port, so there is no second output belt.
\-Its makers are found like the makers of a main belt, with Main belt load \= wanted.
\-When wanted is more than the line speed, the output is over its line speed. The page then shows a warning that the belt (or pipe) is not sufficient for the output.
\-By-products:
\-A maker with a by-product puts it in a container next to it. By-products are not on a main belt and are not used.
By-product of a main belt \= Main belt load \* (By-product Output / Machine Output)
\-The totals:
\-The machines count every maker of every main belt and of the output once.
\-Splitters and mergers are not machines, so they are not in the totals.
\-Raw materials and by-products do not change: the same numbers as one calculation of the whole wanted amount.
Example (from issue #44): 100 Screw on Mk.1, every Miner on Normal: 1 Miner, 1 Smelter, 2 Constructors for Iron Rod and 3 Constructors for Screw. The output is 100 Screw on one Mk.1 belt (60), so the page shows a warning.
**4\. Output**  
\-The page is the only program. The console app was removed in week 8 (#35).
\-Total Machines needed  
 \-Total Item needed
\-Web Page:
\-The theme button switches between dark and light. The page starts dark and reads a saved theme when browser storage is available.
\-If the saved theme cannot be read, keep the current theme. A theme selection applies immediately even if the browser cannot save it; a storage failure must not stop the calculator from working.
\-While recipes are downloading, show "Loading recipes..." and hide the form.
\-If the download fails, times out, or the recipe data cannot be read, show a clear error and a Retry button instead of loading forever. An unknown item reference still shows its item id in the error.
\-Retry downloads recipes.json again, clears the old error and shows loading while it waits. Show the form only after the file is read successfully. Closing the page cancels a pending download.
\-When the user types a valid amount with an item selected, the page waits 200 ms after the latest edit before calculating that amount.
\-Another edit cancels the pending wait and starts a fresh 200 ms wait for the latest valid amount. Amounts replaced during that wait are not calculated.
\-Validation stays immediate. An empty, zero, negative, decimal or non-number amount shows the input error, hides the old output and cancels the pending update.
\-While the typing delay is running, the production drawing, output box and totals are hidden. Waiting alone must not show a plan error.
\-Changing the selected item cancels the old item's pending update and uses the current valid amount for the new item immediately. Selecting no item hides the output.
\-If the belt level or pipe level changes during the wait, the calculation uses the latest levels when the wait finishes.
\-Closing the page cancels any pending typing delay, so it cannot update the page later.
\-Dropdown with item list based on which raw materials they are made of
\-Steel count as it's own base material
\-If the item is made by item from two different raw materials it goes in the MixedInput group
\-A by-product goes into a container next to the makers of its main belt.
\-When the page is wider than the screen, the side scroll bar stays at the bottom of the screen at all times.  
\-Two dropdowns at the top of the page, next to Item and How much: "Belt level" (Mk.1 to Mk.6) and "Pipe level" (Mk.1 and Mk.2). Both start on Mk.1, and both are always shown.
\-Each belt option shows the level and the belt speed, for example "Mk.1 · 60/min".
\-Each pipe option shows the level and the pipe speed, for example "Mk.1 · 300 m³/min".
\-A new item or a new amount keeps the belt level and the pipe level.
\-Miner level: one more dropdown at the top, after Pipe level, with Mk.1, Mk.2 and Mk.3. It is always shown and starts on Mk.1.
\-A pick there changes every Miner on the page, and the number of Miners follows. The node picks stay.
\-A new item, a new amount, a new belt level or a new pipe level keeps the Miner level.
\-Total machines shows the Miner level, for example "3 Miner Mk.2". It changes when the user picks another level. The Miner cards and the merger list only say "Miner 1".
\-Node quality for all nodes (#45): a dropdown "Node quality" at the top, next to Belt level, Pipe level and Miner level, with Impure, Normal and Pure. It is always shown.
\-A pick there changes every node on the page to that quality: every Miner, Oil Extractor and Resource Well Extractor, on every main belt and main pipe and on the output. A Water Extractor has no quality and does not change.
\-The number of Miners (and extractors) follows, like after a pick in one node dropdown.
\-The page remembers the last pick of the top dropdown (the last top pick). It starts on Normal. Every new Miner, Oil Extractor and Resource Well Extractor gets the last top pick, also while the top shows "Mixed".
\-What the top dropdown shows:
\-When all nodes on the page have the same quality, it shows that quality.
\-When the nodes have different qualities (the user changed one node dropdown), it shows "Mixed".
\-When the page has no node (no item, or an item that needs only Water), it shows the last top pick.
\-"Mixed" is a 4th option at the end of the list, only while the nodes are different. It is grey and the user can not pick it. When all nodes are the same again, it goes away.
\-A change in one node dropdown does not change the last top pick.
\-A new amount, a new belt level, a new pipe level or a new Miner level keeps the last top pick and every node pick. A new item sets the last top pick back to Normal and resets every node pick to Normal.
Example: a plan with Miner 1 and Miner 2. The user picks Pure at the top: both Miners are Pure, and the top shows Pure. Then the user sets Miner 2 to Impure: the top shows "Mixed". Then a bigger amount needs a third Miner: Miner 3 is Pure (the last top pick), Miner 2 stays Impure, and the top still shows "Mixed".
\-Manifold for every item (#44): the page has no flows. It has one band per item on the way, one under the other.
\-The ores and the raw fluids are at the top, the item you asked for is at the bottom. A band is always below every item it needs. Example Rotor: Iron Ore, Iron Ingot, Iron Rod, Screw, Rotor.
\-A band shows the name of its item and one main belt card per main belt of that item, side by side, in belt order.
\-The number in the name of a main belt counts only the main belts of that item: Iron Ore main belt 1, Iron Ore main belt 2, Iron Rod main belt 1, Water main pipe 1.
\-A main belt card shows its name, its belt load (Main belt load / Line speed, for example "45 / 60" or "75 / 300 m³"), one machine card per maker, its merger list and its splitter list.
\-The machine cards of the makers are numbered over all main belts of their item, for example Constructor 1 and 2 on belt 1, Constructor 3 on belt 2.
\-Every Miner, Oil Extractor and Resource Well Extractor card has its own node dropdown. The other machine cards have no dropdown.
\-The merger list says which maker each merger takes, for example "Merger 1 ← Constructor 2". The first maker starts the belt, so it is not in the list.
\-The splitter list says which user each splitter feeds, with its amount, for example "Splitter 1 → Constructor 1 (Screw)" and "End of belt → Constructor 3 (Screw)", each with its amount per minute.
\-The output is a box at the bottom of the page with the item you asked for and its belt load, for example "Screw · 100/min" and "100 / 60".
\-When the output is over its line speed, the output box shows a warning that says what you really get (one line can not carry more than its line speed):
"Belt or pipe speed is not sufficient for the output: one [level] [belt or pipe] carries [line speed] [item] per minute instead of [wanted]."
Example: 100 Screw on Mk.1: "Belt or pipe speed is not sufficient for the output: one Mk.1 belt carries 60 Screw per minute instead of 100."
Example with a fluid: "... one Mk.1 pipe carries 300 m³ Water per minute instead of 400."
\-A new Miner, Oil Extractor or Resource Well Extractor starts on the last top pick (Normal at the start, see Node quality for all nodes). When the amount, the belt level, the pipe level or the Miner level changes, every one that is still there (the same item, the same main belt number, the same place on that belt) keeps its pick. A new item resets all picks to Normal.
\-The lines: the bands, their lines and the output box are in the same scroll box, so they move together.
\-Every main belt has its own lane under its card. A belt with no splitter box (the output belt, or a belt with one user only) has one line: it runs along the lane from its first maker, past every merger, to its End of belt.
\-A belt with a splitter box has two lines in its lane: the merger line on top and the splitter line under it ("U on the left"). The belt runs along the merger line to its last merger, goes down a little and runs back to the left end of the lane on its own return line (between the merger boxes and the splitter boxes, so no part of the belt is drawn twice), goes down, and runs to the right along the splitter line to its End of belt. So the splitter boxes sit below the merger boxes, and the lines down do not cross each other.
\-From every maker a line goes down into its "Merger 1", "Merger 2", ... box on the merger line. The first maker's line goes straight into the merger line.
\-A "Splitter 1", "Splitter 2", ... box sits on the splitter line, Splitter 1 on the left. From each splitter a line with an arrow goes down into the machine card of its user, in a band below. The End of belt has no box: the line itself turns down at its right end into the last user.
\-A machine with two inputs gets two lines, one from a main belt of each item.
\-The makers of the item you asked for go with their mergers onto one lane, and the lane ends in the output box.
\-A line may cross the lane of another belt on its way down. The splitter list in the card stays, as a legend.
\-All parts of one line take their middle from the same box, and an arrow head is built around its line, so a line is never 1 pixel off (#43).
\-The lines are drawn after the page is drawn, and again when the window changes size. Main pipes have lines too.
\-Colours: every splitter, every End of belt (End of pipe) and the output have their own colour, so a line is easy to follow from its splitter to the machine it feeds.
\-A splitter's colour is on its box on the lane, its line down, its arrow, and the input it feeds on the machine card. The End of belt has no box on the lane, but its line, its arrow and its input on the machine card get their own colour too, like a splitter.
\-The line of the main belt itself (along its lane) has the colour of its End of belt, so you can follow one colour from the card to the last user.
\-Mergers and their lines have no colour: they stay grey.
\-The colours come from a fixed palette of 8 colours. Every colour has a version for light mode and one for dark mode, so it is easy to read in both.
\-A new splitter or output gets the least used palette colour: the colour that the fewest splitters and outputs have right now. On a tie it gets the first one. Splitters and the output count together.
\-At the start the splitters get their colours first (the bands from top to bottom, in each band the cards from left to right, each in its belt order), then the output. So they get colour 1, 2, 3, ... 8, and then 1 again.
\-The output never gets colour 7 (red) by itself, because its warning is red too and the box would look like an error. It gets the least used colour of the other 7. You may still pick red for the output with its dot.
Example: 100 Screw on Mk.1: the 6 splitters get colours 1 to 6, then the output gets 8 (7 and 8 are both not used, but 7 is skipped).
\-A splitter's colour belongs to the machine it feeds: the item on the belt, the item that machine makes and its machine number. It does not belong to the splitter's name. When that machine moves to another main belt or gets another splitter name, it keeps its colour.
\-A small colour dot on every line of the splitter list in the main belt card, and on the output box, opens the palette. The current colour is marked. A click on a colour changes the colour of that splitter or the output, and the palette closes.
\-You may pick a colour that another splitter or the output already has. Only the one you clicked changes.
\-When the amount, the belt level, the pipe level or a node pick changes, every splitter that is still there and the output keep their colour, picked or not. The colour of a splitter that is gone is forgotten; when it comes back, it gets the least used colour again.
\-A new item, or a reload of the page, starts again with the palette colours. These palette colours are not saved in the browser.
Example: 120 Iron Ingot  
Smelter x 4 makes Iron Ingot needs 120 Iron ore  
Miner x 4 Makes Iron Ore needs Nothing  
Total machines= 4 Smelter, 4 Miners, and Raw Material will be: 120 Iron Ore

**Manual Calculations**

1. 120 Iron Ingot Per Minute  
   Machines needed:  
   \-Smelter  
   \-Miner

   **Smelter**  
   Machines \= roundUP (120 / 30\)  
   Machines \= 4

   **Iron Ore**  
   Needed \= 120 \* (30/30)  
   Needed \= 120 \* 1  
   Needed \= 120

   **Miner**  
   Machines \= roundUP (120 / 30\)  
   Machines \= 4

   120 Iron Ingot will need a total of 4 Smelters, 4 Miners, and 120 Iron Ores

2. 130 Cable Per Minute  
   Machines needed:  
   \-Constructor  
   \-Smelter  
   \-Miner

   **Constructor(Cable)**  
   Machine \= RoundUP (130/30)  
   Machine \= RoundUP (4.3)  
   Machine \= 5

   **Wire**  
   Needed \= 130 \* (60/30)  
   Needed \= 130 \* 2  
   Needed \= 260

   **Constructor(Wire)**  
   Machine \= RoundUP (260/60)  
   Machine \= RoundUP (4.3)  
   Machine \= 5

   **Ingot**  
   Needed \= 260 \* (30/60)  
   Needed \= 130

   **Smelter(Ingot)**  
   Machine \= RoundUP (130/30)  
   Machine \= RoundUP (4.3)  
   Machine \= 5

   **Copper Ore**  
   Needed \= 130 \* (30/30)  
   Needed \= 130

   **Miner**  
   Machine \= RoundUP (130/30)  
   Machine \= RoundUP (4.3)  
   Machine \= 5

   130 Cable per Minute will need a total of 10 Constructor, 5 Smelters, 5 Miners, and 130 Copper Ore.

3. 20 Rotor per Minute  
   Machine needed:  
   \-Assembler  
   \-Constructor  
   \-Smelter  
   \-Miner

   **Assembler(Rotor)**  
   Machines \= roundUP (Wanted / Machine Output)  
   Machines \= roundUP (20 / 4\)  
   Machines \= 5

   **Needed(Iron Rod)**
   Needed \= wanted \* (Machine input /Machine Output)
   Needed \= 20 \* (20/4)  
   Needed \= 20 \* 5  
   Needed \= 100

   **Needed(Screw)**  
   Needed \= 20 \* (100/4)  
   Needed \= 20 \* 25  
   Needed \= 500

   **Iron Rod**  
   **Machines(Constructor)**  
   Machines \= RoundUP (100/15)  
   Machines \= RoundUP (6.7)  
   Machines \= 7

   **Needed(Iron Ingot)**  
   Needed \= 100 \* (15/15)  
   Needed \= 100 \* 1  
   Needed \= 100

   **Machines(Smelter)**  
   Machines \= RoundUP (100/30)  
   Machines \= RoundUP (3.33)  
   Machines \= 4

   **Needed(Iron Ore)**  
   Needed \= 100 \* (30/30)  
   Needed \= 100 \* 1  
   Needed \= 100

   **Machine(Miner)**  
   Machines \= RoundUP (100/30)  
   Machines \= RoundUP (3.33)  
   Machines \= 4

   ***

   **Screw**  
   **Machines(Constructor)**  
   Machines \= RoundUP (500/40)  
   Machines \= RoundUP (12.5)  
   Machines \= 13

   **Needed (Iron Rod)**  
   Needed \= 500 \* (10/40)  
   Needed \= 500 \* 0.25  
   Needed \= 125

   **Machines(Constructor)**  
   Machines \=RoundUP (125/15)  
   Machines \=RoundUP (8.3)  
   Machines \=9

   **Needed(Iron Ingot)**  
   Needed \= 125 \* (15/15)  
   Needed \= 125 \* 1  
   Needed \= 125

   **Machines(Smelter)**  
   Machines \=RoundUP (125/30)  
   Machines \=RoundUP (4.17)  
   Machines \=5

   **Needed(Iron Ore)**  
   Needed \= 125 \* (30/30)  
   Needed \= 125 \* 1  
   Needed \= 125

   **Machines(Miner)**  
   Machines \=RoundUP (125/30)  
   Machines \=RoundUP (4.17)  
   Machines \=5

   For 20 Rotor per Minute you will need 5 Assemblers, 29 Constructors, 9 Smelters, 9 Miners and 225 Iron Ore

4. 30 Iron Plates Per Minute  
   Machine Needed:  
   \-Constructor  
   \-Smelter  
   \-Miner

   **Machines(Constructor)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(30/20)  
   Machines \= RoundUP(1.5)  
   Machines \= 2

   **Needed(Iron Ingot)**  
   Needed \= Wanted \* (Machines Input/Machines Output)  
   Needed \= 30 \* (30/20)  
   Needed \= 30 \* 1.5  
   Needed \= 45

   **Machines(Smelter)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(45/30)  
   Machines \= RoundUP(1.5)  
   Machines \= 2

   **Needed(Iron Ore)**  
   Needed \= Wanted \* (Machines Input/Machines Output)  
   Needed \= 45 \* (30/30)  
   Needed \= 45

   **Machines(Miner)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(45/30)  
   Machines \= RoundUP(1.5)  
   Machines \= 2

   For 30 Iron Plates per Minute you will need 2 Constructor, 2 Smelter, 2 Miner, and 45 Iron Ore

5. 25 Iron Plates per minute  
   Machine Needed:  
   \-Constructor  
   \-Smelter  
   \-Miner

   **Machines(Constructor)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(25/20)  
   Machines \= RoundUP(1.25)  
   Machines \= 2

   **Needed(Iron Ingot)**  
   Needed \= Wanted \* (Machines Input/Machines Output)  
   Needed \= 25 \* (30/20)  
   Needed \= 25 \* 1.5  
   Needed \= 37.5

   **Machines(Smelter)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(37.5/30)  
   Machines \= RoundUP(1.25)  
   Machines \= 2

   **Needed(Iron Ore)**  
   Needed \= Wanted \* (Machines Input/Machines Output)  
   Needed \= 37.5 \* (30/30)  
   Needed \= 37.5

   **Machines(Miner)**  
   Machines \= RoundUP(Wanted/Machines Output)  
   Machines \= RoundUP(37.5/30)  
   Machines \= RoundUP(1.25)  
   Machines \= 2

   For 25 Iron Plates per Minute you will need 2 Constructor, 2 Smelter, 2 Miner, and 37.5 Iron Ore

6. 5 Cable  
   Machines needed:  
   \-Constructor  
   \-Smelter  
   \-Miner

   **Constructor(Cable)**  
   Machine \= RoundUP (5/30)  
   Machine \= RoundUP (0.17)  
   Machine \= 1

   **Wire**  
   Needed \= 1 \* (60/30)  
   Needed \= 1 \* 2  
   Needed \= 2

   **Constructor(Wire)**  
   Machine \= RoundUP (2/60)  
   Machine \= RoundUP (0.84)  
   Machine \= 1

   **Ingot**  
   Needed \= 2 \* (30/60)  
   Needed \= 2 \* 0.5  
   Needed \= 1

   **Smelter(Ingot)**  
   Machine \= RoundUP (0.5/30)  
   Machine \= RoundUP (0)  
   Machine \= 1

   **Copper Ore**  
   Needed \= 0.5 \* (30/30)  
   Needed \= 0.5

   **Miner**  
   Machine \= RoundUP (2.5/30)  
   Machine \= RoundUP (0.084)  
   Machine \= 1

   5 Cable per Minute will need a total of 2 Constructor, 1 Smelters, 1 Miners, and 0.5 Copper Ore.

7. 50 Plastics per Minute
   Recipe (from the wiki): Refinery: 30 m³ Crude Oil → 20 Plastic + 10 m³ Heavy Oil Residue
   Machines needed:
   \-Oil Extractors
   \-Refinery

   **Refinery**
   Machines \= RoundUP(Wanted/Machines Output)
   Machines \= RoundUP(50/20)
   Machines \= RoundUP(2.5)
   Machines \= 3

   **Crude Oil**
   Needed \= 50 \* (30/20)
   Needed \= 50 \* 1.5
   Needed \= 75 m³

   **Oil Extractor**
   Machines \= RoundUP(Wanted/Machines Output)
   Machines \= RoundUP(75 m³/60 m³)
   Machines \= RoundUP(1.25)
   Machines \= 2

   **By-product(Heavy Oil Residue)**
   By-product = Wanted \* (By-product Output / Machine Output)
   By-product = 50 \* (10 / 20)
   By-product = 50 \* 0.5
   By-product = 25 m³

   50 Plastic per Minute will need 3 Refinery, 2 Oil Extractor, and 75 m³ Crude Oil.
   By-product: 25 m³ Heavy Oil Residue per minute.

8. 60 Iron Ingot per Minute
   Quality: Normal
   Machines needed:
   \-Miner
   \-Smelter

   **Smelter**
   Machines \= RoundUP(Wanted/Machines Output)
   Machines \= RoundUP(60/30)
   Machines \= 2

   **Iron ore**
   Needed \= Wanted \* (Machines Input/Machines Output)
   Needed \= 60 \* (30/30)
   Needed \= 60

   **Miner**
   Machines \= RoundUP(Wanted/Machines Output)
   Machines \= RoundUP(60/60)
   Machines \= 1

   60 Iron Ingot per Minute will need 2 smelters and 1 Miner on a normal quality Ore and needs 60 iron ore per Minute.

**Speed factor of one machine on Mk.1** (the smallest of 1 and Line speed / Port amount):
Assembler (Rotor): min(1, 60/20, 60/100, 60/4) = min(1, 3, 0.6, 15) = 0.6
Machine Output = 4 \* 0.6 = 2.4 Rotor per Assembler
Constructor (Screw): min(1, 60/10, 60/40) = 1, Machine Output = 40
Constructor (Iron Rod): min(1, 60/15, 60/15) = 1, Machine Output = 15
Constructor (Cable): min(1, 60/60, 60/30) = 1, Machine Output = 30
Constructor (Wire): min(1, 60/15, 60/30) = 1, Machine Output = 30
Smelter: min(1, 60/30, 60/30) = 1, Machine Output = 30
Miner (Impure): min(1, 60/30) = 1, Machine Output = 30
Miner (Normal): min(1, 60/60) = 1, Machine Output = 60

9. 4 Rotor per Minute on belt level Mk.1, One flow only

   Note: "One flow only" was removed in #40, so this is an old example. It stays, because example 10 still uses its lines of the whole 4 Rotor.

   **Lines of the whole 4 Rotor**
   Rotor 4, Iron Rod 4 \* (20/4) = 20, Screw 4 \* (100/4) = 100
   Iron Rod branch: Iron Ingot 20, Iron Ore 20
   Screw branch: Iron Rod 100 \* (10/40) = 25, Iron Ingot 25, Iron Ore 25

   **Lower factor**
   Lower factor = smallest of (Line speed / Output per minute)
   Lower factor = min(60/4, 60/20, 60/20, 60/20, 60/100, 60/25, 60/25, 60/25)
   Lower factor = min(15, 3, 3, 3, 0.6, 2.4, 2.4, 2.4)
   Lower factor = 0.6 (the Screw line, 100 is more than 60)

   **Lower target**
   Lower target = roundDOWN(4 \* 0.6) to 2 decimals
   Lower target = 2.4

   **Assembler(Rotor)**
   Machines = RoundUP(2.4 / 2.4) = 1
   Needed(Iron Rod) = 2.4 \* (20/4) = 12
   Needed(Screw) = 2.4 \* (100/4) = 60

   **Iron Rod branch**
   Constructor(Iron Rod): Machines = RoundUP(12/15) = RoundUP(0.8) = 1, Needed(Iron Ingot) = 12 \* (15/15) = 12
   Smelter: Machines = RoundUP(12/30) = RoundUP(0.4) = 1, Needed(Iron Ore) = 12
   Miner: Machines = RoundUP(12/30) = RoundUP(0.4) = 1

   **Screw branch**
   Constructor(Screw): Machines = RoundUP(60/40) = RoundUP(1.5) = 2, Needed(Iron Rod) = 60 \* (10/40) = 15
   Constructor(Iron Rod): Machines = RoundUP(15/15) = 1, Needed(Iron Ingot) = 15
   Smelter: Machines = RoundUP(15/30) = RoundUP(0.5) = 1, Needed(Iron Ore) = 15
   Miner: Machines = RoundUP(15/30) = RoundUP(0.5) = 1

   **Belt load (Output per minute / Line speed)**
   Rotor 2.4 / 60, Iron Rod 12 / 60, Iron Ingot 12 / 60, Iron Ore 12 / 60
   Screw 60 / 60, Iron Rod 15 / 60, Iron Ingot 15 / 60, Iron Ore 15 / 60

   Warning: "Belt or pipe speed is not sufficient. One flow makes 2.4 Rotor per minute instead of 4."
   4 Rotor per Minute on Mk.1, one flow only, makes 2.4 Rotor per minute with 1 Assembler, 4 Constructors, 2 Smelters, 2 Miners and 27 Iron Ore (12 + 15).

10. 4 Rotor per Minute on belt level Mk.1, Parallel flows

    Note: example 10 was added before the manifold (#38) was made. With "Parallel flows" the Miners are now on main belts, so the Miner part of this example is not right any more. Everything else stays.

    Note (#44): this example shows the old parallel flows. Since #44 there are no flows: every item has main belts (see Manifold for every item). It is not done again.

    **Flows** (the lines of the whole 4 Rotor are in example 9)
    Flows = biggest of RoundUP(Output per minute / Line speed)
    Flows = max(RoundUP(4/60), RoundUP(20/60), RoundUP(100/60), RoundUP(25/60), ...)
    Flows = max(1, 1, RoundUP(1.67), 1, ...)
    Flows = 2

    **Flow wanted**
    Flow wanted = 4 / 2 = 2

    **One flow (2 Rotor)**
    Assembler(Rotor): Machines = RoundUP(2 / 2.4) = RoundUP(0.83) = 1
    Needed(Iron Rod) = 2 \* (20/4) = 10, Needed(Screw) = 2 \* (100/4) = 50
    Iron Rod branch:
    Constructor(Iron Rod): Machines = RoundUP(10/15) = 1, Needed(Iron Ingot) = 10
    Smelter: Machines = RoundUP(10/30) = 1, Needed(Iron Ore) = 10
    Miner: Machines = RoundUP(10/30) = 1
    Screw branch:
    Constructor(Screw): Machines = RoundUP(50/40) = RoundUP(1.25) = 2, Needed(Iron Rod) = 50 \* (10/40) = 12.5
    Constructor(Iron Rod): Machines = RoundUP(12.5/15) = 1, Needed(Iron Ingot) = 12.5
    Smelter: Machines = RoundUP(12.5/30) = 1, Needed(Iron Ore) = 12.5
    Miner: Machines = RoundUP(12.5/30) = 1
    One flow: 1 Assembler, 4 Constructors, 2 Smelters, 2 Miners, 22.5 Iron Ore (10 + 12.5)
    No line is over: the biggest is Screw 50 / 60.

    **Totals of 2 flows**
    2 Assemblers, 8 Constructors, 4 Smelters, 4 Miners and 45 Iron Ore (2 \* 22.5)

4 Rotor per Minute on Mk.1 with parallel flows needs 2 flows of 2 Rotor: 2 Assemblers, 8 Constructors, 4 Smelters, 4 Miners and 45 Iron Ore.

11. 20 Rotor per Minute on belt level Mk.1, One flow only

    Note: "One flow only" was removed in #40, so this is an old example.

    **Lines of the whole 20 Rotor** (from example 3)
    Rotor 20, Iron Rod 100, Iron Ingot 100, Iron Ore 100, Screw 500, Iron Rod 125, Iron Ingot 125, Iron Ore 125

    **Lower factor**
    Lower factor = min(60/20, 60/100, 60/500, 60/125)
    Lower factor = min(3, 0.6, 0.12, 0.48)
    Lower factor = 0.12 (the Screw line)

    **Lower target**
    Lower target = roundDOWN(20 \* 0.12) to 2 decimals = 2.4

The Lower target is 2.4, the same as example 9, so the rest is the same as example 9:
Iron Rod box: Iron Rod 12/min, Screw box: Screw 60/min
1 Assembler, 4 Constructors, 2 Smelters, 2 Miners and 27 Iron Ore.
Warning: "Belt or pipe speed is not sufficient. One flow makes 2.4 Rotor per minute instead of 20."

12. 130 Cable per Minute on belt level Mk.1, One flow only

    Note: "One flow only" was removed in #40, so this is an old example.

    **Lines of the whole 130 Cable** (from example 2, with the wiki Wire recipe)
    Cable 130, Wire 130 \* (60/30) = 260, Copper Ingot 260 \* (15/30) = 130, Copper Ore 130

    **Lower factor**
    Lower factor = min(60/130, 60/260, 60/130, 60/130)
    Lower factor = min(0.46, 0.23, 0.46, 0.46)
    Lower factor = 60/260 (the Wire line)

    **Lower target**
    Lower target = roundDOWN(130 \* 60/260) to 2 decimals
    Lower target = roundDOWN(30) = 30

    **Constructor(Cable)**
    Machines = RoundUP(30/30) = 1, Needed(Wire) = 30 \* (60/30) = 60
    **Constructor(Wire)**
    Machines = RoundUP(60/30) = 2, Needed(Copper Ingot) = 60 \* (15/30) = 30
    **Smelter**
    Machines = RoundUP(30/30) = 1, Needed(Copper Ore) = 30
    **Miner**
    Machines = RoundUP(30/30) = 1

    **Belt load**
    Cable 30 / 60, Wire 60 / 60, Copper Ingot 30 / 60, Copper Ore 30 / 60

Warning: "Belt or pipe speed is not sufficient. One flow makes 30 Cable per minute instead of 130."
130 Cable per Minute on Mk.1, one flow only, makes 30 Cable per minute with 3 Constructors, 1 Smelter, 1 Miner and 30 Copper Ore.

13. 100 Screw per Minute on belt level Mk.1, Parallel flows (the manifold, #38)

    Note (#44): this example shows the old parallel flows, with main belts only for the ores. Since #44 there are no flows: every item has main belts (see Manifold for every item). It is not done again.

    Recipe (from the wiki): Constructor: 10 Iron Rod → 40 Screw

    **Lines of the whole 100 Screw**
    Screw 100, Iron Rod 100 \* (10/40) = 25, Iron Ingot 25 \* (15/15) = 25, Iron Ore 25

    Quality: Normal
    Machines needed:
    \-Constructor
    \-Smelter
    \-Miner

    **Flows**
    Flows = biggest of RoundUP(Output per minute / Line speed)
    Flows = biggest of RoundUP(100 / 60), RoundUP(25 / 60), RoundUP(25 / 60), RoundUP(25 / 60)
    Flows = biggest of 2, 1, 1, 1
    Flows = 2
    Flow wanted = Wanted / Flows
    Flow wanted = 100 / 2
    Flow wanted = 50
    The steps below are one flow. All 2 flows are the same.

    **Constructor(Screw)**
    Machines = RoundUP(Wanted / Machine Output)
    Machines = RoundUP(50 / 40)
    Machines = RoundUP(1.25)
    Machines = 2

    **Needed(Iron Rod)**
    Needed = Wanted \* (Machine Input / Machine Output)
    Needed = 50 \* (10 / 40)
    Needed = 50 \* 0.25
    Needed = 12.5

    **Constructor(Iron Rod)**
    Machines = RoundUP(12.5 / 15)
    Machines = RoundUP(0.83)
    Machines = 1

    **Needed(Iron Ingot)**
    Needed = 12.5 \* (15 / 15)
    Needed = 12.5 \* 1
    Needed = 12.5

    **Smelter(Iron Ingot)**
    Machines = RoundUP(12.5 / 30)
    Machines = RoundUP(0.42)
    Machines = 1

    **Needed(Iron Ore)**
    Needed = 12.5 \* (30 / 30)
    Needed = 12.5 \* 1
    Needed = 12.5

    **Main belt (Iron Ore)**
    Main belt load = input of flow 1 + input of flow 2
    Main belt load = 12.5 + 12.5
    Main belt load = 25
    Line speed (Mk.1) = 60, the load is 25/60, so the ore fits on 1 main belt: Iron Ore main belt 1
    Splitter 1 → flow 1 · 12.5/min
    End of belt → flow 2 · 12.5/min

    **Miners of Iron Ore main belt 1**
    Miner Output = recipe output \* quality multiplier \* Speed factor
    Miner 1 (Normal): Miner Output = 30 \* 2 \* 1 = 60
    Miner Output of all Miners = 60, it is at least the Main belt load (25), so 1 Miner
    Use of the last Miner = (Main belt load - Miner Output of all other Miners) / its Miner Output
    Use of Miner 1 = (25 - 0) / 60
    Use of Miner 1 = 0.42

One flow: 50 Screw per Minute will need 3 Constructors, 1 Smelter, and 12.5 Iron Ore.
All 2 flows: 100 Screw per Minute will need 6 Constructors, 2 Smelters, 1 Miner, and 25 Iron Ore.

14. 60 Iron Plate per Minute on belt level Mk.1, every Miner on Normal (the manifold for all steps, #44)

    Recipe (from recipes.json): Constructor: 30 Iron Ingot → 20 Iron Plate

    **Output: Iron Plate**
    Makers: Constructor 1, 2, 3, use of constructor 3 = (60-40)/20 = 1
    Output box: 60 / 60 (no warning)

    **Users of Iron Ingot**
    Constructor 1 needs 30 iron ingot, Constructor 2 needs 30 iron ingot, Constructor 3 needs 30 iron ingot

    **Iron Ingot main belts**
    Iron Ingot main belt 1: users Constructor 1, Constructor 2 load 60 / 60
    Iron Ingot main belt 2: users Constructor 3, load 30 / 60

    **Makers of each Iron Ingot main belt**
    Belt 1: Smelter 1 and Smelter 2, (60 - 30)/30 = 1
    Belt 2: Smelter 3, (30 - 0)/30 = 1

    **Iron Ore main belts**
    Iron Ore Main belt 1: users Smelter 1, Smelter 2 load 60 /60
    Iron Ore Main belt 2: users Smelter 3, load 30 /60

    **Makers of each Iron Ore main belt**
    Belt 1: Miner 1, use of Miner 1 = (60 - 0) /60= 1
    Belt 2: Miner 2, Use of Miner 2 = (30 - 0) /60= 0.5

    **Totals**
    60 Iron Plate per Minute will need 3 Constructors, 3 Smelters, 2 Miners and 90 Iron Ore.
