# Understanding Covariance and Contravariance in C#

This repository is a **hands-on guide** to understanding two important but often confusing concepts in C# **generics**:  
- **Covariance (`out`)**
- **Contravariance (`in`)**

We’ll cover:
- What they are
- Why they exist
- How they affect type assignability
- Simple console application examples you can run

---

## 📚 What Are Covariance and Contravariance?

When working with **generic interfaces** or **delegates**, C# normally treats `Generic<Base>` and `Generic<Derived>` as **unrelated types** — even though `Derived` inherits from `Base`.

Variance keywords (`out` and `in`) allow you to control **how generic parameters relate to inheritance**.

---

## 1️⃣ Covariance — `out`

**Definition**: Allows you to use a **more derived type** (`Derived`) where a **less derived type** (`Base`) is expected.

- **Direction**: Same as inheritance (Derived → Base)
- **Keyword**: `out`
- **Use case**: Reading data (producing values)

**Example:**
```csharp
public class Animal { public virtual void Speak() => Console.WriteLine("Animal sound"); }
public class Dog : Animal { public override void Speak() => Console.WriteLine("Woof"); }

// IEnumerable<out T> is covariant
IEnumerable<Dog> dogs = new List<Dog> { new Dog() };
IEnumerable<Animal> animals = dogs; // ✅ Allowed due to covariance

foreach (var animal in animals)
{
    animal.Speak(); // Woof
}
```

💡 **Why safe?** — Because `IEnumerable<out T>` only *produces* `T`.  
You can’t accidentally insert the wrong type into it.

---

## 2️⃣ Contravariance — `in`

**Definition**: Allows you to use a **less derived type** (`Base`) where a **more derived type** (`Derived`) is expected.

- **Direction**: Reverse of inheritance (Base → Derived)
- **Keyword**: `in`
- **Use case**: Writing data (consuming values)

**Example:**
```csharp
public interface IProcessor<in T>
{
    void Process(T item);
}

public class Animal { public virtual void Speak() => Console.WriteLine("Animal sound"); }
public class Dog : Animal { public override void Speak() => Console.WriteLine("Woof"); }

public class AnimalProcessor : IProcessor<Animal>
{
    public void Process(Animal item) => item.Speak();
}

IProcessor<Animal> animalProcessor = new AnimalProcessor();
IProcessor<Dog> dogProcessor = animalProcessor; // ✅ Allowed due to contravariance

dogProcessor.Process(new Dog()); // Woof
```

💡 **Why safe?** — Because `IProcessor<in T>` only *consumes* `T`.  
A processor that can handle any `Animal` can obviously handle a `Dog`.

---

## 🔄 Mental Model

| Concept         | Keyword | Direction of Assignability | Reads T? | Writes T? | Safe Scenario |
|-----------------|---------|----------------------------|----------|-----------|---------------|
| **Covariance**  | `out`   | Derived → Base              | ✅       | ❌        | Data sources (e.g., `IEnumerable<T>`) |
| **Contravariance** | `in`    | Base → Derived              | ❌       | ✅        | Data processors (e.g., `IComparer<T>`) |

---

## 📊 Diagram

```text
Covariance (`out`):
   Dog → Animal
   IEnumerable<Dog> → IEnumerable<Animal>

Contravariance (`in`):
   Animal → Dog
   IProcessor<Animal> → IProcessor<Dog>
```

Think:
- **`out`** → “I only **output** T” → safe to upcast (child → parent)
- **`in`** → “I only **input** T” → safe to downcast (parent → child)

---

## 🖥 Full Console Application Example

```csharp
using System;
using System.Collections.Generic;

namespace VarianceDemo
{
    class Animal { public virtual void Speak() => Console.WriteLine("Animal sound"); }
    class Dog : Animal { public override void Speak() => Console.WriteLine("Woof"); }

    interface IProcessor<in T>
    {
        void Process(T item);
    }

    class AnimalProcessor : IProcessor<Animal>
    {
        public void Process(Animal item) => item.Speak();
    }

    class Program
    {
        static void Main()
        {
            // 1. Covariance Example
            IEnumerable<Dog> dogs = new List<Dog> { new Dog() };
            IEnumerable<Animal> animals = dogs; // ✅ Covariance
            foreach (var animal in animals)
            {
                animal.Speak();
            }

            Console.WriteLine("----");

            // 2. Contravariance Example
            IProcessor<Animal> animalProcessor = new AnimalProcessor();
            IProcessor<Dog> dogProcessor = animalProcessor; // ✅ Contravariance
            dogProcessor.Process(new Dog());
        }
    }
}
```

---

## 🚀 How to Run

1. **Clone the repository**:
```bash
git clone https://github.com/fkucukkara/covarianceVsContravariance.git
cd csharp-variance-demo
```

2. **Run the console app**:
```bash
dotnet run
```

3. **Expected Output**:
```
Woof
----
Woof
```

---

## 📌 Key Takeaways

- **Covariance (`out`)** → works for read-only scenarios — safe to substitute child → parent.
- **Contravariance (`in`)** → works for write-only scenarios — safe to substitute parent → child.
- Variance applies to **interfaces** and **delegates**, not to classes in general.
- Without `in` or `out`, `Generic<Base>` and `Generic<Derived>` are unrelated types.

---

## 📖 Further Reading
- [Microsoft Docs — Covariance and Contravariance](https://learn.microsoft.com/en-us/dotnet/standard/generics/covariance-and-contravariance)

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.
