using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SubTransaction<T> : SubTransaction where T : TransactionExtension
    {
        public SubTransaction(T extension, NetworkType.Types networkType) : base(extension, networkType)
        {
            this.TransactionExtension = extension;
        }

        internal override void Extend(DataSerializer serializer) => TransactionExtension.Extend(serializer);

        public new T TransactionExtension { get; set; }
    }
}
