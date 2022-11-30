using CSharpFunctionalExtensions;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMSApplications.Domain.Model.Terminal.States
{
    public abstract class ContractState
    {
        public virtual Result<bool, Error> CanChangeToDefined(Terminal terminal) => Errors.Contract.StateCannotBeChanged();
        public virtual Result<bool, Error> CanChangeToTakhsis(Terminal terminal) => Errors.Contract.StateCannotBeChanged();
    }
}
