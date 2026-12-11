**Factory Calculator Spec**

**1.What the app does:**  
 This app will tell you how to setup your factory by showing User the list of item it can calculate then the user will need to specify what output they wanted then the app will show how many machines and ores you need to achieve that desired output. Every recipes per minute based on Satisfactory Wiki.  
**2\. Input Rules**  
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
\-enum Item goes away and every item is an object because there are way too many items in the game.
\-An item knows and has its own type (Solid or Fluid), has it's own name, knows its group in the recipes.json.
\-Every item has its own id (a GUID) in recipes.json. The id never changes, even when the name changes.
\-Every recipe has its own id (a GUID) in recipes.json too.
\-A recipe points to its input and output items by their id, not by their name.
\-No two items and no two recipes have the same id.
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
\-In one step, a splitter gives the input line to all its machines, and a merger puts the output of all its machines on one line (each by-product too).
\-The page always uses "Parallel flows" (#40).
**3\. Calculation Rules**  
 \-If the machines is going to be decimal round it up.  
 \-If the machines needed two input then use the Needed formula for each input.  
 \-Only the machines count and the flows count are rounded.  
 \-Items needed will be shown as is in 2 decimal.  
 \-If the same items is needed in two places in the chain, each place get it’s own machine
\-Raw Materials that are the same are added into one total
\-Recipes can have two inputs and the calculator follows every input down to the ores on each branch
\-Recipes can have a list of outputs the one the user ask and the byproducts of that calculations.
\-By-products aren't used only shown.
\-By-product amount follows the wanted amount, like Needed (not the rounded machines).
\-`FindRecipe` looks for a recipe that has the item in any of it's outputs.
\-If more than one recipe has the item in it's outputs, `FindRecipe` uses the first one in the JSON.
\-If the recipe is null then throw an InvalidOperationException with a message "The JSON needs to contain recipes!"
An Oil Extractor makes 60 m³ Crude Oil per minute (impure node, the same quality as the Miner's 30)
A Resource Well Extractor makes 30 m³ Nitrogen Gas per minute (impure node, the same quality as the Miner's 30)
\-Impure Quality are 1x the JSON rate
\-Normal Quality are 2 x the JSON rate
\-Pure Quality are 4 x the JSON rate
\-Only the Miners, the Oil Extractor and the Resource Well Extractor changes other machines keep their number.
\-Each Miner, each Oil Extractor and each Resource Well Extractor step has it's own quality
\-When a step gets no quality, the Calculator uses Impure. The page always gives one (it starts on Normal).
\-The formula used will be:  
Machines \= roundUP(wanted / Machine Output)  
Needed \= wanted \* (Machine input /Machine Output)
By-product = wanted \* (By-product Output / Machine Output)
\-Belt rules (only when there is a belt level and a pipe level, the page always has both):
\-Machine cap: one machine can not use more than one line on each port (every input, output and by-product).
Port amount \= the recipe amount of that port \* the quality multiplier
Speed factor \= the smallest of 1 and (Line speed / Port amount) for every port of one machine
Machine Output \= recipe output \* quality multiplier \* Speed factor
\-Machines then uses this Machine Output. Needed and By-product do not change.
\-A step is over the line speed when its Output per minute, or one of its by-products per minute, is more than its line speed.
\-Output per minute is what the whole step makes (the number under the machines).
\-This is checked for the whole step, not for one machine, because the merger of the step puts all its machines on one line.
\-The input line of a step is the output line of the step before it, so checking every step output also checks every splitter.
\-Parallel flows:
Flows \= the biggest of roundUP(Output per minute / Line speed) for every step output and every by-product
Flow wanted \= wanted / Flows
\-Flows is found with one calculation of the whole wanted amount.
\-Every flow is its own calculation, from the raw materials to the output, with Flow wanted.
\-Every flow has its own node qualities, so two flows can have a different number of machines (the Miners: see Manifold).
\-The totals (machines, raw materials, by-products) add all flows together.
\-Flows are never merged, also not at the end: one merger would be over the line speed again. Every flow keeps its own output line.
\-Manifold (#38). In Jiya's words: a manifold is a line of output going into a bunch of splitters, one for each input.
\-In these rules "ore" is everything a Miner makes, also limestone and coal. An input is one Miner step of one flow: one place where a flow needs that ore.
\-The Miners of an ore stand at the start, on a main belt for that ore. Every ore has its own main belt: two ores never share one.
\-Every flow still has its Miner steps (they say how much ore each input needs), but their Miners are not drawn and not counted: the main belts have the Miners.
\-A main belt has one splitter for each input it feeds. The splitter takes the ore of that input off the belt, and the rest goes on to the next splitter. The last input takes the end of the main belt, so it needs no splitter.
\-When one flow needs the same ore in two places (for example Rotor: Iron Rod and Screw), that is two inputs, so two splitters.
\-The inputs go on the main belts in order: flow 1 first, then flow 2, and so on. Inside one flow, in step order (the order of the steps from Calculate).
Main belt load \= the sum of the ore of all its inputs (what the inputs need, not what the Miners can make)
\-One main belt can not carry more than its line speed. When the next input does not fit (Main belt load \+ input is more than the line speed), a new main belt for that ore starts (main belt 2, 3, ...) with its own Miners.
\-Every input takes all its ore from one main belt. One input always fits on an empty main belt, because Flows already makes every step output fit on one line.
\-The splitter rule is kept by itself: the lines out of one splitter together are the line that goes in, and the main belt is never over its line speed.
\-Every Miner on a main belt has its own node quality. The Machine cap stays:
Miner Output \= recipe output \* quality multiplier \* Speed factor (for example a Pure Miner on Mk.1 makes 60, not 120)
\-Miners of one main belt: go through the picked Miners in order and add up their Miner Output until it is at least the Main belt load.
\-Picked Miners that are not needed any more are not used (they go away from the end).
\-When the picked Miners are not enough, add Normal Miners until it is enough.
\-Every Miner is used 100 % except the last one:
Use of the last Miner \= (Main belt load \- Miner Output of all other Miners) / its Miner Output
\-Everything after the Miners stays as it is: every flow keeps its own steps from its first machine on.
\-Fluids do not change: Oil Extractors, Resource Well Extractors and Water Extractors stay in their flows, with the node quality of their flow.
\-There are always main belts when a flow needs a Miner, also when there is only 1 flow.
\-The totals count the Miners once, from the main belts (not from the Miner steps of the flows). Raw materials and by-products do not change.
\-Splitters are not machines, so they are not in the totals.
**4\. Output**  
\-The page is the only program. The console app was removed in week 8 (#35).
\-Total Machines needed  
 \-Total Item needed
\-Web Page:
\-Dropdown with item list based on which raw materials they are made of
\-Steel count as it's own base material
\-If the item is made by item from two different raw materials it goes in the MixedInput group
\-In the flow tree, a byproduct goes into a container next to the machine that makes it
\-Dropdown at each miner, oil extractor or resource well extractor step. Every dropdown starts on Normal. A new item resets all picks to Normal, and a new amount keeps them.
\-When the flow is wider than the screen, the side scroll bar stays at the bottom of the screen at all times.  
\-Two dropdowns at the top of the page, next to Item and How much: "Belt level" (Mk.1 to Mk.6) and "Pipe level" (Mk.1 and Mk.2). Both start on Mk.1, and both are always shown.
\-Each belt option shows the level and the belt speed, for example "Mk.1 · 60/min".
\-Each pipe option shows the level and the pipe speed, for example "Mk.1 · 300 m³/min".
\-A new item or a new amount keeps the belt level and the pipe level.
\-Every step shows its belt load next to its output: Output per minute / Line speed, for example "45 / 60" or "75 / 300 m³".
\-Every flow is drawn as its own tree, side by side.
\-The Output line shows the wanted amount: all flows together make it.
\-Every flow has its own node quality dropdowns (with the manifold only at the Oil Extractor and the Resource Well Extractor: the Miners are on the main belts).
\-When the belt level, the pipe level or the amount changes the number of flows, every flow that is still there keeps its picks, and a new flow starts on Normal.
\-A new item resets all picks of all flows to Normal.
\-Manifold (#38): a "Main belts" row above the flows, with one card per main belt.
\-The number in the name of a main belt counts only the main belts of that ore: Iron Ore main belt 1, Iron Ore main belt 2, Coal main belt 1.
\-A main belt card shows its name, its belt load (for example "90 / 120"), one machine card per Miner with its own node dropdown, and its splitters, for example "Splitter 1 → Flow 1 · 45/min" and "End of belt → Flow 2 · 45/min".
\-In a flow, an input from a main belt has no Miner cards and no dropdown. It shows a small box instead, for example "From Iron Ore main belt 1 · Splitter 1 · 45/min".
\-A new Miner on a main belt starts on Normal. When the amount, the belt level or the pipe level changes, every Miner that is still there keeps its pick. A new item resets all Miner picks to Normal.
\-The belt lines (step 8 of #38): the main belts, their lines and the flows are in the same scroll box, so they move together.
\-Every main belt has its own lane between the main belt cards and the flows, one lane under the other, in the order of the cards.
\-The line of a main belt starts under its Miners, goes down to its lane, and runs along the lane from its first input to its last input.
\-A "Splitter 1", "Splitter 2", ... box sits on the lane right above the input it feeds. From each splitter a line with an arrow goes down into its "From ..." box in the flow, also when one flow has two inputs (for example Rotor: the Iron Rod box and the Screw box).
\-The last input has no splitter: the lane itself turns down at the end of the belt into its "From ..." box.
\-The line of an upper lane may cross a lower lane on its way down. The splitter list in the card stays, as a legend.
\-The lines are drawn after the page is drawn, and again when the window changes size. Fluids have no lines.
\-Colours : every splitter and every flow output has its own colour, so a line is easy to follow from its splitter to the input it feeds.
\-A splitter's colour is on its box on the lane, its line down, its arrow, its "From ..." box and its ore box. The End of belt has no box on the lane, but its line, its arrow, its "From ..." box and its ore box get their own colour too, like a splitter.
\-The ore box is the group box right around a "From ..." box, for example "Iron Ore · 40/min". Its border and its label have the colour. A group box of any other item (for example "Iron Plate" or "Screw") has no colour: it stays grey.
\-The line of the main belt itself (from under the card down to its lane, and along the lane) has the colour of its End of belt, so you can follow one colour from the card to the last input.
Example: 40 Steel Ingot, Mk.1: the End of belt of Iron Ore main belt 1 = colour 1, the End of belt of Coal main belt 1 = colour 2. So the Iron Ore line and the "Iron Ore · 40/min" box are colour 1, and the Coal line and the "Coal · 40/min" box are colour 2.  
Example: 100 Screw, Mk.1: Splitter 1 = colour 1, End of belt = colour 2. So the line of the main belt is colour 2, and only the box, the line down, the arrow and the "From ..." box of Splitter 1 are colour 1.
\-The output of every flow (the item you asked for, at the bottom of the flow) has its own colour.
\-The colours come from a fixed palette of 8 colours. Every colour has a version for light mode and one for dark mode, so it is easy to read in both.
\-A new splitter or output gets the least used palette colour: the colour that the fewest splitters and outputs have right now. On a tie it gets the first one. Splitters and outputs count together.
\-At the start the splitters get their colours first (the cards from left to right, each in its belt order), then the outputs (flow 1, flow 2, ...). So they get colour 1, 2, 3, ... 8, and then 1 again.
Example: 100 Screw, Mk.1, Parallel flows: Splitter 1 = colour 1, End of belt = colour 2, output of flow 1 = colour 3, output of flow 2 = colour 4.
\-A splitter's colour belongs to the input it feeds (its flow and its step), not to the splitter's name. When that input moves to another main belt or gets another splitter name, it keeps its colour. An output's colour belongs to its flow.
\-A small colour dot on every line of the splitter list in the main belt card, and on every flow output, opens the palette. The current colour is marked. A click on a colour changes the colour of that splitter or output, and the palette closes.
\-You may pick a colour that another splitter or output already has. Only the one you clicked changes.
\-When the amount, the belt level, the pipe level or a Miner pick changes, every splitter and output that is still there keeps its colour, picked or not. The colour of an input or a flow that is gone is forgotten; when it comes back, it gets the least used colour again.
\-A new item, or a reload of the page, starts again with the palette colours. Nothing is saved in the browser.
Example: 120 Iron Ingot  
Smelter x 4 makes Iron Ingot needs 120 Iron ore  
Miner x 4 Makes Iron Ore needs Nothing  
Total machines= 4 Smelter, 4 Miners, and Raw Material will be: 120 Iron Ore

**Recipes:**

| Machines    | Input/Min                              | Output/Min                    |
| :---------- | :------------------------------------- | :---------------------------- |
| Miner       | N/A                                    | 30 Of Any Ore Or 30 Limestone |
| Smelter     | 30 Iron Ore                            | 30 Iron Ingot                 |
|             | 30 Copper Ore                          | 30 Copper Ingot               |
|             | 30 Caterium Ore                        | 30 Caterium Ingot             |
| Constructor | 30 Iron Ingot                          | 20 Iron Plate                 |
|             | 30 Iron Ingot                          | 30 Iron Rod                   |
|             | 30 Iron Rod                            | 120 Screw                     |
|             | 30 Copper Ingot                        | 60 Wire                       |
|             | 30 Copper Ingot                        | 15 Copper Sheet               |
|             | 60 Wire                                | 30 Cable                      |
|             | 30 Caterium Ingot                      | 150 Quickwire                 |
|             | 30 Limestone                           | 15 Concrete                   |
| Assembler   | 5 Iron Plate \+ 12 Screws              | 1 Reinforced Iron Plate       |
|             | 3 Reinforced Iron Plate \+ 15 Iron Rod | 2 Modular Frame               |
|             | 5 Iron Rod \+ 25 Screw                 | 4 Rotor                       |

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

The picture of example 13 (only the numbers from above):

```mermaid
flowchart LR
  MinerOne["Miner 1 · node: Normal · 60/min · use 0.42"] --> IronBelt["Iron Ore main belt 1 · 25 / 60"]
  IronBelt --> SplitterOne["Splitter 1"]
  SplitterOne -->|"12.5/min"| SmelterOne["Flow 1 · 1 Smelter"]
  SplitterOne -->|"End of belt · 12.5/min"| SmelterTwo["Flow 2 · 1 Smelter"]
  SmelterOne -->|"12.5 Iron Ingot/min"| RodOne["Flow 1 · 1 Constructor (Iron Rod)"]
  SmelterTwo -->|"12.5 Iron Ingot/min"| RodTwo["Flow 2 · 1 Constructor (Iron Rod)"]
  RodOne -->|"12.5 Iron Rod/min"| ScrewOne["Flow 1 · 2 Constructors (Screw)"]
  RodTwo -->|"12.5 Iron Rod/min"| ScrewTwo["Flow 2 · 2 Constructors (Screw)"]
  ScrewOne --> OutOne["50 Screw/min"]
  ScrewTwo --> OutTwo["50 Screw/min"]
```
