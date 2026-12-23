# Data-Oriented Design

[← Schools of Code Design](../README.md) | [Next: Functional Programming →](05-Functional-Programming.md)

**In one sentence:** a program exists to turn some data into other data, so design around the real data and the hardware that processes it.

**Data-oriented design (DOD)** comes from game development, where a frame must be finished in about 16 milliseconds. Mike Acton's CppCon 2014 talk, [Data-Oriented Design and C++](https://www.youtube.com/watch?v=rX0ItVEVjHc), made it widely known. Casey Muratori brought the argument directly to clean code in 2023 with [*"Clean" Code, Horrible Performance*](https://www.computerenhance.com/p/clean-code-horrible-performance).

## The main ideas

- **Understand the data first.** How much is there? Which fields are used together? What is the most common case? Without those answers, you don't yet understand the problem.
- **Design for many, not one.** If there is one of something, there are usually thousands. Write the code that processes the batch.
- **Solve the problem you have.** Generality you might need someday has a cost today.
- **Hardware is part of the problem.** The code runs on a real machine, and the machine has strong preferences.

## Why layout matters: the cache

A processor can do arithmetic far faster than it can fetch data from main memory. To hide the gap, it keeps recently used memory in a small, fast store called the **cache**. Memory moves into the cache in fixed blocks called **cache lines**, commonly 64 bytes.

Think of a cook whose ingredients are in a warehouse. Each trip brings back one crate. If the crate is full of what the recipe needs, the trip was worthwhile. If it holds one onion and a lot of unrelated items, the cook spends the day walking.

Suppose each product takes 64 bytes, and you need to add up the 4-byte prices:

```
Array of structs: each cache line holds one product, so one price
[price|name|stock|weight|......] [price|name|stock|weight|......]
 ^^^^^                            ^^^^^

Struct of arrays: each cache line holds sixteen prices
[price|price|price|price|price|price|price|price|...]
 ^^^^^ ^^^^^ ^^^^^ ^^^^^ ^^^^^ ^^^^^ ^^^^^ ^^^^^
```

An **array of structs** keeps each item's fields together. A **struct of arrays** keeps each *field* together:

```csharp
var products = new Products(
    PriceInCents: [250, 1000, 499],
    Stock:        [10, 0, 3]);

int total = 0;
foreach (int price in products.PriceInCents)
    total += price;

Console.WriteLine(total);
// Output: 1749

// Product number i is PriceInCents[i] and Stock[i].
record Products(int[] PriceInCents, int[] Stock);
```

To see the effect, this guide includes [a small benchmark](../benchmarks/layout-and-dispatch.cs) that sums one field across 2 million items in C# on .NET 10:

| Layout | Median time |
| --- | --- |
| Array of class objects, about 64 bytes each | about 14 ms |
| Array of 64-byte structs | about 11 ms |
| Separate array of prices | about 1.6 ms |

The arithmetic is the same each time. Only the layout changed. These numbers come from one simple test on one cloud machine. Expect the direction to hold for large sequential scans, not the exact ratio. For a few hundred items that already fit in the cache, there may be little difference.

## The clash with clean code

In [Clean Code](01-Clean-Code.md#example-polymorphism-instead-of-switch), each shape is an object with its own `Area` method. The data-oriented version puts the data in one plain struct and the operation in one `switch`:

```csharp
Shape[] shapes = [new(Kind.Square, 2, 2), new(Kind.Rectangle, 2, 3), new(Kind.Triangle, 2, 3)];

float total = 0;
foreach (var shape in shapes)
    total += Area(shape);

Console.WriteLine(total);
// Output: 13

static float Area(Shape s) => s.Kind switch
{
    // A square is stored with equal width and height, so it can share the rectangle's formula.
    Kind.Square or Kind.Rectangle => s.Width * s.Height,
    Kind.Triangle                 => 0.5f * s.Width * s.Height,
    _ => throw new ArgumentOutOfRangeException(nameof(s)),
};

enum Kind { Square, Rectangle, Triangle }
record struct Shape(Kind Kind, float Width, float Height);
```

Two costs are gone. The shapes sit next to each other in memory instead of being separate objects, and there are no **virtual calls** (calls whose target is looked up at run time, which are harder for the compiler to optimize).

In Muratori's C++ test, the class version took about 35 **cycles** per shape (a cycle is one tick of the processor's clock) and the `switch` about 24, roughly 1.5 times faster. The bigger win came next. With every formula visible side by side, he saw that they all share the form `coefficient × width × height`. Replacing the `switch` with a table of coefficients brought it down to between 3 and 3.5 cycles. That is about 10 times faster than the class version, and about 7 times faster than the `switch`. That pattern is hard to notice when each formula lives in a different class.

The benchmark in this guide repeats the first step in C# with 2 million shapes. Virtual calls took about 21 ms and the `switch` about 10 ms. The ratio differs from Muratori's because the language, machine, and test are different, but the direction is the same.

## Where it works well

- Games, simulations, graphics, audio, and video.
- Databases, analytics, and other work over large collections.
- Any **hot path** (code that runs so often that its speed matters) that measurement has shown to be slow.

## Criticisms

- **Most code isn't the hot path.** If a request spends 50 ms waiting for a database, saving 10 cycles per object changes nothing a user can notice.
- **Less protection.** Parallel arrays can fall out of step, and plain data does not enforce its own rules the way an object can.
- **Small benchmarks exaggerate.** A loop that only computes areas shows overhead at its worst. Real programs do more work per call.

> **A common misunderstanding:** DOD is not the same as last-minute optimization. Memory layout is hard to change once the whole program depends on it, so DOD asks you to think about it at design time. Its other lesson has nothing to do with speed: look at the actual data before inventing a structure for it.
