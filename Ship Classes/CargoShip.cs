using System;
using System.Collections.Generic;
using System.Text;

namespace Ship_Classes
{
    internal class CargoShip : Ship
    {
        // Properties
        private string shipName {  get; set; }
        private string yearBuilt { get; set; }
        private int maxCargo { get; set; }

        // Constructor
        public CargoShip(string name, string year, int maxCapacity) : base(name, year)
        {
            shipName = name;
            yearBuilt = year;
            maxCargo = maxCapacity;
        }

        // ToString Method
        public override string ToString()
        {
            return $"The cargo ship \"{shipName}\" can carry {maxCargo} tons of cargo.";
        }
    }
}
