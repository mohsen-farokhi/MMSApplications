using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMSApplications.Domain.Model.Terminal;

namespace MMSApplications.Domain.Tests.Unit.Builders
{
    internal class TerminalBuilder
    {
        public  Terminal Build()
        {
            var contractId = 1;
            var merchantNo = "121212";
            var terminalNo = "1212121";
            return Terminal.Create(contractId, merchantNo, terminalNo).Value;
        }
    }
}
