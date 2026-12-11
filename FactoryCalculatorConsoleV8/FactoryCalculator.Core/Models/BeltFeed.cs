namespace FactoryCalculator.Core.Models;

// Week 8 (#38, shape added by Claude): one input on a main belt (Spec.md, Manifold).
// An input is one Miner step of one flow: one place where a flow needs that ore.
//   Flow        which flow: 0 is flow 1, 1 is flow 2 (the same numbers as qualitiesPerFlow on the page).
//   StepNumber  the place of that Miner step in the Steps of its flow (the order of Calculate).
//   PerMinute   the ore this input takes off the main belt: the OutputPerMinute of that Miner step.
// The Feeds of one main belt are in belt order: the first one has Splitter 1, the last one takes the end of the belt.
// Example 13 (100 Screw on Mk.1): new BeltFeed(0, 3, 12.5) and new BeltFeed(1, 3, 12.5).
// Tests: ManifoldTests
public record BeltFeed(int Flow, int StepNumber, double PerMinute);
