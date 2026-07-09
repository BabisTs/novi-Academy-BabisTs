using System;
using System.Collections.Generic;
using System.Text;
using WorldRank.Domain;
using WorldRank.Domain.Wallets;

namespace WorldRank.Application.Strategies;
                                                        
internal interface IFundsStrategy
{
    FundsOperations Operation { get; }

    void Execute(Wallet wallet, decimal amount);
}

