using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SubTransaction : Transaction
    {
        public SubTransaction(TransactionExtension extension, NetworkType.Types networkType) : base(extension, networkType)
        {
            TransactionExtension = extension;
            Size += (uint)TransactionExtension.AddSize();
            Payload = new byte[Size];
        }

        internal override void Extend(DataSerializer serializer) => TransactionExtension.Extend(serializer);

        public TransactionExtension TransactionExtension { get; set; }
    }
}
