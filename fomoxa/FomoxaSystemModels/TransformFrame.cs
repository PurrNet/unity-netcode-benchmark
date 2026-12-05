// Copied by com.fomoxa.networking from its system models. Edit the package, not this file.
using System;
using Fomoxa;

namespace Fomoxa.Networking.Messaging
{
    [Network]
    [Codec("net")]
    public class TransformFrame
    {
        [Network("u32")]
        [Codec("net")]
        public uint Tick { get; set; }

        [Network("bytes")]
        [Codec("net")]
        public ReadOnlyMemory<byte> Items { get; set; }
    }
}
