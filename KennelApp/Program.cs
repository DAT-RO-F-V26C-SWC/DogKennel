// See https://aka.ms/new-console-template for more information
using kennelLib.model;

Console.WriteLine("Hello, World!");


DogKennel kennel = new DogKennel("Peters Hunde", new List<Dog>());

Dog stamFar = new Dog("King", 2013, 3, null, null);
Dog stamMor = new Dog("Frida", 2014, 4, null, null);

kennel.AddDog(stamFar);
kennel.AddDog(stamMor);

kennel.AddDog( new Dog ("BabyHund1", 2020, 100, stamFar, stamMor));
kennel.AddDog(new Dog("BabyHund2", 2020, 101, stamFar, stamMor));
kennel.AddDog(new Dog("BabyHund3", 2020, 102, stamFar, stamMor));
kennel.AddDog(new Dog("BabyHund4", 2021, 103, stamFar, stamMor));

kennel.AddDog(new Dog("BabyHund10", 2026, 110, stamFar, kennel.GetDog(101)));

Console.WriteLine(kennel);

kennel.UpdateDog(110, new Dog("BabyHund10", 2026, 110, kennel.GetDog(103), kennel.GetDog(101)));

List<Dog> stamBørn = kennel.GetDogsWithFather(3);
foreach (Dog dog in stamBørn)
{
    Console.WriteLine(dog);
}




