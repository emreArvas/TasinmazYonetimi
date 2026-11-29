
using System;
using System.Collections.Generic;

namespace TasinmazYonetimi.DTOs
{
    public class PagedResultDto<T>
    {
        // Sayfadaki kayıtlar
        public List<T> Items { get; set; } = new();

        public int TotalCount { get; set; }

        public int PageNumber { get; set; }

        public int PageSize { get; set; }

        public int TotalPages =>
            PageSize > 0
                ? (int)Math.Ceiling(
                    (double)TotalCount / PageSize)
                : 0;
    }
}
