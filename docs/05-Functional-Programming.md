# Functional Programming

[← Schools of Code Design](../README.md) | [Next: CUPID →](06-CUPID.md)

**In one sentence:** build programs from functions that only compute answers and values that never change, and push everything else to the edges.

**Functional programming (FP)** is the oldest approach here. Its roots are in the **lambda calculus**, a 1930s mathematical system in which everything is a function, and the Lisp language of the late 1950s. It is a full paradigm, with its own languages such as Haskell and F#, but its ideas work in C# and most other modern languages.

## The main ideas

| Term | Meaning |
| --- | --- |
| **Side effect** | Anything a function does besides returning a value: changing a variable, writing a file, printing |
| **Pure function** | No side effects, and the same inputs always give the same output |
| **Immutable data** | Values that can't change after creation. To "change" one, you make a new one |
| **Composition** | Building bigger functions by connecting smaller ones, output to input |
| **Higher-order function** | A function that takes or returns another function, such as LINQ's `Where` and `Select` |

A pure function is like a printed multiplication table: 6 × 7 is 42 whenever you look, whoever looked before you. An impure function is like asking a shop assistant what's in stock. The answer depends on when you ask, and asking twice may give two answers.

## Why purity reduces complexity

To understand a pure function, you need its inputs and its body, and nothing else. There is no history to reconstruct. That gives practical benefits:

- Tests need no setup and no fake objects.
- Results can be cached, because the same input always gives the same output.
- Threads can share immutable data without locks, because nobody can change it.

John Hughes makes a further point in [Why Functional Programming Matters](https://www.cse.chalmers.se/~rjmh/Papers/whyfp.html). The value of FP is less in what it forbids than in what it adds: better "glue" for joining small pieces together.

## Example: functional core, imperative shell

A program with no side effects would be useless, since it could never save or display anything. The common solution is to separate the two, a pattern Gary Bernhardt named **functional core, imperative shell**:

```mermaid
flowchart LR
    I[Shell: read clock,<br/>load data] --> C[Core: pure functions<br/>make the decisions]
    C --> O[Shell: save, print, send]
```

Before, with decisions and effects mixed together:

```csharp
var loan = new Loan { Due = new DateOnly(2026, 1, 10) };
loan.Renew();
// What does this print? It depends on the day you run it.

class Loan
{
    public DateOnly Due;

    public void Renew()
    {
        if (DateOnly.FromDateTime(DateTime.Now) > Due)
            Console.WriteLine("Too late to renew");
        else
            Due = Due.AddDays(14);
    }
}
```

After:

```csharp
// Shell: supplies the date, then acts on the result.
// (A real program would read the clock here.)
var loan = new Loan(Due: new DateOnly(2026, 1, 10));
var today = new DateOnly(2026, 1, 8);

var renewed = Renew(loan, today);
Console.WriteLine(renewed is null ? "Too late to renew" : $"Due {renewed.Due:yyyy-MM-dd}");
Console.WriteLine($"Original still {loan.Due:yyyy-MM-dd}");
// Output:
// Due 2026-01-24
// Original still 2026-01-10

// Core: pure. Returns the renewed loan, or null if it is overdue.
static Loan? Renew(Loan loan, DateOnly today) =>
    today > loan.Due ? null : loan with { Due = loan.Due.AddDays(14) };

record Loan(DateOnly Due);
```

The date is now an input, so a test can use any date it likes. The original loan is untouched, so other code holding it gets no surprise. The return type `Loan?` also tells the caller that renewal can fail, which `void Renew()` hid.

## How it relates to the other schools

- **Clean code** also likes small functions and few side effects. The difference is the tool: clean code uses objects that guard their state, and FP tries not to have changing state at all.
- **Deep modules** fits well. A pure function's interface is honest, because the signature shows everything that goes in and comes out.
- **Data-oriented design** agrees that programs transform data, and separates data from behavior in the same way. They part ways on memory: DOD often updates arrays in place for speed, while FP makes new values.

## Where it works well

- Rules, calculations, validation, and data pipelines.
- Concurrent code.
- Anywhere bugs come from "who changed this?"

## Criticisms

- **Unfamiliarity.** Some ideas take time to learn, such as **monads**, a pattern for chaining steps that may fail, wait, or carry extra information. A dense chain of functions can be as unreadable as any tangled loop.
- **Allocation.** New values cost memory and time, which matters in hot loops.
- **Friction in some places.** Highly interactive or stateful programs can need extra machinery to stay pure.
- **Going against the language.** Heavy FP in a team or language that isn't used to it reads as foreign. That is the "idiomatic" concern in [CUPID](06-CUPID.md).
