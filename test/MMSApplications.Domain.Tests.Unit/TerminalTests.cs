using FluentAssertions;
using MMSApplications.Domain.Model.Terminal;
using MMSApplications.Domain.Model.Terminal.States;
using MMSApplications.Domain.Tests.Unit.Builders;

namespace MMSApplications.Domain.Tests.Unit
{
    public class TerminalTests
    {
        [Fact]
        public void TerminalState_must_be_Defined_when_it_is_created()
        {
            var contractId = 1;
            var merchantNo = "121212";
            var terminalNo = "1212121";
            var terminal = Terminal.Create(contractId, merchantNo, terminalNo);

            terminal.Value.CurrentState.Should().BeOfType<DefinedState>();
            terminal.Value.SerialNo.Should().Be(null);
            terminal.Value.ContractId.Should().Be(contractId);
            terminal.Value.MerchantNo.Should().Be(merchantNo);
            terminal.Value.TerminalNo.Should().Be(terminalNo);
        }

        [Theory]
        [InlineData(1, "", "12121212")]
        [InlineData(0, "2232323", "12121212")]
        [InlineData(2, "2232323", null)]
        [InlineData(2, null, "sasasss")]
        public void Terminal_can_not_be_created_by_Invalid_Input(long contractId, string merchantNo, string terminalNo)
        {

            var terminal = Terminal.Create(contractId, merchantNo, terminalNo);
            terminal.IsFailure.Should().BeTrue();
        }
        [Theory]
        [InlineData(1, "12121212121", "12121212asdasdadsd111")]
        [InlineData(1, "12121212asdasdadsd111", "121212121")]

        public void Terminal_can_not_be_created_by_merchantNo_or_teminalNo_which_is_its_length_more_than_20(long contractId, string merchantNo, string terminalNo)
        {

            var terminal = Terminal.Create(contractId, merchantNo, terminalNo);
            terminal.IsFailure.Should().BeTrue();

        }
        [Fact]
        public void User_is_able_to_Takhsis_when_terminalState_is_Defined()
        {
            TerminalBuilder builder = new();
            var terminal = builder.Build();

            var serial = "124343434";
            // call can takhsis ?

            terminal.Takhsis(serial);

            terminal.CurrentState.Should().BeOfType<TakhsisState>();
            terminal.SerialNo.Should().Be(serial);
        }
        [Fact]
        public void User_is_not_able_to_Nasb_when_terminalState_is_Defined()
        {
            TerminalBuilder builder = new();
            //check failure in test ??

            var terminal = builder.Build();
             var check = terminal.CanNasb();
            check.IsFailure.Should().BeTrue();
        }

        [Fact]
        public void User_is_able_to_JamAavary_when_terminalState_is_Defined()
        {
            TerminalBuilder builder = new();
            var terminal = builder.Build();        
                                                     
            terminal.JamAavary();
           terminal.CurrentState.Should().BeOfType<JamAavaryState>();
        }

        [Fact]
        public void User_is_able_to_Nasb_when_terminalState_is_Takhsis()
        {
            TerminalBuilder builder = new();
            var terminal = builder.Build();
            terminal.Takhsis(Constants.Terminal.SerialNo);

            terminal.Nasb();
            terminal.CurrentState.Should().BeOfType<NasbState>();

        }
    }
}
