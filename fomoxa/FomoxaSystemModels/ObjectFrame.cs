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
        public ReadOnlyMemory<byte> Items { get; set; }

        [Obsolete("Renamed to Items in 0.8.0. Regenerate the project's code; generated code no longer uses this property.")]
        public ReadOnlyMemory<byte> Data
        {
            get => Items;
            set => Items = value;
        }
    }
}
