# Deep Modules

[← Schools of Code Design](../README.md) | [Next: Locality and Delayed Abstraction →](03-Locality-and-Delayed-Abstraction.md)

**In one sentence:** the enemy is complexity, and the best defense is a module that does a lot behind a simple interface.

This school comes from *A Philosophy of Software Design* (2018) by John Ousterhout, a Stanford professor who also created the Tcl language. It is the most direct rival to clean code, because it starts from the same goal and reaches opposite advice about size and comments.

## Complexity, defined

Ousterhout treats **complexity** as anything about a system's structure that makes it hard to understand or change. It has three symptoms:

| Symptom | What it feels like |
| --- | --- |
| **Change amplification** | One simple change means editing many places |
| **Cognitive load** | You must hold a lot in your head to make a change safely |
| **Unknown unknowns** | You can't tell what you need to know, so you find out from the bug report |

The third is the worst, because nothing warns you.

This gives a test for any design advice. Don't ask whether the functions are short. Ask whether the change reduces these three things.

## Deep and shallow

A **module** is anything with an interface and an implementation: a function, a class, a service. The **interface** is everything a caller must know to use it, including unwritten rules such as "call `Open` first". The interface is the module's cost to everyone else. The functionality is its benefit.

> **Not the C# keyword.** In C#, an `interface` is a type that lists methods. That is only the part of a module's interface that the compiler can check. Here the word always has the wider meaning, unless it appears in code style as `interface`.

```
   Deep module                 Shallow module

  ┌───────────┐        ┌─────────────────────────────┐
  │ interface │        │          interface          │
  ├───────────┤        ├─────────────────────────────┤
  │           │        │       implementation        │
  │ implemen- │        └─────────────────────────────┘
  │  tation   │
  │           │         Much to learn, little gained
  │           │
  └───────────┘
  Little to learn,
  much gained
```

A **deep module** has a small interface and a lot behind it. A **shallow module** has an interface nearly as complicated as what it hides, so it barely helps. A light switch is deep: one simple control hides wiring, circuits, and a power grid.

This is where the school collides with clean code. A three-line function used once is usually shallow. The reader must learn its name, its parameters, and its assumptions, and saves only three lines.

## Example: the same feature, shallow and deep

The settings text has one `key=value` per line. Real input is messy, so this sample has a value that isn't a number and a blank last line.

Shallow:

```csharp
var values = new SettingsParser().Parse("timeout=45\nretries=x\n");
var validator = new SettingsValidator();
int timeout = validator.IsValidInt(values, "timeout") ? int.Parse(values["timeout"]) : 30;
int retries = validator.IsValidInt(values, "retries") ? int.Parse(values["retries"]) : 3;
Console.WriteLine($"{timeout} {retries}");
// Output: 45 3

class SettingsParser
{
    public Dictionary<string, string> Parse(string text)
    {
        var values = new Dictionary<string, string>();
        foreach (var line in text.Split('\n'))
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2) values[parts[0].Trim()] = parts[1].Trim();
        }
        return values;
    }
}

class SettingsValidator
{
    public bool IsValidInt(Dictionary<string, string> values, string key) =>
        values.TryGetValue(key, out var text) && int.TryParse(text, out _);
}
```

Each class does one thing, but every caller has to know about both classes, the order to use them in, and the dictionary between them.

Deep:

```csharp
var settings = new Settings("timeout=45\nretries=x\n");
Console.WriteLine($"{settings.GetInt("timeout", 30)} {settings.GetInt("retries", 3)}");
// Output: 45 3

/// <summary>
/// Settings read from text with one key=value per line. Lines without '=' are
/// ignored. If a key appears more than once, the last value wins.
/// </summary>
class Settings
{
    private readonly Dictionary<string, string> _values = new();

    public Settings(string text)
    {
        foreach (var line in text.Split('\n'))
        {
            var parts = line.Split('=', 2);
            if (parts.Length == 2) _values[parts[0].Trim()] = parts[1].Trim();
        }
    }

    /// <summary>
    /// Returns the setting, or the fallback if it is missing or not a whole number.
    /// Bad values are not reported.
    /// </summary>
    public int GetInt(string key, int fallback) =>
        _values.TryGetValue(key, out var text) && int.TryParse(text, out var value) ? value : fallback;
}
```

The parsing code is the same. What changed is how much a caller must know: one class and one method. The comments cover what the signatures can't, such as which value wins when a key repeats. The text format is hidden, so it can change without touching any caller. This is **information hiding**, an idea David Parnas described in 1972: give each module a design decision to keep secret.

## The other main ideas

- **Entanglement.** If you can't understand one function without reading another, splitting them made things worse. The code is still one idea, but now it lives in two places. In the [README example](../README.md#the-disagreement-in-one-example), `RawFee` is entangled with the grace-period check.
- **Comments are part of the design.** The interface includes facts that code can't express: units, limits, what happens on bad input, why this approach was chosen. Write those down. If an interface comment is hard to write, the design may be wrong.
- **Define errors out of existence.** Choose behavior that makes the special case normal. Deleting a file that is already gone can simply succeed, because the caller's goal has been met. The `GetInt` fallback above is another example.
- **Pull complexity downward.** It is better for one implementer to suffer than for every caller to. Avoid passing a hard decision up as yet another configuration option.
- **Design it twice.** Sketch at least two different designs before choosing. The first idea is rarely the best.
- **Strategic over tactical.** *Tactical* programming does whatever makes the feature work today. *Strategic* programming spends a little extra each time to keep the design healthy.

## Where it works well

- Libraries, frameworks, and shared services, where many callers pay for a bad interface.
- Systems software such as storage, networking, and operating systems.
- Codebases that are already split into many small classes and are hard to follow.

## Criticisms

- **It relies on judgment.** "Is this module deep?" is harder to teach or check in a review than "is this function short?"
- **It can excuse sprawl.** "It's deep" is a convenient defense for a class that has simply grown too big. A deep module still needs one coherent purpose.
- **Comments need upkeep.** They only help if the team maintains them, which is exactly what Martin doubts.
- **Hidden behavior can surprise.** In the example, `retries=x` is silently ignored. That is convenient until someone loses an afternoon to a typo. The comment says so, but a comment only helps the people who read it. A design that logged a warning might be better.

> **A common misunderstanding:** this school is not in favor of long functions. It says that *length is the wrong measurement*. Split a function when the pieces make sense independently, not because it passed a line count.
