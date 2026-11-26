using MVVM.Models;
using System;
using System.Collections.Generic;
using System.Text;
using System.Xml.Linq;

namespace MVVM.ViewModels {
    internal class PeopleViewModel {
        public List<Person> People { get; set; }

        public PeopleViewModel() {
            People = new List<Person> { 
                new Person("Rubén", 17, true, new DateTime(2007, 12, 25), 125, new TimeSpan(15, 0, 0)),
                new Person("Alejandro", 17, false, new DateTime(2007, 12, 25), 125, new TimeSpan(15, 0, 0)),
                new Person("Andrés", 20, true, new DateTime(2004, 12, 25), 125, new TimeSpan(15, 0, 0))
            };
        }
    }
}
