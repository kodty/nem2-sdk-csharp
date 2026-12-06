using io.nem2.sdk.Infrastructure;

namespace io.nem2.sdk.Model.Transactions
{
    public class KeyLinkTransaction : TransactionFields
    {
		internal override void SerializeTransactionExtension(DataSerializer serializer)
        {
            serializer.SerializeProperty(LinkedPublicKey);
            serializer.SerializeProperty(LinkAction);        
        }

        public KeyLinkTransaction(TransactionTypes.Types type, string linkedPublicKey, byte linkAction) : base(type.GetValue())
        {
			LinkedPublicKey = linkedPublicKey.FromHex();
            LinkAction = linkAction;           
        }

        public byte[] LinkedPublicKey { get; set; }

        public byte LinkAction { get; set; }

        public TransactionTypes.Types TransactionType { get; set; }

        internal override uint AddExtensionSize()
        {
            return 33;
        }

        internal override byte SetVersion()
        {
            return 0x01;
        }

        internal override TransactionTypes.Types SetType()
        {
            return TransactionType;
        }
    }
}
