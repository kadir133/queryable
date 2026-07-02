using System;
using System.Collections.Generic;
using System.Linq.Expressions;

namespace Enovis.ELiteORM.Queryable
{
    public interface IAggregateQueryable<T>
    {
        TMin Min<TMin>(Expression<Func<T, TMin>> minSelector, TMin defaultVal = default) where TMin : IComparable<TMin>, IConvertible;
        TMax Max<TMax>(Expression<Func<T, TMax>> maxSelector, TMax defaultVal = default) where TMax : IComparable<TMax>, IConvertible;
    }

    public interface IGroupedAggregateQueryable<T, TGroup>
    {
        List<TMin> Min<TMin>(Expression<Func<T, TMin>> minSelector) where TMin : IComparable<TMin>, IConvertible;
        List<TMax> Max<TMax>(Expression<Func<T, TMax>> maxSelector) where TMax : IComparable<TMax>, IConvertible;
    }
}
