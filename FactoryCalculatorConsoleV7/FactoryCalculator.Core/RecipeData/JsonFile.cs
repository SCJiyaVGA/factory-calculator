namespace FactoryCalculator.Core.RecipeData;

using FactoryCalculator.Core.Enums;
using FactoryCalculator.Core.Models;

// STUB (shape only): written by Claude in week 7 (#32), on Jiya's ask.
// These records look EXACTLY like recipes.json, so JsonSerializer can read the file into them by itself.
// They are only used inside Recipes.Parse: Parse reads the text into a JsonFile, then turns every JsonRecipe
// into a real Recipe (the item ids become the Item objects from the list). Nobody else needs them.
// Each value has the same name as its key in the JSON ("itemId" -> ItemId), big or small letters do not matter.
// Tests: RecipesTests (Parse_...)

// The whole file: { "items": [...], "recipes": [...] }
// An item in the file already looks like the Item record (id, name, type, group), so it needs no helper.
public record JsonFile(List<Item> Items, List<JsonRecipe> Recipes);

// One recipe as it is written in the file: { "id": ..., "machine": ..., "inputs": [...], "outputs": [...] }
public record JsonRecipe(Guid Id, Machine Machine, List<JsonAmount> Inputs, List<JsonAmount> Outputs);

// One input or output as it is written in the file: { "itemId": ..., "perMinute": ... }
// Only the id of the item: Parse finds the Item with this id in the item list.
public record JsonAmount(Guid ItemId, double PerMinute);
