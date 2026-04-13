using System;
using System.Collections.Generic;
using System.Diagnostics.Metrics;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;
using System.Xml.Linq;

namespace kennelLib.model
{
    public class Dog
    {
        // instans felter
        private string _name;
        private int _yearOfBirth;
        private int _id;
        private Dog _father;
        private Dog _mother;

        // konstruktør
        public Dog()
        {
            _name = "";
            _yearOfBirth = 0;
            _id = 0;
            _father = null;
            _mother = null;
        }

        public Dog(string name, int yearOfBirth, int id, Dog father, Dog mother)
        {
            _name = name;
            _yearOfBirth = yearOfBirth;
            _id = id;
            _father = father;
            _mother = mother;
        }

        // properties
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }
        public int YearOfBirth
        {
            get { return _yearOfBirth; }
            set { _yearOfBirth = value; }
        }
        public int Id
        {
            get { return _id; }
            set { _id = value; }
        }
        public Dog Father
        {
            get { return _father; }
            set { _father = value; }
        }
        public Dog Mother
        {
            get { return _mother; }
            set { _mother = value; }
        }

        // toString
        public override string ToString()
        {
            return "Name=" + Name +", YearOfBirth=" + YearOfBirth + ", Id=" + Id +
                ", Father=" + Father + ", Mother=" + Mother;
        }

        

    }
}
