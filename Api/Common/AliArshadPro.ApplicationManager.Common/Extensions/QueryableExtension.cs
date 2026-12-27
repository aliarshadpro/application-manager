using System.Linq.Expressions;

namespace AliArshadPro.ApplicationManager.Common.Extensions;

public static class QueryableExtension
{
    private static IQueryable<TSource> ApplySorting<TSource, TKey>(this IQueryable<TSource> query, Expression<Func<TSource, TKey>> keySelector, bool isDescending = false)
    {
        return isDescending ? query.OrderByDescending(keySelector) : query.OrderBy(keySelector);
    }

    public static IQueryable<TSource> OrderByIf<TSource, TKey>(this IQueryable<TSource> query, bool condition, Expression<Func<TSource, TKey>> keySelector, bool isDescending = true)
    {
        return condition ? query.ApplySorting(keySelector, isDescending) : query;
    }

    public static IQueryable<TSource> PageBy<TSource>(this IQueryable<TSource> query, uint pageNumber, uint pageSize)
    {
        return query.Skip((int)((pageNumber - 1) * pageSize)).Take((int)pageSize);
    }
}