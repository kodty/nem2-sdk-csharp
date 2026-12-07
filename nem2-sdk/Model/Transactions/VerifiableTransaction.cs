using io.nem2.sdk.Infrastructure;
using Org.BouncyCastle.Crypto.Digests;
using io.nem2.sdk.Model.Articles.Distinct.Symbol;
using io.nem2.sdk.Model.Articles;

namespace io.nem2.sdk.Model.Transactions
{
    public abstract class VerifiableTransaction : Transaction
    {
        public static SimpleTransaction Create(string signer, TransactionExtension transaction, NetworkType.Types networkType, TransactionCost cost)
        {
            return new SimpleTransaction(transaction, networkType, cost) { Signer = signer.FromHex() };
        }

        public static SimpleTransaction<T> Create<T>(string signer, T transaction, NetworkType.Types networkType, TransactionCost cost) where T : TransactionExtension
        {
            return new SimpleTransaction<T>(transaction, networkType, cost) { Signer = signer.FromHex() };
        }

        public VerifiableTransaction(TransactionExtension extension, NetworkType.Types networkType, TransactionCost cost) : base(extension, networkType)
        {
            Size += 80;
            Cost = cost;
            Signature = Signature.Empty;
        }

        public Signature Signature { get; set; }

        public TransactionCost Cost { get; set; }

        public byte[] VerifiedPayload { get; set; }

        public abstract bool IsAggregate();

        public override SignedTransaction Prepare()
        {
            Serialize();

            return new SignedTransaction()
            {
                Payload = Payload,
                PayloadSigned = VerifiablePayload,
                Signature = Signature.Value.ToHex(),
                Signer = Signer.ToHex(),
                Hash = Hash,
                IsAggregate = IsAggregate()
            };
        }

        public static byte[] HashTransaction(byte[] signature, byte[] signer, byte[] signBytes)
        {
            var hash = new byte[32];

            var sha3Hasher = new Sha3Digest(256);
            sha3Hasher.BlockUpdate(signature, 0, signature.Length);
            sha3Hasher.BlockUpdate(signer, 0, signer.Length);
            sha3Hasher.BlockUpdate(signBytes, 0, signBytes.Length);
            sha3Hasher.DoFinal(hash, 0);

            return hash;
        }

        protected override void Serialize()
        {
            lock (this)
            {
                DataSerializer serializer = new DataSerializer(Payload);

                serializer.SerializeProperty(Size);
                serializer.SerializeProperty(new byte[4]);
                serializer.SerializeProperty(Signature.Value);
                serializer.SerializeProperty(Signer);
                serializer.SerializeProperty(new byte[4]);
                serializer.SerializeProperty(Version);
                serializer.SerializeProperty(Network);
                serializer.SerializeProperty(Type);
                serializer.SerializeProperty(Cost.Fee);
                serializer.SerializeProperty(Cost.Deadline);

                Extend(serializer);

                VerifiablePayload = Payload.Take(new Range(108, Payload.Length)).ToArray();
            }

        }
    }
}
