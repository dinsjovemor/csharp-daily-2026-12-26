using System;
using System.Collections.Generic;
using System.Text;

namespace CSharpDaily20261226
{
    internal class PirateShip
    {
        public string Name { get; set; }
        public string Captain { get; set; }
        public int NumberOfCannons { get; set; }
        public PirateShip (string name, string captain, int numberOfCannons)
        {
            Name = name;
            Captain = captain;
            NumberOfCannons = numberOfCannons;
        }
    }
}
