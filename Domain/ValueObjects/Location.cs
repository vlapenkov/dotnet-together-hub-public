using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.ValueObjects
{

    public record Location
    {
        private Location(string city, string street)
        {
            City = city;
            Street = street;
        }

        public string City { get;  }

        public string Street { get;  }

        public static Location Of(string city, string street) {
            ArgumentException.ThrowIfNullOrWhiteSpace(city);
            ArgumentException.ThrowIfNullOrWhiteSpace(street);

            return new Location(city, street);
        }
        
    }
}
