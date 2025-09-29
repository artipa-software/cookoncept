// Decompiled with JetBrains decompiler
// Type: ZAccount.Nop.Common.Mapper.MappingExtensions
// Assembly: ZAccount.Nop.Common, Version=43.0.9.0, Culture=neutral, PublicKeyToken=null
// MVID: 4BDC2B78-E83F-4AE8-A4C5-C7075A5AB71B
// Assembly location: C:\Data\temp\zasilkovna\ZAccount.Nop.Common.dll

using Nop.Core.Infrastructure.Mapper;

#nullable disable
namespace ZAccount.Nop.Common.Mapper
{
  public static class MappingExtensions
  {
    public static TDestination MapTo<TSource, TDestination>(this TSource source)
    {
      return AutoMapperConfiguration.Mapper.Map<TSource, TDestination>(source);
    }

    public static TDestination MapTo<TSource, TDestination>(
      this TSource source,
      TDestination destination)
    {
      return AutoMapperConfiguration.Mapper.Map<TSource, TDestination>(source, destination);
    }
  }
}
