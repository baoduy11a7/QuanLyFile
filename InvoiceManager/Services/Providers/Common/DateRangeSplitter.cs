using System;
using System.Collections.Generic;

namespace InvoiceManager.Services.Providers.Common
{
    public static class DateRangeSplitter
    {
        /// <summary>
        /// Chia nhỏ khoảng ngày theo từng tháng dương lịch (01/MM -> ngày cuối tháng MM)
        /// để luôn tuân thủ tuyệt đối giới hạn "không quá 1 tháng" của Cổng Tổng cục Thuế
        /// (tránh lỗi HTTP 400 ở các tháng 28/29/30 ngày như tháng 2, 4, 6, 9, 11).
        /// </summary>
        public static IEnumerable<(DateTime Start, DateTime End)> SplitByCalendarMonth(DateTime fromDate, DateTime toDate)
        {
            if (fromDate > toDate)
            {
                var temp = fromDate;
                fromDate = toDate;
                toDate = temp;
            }

            var currentStart = fromDate.Date;
            var finalEnd = toDate.Date;

            while (currentStart <= finalEnd)
            {
                var daysInMonth = DateTime.DaysInMonth(currentStart.Year, currentStart.Month);
                var monthEnd = new DateTime(currentStart.Year, currentStart.Month, daysInMonth);
                var currentEnd = monthEnd < finalEnd ? monthEnd : finalEnd;

                yield return (currentStart, currentEnd);

                currentStart = currentEnd.AddDays(1);
            }
        }

        /// <summary>
        /// Chia nhỏ khoảng ngày thành từng chu kỳ nhỏ hơn (mặc định tối đa 31 ngày)
        /// để tránh vượt quá giới hạn truy vấn của Cổng Tổng cục Thuế.
        /// </summary>
        public static IEnumerable<(DateTime Start, DateTime End)> Split(DateTime fromDate, DateTime toDate, int maxDays = 31)
        {
            if (maxDays >= 28)
            {
                foreach (var chunk in SplitByCalendarMonth(fromDate, toDate))
                {
                    yield return chunk;
                }
                yield break;
            }

            if (fromDate > toDate)
            {
                var temp = fromDate;
                fromDate = toDate;
                toDate = temp;
            }

            var currentStart = fromDate.Date;
            var finalEnd = toDate.Date;

            while (currentStart <= finalEnd)
            {
                var currentEnd = currentStart.AddDays(maxDays - 1);
                if (currentEnd > finalEnd)
                {
                    currentEnd = finalEnd;
                }

                yield return (currentStart, currentEnd);

                currentStart = currentEnd.AddDays(1);
            }
        }
    }
}
