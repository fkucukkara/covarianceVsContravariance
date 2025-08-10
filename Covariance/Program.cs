IEnumerable<Dog> dogs = new List<Dog> { new Dog() };

// We can assign IEnumerable<Dog> to IEnumerable<Animal>
IEnumerable<Animal> animals = dogs;

foreach (var animal in animals)
{
    animal.Speak(); // Works fine
}


class Animal { public virtual void Speak() => Console.WriteLine("Animal sound"); }
class Dog : Animal { public override void Speak() => Console.WriteLine("Woof"); }
