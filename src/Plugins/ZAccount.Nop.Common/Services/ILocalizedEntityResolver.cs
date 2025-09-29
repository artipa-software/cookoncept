// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.ILocalizedEntityResolver
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Localization;
using System;
using System.Linq.Expressions;

#nullable disable
namespace ZAccount.Nop.Common.Services
{
  public interface ILocalizedEntityResolver
  {
    int? GetEntityIdByLocalizedPropertyValue<TEntity>(
      Expression<Func<TEntity, string>> keySelector,
      string propertyValue,
      int languageId)
      where TEntity : BaseEntity;

    LocalizedProperty GetLocalizedProperty<TEntity>(
      Expression<Func<TEntity, string>> keySelector,
      string propertyValue,
      int languageId)
      where TEntity : BaseEntity;
  }
}
