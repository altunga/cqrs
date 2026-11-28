using CommerceCqrs.Application.Common.Models;

namespace CommerceCqrs.Application.Common.Extensions;

public static class PagedResultExtensions
{
    extension<T>(PagedResult<T> page)
    {
        public bool IsEmpty => page.Items.Count == 0;
        public bool HasMore => page.Skip + page.Items.Count < page.TotalCount;
        public T this[int index] => page.Items[index];
        public T this[Index index] => page.Items[index.GetOffset(page.Items.Count)];
    }
}
