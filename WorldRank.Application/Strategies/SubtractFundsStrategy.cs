using System;
using System.Collections.Generic;
using System.Text;

using WorldRank.Domain.Wallets;

namespace WorldRank.Application.Strategies
{
    internal class SubtractFundsStrategy : IFundsStrategy
    {
        FundsOperations IFundsStrategy.Operation => FundsOperations.Subtract;

        public void Execute(Wallet wallet, decimal amount) => wallet.Withdraw(amount);
    }
}
