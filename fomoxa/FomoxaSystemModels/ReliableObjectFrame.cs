// Copied by com.fomoxa.networking from its system models. Edit the package, not this file.
using System;
using Fomoxa;

namespace Fomoxa.Networking.Messaging
{
    [Network]
    [Codec("net")]
    [NetworkChannel("net", Channel.ReliableOrdered)]
    public class ReliableObjectFrame
    {
        [Network("u32")]
        [Codec("net")]
        public uint MessageId { get; set; }

        [Network("u16")]
        [Codec("net")]
        public ushort BodyLength { get; set; }

        [Network("bytes")]
        [Codec("net")]
        public ReadOnlyMemory<byte> Items { get; set; }
    }
}
