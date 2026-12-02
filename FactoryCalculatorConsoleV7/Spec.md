**Factory Calculator Spec**

**1.What the app does:**  
 This app will tell you how to setup your factory by showing User the list of item it can calculate then the user will need to specify what output they wanted then the app will show how many machines and ores you need to achieve that desired output. Every recipes per minute based on Satisfactory Wiki.  
**2\. Input Rules**  
 \-Item Number must be a whole number.  
 \-If the input is raw resources then show Miners.  
 \-If the input isn’t a whole number OR a 0, negative, or letter show error message then ask the user again.  
 \-Number must be in the list (Console).  
 \-Recipe comes from a JSON file in the web that the page download for the page.
\-Recipe comes from a JSON file that the console read in the program's own folder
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
\-Belts and pipes have levels. The user picks one level for all belts and pipes of one calculation.
\-Belts and pipes have the same level: level 2 means Mk.2 belts and Mk.2 pipes.
\-Belt levels are Mk.1(60/min), Mk.2(120/min), Mk.3(270/min), Mk.4(480/min), Mk.5(780/min), Mk.6(1200/min)
\-Pipe levels are Mk.1(300 m³/min), Mk.2(600 m³/min)
\-If the level has no pipe level (Mk.3 to Mk.6), pipes use their highest level (Mk.2).
\-The pipe level comes from the belt level: belt Mk.1 → pipe Mk.1, belt Mk.2 to Mk.6 → pipe Mk.2. There is no pipe dropdown.
\-A solid item goes on belts, a fluid goes in pipes. Line speed is the speed of the belt or the pipe of that item.
\-A machine has only one input port per input item and one output port per output item, so one port is one line.
\-One line can not carry more than its line speed. More belts on one machine are not possible.
\-A merger puts several lines into one line. Its output is still one line, so all lines going into a merger together can not be more than the line speed.
\-A splitter makes several lines from one line. Its input is one line, so all lines coming out of a splitter together can not be more than the line speed.
\-In one step, a splitter gives the input line to all its machines, and a merger puts the output of all its machines on one line (each by-product too).
\-The user picks "One flow only" or "Parallel flows". It starts on "One flow only".
**3\. Calculation Rules**  
 \-If the machines is going to be decimal round it up.  
 \-If the machines needed two input then use the Needed formula for each input.  
 \-Only the machines count, the flows count and the lower target are rounded.  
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
\-The formula used will be:  
Machines \= roundUP(wanted / Machine Output)  
Needed \= wanted \* (Machine input /Machine Output)
By-product = wanted \* (By-product Output / Machine Output)
\-Belt rules (only when there is a belt level, the console has none):
\-Machine cap: one machine can not use more than one line on each port (every input, output and by-product).
Port amount \= the recipe amount of that port \* the quality multiplier
Speed factor \= the smallest of 1 and (Line speed / Port amount) for every port of one machine
Machine Output \= recipe output \* quality multiplier \* Speed factor
\-Machines then uses this Machine Output. Needed and By-product do not change.
\-A step is over the line speed when its Output per minute, or one of its by-products per minute, is more than its line speed.
\-Output per minute is what the whole step makes (the number under the machines).
\-This is checked for the whole step, not for one machine, because the merger of the step puts all its machines on one line.
\-The input line of a step is the output line of the step before it, so checking every step output also checks every splitter.
\-One flow only:
Lower factor \= the smallest of (Line speed / Output per minute) for every step output and every by-product
Lower target \= roundDOWN(wanted \* Lower factor) to 2 decimals
\-When no step is over the line speed, the target does not change.
\-When a step is over, the whole calculation uses the Lower target instead of wanted.
\-Parallel flows:
Flows \= the biggest of roundUP(Output per minute / Line speed) for every step output and every by-product
Flow wanted \= wanted / Flows
\-Flows is found with one calculation of the whole wanted amount.
\-Every flow is its own calculation, from the raw materials to the output, with Flow wanted.
\-Every flow has its own node qualities, so two flows can have a different number of machines.
\-The totals (machines, raw materials, by-products) add all flows together.
\-Flows are never merged, also not at the end: one merger would be over the line speed again. Every flow keeps its own output line.
**4\. Output**  
\-Console:
\-Total Machines needed  
 \-Steps list all inputs joined with +  
 \-Total Item needed
\-Console should print one line and stop when the file is missing or the recipe is empty.
\-Miner says "needs nothing"
\-One question for all Miners, Oil Extractors and Resource Well Extractors. Enter alone means Impure. Anything else show an error and ask again.
\-The user types 1 for Impure, 2 for Normal, and 3 for Pure
\-If the user picks nothing on the console then Impure is the default.
\-The console app is not needed any more. It gets no belt level and no flows, so it works like before. Removing it is a new issue.
\-Web Page:
\-Dropdown with item list based on which raw materials they are made of
\-Steel count as it's own base material
\-If the item is made by item from two different raw materials it goes in the MixedInput group
\-In the flow tree, a byproduct goes into a container next to the machine that makes it
\-Dropdown at each miner, oil extractor or resource well extractor step. Every dropdown starts on Normal. A new item resets all picks to Normal, and a new amount keeps them.
\-When the flow is wider than the screen, the side scroll bar stays at the bottom of the screen at all times.  
\-One belt level dropdown at the top of the page, next to Item and How much. It starts on Mk.1.
\-Each option shows the level and both speeds, for example "Mk.1 · belt 60/min · pipe 300 m³/min".
\-An iOS-style switch "Parallel flows" next to the belt level. Off is "One flow only", and it starts off.
\-A new item or a new amount keeps the belt level and the switch.
\-Every step shows its belt load next to its output: Output per minute / Line speed, for example "45 / 60" or "75 / 300 m³".
\-One flow only, when the target is lowered: a warning at the top of the flow says
"Belt speed is not sufficient. One flow makes [Lower target] [item] per minute instead of [wanted]."
The Output line and the flow use the Lower target.
\-Parallel flows: every flow is drawn as its own tree, side by side.
\-Every flow has its own node quality dropdowns.
\-When the belt level, the switch or the amount changes the number of flows, every flow that is still there keeps its picks, and a new flow starts on Normal.
\-A new item resets all picks of all flows to Normal.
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

9. 4 Rotor per Minute on belt level Mk.1, One flow only
   TODO (Jiya): your hand calculation: find the Lower factor and the Lower target, then the machines with the Lower target.

10. 4 Rotor per Minute on belt level Mk.1, Parallel flows
   TODO (Jiya): your hand calculation: find Flows and Flow wanted, then one flow, then the totals of all flows.
