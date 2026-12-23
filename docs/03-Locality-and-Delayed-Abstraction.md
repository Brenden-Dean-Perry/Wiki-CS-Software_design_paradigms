# Locality and Delayed Abstraction

[← Schools of Code Design](../README.md) | [Next: Data-Oriented Design →](04-Data-Oriented-Design.md)

**In one sentence:** keep behavior where people can see it, and don't combine similar code until you understand what it has in common.

These are two separate ideas from different people. They share a page because they push the same way: against moving code somewhere else too soon.

## Part 1: Locality of behavior

**Locality of behavior (LoB)** says that you should be able to tell what a piece of code does by looking at that piece of code. Carson Gross, creator of the htmx library, [named it in 2020](https://htmx.org/essays/locality-of-behaviour/), building on an older observation by Richard Gabriel that locality is what makes code easy to maintain.

Compare two ways to give a button behavior:

```html
<!-- Low locality: nothing here says that the button does anything -->
<button id="save">Save</button>
```

```javascript
// In another file, somewhere:
document.querySelector("#save").addEventListener("click", () => {
  fetch("/save", { method: "POST" });
});
```

```html
<!-- High locality: the behavior is visible on the element (htmx) -->
<button hx-post="/save">Save</button>
```

In the first version, someone who renames the `id` breaks the page, and nothing in the HTML warned them. In [Ousterhout's terms](02-Deep-Modules.md#complexity-defined), that is an unknown unknown.

**Clarification:** LoB does not mean writing everything inline. It separates *invoking* behavior from *implementing* it. `hx-post` shows that a click sends a POST request. The code that sends it is still hidden in the library. Calling a well-named function is good locality too. An event handler attached from far away is not.

LoB conflicts with **separation of concerns**, the principle of grouping code by technical kind (all HTML here, all JavaScript there). LoB groups by feature instead. Gross presents it as something to balance against other principles, not an absolute.

## Part 2: Delayed abstraction

An **abstraction** here means shared code that replaces several similar pieces. DRY says to remove duplication. This school adds: *not yet*.

| Name | The advice |
| --- | --- |
| **Rule of three** | Copying once is fine. Refactor at the third occurrence. (Popularized by Martin Fowler's *Refactoring*, credited to Don Roberts) |
| **WET** | "Write everything twice": a joking reply to DRY with the same meaning |
| **AHA** | "Avoid hasty abstractions": wait until the common part is obvious. ([Kent C. Dodds](https://kentcdodds.com/blog/aha-programming), who credits Cher Scarlett for the name) |
| **The wrong abstraction** | Duplication costs far less than a bad abstraction. ([Sandi Metz](https://sandimetz.com/blog/2016/1/20/the-wrong-abstraction)) |

### How a good helper goes bad

Metz's argument is about what happens over time:

```mermaid
flowchart TD
    A[Two pieces of code look alike] --> B[Someone extracts a shared function]
    B --> C[A new caller needs something slightly different]
    C --> D[Someone adds a parameter and an if]
    D --> C
    D --> E[Nobody can safely change the function]
    E --> F[Fix: copy it back into each caller,<br/>delete what each one doesn't use]
```

Each step is reasonable on its own. The loop continues because existing code feels like an investment worth protecting, even once it no longer fits.

### Example

After a few trips around the loop:

```csharp
Console.WriteLine(BuildMessage("Ana", isReceipt: true, isReminder: false, amount: 20m, days: 0));
Console.WriteLine(BuildMessage("Ben", isReceipt: false, isReminder: true, amount: 0m, days: 3));
// Output:
// Hi Ana, thanks for your payment of $20.
// Hi Ben, your book is due in 3 days.

static string BuildMessage(string name, bool isReceipt, bool isReminder, decimal amount, int days)
{
    var message = $"Hi {name}, ";
    if (isReceipt) message += $"thanks for your payment of ${amount}.";
    if (isReminder) message += $"your book is due in {days} days.";
    return message;
}
```

The callers pass values that mean nothing to them, and nothing stops someone from setting both flags. After undoing the abstraction:

```csharp
Console.WriteLine(Receipt("Ana", 20m));
Console.WriteLine(Reminder("Ben", 3));
// Output:
// Hi Ana, thanks for your payment of $20.
// Hi Ben, your book is due in 3 days.

static string Receipt(string name, decimal amount) =>
    $"Hi {name}, thanks for your payment of ${amount}.";

static string Reminder(string name, int days) =>
    $"Hi {name}, your book is due in {days} days.";
```

`Hi {name},` now appears twice. That is cheap, and each message can change without risk to the other.

### Which duplication is dangerous?

Looking alike is not the test. Ask: **if one copy changes, must the other change too?**

| Code | Must they change together? | What to do |
| --- | --- | --- |
| The sales tax rate, written in checkout and in invoicing | Yes. If they differ, it is a bug | Combine now, even with only two copies |
| Two web forms that both have a name and an email field | No. They will grow apart | Leave them alone |

This is closer to what DRY meant originally. Andy Hunt and Dave Thomas defined it in *The Pragmatic Programmer* as avoiding duplicate *knowledge*, not duplicate text.

## Where it works well

- Early-stage products and prototypes, where requirements are still moving.
- User interfaces, where screens look alike at first and then diverge.
- Handling a shared function that has collected flags.

## Criticisms

- **Duplicated bugs.** A fix applied to one copy is easily missed in the others.
- **Counting is a crude guide.** Two copies of a tax rule are already too many, and five similar-looking forms may be fine.
- **"Later" may never come.** Delaying an abstraction works only if someone returns to it.
- **Locality has limits.** *Cross-cutting* behavior, which many unrelated features need in the same way, such as logging or security, usually belongs in one central place, even though that makes it less visible.
