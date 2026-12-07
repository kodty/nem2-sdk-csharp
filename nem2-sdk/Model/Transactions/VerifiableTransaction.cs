using io.nem2.sdk.Infrastructure;
using Org.BouncyCastle.Crypto.Digests;

namespace io.nem2.sdk.Model.Transactions
{
    public abstract class VerifiableTransaction : Transaction
    {
        public static SimpleTransaction Create(TransactionFields transaction, NetworkType.Types networkType, ulong fee, Deadline deadline) 
        {
            return new SimpleTransaction(transaction, networkType, fee, deadline);
        }

        public static SimpleTransaction<T> Create<T>(T transaction, NetworkType.Types networkType, ulong fee, Deadline deadline) where T : TransactionFields
        {
            return new SimpleTransaction<T>(transaction);
        }

        public static SimpleTransaction<T> Create<T>(T transaction) where T : TransactionFields
        {
            return new SimpleTransaction<T>(transaction);
        }

        public VerifiableTransaction(ISerializableTransaction extension) : base(extension)
        {
            TransactionExtension = extension;
            TransactionFields.Size += 80;
        }

        public ISerializableTransaction TransactionExtension { get; set; }

        public abstract bool IsAggregate();

        public override SignedTransaction Prepare()
        {
            Serialize();

            return new SignedTransaction()
            {
                Payload = Payload,
                PayloadSigned = VerifiablePayload,
                Signature = TransactionExtension.Signature.ToHex(),
                Signer = TransactionExtension.Signer.ToHex(),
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

    }
}
