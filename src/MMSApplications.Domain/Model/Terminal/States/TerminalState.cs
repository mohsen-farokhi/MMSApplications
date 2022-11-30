using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMSApplications.Domain.Model.Terminal.States
{
    public abstract class TerminalState
    {
        public virtual Result<bool, Error> CanChangeToDefined(Terminal terminal) => Errors.Contract.StateCannotBeChanged();
        public virtual Result<bool, Error> CanChangeToTakhsis(Terminal terminal) => Errors.Contract.StateCannotBeChanged();
        public virtual Result<bool, Error> CanChangeToNasb(Terminal terminal) => Errors.Contract.StateCannotBeChanged();
        public virtual Result<bool, Error> CanChangeToJamAavary(Terminal terminal) => true;
    }
}
