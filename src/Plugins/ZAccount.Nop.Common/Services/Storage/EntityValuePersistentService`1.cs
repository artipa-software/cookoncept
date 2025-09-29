// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Services.Storage.EntityValuePersistentService`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Data;
using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Common.Services.Storage
{
  public class EntityValuePersistentService<TEntity> : IValuePersistentService<TEntity> where TEntity : BaseEntity, new()
  {
    private readonly IRepository<TEntity> _entityRepository;
    private readonly int _entityId;

    public EntityValuePersistentService(int entityId, IRepository<TEntity> entityRepository)
    {
      this._entityId = entityId;
      this._entityRepository = entityRepository;
    }

    public TEntity Load(int storeId = 0)
    {
      ParameterExpression parameterExpression;
      // ISSUE: method reference
      // ISSUE: field reference
      // ISSUE: type reference
      return this._entityRepository.Table.FirstOrDefault<TEntity>(Expression.Lambda<Func<TEntity, bool>>((Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (BaseEntity.get_Id))), (Expression) Expression.Field((Expression) Expression.Constant((object) this, typeof (EntityValuePersistentService<TEntity>)), FieldInfo.GetFieldFromHandle(__fieldref (EntityValuePersistentService<TEntity>._entityId), __typeref (EntityValuePersistentService<TEntity>)))), parameterExpression));
    }

    public void Save(TEntity value, int storeId = 0)
    {
      if ((object) value == null)
        return;
      this._entityRepository.Update(value);
    }
  }
}
