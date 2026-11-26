namespace FactoryCalculator.Core.Models;

using FactoryCalculator.Core.Enums;

// Week 6 (#27, shape added by Claude for the page): the user picked a node quality in the dropdown of one step.
// FlowStep sends it up to Home (through FlowBranch). Step is the step of the dropdown, Quality is the new pick.
public record QualityPick(Step Step, NodeQuality Quality);
