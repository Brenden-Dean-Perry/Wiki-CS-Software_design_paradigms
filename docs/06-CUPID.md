# CUPID

[← Schools of Code Design](../README.md) | [Next: One Problem, Four Ways →](07-One-Problem-Four-Ways.md)

**In one sentence:** instead of asking whether code follows the rules, ask how far it has the qualities that make code a joy to work with.

CUPID was proposed by Daniel Terhorst-North (also known as Dan North) as an answer to [SOLID](01-Clean-Code.md#the-main-ideas). He presented it in 2021 and published the full article, [CUPID: for joyful coding](https://dannorth.net/blog/cupid-for-joyful-coding/), in 2022.

## The five properties

| Letter | Property | Ask yourself |
| --- | --- | --- |
| C | **Composable** | Is it easy to use with other things? Does it have a small interface and few dependencies? |
| U | **Unix philosophy** | Does it do one thing well? |
| P | **Predictable** | Does it do what it looks like it does, every time? Can you tell what it is doing when it runs? |
| I | **Idiomatic** | Does it feel natural to someone who knows this language and this team's style? |
| D | **Domain-based** | Do its names and structure match the problem, in the language of the people who have it? |

## Properties, not principles

This is the real difference from SOLID. A **principle** works like a rule: you comply or you don't. A **property** is a quality that code has *to some degree*, so there is always a direction to improve in.

Compare "be fit" with "run 5 km every day". The rule is easier to check. The quality still makes sense on the day the rule doesn't.

| | SOLID | CUPID |
| --- | --- | --- |
| Form | Principles to follow | Properties to move toward |
| Scope | Mostly object-oriented classes | Any code, in any paradigm |
| Main viewpoint | The structure of the code | The person working with the code |
| Failure mode | Applied mechanically | Too vague to settle an argument |

"Do one thing" shows the difference in viewpoint. SOLID's single responsibility principle looks from the inside: how many reasons does this class have to change? The Unix philosophy looks from the outside: does this tool have one clear use?

## Example: domain-based and predictable

```csharp
Console.WriteLine(Check("2026-01-10", "2026-01-15", 1));
// Output: 5

static int Check(string a, string b, int mode) =>
    mode == 1 ? Math.Max(0, DateTime.Parse(b).Subtract(DateTime.Parse(a)).Days) : 0;
```

This is short and correct, but a librarian couldn't tell you what it is for. Neither could the next developer.

```csharp
var loan = new Loan(Due: new DateOnly(2026, 1, 10));
Console.WriteLine(loan.DaysOverdue(on: new DateOnly(2026, 1, 15)));
// Output: 5

record Loan(DateOnly Due)
{
    public int DaysOverdue(DateOnly on) => Math.Max(0, on.DayNumber - Due.DayNumber);
}
```

- **Domain-based:** `Loan`, `Due`, and `DaysOverdue` are the library's own words.
- **Predictable:** there is no `mode` that silently turns the answer into 0, and no text that might not be a date. For valid input, both versions give the same result.
- **Idiomatic:** it uses a `record` and `DateOnly`, as a C# developer would expect.

Domain-based applies to folders too. Top-level folders named `Loans`, `Members`, and `Catalog` say more about a system than `Models`, `Views`, and `Controllers`, which could belong to any application.

## Where it works well

- Code reviews, as questions that start a conversation.
- Codebases that mix paradigms or languages, where SOLID's class-based advice doesn't fit.
- Teams that already have experience and want shared vocabulary rather than instructions.

## Criticisms

- **Little concrete guidance.** A beginner told to make code "predictable" still needs to learn how. The other schools supply techniques, and CUPID mostly supplies goals.
- **No tie-breaker.** When composable and idiomatic pull in different directions, it doesn't say which should win.
- **Overlap.** Many clean code supporters would say they already want all five.

Because it describes goals rather than methods, CUPID can sit on top of any other school in this guide.
