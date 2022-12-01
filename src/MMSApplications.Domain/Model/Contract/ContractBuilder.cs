using CSharpFunctionalExtensions;
using MMSApplications.Domain.Model.Contract.ValueObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MMSApplications.Domain.Model.Contract
{
    public class ContractBuilder
    {
        Func<Result<ContractNo, Error>> _contractNo;
        Func<Result<AccountInfo, Error>> _accountInfo;
        public ContractBuilder WithContractNo(string value)
        {
            _contractNo = ()=> ContractNo.Create(value);
            return this;
        }
        public ContractBuilder WithAccountInfo(string value)
        {
            _accountInfo = ()=> AccountInfo.Create(value);
            return this;
        }

        public Result<Contract, Error> Build()
        {
            var contractNo = _contractNo();

            return Contract.Create(null, null, contractNo, null);
        }
    }
}
