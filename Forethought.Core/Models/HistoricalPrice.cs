using System;
using System.Collections.Generic;
using System.Text;

namespace Forethought.Core.Models
{
    public class HistoricalPrice
    {
        public string Symbol { get; set; } = string.Empty;

        public DateTime PriceDate { get; set; }

        public decimal ClosePrice { get; set; }
    }
}