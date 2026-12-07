using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace io.nem2.sdk.Model.Articles
{
    public struct TransactionCost
    {
        public TransactionCost(ulong fee, Deadline deadline)
        {
            Fee = fee;
            Deadline = deadline.Ticks;
        }

        public ulong Fee { get; set; }

        public ulong Deadline { get; set; }
    }
}
