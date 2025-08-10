IProcessor<Animal> animalProcessor = new AnimalProcessor();

// Contravariance: IProcessor<in T>
IProcessor<Dog> dogProcessor = animalProcessor;

dogProcessor.Process(new Dog()); // Works fine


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
