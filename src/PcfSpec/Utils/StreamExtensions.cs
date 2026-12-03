using System.Buffers;
using System.Buffers.Binary;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;

[assembly: InternalsVisibleTo("PcfSpec.Tests")]
namespace PcfSpec.Utils;

internal static class StreamExtensions
{
    extension(Stream stream)
    {
        public byte[] ReadBytes(int size, bool throwOnEndOfStream = true)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(size);
            if (size == 0)
            {
                return [];
            }

            var buffer = new byte[size];
            var numRead = stream.ReadAtLeast(buffer, size, throwOnEndOfStream);
            if (numRead != size)
            {
                var newBuffer = new byte[numRead];
                Buffer.BlockCopy(buffer, 0, newBuffer, 0, numRead);
                buffer = newBuffer;
            }
            return buffer;
        }

        public byte ReadUInt8()
        {
            var b = stream.ReadByte();
            if (b == -1)
            {
                throw new EndOfStreamException("Unable to read beyond the end of the stream.");
            }
            return (byte)b;
        }

        public byte[] ReadUInt8Array(int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new byte[count];
            stream.ReadExactly(values);
            return values;
        }

        public sbyte ReadInt8()
        {
            var b = stream.ReadByte();
            if (b == -1)
            {
                throw new EndOfStreamException("Unable to read beyond the end of the stream.");
            }
            return (sbyte)b;
        }

        public sbyte[] ReadInt8Array(int count)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new sbyte[count];
            stream.ReadExactly(MemoryMarshal.AsBytes(values.AsSpan()));
            return values;
        }

        public ushort ReadUInt16(bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[2];
            stream.ReadExactly(span);
            return msByteFirst ? BinaryPrimitives.ReadUInt16BigEndian(span) : BinaryPrimitives.ReadUInt16LittleEndian(span);
        }

        public ushort[] ReadUInt16Array(int count, bool msByteFirst = false)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new ushort[count];
            var target = values.AsSpan();
            stream.ReadExactly(MemoryMarshal.AsBytes(target));
            if (msByteFirst != !BitConverter.IsLittleEndian)
            {
                for (var i = 0; i < target.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(target[i]);
                }
            }
            return values;
        }

        public short ReadInt16(bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[2];
            stream.ReadExactly(span);
            return msByteFirst ? BinaryPrimitives.ReadInt16BigEndian(span) : BinaryPrimitives.ReadInt16LittleEndian(span);
        }

        public short[] ReadInt16Array(int count, bool msByteFirst = false)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new short[count];
            var target = values.AsSpan();
            stream.ReadExactly(MemoryMarshal.AsBytes(target));
            if (msByteFirst != !BitConverter.IsLittleEndian)
            {
                for (var i = 0; i < target.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(target[i]);
                }
            }
            return values;
        }

        public uint ReadUInt32(bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[4];
            stream.ReadExactly(span);
            return msByteFirst ? BinaryPrimitives.ReadUInt32BigEndian(span) : BinaryPrimitives.ReadUInt32LittleEndian(span);
        }

        public uint[] ReadUInt32Array(int count, bool msByteFirst = false)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new uint[count];
            var target = values.AsSpan();
            stream.ReadExactly(MemoryMarshal.AsBytes(target));
            if (msByteFirst != !BitConverter.IsLittleEndian)
            {
                for (var i = 0; i < target.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(target[i]);
                }
            }
            return values;
        }

        public int ReadInt32(bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[4];
            stream.ReadExactly(span);
            return msByteFirst ? BinaryPrimitives.ReadInt32BigEndian(span) : BinaryPrimitives.ReadInt32LittleEndian(span);
        }

        public int[] ReadInt32Array(int count, bool msByteFirst = false)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(count);
            if (count == 0)
            {
                return [];
            }

            var values = new int[count];
            var target = values.AsSpan();
            stream.ReadExactly(MemoryMarshal.AsBytes(target));
            if (msByteFirst != !BitConverter.IsLittleEndian)
            {
                for (var i = 0; i < target.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(target[i]);
                }
            }
            return values;
        }

        public string ReadString()
        {
            var buffer = ArrayPool<byte>.Shared.Rent(256);
            try
            {
                var size = 0;
                while (true)
                {
                    var b = stream.ReadUInt8();
                    if (b == 0)
                    {
                        break;
                    }

                    if (size == buffer.Length)
                    {
                        var newBuffer = ArrayPool<byte>.Shared.Rent(size * 2);
                        Buffer.BlockCopy(buffer, 0, newBuffer, 0, size);
                        ArrayPool<byte>.Shared.Return(buffer);
                        buffer = newBuffer;
                    }

                    buffer[size] = b;
                    size += 1;
                }
                return Encoding.UTF8.GetString(buffer, 0, size);
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public bool ReadBool() => stream.ReadUInt8() != 0;

        public int WriteBytes(ReadOnlySpan<byte> buffer)
        {
            if (buffer.IsEmpty)
            {
                return 0;
            }

            stream.Write(buffer);
            return buffer.Length;
        }

        public int WriteUInt8(byte value)
        {
            stream.WriteByte(value);
            return 1;
        }

        public int WriteUInt8Array(ReadOnlySpan<byte> values)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            stream.Write(values);
            return values.Length;
        }

        public int WriteInt8(sbyte value)
        {
            stream.WriteByte((byte)value);
            return 1;
        }

        public int WriteInt8Array(ReadOnlySpan<sbyte> values)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            stream.Write(MemoryMarshal.Cast<sbyte, byte>(values));
            return values.Length;
        }

        public int WriteUInt16(ushort value, bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[2];
            if (msByteFirst)
            {
                BinaryPrimitives.WriteUInt16BigEndian(span, value);
            }
            else
            {
                BinaryPrimitives.WriteUInt16LittleEndian(span, value);
            }
            return stream.WriteBytes(span);
        }

        public int WriteUInt16Array(ReadOnlySpan<ushort> values, bool msByteFirst = false)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            var size = values.Length * 2;

            if (msByteFirst == !BitConverter.IsLittleEndian)
            {
                stream.Write(MemoryMarshal.Cast<ushort, byte>(values));
                return size;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                var target = MemoryMarshal.Cast<byte, ushort>(buffer.AsSpan(0, size));
                for (var i = 0; i < values.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(values[i]);
                }

                stream.Write(buffer, 0, size);
                return size;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int WriteInt16(short value, bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[2];
            if (msByteFirst)
            {
                BinaryPrimitives.WriteInt16BigEndian(span, value);
            }
            else
            {
                BinaryPrimitives.WriteInt16LittleEndian(span, value);
            }
            return stream.WriteBytes(span);
        }

        public int WriteInt16Array(ReadOnlySpan<short> values, bool msByteFirst = false)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            var size = values.Length * 2;

            if (msByteFirst == !BitConverter.IsLittleEndian)
            {
                stream.Write(MemoryMarshal.Cast<short, byte>(values));
                return size;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                var target = MemoryMarshal.Cast<byte, short>(buffer.AsSpan(0, size));
                for (var i = 0; i < values.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(values[i]);
                }

                stream.Write(buffer, 0, size);
                return size;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int WriteUInt32(uint value, bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[4];
            if (msByteFirst)
            {
                BinaryPrimitives.WriteUInt32BigEndian(span, value);
            }
            else
            {
                BinaryPrimitives.WriteUInt32LittleEndian(span, value);
            }
            return stream.WriteBytes(span);
        }

        public int WriteUInt32Array(ReadOnlySpan<uint> values, bool msByteFirst = false)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            var size = values.Length * 4;

            if (msByteFirst == !BitConverter.IsLittleEndian)
            {
                stream.Write(MemoryMarshal.Cast<uint, byte>(values));
                return size;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                var target = MemoryMarshal.Cast<byte, uint>(buffer.AsSpan(0, size));
                for (var i = 0; i < values.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(values[i]);
                }

                stream.Write(buffer, 0, size);
                return size;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int WriteInt32(int value, bool msByteFirst = false)
        {
            Span<byte> span = stackalloc byte[4];
            if (msByteFirst)
            {
                BinaryPrimitives.WriteInt32BigEndian(span, value);
            }
            else
            {
                BinaryPrimitives.WriteInt32LittleEndian(span, value);
            }
            return stream.WriteBytes(span);
        }

        public int WriteInt32Array(ReadOnlySpan<int> values, bool msByteFirst = false)
        {
            if (values.Length == 0)
            {
                return 0;
            }

            var size = values.Length * 4;

            if (msByteFirst == !BitConverter.IsLittleEndian)
            {
                stream.Write(MemoryMarshal.Cast<int, byte>(values));
                return size;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                var target = MemoryMarshal.Cast<byte, int>(buffer.AsSpan(0, size));
                for (var i = 0; i < values.Length; i++)
                {
                    target[i] = BinaryPrimitives.ReverseEndianness(values[i]);
                }

                stream.Write(buffer, 0, size);
                return size;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int WriteString(string value)
        {
            if (value.Length == 0)
            {
                stream.WriteByte(0);
                return 1;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(Encoding.UTF8.GetMaxByteCount(value.Length));
            try
            {
                var size = Encoding.UTF8.GetBytes(value, buffer);
                stream.Write(buffer, 0, size);
                stream.WriteByte(0);
                return size + 1;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int WriteBool(bool value) => stream.WriteUInt8(value ? (byte)1 : (byte)0);

        public int WriteNulls(int size)
        {
            ArgumentOutOfRangeException.ThrowIfNegative(size);
            if (size == 0)
            {
                return 0;
            }

            if (size <= 64)
            {
                Span<byte> span = stackalloc byte[size];
                span.Clear();
                stream.Write(span);
                return size;
            }

            var buffer = ArrayPool<byte>.Shared.Rent(size);
            try
            {
                Array.Clear(buffer, 0, size);
                stream.Write(buffer, 0, size);
                return size;
            }
            finally
            {
                ArrayPool<byte>.Shared.Return(buffer);
            }
        }

        public int AlignTo4Bytes() => stream.WriteNulls((int)(3 - (stream.Position + 3) % 4));
    }
}
