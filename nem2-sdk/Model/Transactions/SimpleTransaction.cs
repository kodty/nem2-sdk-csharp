using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SimpleTransaction : VerifiableTransaction
    {
        public SimpleTransaction(TransactionFields extension, NetworkType.Types networkType, ulong fee, Deadline deadline)
            : base(extension)
        {
            TransactionExtension = extension;
            TransactionExtension.Network = networkType.GetNetworkByte();
            TransactionExtension.Fee = fee;
            TransactionExtension.Deadline = deadline.Ticks;

        }

        internal override int SerializeSegments(DataSerializer serializer) => TransactionFields.SerializeFields(serializer, [0, 0, 0]);

        public TransactionFields TransactionExtension { get; set; }

        public override bool IsAggregate()
        {
            return typeof(AggregatePayload) == TransactionExtension.GetType();
        }
    }
}
