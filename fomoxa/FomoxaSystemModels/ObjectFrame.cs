// Copied by com.fomoxa.networking from its system models. Edit the package, not this file.
using System;
using Fomoxa;

namespace Fomoxa.Networking.Messaging
{
    [Network]
    [Codec("net")]
    public class ObjectFrame
    {
        [Network("u32")]
        [Codec("net")]
        public uint MessageId { get; set; }

        [Network("u16")]
        [Codec("net")]
        public ushort BodyLength { get; set; }

        [Network("bytes")]
        [Codec("net")]
        public ReadOnlyMemory<byte> Data { get; set; }
    }
}
