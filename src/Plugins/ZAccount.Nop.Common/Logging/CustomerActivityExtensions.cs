// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Logging.CustomerActivityExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Core.Domain.Logging;
using Nop.Services.Logging;

#nullable disable
namespace ZAccount.Nop.Common.Logging
{
  public static class CustomerActivityExtensions
  {
    public static ActivityLog InsertActivity<TEntity>(
      this ICustomerActivityService customerActivityService,
      string systemKeyword,
      string comment,
      string commentParam,
      TEntity entity)
      where TEntity : BaseEntity
    {
      return customerActivityService.InsertActivity(systemKeyword, string.Format(comment, (object) commentParam), (BaseEntity) entity);
    }
  }
}
