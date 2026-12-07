using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace io.nem2.sdk.Model.Articles.Distinct.Symbol
{       
    public struct Signature
    {
        public static readonly Signature Empty = new Signature(new byte[64]);
        public Signature(byte[] value)
        {
            Value = value;
        }
        public byte[] Value { get; }
    }
}
