using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public interface ISerializableTransaction
    {
        public uint Size { get; set; }
        public byte[] Signature { get; set; }
        public byte[] Signer { get; set; }
        public int SerializeFields(DataSerializer serializer, int[] excludes);
        internal uint AddExtensionSize();
    }

    public abstract class TransactionFields : ISerializableTransaction
    { 
        public TransactionFields()
        {
            Version = SetVersion();
            Type = SetType().GetValue();
            Signature = new byte[64];
        }

        public TransactionFields(ushort type)
        {
            Version = SetVersion();
            Type = type;
            Signature = new byte[64];
        }

        public uint Size { get; set; }

        public byte[] Signer { get; set; }

        public byte[] Signature { get; set; }

        public byte Version { get; set; }

        public byte Network { get; set; }

        public ushort Type { get; set; }

        public ulong Fee { get; set; }

        public ulong Deadline { get; set; }

        public int SerializeFields(DataSerializer serializer, int[] excludes)
        {
            serializer.SerializeProperty(Size);
            serializer.SerializeProperty(new byte[4]);
            if(excludes[0] == 0)
                serializer.SerializeProperty(Signature);
            serializer.SerializeProperty(Signer);
            serializer.SerializeProperty(new byte[4]);
            serializer.SerializeProperty(Version);
            serializer.SerializeProperty(Network);
            serializer.SerializeProperty(Type);
            if (excludes[0] == 0)
                serializer.SerializeProperty(Fee);
            if (excludes[0] == 0)
                serializer.SerializeProperty(Deadline);

            SerializeTransactionExtension(serializer);

            //if (excludes.Sum() == excludes.Length)
                return 108;
            //else 
            //    return 44;
        }

        internal abstract void SerializeTransactionExtension(DataSerializer serializer);
        internal abstract uint AddExtensionSize();
        internal abstract byte SetVersion();
        internal abstract TransactionTypes.Types SetType();

        uint ISerializableTransaction.AddExtensionSize()
        {
            return AddExtensionSize();
        }
    }
}
