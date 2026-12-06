using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SubTransaction : Transaction
    {
        public SubTransaction(TransactionFields extension, NetworkType.Types networkType) : base(extension)
        {
            TransactionExtension = extension;
            TransactionExtension.Network = networkType.GetNetworkByte();
        }

        internal override int SerializeSegments(DataSerializer serializer) => TransactionFields.SerializeFields(serializer, [0, 0, 0]);

        public TransactionFields TransactionExtension { get; set; }
    }
}
