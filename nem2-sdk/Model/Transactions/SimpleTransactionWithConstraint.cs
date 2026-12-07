using io.nem2.sdk.Infrastructure;
using io.nem2.sdk.Model.Articles;

namespace io.nem2.sdk.Model.Transactions
{
    public class SimpleTransaction<T> : SimpleTransaction where T : TransactionExtension
    {
        public SimpleTransaction(T extension, NetworkType.Types networkType, TransactionCost cost) : base(extension, networkType, cost)
        {
            this.TransactionExtension = extension;
        }

        internal override void Extend(DataSerializer serializer) => TransactionExtension.Extend(serializer);

        public new T TransactionExtension { get; set; }
    }
}
