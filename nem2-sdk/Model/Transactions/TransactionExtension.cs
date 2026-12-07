using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public abstract class TransactionExtension
    {
        internal abstract void Extend(DataSerializer serializer);
        internal abstract int AddSize();
        internal virtual byte SetVersion => 0x01;
        internal abstract TransactionTypes.Types SetType();
    }
}
