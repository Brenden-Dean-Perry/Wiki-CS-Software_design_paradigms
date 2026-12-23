# One Problem, Four Ways

[← Schools of Code Design](../README.md) | [Next: Comparing and Choosing →](08-Comparing-and-Choosing.md)

The schools are easiest to compare when they solve the same problem. Here is a small one.

**The rules for pricing an order:**

1. The subtotal is the sum of price × quantity.
2. Members get 10% off if the subtotal is $100 or more.
3. Shipping is $5, or free if the total *after the discount* is $100 or more.

**The test orders:**

| Order | Subtotal | After discount | Shipping | Total | What it tests |
| --- | --- | --- | --- | --- | --- |
| Member, 2 × $60 | 120 | 108 | 0 | **108** | Discount and free shipping |
| Guest, 2 × $20 | 40 | 40 | 5 | **45** | Neither |
| Member, 1 × $100 | 100 | 90 | 5 | **95** | The discount costs them free shipping |
| Member, 2 × $40 | 80 | 80 | 5 | **85** | Too small for the discount |
| Guest, 1 × $100 | 100 | 100 | 0 | **100** | Exactly at the free shipping limit |

The third order is the interesting one. It shows that rules 2 and 3 must run in the right order.

Every version below gives these five totals, and each one aims to be a fair example of its school. [Locality](03-Locality-and-Delayed-Abstraction.md) and [CUPID](06-CUPID.md) don't get their own versions, because they would shape these four rather than replace them.

## Version 1: Clean code

```csharp
IDiscount member = new MemberDiscount(), guest = new NoDiscount();
Console.WriteLine(new Order([new(60m, 2)], member).Total());
Console.WriteLine(new Order([new(20m, 2)], guest).Total());
Console.WriteLine(new Order([new(100m, 1)], member).Total());
Console.WriteLine(new Order([new(40m, 2)], member).Total());
Console.WriteLine(new Order([new(100m, 1)], guest).Total());
// Output:
// 108.00
// 45
// 95.00
// 85
// 100

class Order(List<Line> lines, IDiscount discount)
{
    private const decimal FreeShippingMinimum = 100m;
    private const decimal ShippingFee = 5m;

    public decimal Total() => DiscountedSubtotal() + Shipping();

    private decimal DiscountedSubtotal() => discount.Apply(Subtotal());
    private decimal Subtotal() => lines.Sum(line => line.Total);
    private decimal Shipping() => QualifiesForFreeShipping() ? 0m : ShippingFee;
    private bool QualifiesForFreeShipping() => DiscountedSubtotal() >= FreeShippingMinimum;
}

interface IDiscount { decimal Apply(decimal subtotal); }

class NoDiscount : IDiscount
{
    public decimal Apply(decimal subtotal) => subtotal;
}

class MemberDiscount : IDiscount
{
    private const decimal Minimum = 100m;
    private const decimal Rate = 0.10m;

    public decimal Apply(decimal subtotal) =>
        subtotal >= Minimum ? subtotal * (1 - Rate) : subtotal;
}

record Line(decimal Price, int Quantity) { public decimal Total => Price * Quantity; }
```

**Strength:** every rule has a name, and new kinds of discount can be added without touching `Order`.

**Cost:** the three rules are spread over five types. `DiscountedSubtotal` is also quietly computed twice.

## Version 2: Deep module

```csharp
Console.WriteLine(Pricing.Total([new(60m, 2)], isMember: true));
Console.WriteLine(Pricing.Total([new(20m, 2)], isMember: false));
Console.WriteLine(Pricing.Total([new(100m, 1)], isMember: true));
Console.WriteLine(Pricing.Total([new(40m, 2)], isMember: true));
Console.WriteLine(Pricing.Total([new(100m, 1)], isMember: false));
// Output:
// 108.00
// 45
// 95.00
// 85
// 100

static class Pricing
{
    /// <summary>
    /// Returns the amount to charge in dollars, including any discount and shipping.
    /// The result is not rounded to whole cents.
    /// </summary>
    public static decimal Total(List<Line> lines, bool isMember)
    {
        const decimal discountMinimum = 100m, discountRate = 0.10m;
        const decimal freeShippingMinimum = 100m, shippingFee = 5m;

        decimal total = lines.Sum(line => line.Price * line.Quantity);

        if (isMember && total >= discountMinimum)
            total *= 1 - discountRate;

        // This must come after the discount. A $100 order that is discounted
        // to $90 no longer qualifies for free shipping.
        if (total < freeShippingMinimum)
            total += shippingFee;

        return total;
    }
}

record Line(decimal Price, int Quantity);
```

**Strength:** it reads top to bottom in the same order as the rules, and callers learn one method. The comment records something no function name would: the order of the steps is deliberate.

**Cost:** the shipping rule can't be tested or reused alone. If rules keep arriving, this method will need splitting at some point.

## Version 3: Functional

```csharp
Console.WriteLine(Total(new Order([new(60m, 2)], IsMember: true)));
Console.WriteLine(Total(new Order([new(20m, 2)], IsMember: false)));
Console.WriteLine(Total(new Order([new(100m, 1)], IsMember: true)));
Console.WriteLine(Total(new Order([new(40m, 2)], IsMember: true)));
Console.WriteLine(Total(new Order([new(100m, 1)], IsMember: false)));
// Output:
// 108.00
// 45
// 95.00
// 85
// 100

const decimal DiscountMinimum = 100m, DiscountRate = 0.10m;
const decimal FreeShippingMinimum = 100m, ShippingFee = 5m;

static decimal Total(Order order)
{
    var discounted = ApplyDiscount(Subtotal(order.Lines), order.IsMember);
    return discounted + ShippingFor(discounted);
}

static decimal Subtotal(IEnumerable<Line> lines) => lines.Sum(l => l.Price * l.Quantity);

static decimal ApplyDiscount(decimal subtotal, bool isMember) =>
    isMember && subtotal >= DiscountMinimum ? subtotal * (1 - DiscountRate) : subtotal;

static decimal ShippingFor(decimal discounted) =>
    discounted >= FreeShippingMinimum ? 0m : ShippingFee;

record Order(IReadOnlyList<Line> Lines, bool IsMember);
record Line(decimal Price, int Quantity);
```

**Strength:** the functions are small, as in version 1, but not entangled. Each one shows the values it works on in its parameters, so each can be tested alone. `Total` makes the order of the steps visible.

**Cost:** values must be passed along explicitly, which gets tiring as the number of inputs grows.

## Version 4: Data-oriented

```csharp
// Five orders with one line each. Line i belongs to order lineOrder[i].
// Money is in whole cents.
int[]  lineOrder = [0, 1, 2, 3, 4];
int[]  price     = [6000, 2000, 10000, 4000, 10000];
int[]  quantity  = [2, 2, 1, 2, 1];
bool[] isMember  = [true, false, true, true, false];

int[] total = new int[isMember.Length];
AddSubtotals(lineOrder, price, quantity, total);
ApplyDiscountAndShipping(isMember, total);

foreach (int cents in total)
    Console.WriteLine(cents / 100m);
// Output:
// 108
// 45
// 95
// 85
// 100

static void AddSubtotals(int[] lineOrder, int[] price, int[] quantity, int[] total)
{
    for (int i = 0; i < lineOrder.Length; i++)
        total[lineOrder[i]] += price[i] * quantity[i];
}

// On entry, total holds subtotals. On exit, it holds the amounts to charge.
static void ApplyDiscountAndShipping(bool[] isMember, int[] total)
{
    const int discountMinimum = 10000, percentToPay = 90;
    const int freeShippingMinimum = 10000, shippingFee = 500;

    for (int i = 0; i < total.Length; i++)
    {
        int t = total[i];

        // Integer division drops any fraction of a cent, in the customer's favor.
        if (isMember[i] && t >= discountMinimum) t = t * percentToPay / 100;
        if (t < freeShippingMinimum) t += shippingFee;

        total[i] = t;
    }
}
```

**Strength:** it can price a million orders without creating an object for each one, reading memory mostly in sequence.

**Cost:** the caller must keep the arrays in step, and the meaning of `total` changes partway through. For a shop pricing one order at checkout, this gains nothing.

## Now change it

Three new requirements arrive, separately.

**Change A: customers can choose express shipping, which costs $15 and is never free.**

| Version | What changes |
| --- | --- |
| 1. Clean code | Add an `IShipping` interface with standard and express classes, matching the discount design. Low risk, but more types |
| 2. Deep module | Add an `isExpress` parameter and a branch. Callers now pass two booleans, which are easy to swap by mistake |
| 3. Functional | Add the choice to `Order`, and a parameter to `ShippingFor`. The compiler finds the call to update |
| 4. Data-oriented | Add an `isExpress` array and a branch, or price express orders as their own batch |

**Change B: free shipping now depends on the subtotal, before the discount.** The third test order should now cost $90.

| Version | What changes |
| --- | --- |
| 1. Clean code | One word: `QualifiesForFreeShipping` calls `Subtotal` instead |
| 2. Deep module | Work out shipping before the discount changes `total`. The comment warns that the order matters, and must be updated too |
| 3. Functional | Pass the subtotal to `ShippingFor`, and rename its parameter |
| 4. Data-oriented | Keep a copy of the subtotal inside the loop |

**Change C: the receipt must show the discount and shipping as separate amounts.**

| Version | What changes |
| --- | --- |
| 1. Clean code | The amounts already have names. Make them public |
| 2. Deep module | `Total` returns one number, so it must return a record instead. Every caller changes |
| 3. Functional | The functions already exist. Return a record from `Total`, or call them separately |
| 4. Data-oriented | Add an output array for each amount |

## What this shows

- **Each design is a bet on which changes are coming.** Version 2 was the simplest to read, but its small interface hid something that change C needed. Version 1 pays for extra types up front, and gets some of it back in changes A and C.
- **Some changes are easy everywhere.** Change B is small in all four. A style matters most when a change crosses a boundary the design has drawn.
- **Size isn't the deciding factor.** Versions 1 and 3 both use small functions. Version 3 is easier to follow in pieces because its dependencies are visible in the parameters.
- **For a problem this small, all four are acceptable.** The differences grow with the codebase, the team, and the amount of data.
