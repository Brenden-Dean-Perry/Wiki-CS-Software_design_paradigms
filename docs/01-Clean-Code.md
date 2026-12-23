# Clean Code

[← Schools of Code Design](../README.md) | [Next: Deep Modules →](02-Deep-Modules.md)

**In one sentence:** code is read far more often than it is written, so make it read like well-written prose, using small functions and names that explain themselves.

"Clean code" can mean any code that is pleasant to work with. In this guide it means the specific style taught by Robert C. Martin ("Uncle Bob") in *Clean Code* (2008; second edition 2025).

## The main ideas

| Idea | What it means |
| --- | --- |
| **Small functions** | Keep functions to a few lines, and extract pieces until you can't usefully extract more |
| **Do one thing** | Each function has a single job, at a single level of detail |
| **The stepdown rule** | Order functions so the file reads from the big picture down to the details |
| **Expressive names over comments** | If code needs a comment, first try to rewrite it so that it doesn't |
| **DRY** | "Don't repeat yourself": each piece of knowledge lives in one place |
| **Polymorphism over `switch`** | Let each type supply its own behavior, rather than checking types all over the code |
| **Test-driven development (TDD)** | Write a failing test, make it pass, then clean up, in very short cycles |

Clean code is usually taught together with **SOLID**, five principles for object-oriented design that Martin also promoted:

| Letter | Principle | In plain words |
| --- | --- | --- |
| S | Single responsibility | A class should have one reason to change |
| O | Open/closed | Add behavior by adding code, not by editing working code |
| L | Liskov substitution | A subtype must work anywhere its base type does |
| I | Interface segregation | Don't make callers depend on methods they don't use |
| D | Dependency inversion | Depend on abstractions, not on concrete details |

## Example: extract and name

Before:

```csharp
Console.WriteLine(CanBorrow(19, 2, 0m));
// Output: True

static bool CanBorrow(int age, int booksOut, decimal fees)
{
    // must be an adult with room on the card and no big debt
    return age >= 18 && booksOut < 5 && fees < 10m;
}
```

After:

```csharp
Console.WriteLine(new Member(19, 2, 0m).CanBorrow);
// Output: True

record Member(int Age, int BooksOut, decimal Fees)
{
    public bool CanBorrow => IsAdult && HasRoomOnCard && IsInGoodStanding;

    private bool IsAdult => Age >= 18;
    private bool HasRoomOnCard => BooksOut < 5;
    private bool IsInGoodStanding => Fees < 10m;
}
```

The comment is gone because the names carry the same information, and the compiler keeps those names attached to the code they describe. A comment can go out of date without anything breaking.

## Example: polymorphism instead of `switch`

**Polymorphism** means that code can call the same method on different types and get each type's own behavior.

```csharp
Shape[] shapes = [new Square(2), new Rectangle(2, 3)];
foreach (var shape in shapes)
    Console.WriteLine(shape.Area());
// Output:
// 4
// 6

abstract record Shape { public abstract double Area(); }

record Square(double Side) : Shape
{
    public override double Area() => Side * Side;
}

record Rectangle(double Width, double Height) : Shape
{
    public override double Area() => Width * Height;
}
```

To add a `Triangle`, you write one new type and leave the loop alone. That is the open/closed principle at work.

There is a cost in the other direction. To add a new *operation*, such as `Perimeter`, you must edit every type. With a `switch`, it is the reverse: new operations are easy, and new types mean finding every `switch`. This trade-off is called the **expression problem**. Clean code generally bets that new types are the more common change.

## Where it works well

- Business applications with many rules, long lifetimes, and changing teams.
- Rescuing legacy code. Extracting and naming pieces of a 500-line function is often the best first step.
- Teams that need shared habits. The advice is concrete enough to teach and review.

## Criticisms

- **Over-splitting.** Many tiny functions can force the reader to jump around and rebuild the whole picture in their head. This is the main argument of [Deep Modules](02-Deep-Modules.md).
- **Too little trust in comments.** Names can say *what* code does. They rarely have room for *why*, or for the units, limits, and assumptions a caller needs.
- **Performance.** Clean code adds **indirection**: steps between asking for something and the code that does it, such as a call through an interface. Indirection and scattered objects can slow down **hot paths**, the small parts of a program that run most often. See [Data-Oriented Design](04-Data-Oriented-Design.md).
- **Heuristics taught as laws.** Some of this is the audience's doing. In his [written debate with John Ousterhout](https://github.com/johnousterhout/aposd-vs-clean-code), Martin says that the book's 2-to-4-line functions described one program he admired, and that he offers such limits as guidance rather than rules.

> **A common misunderstanding:** clean code does not say "never write comments". Martin accepts legal notices, warnings, and explanations of intent. His position is that a comment is a fallback for when code can't be made clear enough.
