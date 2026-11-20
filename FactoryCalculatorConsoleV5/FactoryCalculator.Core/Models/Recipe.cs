namespace FactoryCalculator.Core.Models;
using FactoryCalculator.Core.Enums;

// Week 5 (shape changed by Claude so the tests compile): one input became a list of inputs. An ore has an empty list.
// Old: public record Recipe(Item Output, Machine Machine, double OutputPerMinute, Item? Input, double InputPerMinute);
public record Recipe(Item Output, Machine Machine, double OutputPerMinute, List<RecipeInput> Inputs);
