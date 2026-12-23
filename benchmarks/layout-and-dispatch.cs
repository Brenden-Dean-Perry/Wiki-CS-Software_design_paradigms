// The benchmark behind the timings in docs/04-Data-Oriented-Design.md.
// Run with: dotnet run -c Release layout-and-dispatch.cs
//
// It is deliberately simple. For serious measurements, use BenchmarkDotNet.

using System.Diagnostics;
using System.Runtime.InteropServices;

const int Count = 2_000_000;
const int WarmupRuns = 60;    // Lets the JIT compiler finish optimizing before timing starts.
const int MeasuredRuns = 41;  // An odd number, so that the median is a single run.

// Part 1: sum one 4-byte field, stored three different ways.
var productObjects = new ProductObject[Count];
var productStructs = new ProductStruct[Count];
var prices = new int[Count];
for (int i = 0; i < Count; i++)
{
    int price = i % 100;
    productObjects[i] = new ProductObject { Price = price };
    productStructs[i].Price = price;
    prices[i] = price;
}

Measure("Array of class objects", () =>
{
    long sum = 0;
    foreach (var product in productObjects) sum += product.Price;
    return sum;
});
Measure("Array of 64-byte structs", () =>
{
    long sum = 0;
    for (int i = 0; i < productStructs.Length; i++) sum += productStructs[i].Price;
    return sum;
});
Measure("Separate array of prices", () =>
{
    long sum = 0;
    for (int i = 0; i < prices.Length; i++) sum += prices[i];
    return sum;
});

// Part 2: total the area of the same random shapes, using virtual calls and then a switch.
var shapeObjects = new Shape[Count];
var shapeStructs = new ShapeData[Count];
var random = new Random(1);  // A fixed seed, so that every run uses the same shapes.
for (int i = 0; i < Count; i++)
{
    var kind = (Kind)random.Next(3);
    float width = random.Next(1, 9);
    float height = kind == Kind.Square ? width : random.Next(1, 9);

    shapeStructs[i] = new ShapeData(kind, width, height);
    shapeObjects[i] = kind switch
    {
        Kind.Square    => new Square { Side = width },
        Kind.Rectangle => new Rectangle { Width = width, Height = height },
        _              => new Triangle { Width = width, Height = height },
    };
}

Measure("Virtual calls", () =>
{
    double sum = 0;
    foreach (var shape in shapeObjects) sum += shape.Area();
    return sum;
});
Measure("Switch", () =>
{
    double sum = 0;
    foreach (ref readonly var shape in shapeStructs.AsSpan()) sum += Area(shape);
    return sum;
});

static float Area(in ShapeData s) => s.Kind switch
{
    Kind.Square or Kind.Rectangle => s.Width * s.Height,
    _                             => 0.5f * s.Width * s.Height,
};

// Prints the result too, so the work can't be optimized away and the versions can be compared.
static void Measure(string name, Func<double> work)
{
    double result = 0;
    for (int i = 0; i < WarmupRuns; i++) result = work();

    var times = new double[MeasuredRuns];
    for (int i = 0; i < MeasuredRuns; i++)
    {
        long start = Stopwatch.GetTimestamp();
        result = work();
        times[i] = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
    }

    Array.Sort(times);
    Console.WriteLine($"{name,-26} {times[MeasuredRuns / 2],6:F1} ms   (result {result})");
}

[StructLayout(LayoutKind.Sequential, Size = 64)]
struct ProductStruct { public int Price; }

// About 64 bytes in a 64-bit process: a 16-byte object header, plus these fields and padding.
#pragma warning disable CS0649 // The unused fields only take up space.
class ProductObject { public int Price; public long A, B, C, D, E; }
#pragma warning restore CS0649

enum Kind { Square, Rectangle, Triangle }
record struct ShapeData(Kind Kind, float Width, float Height);

abstract class Shape { public abstract float Area(); }
class Square : Shape { public float Side; public override float Area() => Side * Side; }
class Rectangle : Shape { public float Width, Height; public override float Area() => Width * Height; }
class Triangle : Shape { public float Width, Height; public override float Area() => 0.5f * Width * Height; }
