using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class SimpleTransaction<T> : VerifiableTransaction where T : ISerializableTransaction
    {
        public SimpleTransaction(T extension) : base(extension)
        {
            TransactionFields = extension;
        }

        internal override int SerializeSegments(DataSerializer serializer) => TransactionFields.SerializeFields(serializer, [0,0,0]);

        public T TransactionFields { get; set; } 

        public override bool IsAggregate()
        {
            return typeof(AggregatePayload) == TransactionFields.GetType();
        }
    }
}
