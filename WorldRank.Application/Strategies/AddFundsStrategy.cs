using System;
using System.Collections.Generic;
using System.Text;
using WorldRank.Domain;
using WorldRank.Domain.Wallets;

namespace WorldRank.Application.Strategies;

public class AddFundsStrategy : IFundsStrategy
{
    public FundsOperations Operation => FundsOperations.Add;

    public void Execute(Wallet wallet, decimal amount)
    {
        wallet.Deposit(amount);
    }
}

