# Schools of Code Design

A guide to clean code, its main alternatives, and how to choose between them.

## What this is about

Ask two experienced programmers to edit the same essay and they will both fix the typos, but one may split every long paragraph while the other leaves them whole. Code is the same. Everyone wants code that is easy to understand and change, but there are several well-developed schools of thought on how to get there, and they give conflicting advice.

The best known is **clean code**: the style popularized by Robert C. Martin's 2008 book of that name. It is so widely taught that its rules are often mistaken for facts. They are one set of answers to a question with several good answers.

### The disagreement in one example

A library charges $0.25 per day for a late book, after a 3-day grace period, up to $10. Here are two ways to write it.

**Many small, named functions** (clean code):

```csharp
Console.WriteLine(LateFee(13));
// Output: 2.50

const int GraceDays = 3;
const decimal FeePerDay = 0.25m;
const decimal MaximumFee = 10m;

static decimal LateFee(int daysLate) =>
    IsWithinGracePeriod(daysLate) ? 0m : CapFee(RawFee(daysLate));

static bool IsWithinGracePeriod(int daysLate) => daysLate <= GraceDays;
static decimal RawFee(int daysLate) => (daysLate - GraceDays) * FeePerDay;
static decimal CapFee(decimal fee) => Math.Min(fee, MaximumFee);
```

**One function with a comment** (deep modules):

```csharp
Console.WriteLine(LateFee(13));
// Output: 2.50

// Returns the fee in dollars. The grace days are always free, so a book
// that is 4 days late is charged for 1 day, not 4.
static decimal LateFee(int daysLate)
{
    const int graceDays = 3;
    const decimal feePerDay = 0.25m;
    const decimal maximumFee = 10m;

    if (daysLate <= graceDays) return 0m;
    return Math.Min((daysLate - graceDays) * feePerDay, maximumFee);
}
```

Both are correct. The first reads almost like a sentence, and each rule has a name. The second shows the whole policy in one place, and its comment settles a question the rules leave open: does the grace period still count once you miss it? Notice that `RawFee` in the first version gives a negative answer for `daysLate = 1`: it only works because `LateFee` checks the grace period first. Is that a small price for readable names, or a sign that the pieces should never have been separated? The schools in this guide answer differently.

### Why there is more than one school

Each one grew out of a different kind of pain:

| School | The pain it responds to |
| --- | --- |
| Clean code | Long, tangled functions with unclear names that nobody dares to change |
| Deep modules | Systems split into so many small pieces that no piece makes sense alone |
| Locality of behavior | Having to open ten files to learn what one button does |
| Delayed abstraction | Shared helpers full of flags and special cases, built too early |
| Data-oriented design | Programs that waste most of the hardware's speed |
| Functional programming | Bugs caused by state that changes when you don't expect it |
| CUPID | Design principles applied as rigid rules |

They are not all the same kind of thing. Functional programming is a true **programming paradigm**, a basic model of what a program is made of. The others are closer to **design philosophies**: ways to make choices within whatever paradigm you use. That is why many of them can be combined.

## Where to start

Read pages 1 and 2 first. They are the two sides of the central debate. After that, read 3 to 6 in any order, or skip to the comparisons.

**The schools**

1. [Clean Code](docs/01-Clean-Code.md): small functions, expressive names, and polymorphism
2. [Deep Modules](docs/02-Deep-Modules.md): simple interfaces that hide a lot, and why comments matter
3. [Locality and Delayed Abstraction](docs/03-Locality-and-Delayed-Abstraction.md): keep behavior visible, and tolerate some duplication
4. [Data-Oriented Design](docs/04-Data-Oriented-Design.md): start from the data and the hardware
5. [Functional Programming](docs/05-Functional-Programming.md): pure functions and immutable data
6. [CUPID](docs/06-CUPID.md): properties to aim for instead of rules to follow

**The comparisons**

7. [One Problem, Four Ways](docs/07-One-Problem-Four-Ways.md): the same feature in four styles, then the same change made to each
8. [Comparing and Choosing](docs/08-Comparing-and-Choosing.md): summary tables, the real conflicts, and which approach fits which situation

**Short on time?** Read page 1, page 2, and page 8.

## About the examples

Examples are in C#, apart from one in HTML and JavaScript. Each C# block is a complete program. Save it as `example.cs` and run `dotnet run example.cs` (.NET 10 or later). The timings on page 4 come from [benchmarks/layout-and-dispatch.cs](benchmarks/layout-and-dispatch.cs), which you can run the same way.
