using io.nem2.sdk.Infrastructure;
using io.nem2.sdk.Infrastructure.Responses;
using Org.BouncyCastle.Crypto.Digests;
using System.Diagnostics;

namespace io.nem2.sdk.Model.Transactions
{
    public class AggregatePayload : TransactionFields
    {
        public byte[] TransactionsHash { get; set; }

        public uint PayloadSize { get; set; }

        public SignedTransaction[] EmbeddedTransactions { get; set; }

        public List<Cosignature> Cosignatures = new List<Cosignature>();

        internal bool IsComplete { get; set; }

        public AggregatePayload(Transaction[] transactions, bool isComplete)
        {
            IsComplete = isComplete;

            EmbeddedTransactions = new SignedTransaction[transactions.Count()];

            for (int i = 0; i < transactions.Count(); i++)
            {
                EmbeddedTransactions[i] = transactions[i].Prepare();
                Debug.WriteLine(EmbeddedTransactions[0].Payload.ToHex());
				PayloadSize += (uint)EmbeddedTransactions[i].Payload.Length;
            }
 
            TransactionsHash 
                = CalculateMerkleRoot(
                    EmbeddedTransactions.Select(e => e.Hash.FromHex()).ToArray()
                    );
        }

        private byte[] CalculateMerkleRoot(byte[][] embeddedTransactionHashes)
        {
            var numRemainingHashes = embeddedTransactionHashes.Length;

            var sha3Hasher = new Sha3Digest(256);

            while (1 < numRemainingHashes)
            {
                int i = 0;

                while (i < numRemainingHashes)
                {
                    sha3Hasher.BlockUpdate(embeddedTransactionHashes[i], 0, 32);

                    if (i + 1 < numRemainingHashes)
                    {
                        sha3Hasher.BlockUpdate(embeddedTransactionHashes[i + 1], 0, 32);
                    }
                    else
                    {
                        // duplicate
                        sha3Hasher.BlockUpdate(embeddedTransactionHashes[i], 0, 32);
                        numRemainingHashes += 1;
                    }

                    sha3Hasher.DoFinal(embeddedTransactionHashes[(int)Math.Floor((double)i / 2)]);
                    i += 2;
                }

                numRemainingHashes = (int)Math.Floor((double)numRemainingHashes / 2);
            }

            return embeddedTransactionHashes[0];
        }

        internal override void SerializeTransactionExtension(DataSerializer serializer)
        {
            serializer.SerializeProperty(TransactionsHash);
            serializer.SerializeProperty(PayloadSize);
            serializer.SerializeProperty(new byte[4]);

            foreach (SignedTransaction p in EmbeddedTransactions)
                serializer.SerializeProperty(p.Payload);

            foreach (Cosignature c in Cosignatures)
            {
                serializer.SerializeProperty((ulong)0);
                serializer.SerializeProperty(c.SignerPublicKey.FromHex());
                serializer.SerializeProperty(c.Signature.FromHex());
            }
        }

        internal override uint AddExtensionSize()
        {
            return (uint)(32 + 4 + 4 + (int)PayloadSize);
        }

        internal override byte SetVersion()
        {
            return 0x03;
        }

        internal override TransactionTypes.Types SetType()
        {
            return IsComplete ? TransactionTypes.Types.AGGREGATE_COMPLETE : TransactionTypes.Types.AGGREGATE_BONDED;
        }

        private static byte[] Hash(byte[] data)
        {
            var hash = new byte[32];

            var sha3Hasher = new Sha3Digest(256);
            sha3Hasher.BlockUpdate(data, 0, data.Length);
            sha3Hasher.DoFinal(hash, 0);

            return hash;
        }
    }
}