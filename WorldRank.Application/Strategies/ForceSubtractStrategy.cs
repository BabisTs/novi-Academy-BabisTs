using System;
using System.Collections.Generic;
using System.Text;

using WorldRank.Domain.Wallets;
using WorldRank.Domain.Exceptions;

namespace WorldRank.Application.Strategies;

public class ForceSubtractStrategy : IFundsStrategy
{
    
    
        FundsOperations IFundsStrategy.Operation => FundsOperations.ForceSubract;

        public void Execute(Wallet wallet, decimal amount) => wallet.ForceWithdraw(amount);
}

