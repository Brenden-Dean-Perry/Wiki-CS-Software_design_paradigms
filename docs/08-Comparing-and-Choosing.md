# Comparing and Choosing

[← Schools of Code Design](../README.md) | [Back to the start: Clean Code →](01-Clean-Code.md)

## The schools at a glance

| School | Main enemy | Main tool | Best fit | Fails by |
| --- | --- | --- | --- | --- |
| [Clean code](01-Clean-Code.md) | Unreadable, tangled code | Small named functions | Long-lived business software | Splitting too much |
| [Deep modules](02-Deep-Modules.md) | Complexity | Simple interfaces that hide a lot | Libraries and systems | Modules that sprawl |
| [Locality](03-Locality-and-Delayed-Abstraction.md#part-1-locality-of-behavior) | Behavior hidden far away | Keep it visible where it's used | User interfaces | Mixing in too much detail |
| [Delayed abstraction](03-Locality-and-Delayed-Abstraction.md#part-2-delayed-abstraction) | Wrong shared code | Tolerate duplication for now | Changing requirements | Copies that drift apart |
| [Data-oriented](04-Data-Oriented-Design.md) | Wasted hardware | Data layout and batches | Games, large data | Effort where speed doesn't matter |
| [Functional](05-Functional-Programming.md) | Changing state | Pure functions, immutable values | Rules, pipelines, concurrency | Cleverness and unfamiliarity |
| [CUPID](06-CUPID.md) | Rules followed blindly | Shared goals | Reviews, mixed codebases | Vagueness |

## Where they disagree

Entries marked * are this guide's inference from a school's general ideas, not something its authors are known to have said in those terms. A dash means the school takes no clear position, which is not the same as being opposed.

**Writing functions**

| School | Function size | Comments | Duplication |
| --- | --- | --- | --- |
| Clean code | A few lines | A fallback | Remove it |
| Deep modules | One coherent job, whatever the length | Essential | Remove it if the shared code is deep* |
| Locality and delayed abstraction | Enough to see the behavior* | – | Wait until the pattern is clear |
| Data-oriented | Whatever suits the batch* | – | Usually remove it, unless copying is faster |
| Functional | Small, then composed | Let types say it first* | Extract functions freely* |

**Organizing behavior and data**

| School | `switch` or polymorphism | Where state lives |
| --- | --- | --- |
| Clean code | Polymorphism | Inside objects |
| Deep modules | Whichever gives the simpler interface* | Hidden in the module |
| Locality and delayed abstraction | Whichever is easier to see* | Near where it's used* |
| Data-oriented | `switch`, or a table | In plain arrays |
| Functional | `switch`, as pattern matching | At the edges |

[CUPID](06-CUPID.md) is not listed because it sets goals rather than answering these questions.

### The three conflicts that matter most

**1. Split or keep together?** Clean code fears the function that does too much. Deep modules fears the function that means nothing alone. A test that respects both: *can someone understand and use this piece without reading its neighbors?* If yes, splitting helps. If no, you have only moved the complexity.

**2. Names or comments?** Much of this conflict disappears once you ask what kind of information it is. *What* the code does belongs in names. *Why*, and what callers must know, usually needs sentences. The remaining dispute is about trust: whether a team will keep its comments accurate.

**3. Easy to extend, or fast and visible?** Polymorphism makes new types cheap. A `switch` makes new operations cheap, keeps the logic in one place, and is often faster. Ask which kind of change you actually expect. See the [expression problem](01-Clean-Code.md#example-polymorphism-instead-of-switch).

### The debate between Martin and Ousterhout

Between September 2024 and February 2025, the two authors [argued it out in writing](https://github.com/johnousterhout/aposd-vs-clean-code). It is a rare chance to see the sides answer each other directly.

| Topic | Robert Martin | John Ousterhout | Common ground |
| --- | --- | --- | --- |
| Function length | Would rather split too far, since it is easy to undo | Splitting too far causes entanglement | Over-splitting is possible, and the book's `PrimeGenerator` example suffers from it |
| Comments | A necessary evil, often misleading | Missing ones cost far more time than wrong ones | Some facts can't be expressed in code |
| TDD | Keeps cycles short and enables refactoring | Works in steps too small for design. Prefers to design first, then code, then test | Unit tests are essential |

They also agreed that there was no data to settle the TDD question. That is worth remembering for this whole subject: most of the advice comes from experience and argument, not controlled studies.

## What they agree on

- Code should be written for the person who reads it next.
- Good names matter.
- Consistency within a codebase beats any one person's preference.
- Unnecessary complexity is the thing to fight.
- Design needs continuing attention. It isn't finished in the first draft.

If you do these well, the choice of school matters less.

## Choosing by situation

These are starting points based on the strengths and weaknesses in this guide, not proven rules.

| Your situation | Lean toward | Why |
| --- | --- | --- |
| Large business app, changing team | Clean code, with interface comments | Shared, teachable habits |
| Library or API used by others | Deep modules | Every caller pays for a complicated interface |
| Prototype or new product | Delayed abstraction | You don't know yet what will be common |
| Web front end | Locality | Features change as a unit |
| Game, simulation, or large data processing | Data-oriented | Memory layout can matter more than the arithmetic |
| Complicated rules or calculations | Functional core | Easy to test and reason about |
| Messy legacy code | Clean code first, then deep modules | Name the pieces, then regroup them behind better interfaces |
| Existing codebase with its own style | That style | Consistency wins |

## Combining them

Different parts of one system can follow different schools. A reasonable setup for a typical application:

1. **Overall structure:** domain-based folders (CUPID), with each module deep.
2. **Business rules:** a functional core.
3. **User interface:** locality of behavior.
4. **Measured hot paths:** data-oriented, hidden behind a simple interface.
5. **Everywhere:** clear names, and patience before abstracting.

What doesn't work is mixing styles at random within one module. The reader then has to work out which rules apply on every line.

## Questions for a design or code review

These come from different schools, and are useful whichever you prefer:

1. Can I understand this without opening another file? *(locality)*
2. Does this interface hide more than it demands? *(deep modules)*
3. If one copy changes, must the other? *(delayed abstraction)*
4. What can this function change besides its return value? *(functional)*
5. How many of these will there be at run time? *(data-oriented)*
6. Would an expert in the problem recognize these names? *(CUPID, clean code)*
7. Which change is most likely next, and does this make it easy? *(all of them)*

## Further reading

| Source | Why read it |
| --- | --- |
| Robert C. Martin, *Clean Code*, 2nd ed. (2025) | The main text. Includes the Ousterhout debate as an appendix |
| John Ousterhout, *A Philosophy of Software Design* | Short, and the best counterweight |
| [The Martin and Ousterhout debate](https://github.com/johnousterhout/aposd-vs-clean-code) | Both sides at their best, free online |
| [Locality of Behaviour](https://htmx.org/essays/locality-of-behaviour/), Carson Gross | A few minutes' read |
| [The Wrong Abstraction](https://sandimetz.com/blog/2016/1/20/the-wrong-abstraction), Sandi Metz | A few minutes' read, and it will change how you see flags |
| [Data-Oriented Design and C++](https://www.youtube.com/watch?v=rX0ItVEVjHc), Mike Acton | The talk that spread the idea |
| [*"Clean" Code, Horrible Performance*](https://www.computerenhance.com/p/clean-code-horrible-performance), Casey Muratori | The performance case, with measurements |
| [Why Functional Programming Matters](https://www.cse.chalmers.se/~rjmh/Papers/whyfp.html), John Hughes | The classic argument for FP |
| [Boundaries](https://www.destroyallsoftware.com/talks/boundaries), Gary Bernhardt | Functional core, imperative shell |
| [CUPID: for joyful coding](https://dannorth.net/blog/cupid-for-joyful-coding/), Daniel Terhorst-North | Properties instead of principles |
