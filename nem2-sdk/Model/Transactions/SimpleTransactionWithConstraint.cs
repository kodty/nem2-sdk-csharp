using io.nem2.sdk.Infrastructure;
using io.nem2.sdk.Model.Articles;

namespace io.nem2.sdk.Model.Transactions
{
    public class SimpleTransaction<T> : VerifiableTransaction where T : TransactionExtension
    {
        public SimpleTransaction(T extension, NetworkType.Types networkType, TransactionCost cost)
            : base(extension.SetVersion(), networkType.GetNetworkByte(), extension.SetType().GetValue(), cost)
        {
            TransactionExtension = extension;
            Size += (uint)TransactionExtension.AddSize();
        }

        internal override void Extend(DataSerializer serializer) => TransactionExtension.Extend(serializer);

        public T TransactionExtension { get; set; }

        public override bool IsAggregate()
        {
            return typeof(AggregatePayload) == TransactionExtension.GetType();
        }
    }
}
