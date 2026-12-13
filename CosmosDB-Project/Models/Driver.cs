using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CosmosDB_Project.Models
{
    internal class Driver
    {
        public string id { get; set; }
        public string DriverName { get; set; }
        public int YearsInService { get; set; }
        public double Age { get; set; }
        public Passenger[] Passengers { get; set; }

        public CabStation[] CabStations { get; set; }
    }
}
