using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Reflection.Metadata;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Threading.Tasks;

namespace kennelLib.model
{
    public class DogKennel
    {
        // instans felter
        private string _name;

        // aggregering
        private List<Dog> _dogs;

        // konstruktører
        public DogKennel()
        {
            _name = "";
            _dogs = new List<Dog>();
        }

        public DogKennel(string name, List<Dog> dogs)
        {
            _name = name;
            _dogs = dogs;
        }

        // properties
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public List<Dog> Dogs
        {
            get { return _dogs; }
            set { _dogs = value; }
        }



        // metoder
        public void AddDog(Dog newDog)
        {
            _dogs.Add(newDog);
        }

        public void RemoveDog(int dogIdToRemove)
        {
            Dog dogToRemove = GetDog(dogIdToRemove);
            if (dogToRemove != null) {
                _dogs.Remove(dogToRemove);
            }
        }

        public List<Dog> ListAll()
        {
            return new List<Dog>(_dogs);
        }

        public Dog GetDog(int id)
        {
            Dog dogNotFound = null;
            foreach (Dog dog in _dogs)
            {
                if (dog.Id == id) {
                    return dog;
                }
            }

            return dogNotFound;
        }

        public List<Dog> GetDogsWithFather(int dogId)
        {
            List<Dog> dogsWithFather = new List<Dog>();

            foreach (Dog dog in _dogs)
            {
                if (dog.Father != null && dog.Father.Id == dogId)
                {
                    dogsWithFather.Add(dog);
                }
            }
            return dogsWithFather;
        }

        public Dog UpdateDog(int id, Dog updatedDog)
        {
            Dog dogToUpdate = GetDog(id);
            if (dogToUpdate != null)
            {
                dogToUpdate.Name = updatedDog.Name;
                dogToUpdate.Id = updatedDog.Id;
                dogToUpdate.YearOfBirth = updatedDog.YearOfBirth;
                dogToUpdate.Father = updatedDog.Father;
                dogToUpdate.Mother = updatedDog.Mother;
            }

            return dogToUpdate;
        }

        public override string ToString()
        {
            string hunde = "[";
            foreach (Dog dog in _dogs)
            {
                hunde = hunde + "\n" + dog;
            }
            hunde = hunde + "]";

            return "Navn=" + Name + ", Hunde=" + hunde;
        }
    }
}
