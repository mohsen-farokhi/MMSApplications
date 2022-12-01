using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMSApplications.Domain.Model.Terminal
{
    public interface IDeviceFinder
    {
        Device GetBySerial(string serialNumber);
    }

    public class Device : ValueObject
    {
        public bool IsHealthy { get; set; }

        protected override IEnumerable<object> GetEqualityComponents()
        {
            throw new NotImplementedException();
        }
    }
}
