using System;
using System.IO;

// WBX2 is a data-only patch. Lengths and positions are little-endian uint32.
// The caller verifies the base, patch and completed target by SHA-256.
static class WolverinePatchCodec {
    public static void Apply(string original, string patch, string output) {
        byte[] a = File.ReadAllBytes(original);
        using (var reader = new BinaryReader(File.OpenRead(patch))) {
            if (reader.ReadUInt32() != 0x32584257) throw new InvalidDataException("Expected a WBX2 patch.");
            int n = reader.ReadInt32(), m = reader.ReadInt32(), pivot = reader.ReadInt32();
            if (a.Length != n || m < 1 || m > 67108864 || pivot < 0 || pivot > Math.Min(m,n))
                throw new InvalidDataException("Invalid patch lengths.");
            byte[] b = new byte[m];
            Buffer.BlockCopy(a,0,b,0,pivot);
            if (Math.Min(n,m) > pivot) {
                if (m < n) throw new InvalidDataException("Invalid patch pivot.");
                Buffer.BlockCopy(a,pivot,b,pivot+m-n,n-pivot);
            }
            int next = 0;
            while (reader.BaseStream.Position < reader.BaseStream.Length) {
                int pos = reader.ReadInt32(), count = reader.ReadInt32();
                if (pos < next || count < 1 || count > 4096 || pos > m-count)
                    throw new InvalidDataException("Invalid patch span.");
                byte[] data = reader.ReadBytes(count);
                if (data.Length != count) throw new EndOfStreamException("Truncated patch.");
                for(int i=0; i<count; i++) b[pos+i] ^= data[i];
                next = pos + count;
            }
            File.WriteAllBytes(output,b);
        }
    }
}
