// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Service.EntityServiceBase`1
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core;
using Nop.Data;
using Nop.Services.Events;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

#nullable disable
namespace ZAccount.Nop.Common.Service
{
  public abstract class EntityServiceBase<TEntity> where TEntity : BaseEntity
  {
    private readonly IEventPublisher _eventPublisher;

    public EntityServiceBase(IRepository<TEntity> repository, IEventPublisher eventPublisher)
    {
      this.Repository = repository;
      this._eventPublisher = eventPublisher;
    }

    public IRepository<TEntity> Repository { get; }

    protected virtual IPagedList<TEntity> GetAll(
      int pageIndex = 0,
      int pageSize = 2147483647,
      Func<IQueryable<TEntity>, IQueryable<TEntity>> queryExtension = null)
    {
      IQueryable<TEntity> table = this.Repository.Table;
      IQueryable<TEntity> queryable;
      if (queryExtension != null)
      {
        queryable = queryExtension(table);
      }
      else
      {
        ParameterExpression parameterExpression;
        // ISSUE: method reference
        queryable = (IQueryable<TEntity>) table.OrderBy<TEntity, int>(Expression.Lambda<Func<TEntity, int>>((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (BaseEntity.get_Id))), parameterExpression));
      }
      return (IPagedList<TEntity>) new PagedList<TEntity>(queryable, pageIndex, pageSize, false);
    }

    protected virtual void Insert(TEntity entity, bool publishEvent = true)
    {
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      this.Repository.Insert(entity);
      if (!publishEvent)
        return;
      EventPublisherExtensions.EntityInserted<TEntity>(this._eventPublisher, entity);
    }

    protected virtual void Insert(IEnumerable<TEntity> entities, bool publishEvent = true)
    {
      if (entities == null)
        throw new ArgumentNullException(nameof (entities));
      this.Repository.Insert(entities);
      if (!publishEvent)
        return;
      entities.ToList<TEntity>().ForEach(new Action<TEntity>(((EventPublisherExtensions) this._eventPublisher).EntityInserted<TEntity>));
    }

    protected virtual void Update(TEntity entity, bool publishEvent = true)
    {
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      this.Repository.Update(entity);
      if (!publishEvent)
        return;
      EventPublisherExtensions.EntityUpdated<TEntity>(this._eventPublisher, entity);
    }

    protected virtual void Update(IEnumerable<TEntity> entities, bool publishEvent = true)
    {
      if (entities == null)
        throw new ArgumentNullException(nameof (entities));
      this.Repository.Update(entities);
      if (!publishEvent)
        return;
      entities.ToList<TEntity>().ForEach(new Action<TEntity>(((EventPublisherExtensions) this._eventPublisher).EntityUpdated<TEntity>));
    }

    protected virtual void Delete(TEntity entity, bool publishEvent = true)
    {
      if ((object) entity == null)
        throw new ArgumentNullException(nameof (entity));
      this.Repository.Delete(entity);
      if (!publishEvent)
        return;
      EventPublisherExtensions.EntityDeleted<TEntity>(this._eventPublisher, entity);
    }

    protected virtual void Delete(IEnumerable<int> idsToDelete, bool publishEvent = true)
    {
      if (idsToDelete == null)
        throw new ArgumentNullException(nameof (idsToDelete));
      ParameterExpression parameterExpression1;
      ParameterExpression parameterExpression2;
      // ISSUE: method reference
      // ISSUE: reference to a compiler-generated field
      // ISSUE: method reference
      // ISSUE: method reference
      this.Delete((IEnumerable<TEntity>) this.GetAll(queryExtension: (Func<IQueryable<TEntity>, IQueryable<TEntity>>) (query => (IQueryable<TEntity>) query.Where<TEntity>(Expression.Lambda<Func<TEntity, bool>>((Expression) Expression.Call((Expression) null, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (Enumerable.Contains)), new Expression[2]
      {
        this.idsToDelete,
        (Expression) Expression.Property((Expression) parameterExpression1, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (BaseEntity.get_Id)))
      }), parameterExpression1)).OrderBy<TEntity, int>(Expression.Lambda<Func<TEntity, int>>((Expression) Expression.Property((Expression) parameterExpression2, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (BaseEntity.get_Id))), parameterExpression2)))), publishEvent);
    }

    protected virtual void Delete(IEnumerable<TEntity> entities, bool publishEvent = true)
    {
      if (entities == null)
        throw new ArgumentNullException(nameof (entities));
      this.Repository.Delete(entities);
      if (!publishEvent)
        return;
      entities.ToList<TEntity>().ForEach(new Action<TEntity>(((EventPublisherExtensions) this._eventPublisher).EntityDeleted<TEntity>));
    }

    protected virtual TEntity GetOneById(
      int id,
      Func<IQueryable<TEntity>, IQueryable<TEntity>> queryExtension = null)
    {
      // ISSUE: object of a compiler-generated type is created
      // ISSUE: variable of a compiler-generated type
      EntityServiceBase<TEntity>.\u003C\u003Ec__DisplayClass130 cDisplayClass130 = new EntityServiceBase<TEntity>.\u003C\u003Ec__DisplayClass13_0();
      // ISSUE: reference to a compiler-generated field
      cDisplayClass130.id = id;
      ParameterExpression parameterExpression;
      // ISSUE: method reference
      // ISSUE: field reference
      // ISSUE: type reference
      return this.GetOne(Expression.Lambda<Func<TEntity, bool>>((Expression) Expression.Equal((Expression) Expression.Property((Expression) parameterExpression, (MethodInfo) MethodBase.GetMethodFromHandle(__methodref (BaseEntity.get_Id))), (Expression) Expression.Field((Expression) Expression.Constant((object) cDisplayClass130, typeof (EntityServiceBase<TEntity>.\u003C\u003Ec__DisplayClass13_0)), FieldInfo.GetFieldFromHandle(__fieldref (EntityServiceBase<TEntity>.\u003C\u003Ec__DisplayClass13_0.id), __typeref (EntityServiceBase<TEntity>.\u003C\u003Ec__DisplayClass13_0)))), parameterExpression), queryExtension);
    }

    protected virtual TEntity GetOne(
      Expression<Func<TEntity, bool>> whereExpression,
      Func<IQueryable<TEntity>, IQueryable<TEntity>> queryExtension = null)
    {
      if (whereExpression == null)
        throw new ArgumentNullException(nameof (whereExpression));
      return (queryExtension == null ? this.Repository.Table : queryExtension(this.Repository.Table)).FirstOrDefault<TEntity>(whereExpression);
    }
  }
}
