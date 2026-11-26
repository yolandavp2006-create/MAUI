using MVVM.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace MVVM.ViewModels {
    internal class PersonViewModel {
        public Person Person { get; set; } //propiedad
        public PersonViewModel() {
            Person = new Person(
                "Rubén",
                18,
                true,
                new DateTime(2007, 12, 25),
                125,
                new TimeSpan(15, 0, 0)
            );
        }
    }
}
