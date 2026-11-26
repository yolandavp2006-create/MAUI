using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM.Models {
    internal class Person {
        public string Name { get; set; }
        public int Age { get; set; }
        public bool Married { get; set; }
        public DateTime Birthdate { get; set; }
        public int Weight { get; set; }
        public TimeSpan Lunchtime { get; set; }

        public Person(string name, int age, bool married, DateTime birthdate, int weight, TimeSpan lunchtime) {
            Name = name;
            Age = age;
            Married = married;
            Birthdate = birthdate;
            Weight = weight;
            Lunchtime = lunchtime;
        }
    }
}
