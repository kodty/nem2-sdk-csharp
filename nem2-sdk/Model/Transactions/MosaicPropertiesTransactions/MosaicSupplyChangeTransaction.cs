using io.nem2.sdk.Infrastructure;
using io.nem2.sdk.Model;
using io.nem2.sdk.Model.Articles;
using io.nem2.sdk.Model.Transactions;

namespace io.nem2.sdk.Model.Transactions
{   
    public class MosaicSupplyChangeTransaction : TransactionFields
    {
		internal override void SerializeTransactionExtension(DataSerializer serializer)
        {
            serializer.SerializeProperty(MosaicId);
            serializer.SerializeProperty(Delta);
            serializer.SerializeProperty(SupplyType);
        }

        public MosaicSupplyChangeTransaction(ulong delta, ulong mosaicId, MosaicSupplyType.Type supplyType)
        {
			MosaicId = mosaicId;
            Delta = delta;
            SupplyType = supplyType.GetValue();
        }

        public ulong MosaicId { get; set; }

        public ulong Delta { get; set; }

        public byte SupplyType { get; set; }

        internal override uint AddExtensionSize()
        {
            return 17;
        }

        internal override byte SetVersion()
        {
            return 0x01;
        }

        internal override TransactionTypes.Types SetType()
        {
            return TransactionTypes.Types.MOSAIC_SUPPLY_CHANGE;
        }
    }
}
