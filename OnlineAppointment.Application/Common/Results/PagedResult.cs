using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OnlineAppointment.Application.Common.Results
{


    public class PagedResult<T> : Result<T>
    {
        public int Page { get; set; }
        public int Size { get; set; }
        public int TotalCount { get; set; }
        public int TotalPage { get; set; }

        public static PagedResult<T> Ok(T? data, int page, int size, int totalCount, string? message = null)
            => new()
            {
                IsSuccess = true,
                Data = data,
                Message = message,
                Page = page,
                Size = size,
                TotalCount = totalCount,
                TotalPage = (int)Math.Ceiling((double)totalCount / size)
            };
    }

}
