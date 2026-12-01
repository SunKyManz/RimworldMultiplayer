using System;
using System.IO;

namespace Multiplayer.Common;

public record FragmentedPacket(
    Packets Id,
    MemoryStream Data,
    uint ReceivedPartsCount,
    uint ExpectedPartsCount,
    uint ReceivedSize,
    uint ExpectedSize)
{
    internal MemoryStream Data { get; } = Data;
    public uint ReceivedSize { get; internal set; } = ReceivedSize;
    public uint ReceivedPartsCount { get; internal set; } = ReceivedPartsCount;

    internal static FragmentedPacket Create(Packets id, uint expectedPartsCount, uint expectedSize, uint initialCapacity) =>
        new(id, new MemoryStream(Convert.ToInt32(initialCapacity)), ReceivedPartsCount: 0, expectedPartsCount, 0,
            expectedSize);
}
