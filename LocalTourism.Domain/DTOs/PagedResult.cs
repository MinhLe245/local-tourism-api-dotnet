using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LocalTourism.Domain.DTOs
{
    public class PagedResult<T>
    {

        public List<T> Items { get; set; } = new List<T>();
        public DateTime? NextCursor { get; set; }
        public bool HasNextPage { get; set; }
        public int TotalCount { get; set; }
        public PagedResult() { }
        public PagedResult(List<T> items, DateTime? nextCursor, bool hasNextPage, int totalCount)
        {
            Items = items;
            NextCursor = nextCursor;
            HasNextPage = hasNextPage;
            TotalCount = totalCount;
        }

    }
}
