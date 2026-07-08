using System;
using System.Collections.Generic;
using System.Text;

namespace Ship_Classes
{
    internal class CruiseShip: Ship
    {
        // Properties
        private string shipName {  get; set; }
        private string yearBuilt { get; set; }
        private int maxPassengers { get; set; }

        // Constructor
        public CruiseShip(string name, string year, int maxCapacity) : base(name, year)
        {
            shipName = name;
            yearBuilt = year;
            maxPassengers = maxCapacity;
        }

        // ToString Method
        public override string ToString()
        {
            return $"The cruise ship \"${shipName}\" can hold {maxPassengers} passengers.";
        }
    }
}
