using System;
using System.Collections.Generic;
using System.Text;

namespace Ship_Classes
{
    internal class Ship
    {
        // Properties
        private string shipName {  get; set; }
        private string yearBuilt { get; set; }

        // Constructor
        public Ship(string name, string year)
        {
            shipName = name;
            yearBuilt = year;
        }

        // ToString Method
        public override string ToString()
        {
            return $"The ship \"{shipName}\" was built in {yearBuilt}.";
        }
    }
}