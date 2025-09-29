// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Commands.CommandInvoker`2
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using System;

#nullable disable
namespace ZAccount.Nop.Common.Commands
{
  public class CommandInvoker<TContext, TResult> : ICommand<TContext, TResult> where TResult : Enum
  {
    private readonly ICommand<TContext, TResult>[] _commands;
    private readonly Func<TResult, bool> _continuePredicate;

    public CommandInvoker(
      ICommand<TContext, TResult>[] commands,
      Func<TResult, bool> continuePredicate)
    {
      this._commands = commands;
      this._continuePredicate = continuePredicate;
    }

    public virtual TResult Execute(TContext context)
    {
      TResult result = default (TResult);
      foreach (ICommand<TContext, TResult> command in this._commands)
      {
        result = command.Execute(context);
        if (!this._continuePredicate(result))
          return result;
      }
      return result;
    }
  }
}
