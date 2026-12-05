using System;
using System.Collections.Generic;
using System.Text;

namespace GVENBH;

internal static class Extensions // AI generált
{
    public static IOrderedEnumerable<T> OrderBy<T, TKey>(
    this IEnumerable<T> source, Func<T, TKey> keySelector, bool descending)
    => descending ? source.OrderByDescending(keySelector) : source.OrderBy(keySelector);
}
