# LINQ Operators – Complete Reference

This document lists **LINQ operators**, their **overloads**, and **usage examples**. Organized by category for easy lookup.

It also includes **Query Expression Syntax** equivalents where applicable.

---

## 📑 Table of Contents

1. [Restriction (Filtering)](#1-restriction-filtering)
2. [Projection (Transforming)](#2-projection-transforming)
3. [Joining](#3-joining)
4. [Grouping](#4-grouping)
5. [Ordering](#5-ordering)
6. [Set Operators](#6-set-operators)
7. [Element Operators](#7-element-operators)

   * First / FirstOrDefault
   * Single / SingleOrDefault
   * Last / LastOrDefault
   * ElementAt / ElementAtOrDefault
8. [Quantifiers](#8-quantifiers)

   * Any
   * All
   * Contains
9. [Aggregation](#9-aggregation)

   * Count
   * Sum
   * Min / Max
   * Average
   * Aggregate
10. [Generation](#10-generation)

* Range
* Repeat
* Empty

11. [Conversion](#11-conversion)

* ToList / ToArray
* ToDictionary
* ToLookup

12. [Partitioning](#12-partitioning)

* Take / TakeWhile
* Skip / SkipWhile

13. [Concatenation](#13-concatenation)

* Concat

14. [Equality](#14-equality)

* SequenceEqual

15. [Misc](#15-misc)

* DefaultIfEmpty
* Zip

---

## 1. Restriction (Filtering)

### `Where`

```csharp
IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
IEnumerable<TSource> Where<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
```

**Method Syntax:**

```csharp
var evenNumbers = numbers.Where(n => n % 2 == 0);
```

**Query Syntax:**

```csharp
var evenNumbers = from n in numbers
                  where n % 2 == 0
                  select n;
```

### `OfType`

```csharp
IEnumerable<TResult> OfType<TResult>(this IEnumerable source)
```

**Method Syntax:**

```csharp
var strings = list.OfType<string>();
```

**Query Syntax:** *(no direct equivalent)*

---

## 2. Projection (Transforming)

### `Select`

```csharp
IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
IEnumerable<TResult> Select<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, TResult> selector)
```

**Method Syntax:**

```csharp
var squares = numbers.Select(x => x * x);
```

**Query Syntax:**

```csharp
var squares = from n in numbers
              select n * n;
```

### `SelectMany`

```csharp
IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TResult>> selector)
IEnumerable<TResult> SelectMany<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, int, IEnumerable<TResult>> selector)
IEnumerable<TResult> SelectMany<TSource, TCollection, TResult>(this IEnumerable<TSource> source, Func<TSource, IEnumerable<TCollection>> collectionSelector, Func<TSource, TCollection, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var allChars = words.SelectMany(w => w.ToCharArray());
```

**Query Syntax:**

```csharp
var allChars = from w in words
               from c in w
               select c;
```

---

## 3. Joining

### `Join`

```csharp
IEnumerable<TResult> Join<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, TInner, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var query = customers.Join(orders,
    c => c.Id,
    o => o.CustomerId,
    (c, o) => new { c.Name, o.Id });
```

**Query Syntax:**

```csharp
var query = from c in customers
            join o in orders on c.Id equals o.CustomerId
            select new { c.Name, o.Id };
```

### `GroupJoin`

```csharp
IEnumerable<TResult> GroupJoin<TOuter, TInner, TKey, TResult>(this IEnumerable<TOuter> outer, IEnumerable<TInner> inner, Func<TOuter, TKey> outerKeySelector, Func<TInner, TKey> innerKeySelector, Func<TOuter, IEnumerable<TInner>, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var query = customers.GroupJoin(orders,
    c => c.Id,
    o => o.CustomerId,
    (c, os) => new { c.Name, Orders = os });
```

**Query Syntax:**

```csharp
var query = from c in customers
            join o in orders on c.Id equals o.CustomerId into customerOrders
            select new { c.Name, Orders = customerOrders };
```

---

## 4. Grouping

### `GroupBy`

```csharp
IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
...
```

**Method Syntax:**

```csharp
var groups = words.GroupBy(w => w.Length);
```

**Query Syntax:**

```csharp
var groups = from w in words
             group w by w.Length;
```

---

## 5. Ordering

### `OrderBy`

```csharp
IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(...)
```

**Method Syntax:**

```csharp
var sorted = numbers.OrderBy(n => n);
```

**Query Syntax:**

```csharp
var sorted = from n in numbers
             orderby n ascending
             select n;
```

### `OrderByDescending`

```csharp
IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(...)
```

**Method Syntax:**

```csharp
var sorted = numbers.OrderByDescending(n => n);
```

**Query Syntax:**

```csharp
var sorted = from n in numbers
             orderby n descending
             select n;
```

### `ThenBy` / `ThenByDescending`

**Method Syntax:**

```csharp
var sorted = people.OrderBy(p => p.LastName).ThenBy(p => p.FirstName);
```

**Query Syntax:**

```csharp
var sorted = from p in people
             orderby p.LastName, p.FirstName
             select p;
```

---

## 6. Set Operators

### `Distinct`

**Method Syntax:**

```csharp
var unique = numbers.Distinct();
```

**Query Syntax:** *(no direct equivalent)*

### `Union`

**Method Syntax:**

```csharp
var combined = list1.Union(list2);
```

**Query Syntax:** *(no direct equivalent)*

### `Intersect`

**Method Syntax:**

```csharp
var common = list1.Intersect(list2);
```

**Query Syntax:** *(no direct equivalent)*

### `Except`

**Method Syntax:**

```csharp
var diff = list1.Except(list2);
```

**Query Syntax:** *(no direct equivalent)*

---

## 7. Element Operators

### `First` / `FirstOrDefault`

```csharp
TSource First<TSource>(this IEnumerable<TSource> source)
TSource First<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source)
TSource? FirstOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
var first = numbers.First();
var maybeFirst = numbers.FirstOrDefault(n => n > 100);
```

**Query Syntax:** *(no direct equivalent)*

### `Single` / `SingleOrDefault`

```csharp
TSource Single<TSource>(this IEnumerable<TSource> source)
TSource Single<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source)
TSource? SingleOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
var single = numbers.Single(n => n == 5);
```

**Query Syntax:** *(no direct equivalent)*

### `Last` / `LastOrDefault`

```csharp
TSource Last<TSource>(this IEnumerable<TSource> source)
TSource Last<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source)
```

**Method Syntax:**

```csharp
var last = numbers.Last();
```

**Query Syntax:** *(no direct equivalent)*

### `ElementAt` / `ElementAtOrDefault`

```csharp
TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
TSource? ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index)
```

**Method Syntax:**

```csharp
var third = numbers.ElementAt(2);
```

**Query Syntax:** *(no direct equivalent)*

---

## 8. Quantifiers

### `Any`

```csharp
bool Any<TSource>(this IEnumerable<TSource> source)
bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
bool hasEven = numbers.Any(n => n % 2 == 0);
```

**Query Syntax:** *(no direct equivalent, use `where` + `select` + `Any` method)*

### `All`

```csharp
bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
bool allPositive = numbers.All(n => n > 0);
```

**Query Syntax:** *(no direct equivalent)*

### `Contains`

```csharp
bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
bool has5 = numbers.Contains(5);
```

**Query Syntax:** *(no direct equivalent)*

---

## 9. Aggregation

### `Count`

```csharp
int Count<TSource>(this IEnumerable<TSource> source)
int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
int count = numbers.Count();
```

**Query Syntax:**

```csharp
int count = (from n in numbers select n).Count();
```

### `Sum`

```csharp
int Sum(this IEnumerable<int> source)
int? Sum(this IEnumerable<int?> source)
double Sum(this IEnumerable<double> source)
decimal Sum(this IEnumerable<decimal> source)
```

**Method Syntax:**

```csharp
var total = numbers.Sum();
```

**Query Syntax:**

```csharp
var total = (from n in numbers select n).Sum();
```

### `Min` / `Max`

```csharp
TSource Min<TSource>(this IEnumerable<TSource> source)
TSource Max<TSource>(this IEnumerable<TSource> source)
```

**Method Syntax:**

```csharp
var min = numbers.Min();
var max = numbers.Max();
```

**Query Syntax:**

```csharp
var min = (from n in numbers select n).Min();
var max = (from n in numbers select n).Max();
```

### `Average`

```csharp
double Average(this IEnumerable<int> source)
double? Average(this IEnumerable<int?> source)
double Average(this IEnumerable<double> source)
```

**Method Syntax:**

```csharp
var avg = numbers.Average();
```

**Query Syntax:**

```csharp
var avg = (from n in numbers select n).Average();
```

### `Aggregate`

```csharp
TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var product = numbers.Aggregate(1, (acc, n) => acc * n);
```

**Query Syntax:** *(no direct equivalent)*

---

## 10. Generation

### `Range`

```csharp
IEnumerable<int> Range(int start, int count)
```

**Method Syntax:**

```csharp
var range = Enumerable.Range(1, 10);
```

**Query Syntax:** *(no direct equivalent)*

### `Repeat`

```csharp
IEnumerable<TResult> Repeat<TResult>(TResult element, int count)
```

**Method Syntax:**

```csharp
var repeated = Enumerable.Repeat("Hi", 5);
```

**Query Syntax:** *(no direct equivalent)*

### `Empty`

```csharp
IEnumerable<TResult> Empty<TResult>()
```

**Method Syntax:**

```csharp
var empty = Enumerable.Empty<int>();
```

**Query Syntax:** *(no direct equivalent)*

---

## 11. Conversion

### `ToList` / `ToArray`

```csharp
List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
```

**Method Syntax:**

```csharp
var list = numbers.ToList();
```

**Query Syntax:** *(no direct equivalent)*

### `ToDictionary`

```csharp
Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
```

**Method Syntax:**

```csharp
var dict = people.ToDictionary(p => p.Id);
```

**Query Syntax:** *(no direct equivalent)*

### `ToLookup`

```csharp
ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
```

**Method Syntax:**

```csharp
var lookup = people.ToLookup(p => p.Department);
```

**Query Syntax:** *(no direct equivalent)*

---

## 12. Partitioning

### `Take` / `TakeWhile`

```csharp
IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
var first3 = numbers.Take(3);
```

**Query Syntax:**

```csharp
var first3 = (from n in numbers select n).Take(3);
```

### `Skip` / `SkipWhile`

```csharp
IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count)
IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
var skip3 = numbers.Skip(3);
```

**Query Syntax:**

```csharp
var skip3 = (from n in numbers select n).Skip(3);
```

---

## 13. Concatenation

### `Concat`

```csharp
IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
```

**Method Syntax:**

```csharp
var combined = list1.Concat(list2);
```

**Query Syntax:**

```csharp
var combined = (from n in list1 select n).Concat(list2);
```

---

## 14. Equality

### `SequenceEqual`

```csharp
bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
bool same = list1.SequenceEqual(list2);
```

**Query Syntax:** *(no direct equivalent)*

---

## 15. Misc

### `DefaultIfEmpty`

```csharp
IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source)
IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
```

**Method Syntax:**

```csharp
var safe = numbers.DefaultIfEmpty(0);
```

**Query Syntax:** *(no direct equivalent)*

### `Zip`

```csharp
IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(this IEnumerable<TFirst> first, IEnumerable<TSecond> second, Func<TFirst, TSecond, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var zipped = numbers.Zip(words, (n, w) => $"{n}-{w}");
```

**Query Syntax:** *(no direct equivalent)*

---

# ✅ Notes

* Query syntax is limited; not all operators have equivalents.
* Method syntax is more expressive and supports all operators.
* Use **query syntax for readability**, and **method syntax for advanced operations**.

---
