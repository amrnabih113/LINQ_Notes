# LINQ Operators – Complete Reference

This document lists **LINQ operators**, their **overloads**, **short explanations**, and **usage examples**. Organized by category for easy lookup.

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
*Filters a sequence based on a condition.*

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
*Filters elements of a collection by their type.*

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
*Projects each element into a new form.*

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
*Projects each element into a collection and flattens the results.*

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
*Joins two sequences based on matching keys.*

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
*Groups elements from two sequences based on keys.*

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
*Groups elements that share a common key.*

```csharp
IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
IEnumerable<IGrouping<TKey, TSource>> GroupBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
IEnumerable<IGrouping<TKey, TElement>> GroupBy<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, IGrouping<TKey, TSource>, TResult> resultSelector)
IEnumerable<TResult> GroupBy<TSource, TKey, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, IGrouping<TKey, TSource>, TResult> resultSelector, IEqualityComparer<TKey> comparer)
IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector)
IEnumerable<TResult> GroupBy<TSource, TKey, TElement, TResult>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, Func<TKey, IEnumerable<TElement>, TResult> resultSelector, IEqualityComparer<TKey> comparer)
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
## 5. Ordering

### `OrderBy`

*Sorts a sequence in ascending order.*

```csharp
IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
IOrderedEnumerable<TSource> OrderBy<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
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

---

### `OrderByDescending`

*Sorts a sequence in descending order.*

```csharp
IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
IOrderedEnumerable<TSource> OrderByDescending<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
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

---

### `ThenBy`

*Performs a secondary ascending sort on an already ordered sequence.*

```csharp
IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
IOrderedEnumerable<TSource> ThenBy<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
```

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

### `ThenByDescending`

*Performs a secondary descending sort on an already ordered sequence.*

```csharp
IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector)
IOrderedEnumerable<TSource> ThenByDescending<TSource, TKey>(this IOrderedEnumerable<TSource> source, Func<TSource, TKey> keySelector, IComparer<TKey> comparer)
```

**Method Syntax:**

```csharp
var sorted = people.OrderBy(p => p.LastName).ThenByDescending(p => p.FirstName);
```

**Query Syntax:**

```csharp
var sorted = from p in people
             orderby p.LastName ascending, p.FirstName descending
             select p;
```

---

## 6. Set Operators

### `Distinct`

*Removes duplicate elements from a sequence.*

```csharp
IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source)
IEnumerable<TSource> Distinct<TSource>(this IEnumerable<TSource> source, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
var unique = numbers.Distinct();
```

**Query Syntax:** *(no direct equivalent)*

---

### `Union`

*Produces the set union of two sequences (unique elements only).*

```csharp
IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
IEnumerable<TSource> Union<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
var combined = list1.Union(list2);
```

**Query Syntax:** *(no direct equivalent)*

---

### `Intersect`

*Finds common elements between two sequences.*

```csharp
IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
IEnumerable<TSource> Intersect<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
var common = list1.Intersect(list2);
```

**Query Syntax:** *(no direct equivalent)*

---

### `Except`

*Produces elements in the first sequence that are not in the second.*

```csharp
IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
IEnumerable<TSource> Except<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
var diff = list1.Except(list2);
```

**Query Syntax:** *(no direct equivalent)*

---


## 7. Element Operators

### `First` / `FirstOrDefault`

*Returns the first element, or a default value if none is found.*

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

---

### `Single` / `SingleOrDefault`

*Returns the only matching element, or default if none. Throws exception if multiple match.*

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

---

### `Last` / `LastOrDefault`

*Returns the last element, or a default value if none is found.*

```csharp
TSource Last<TSource>(this IEnumerable<TSource> source)
TSource Last<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source)
TSource? LastOrDefault<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
var last = numbers.Last();
```

---

### `ElementAt` / `ElementAtOrDefault`

*Returns the element at a specified index.*

```csharp
TSource ElementAt<TSource>(this IEnumerable<TSource> source, int index)
TSource? ElementAtOrDefault<TSource>(this IEnumerable<TSource> source, int index)
```

**Method Syntax:**

```csharp
var third = numbers.ElementAt(2);
```

---

## 8. Quantifiers

### `Any`

*Determines if any elements satisfy a condition.*

```csharp
bool Any<TSource>(this IEnumerable<TSource> source)
bool Any<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
bool hasEven = numbers.Any(n => n % 2 == 0);
```

---

### `All`

*Determines if all elements satisfy a condition.*

```csharp
bool All<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
bool allPositive = numbers.All(n => n > 0);
```

---

### `Contains`

*Determines if a sequence contains a specified element.*

```csharp
bool Contains<TSource>(this IEnumerable<TSource> source, TSource value)
bool Contains<TSource>(this IEnumerable<TSource> source, TSource value, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
bool has5 = numbers.Contains(5);
```

---

## 9. Aggregation

### `Count`

*Counts the number of elements in a sequence.*

```csharp
int Count<TSource>(this IEnumerable<TSource> source)
int Count<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
```

**Method Syntax:**

```csharp
int count = numbers.Count();
```

---

### `Sum`

*Computes the sum of numeric values in a sequence.*

```csharp
int Sum(this IEnumerable<int> source)
int? Sum(this IEnumerable<int?> source)
long Sum(this IEnumerable<long> source)
long? Sum(this IEnumerable<long?> source)
float Sum(this IEnumerable<float> source)
float? Sum(this IEnumerable<float?> source)
double Sum(this IEnumerable<double> source)
double? Sum(this IEnumerable<double?> source)
decimal Sum(this IEnumerable<decimal> source)
decimal? Sum(this IEnumerable<decimal?> source)
```

**Method Syntax:**

```csharp
var total = numbers.Sum();
```

---

### `Min` / `Max`

*Finds the smallest or largest element in a sequence.*

```csharp
TSource Min<TSource>(this IEnumerable<TSource> source)
TResult Min<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
TSource Max<TSource>(this IEnumerable<TSource> source)
TResult Max<TSource, TResult>(this IEnumerable<TSource> source, Func<TSource, TResult> selector)
```

**Method Syntax:**

```csharp
var min = numbers.Min();
var max = numbers.Max();
```

---

### `Average`

*Computes the average of numeric values.*

```csharp
double Average(this IEnumerable<int> source)
double? Average(this IEnumerable<int?> source)
double Average(this IEnumerable<long> source)
double? Average(this IEnumerable<long?> source)
double Average(this IEnumerable<double> source)
double? Average(this IEnumerable<double?> source)
float Average(this IEnumerable<float> source)
float? Average(this IEnumerable<float?> source)
decimal Average(this IEnumerable<decimal> source)
decimal? Average(this IEnumerable<decimal?> source)
```

**Method Syntax:**

```csharp
var avg = numbers.Average();
```

---

### `Aggregate`

*Applies an accumulator function over a sequence.*

```csharp
TSource Aggregate<TSource>(this IEnumerable<TSource> source, Func<TSource, TSource, TSource> func)
TAccumulate Aggregate<TSource, TAccumulate>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func)
TResult Aggregate<TSource, TAccumulate, TResult>(this IEnumerable<TSource> source, TAccumulate seed, Func<TAccumulate, TSource, TAccumulate> func, Func<TAccumulate, TResult> resultSelector)
```

**Method Syntax:**

```csharp
var product = numbers.Aggregate(1, (acc, n) => acc * n);
```

---

## 10. Generation

### `Range`

*Generates a sequence of integer values.*

```csharp
IEnumerable<int> Range(int start, int count)
```

**Method Syntax:**

```csharp
var range = Enumerable.Range(1, 10);
```

---

### `Repeat`

*Generates a sequence with a repeated value.*

```csharp
IEnumerable<TResult> Repeat<TResult>(TResult element, int count)
```

**Method Syntax:**

```csharp
var repeated = Enumerable.Repeat("Hi", 5);
```

---

### `Empty`

*Returns an empty sequence of a specified type.*

```csharp
IEnumerable<TResult> Empty<TResult>()
```

**Method Syntax:**

```csharp
var empty = Enumerable.Empty<int>();
```

---

## 11. Conversion

### `ToList` / `ToArray`

*Converts a sequence into a List or Array.*

```csharp
List<TSource> ToList<TSource>(this IEnumerable<TSource> source)
TSource[] ToArray<TSource>(this IEnumerable<TSource> source)
```

**Method Syntax:**

```csharp
var list = numbers.ToList();
```

---

### `ToDictionary`

*Creates a dictionary from a sequence using key selectors.*

```csharp
Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
Dictionary<TKey, TSource> ToDictionary<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
Dictionary<TKey, TElement> ToDictionary<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
```

**Method Syntax:**

```csharp
var dict = people.ToDictionary(p => p.Id);
```

---

### `ToLookup`

*Creates a lookup (one-to-many dictionary).*

```csharp
ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector)
ILookup<TKey, TSource> ToLookup<TSource, TKey>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, IEqualityComparer<TKey> comparer)
ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector)
ILookup<TKey, TElement> ToLookup<TSource, TKey, TElement>(this IEnumerable<TSource> source, Func<TSource, TKey> keySelector, Func<TSource, TElement> elementSelector, IEqualityComparer<TKey> comparer)
```

**Method Syntax:**

```csharp
var lookup = people.ToLookup(p => p.Department);
```

---

## 12. Partitioning

### `Take` / `TakeWhile`

*Returns the first N elements, or while a condition is true.*

```csharp
IEnumerable<TSource> Take<TSource>(this IEnumerable<TSource> source, int count)
IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
IEnumerable<TSource> TakeWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
```

**Method Syntax:**

```csharp
var first3 = numbers.Take(3);
```

---

### `Skip` / `SkipWhile`

*Skips the first N elements, or while a condition is true.*

```csharp
IEnumerable<TSource> Skip<TSource>(this IEnumerable<TSource> source, int count)
IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, bool> predicate)
IEnumerable<TSource> SkipWhile<TSource>(this IEnumerable<TSource> source, Func<TSource, int, bool> predicate)
```

**Method Syntax:**

```csharp
var skip3 = numbers.Skip(3);
```

---

## 13. Concatenation

### `Concat`

*Concatenates two sequences.*

```csharp
IEnumerable<TSource> Concat<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
```

**Method Syntax:**

```csharp
var combined = list1.Concat(list2);
```

---

## 14. Equality

### `SequenceEqual`

*Determines whether two sequences are equal.*

```csharp
bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second)
bool SequenceEqual<TSource>(this IEnumerable<TSource> first, IEnumerable<TSource> second, IEqualityComparer<TSource> comparer)
```

**Method Syntax:**

```csharp
bool same = list1.SequenceEqual(list2);
```

---

## 15. Misc

### `DefaultIfEmpty`

*Returns a default value if a sequence is empty.*

```csharp
IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source)
IEnumerable<TSource> DefaultIfEmpty<TSource>(this IEnumerable<TSource> source, TSource defaultValue)
```

**Explanation:**
If the sequence has no elements, this returns a sequence containing either the type’s default value or a user-specified default.

**Method Syntax:**

```csharp
var safe = numbers.DefaultIfEmpty(0);
```

**Query Syntax:** *(no direct equivalent)*

---

### `Zip`

*Combines two sequences into one sequence of pairs.*

```csharp
IEnumerable<TResult> Zip<TFirst, TSecond, TResult>(
    this IEnumerable<TFirst> first,
    IEnumerable<TSecond> second,
    Func<TFirst, TSecond, TResult> resultSelector)
```

**Explanation:**
Pairs elements from two sequences based on position. If one sequence is shorter, pairing stops when the shortest ends.

**Method Syntax:**

```csharp
var zipped = numbers.Zip(words, (n, w) => $"{n}: {w}");
```

**Query Syntax:** *(no direct equivalent)*

---

✅ This concludes the **complete LINQ Operators Reference** with all overloads, explanations, and usage examples.
