using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MMSApplications.Domain.Model.Terminal;

namespace MMSApplications.Domain.Tests.Unit
{
    public class TerminalTests
    {
        [Fact]
        public void User_is_able_to_Takhsis()
        {
            var terminal = Terminal.Create(1, "121212", "1212121");

            terminal.Takhsis();
        }
    }
}
