using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SubTransaction<T> : Transaction where T : ISerializableTransaction
    {
        public SubTransaction(T extension, NetworkType.Types networkType) : base(extension)
        {         
            TransactionExtension = extension;
        }

        internal override int SerializeSegments(DataSerializer serializer) => TransactionFields.SerializeFields(serializer, [1, 1, 1]);

        public T TransactionExtension { get; set; }
    }
}
