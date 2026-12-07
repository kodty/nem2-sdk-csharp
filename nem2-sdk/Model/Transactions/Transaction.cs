using io.nem2.sdk.Infrastructure;
using Org.BouncyCastle.Crypto.Digests;

namespace io.nem2.sdk.Model.Transactions
{
    public abstract class Transaction
    {
        public ISerializableTransaction TransactionFields { get; set; }

        internal byte[] Payload { get; set; }

        internal byte[] VerifiablePayload { get; set; }

        public string Hash { get; set; }

        public Transaction(ISerializableTransaction extension)
        {
            TransactionFields = extension;
            TransactionFields.Size += 48; 
            TransactionFields.Size += TransactionFields.AddExtensionSize();

        }

        public static SubTransaction Create(TransactionFields transaction, NetworkType.Types networkType)
        {
            return new SubTransaction(transaction, networkType);
        }

        public static SubTransaction<T> Create<T>(T transaction, NetworkType.Types networkType) where T : TransactionFields
        {
            return new SubTransaction<T>(transaction);
        }

        public static SubTransaction<T> Create<T>(T transaction) where T : TransactionFields
        {
            return new SubTransaction<T>(transaction);
        }

        public Transaction SetSigner(string signer)
        {
            TransactionFields.Signer = signer.FromHex();

            return this;
        }

        public virtual SignedTransaction Prepare()
        {
            //if (Size % 8 != 0)
            //    Size += (uint)((Math.Ceiling((decimal)Size / 8) * 8) - Size);
            
            Serialize();

            return new SignedTransaction()
            {
                Payload = Payload,
                PayloadSigned = VerifiablePayload,
                Signer = TransactionFields.Signer.ToHex(),
                Hash = HashTransaction(TransactionFields.Signer.Concat(Payload).ToArray()).ToHex()
            };
        }

        public static byte[] HashTransaction(byte[] data3)
        {
            var hash = new byte[32];

            var sha3Hasher = new Sha3Digest(256);
            sha3Hasher.BlockUpdate(data3, 0, data3.Length);
            sha3Hasher.DoFinal(hash, 0);

            return hash;
        }

        protected void Serialize()
        {
            Payload = new byte[TransactionFields.Size];
            
            lock (this)
            {
                DataSerializer serializer = new DataSerializer(Payload);

                var headerlen = SerializeSegments(serializer);

                VerifiablePayload = Payload.Take(new Range(headerlen, Payload.Length)).ToArray();
            }
        }

        internal abstract int SerializeSegments(DataSerializer serializer);
    }   
}
