using System;
using System.IO;
using System.Text;

// Only reads blocks with a matching SHA-256 in the embedded release manifest.
static class Stock {
    static int Int(byte[] b,int i) { return BitConverter.ToInt32(b,i); }
    static int Extended(byte[] b,ref int p,int mask) {
        int n=mask;
        while(b[p]==0) { n+=255; p++; }
        return n+b[p++];
    }
    // LZO1X stream in the PC game's UE3 bulk data. Each block has its own dictionary.
    static void Block(byte[] src,int pos,int end,byte[] dst,int start,int size) {
        int p=pos,q=start,prev=0,limit=start+size;
        if(src[p]>17) {
            int n=src[p++]-17;
            Buffer.BlockCopy(src,p,dst,q,n); q+=n;p+=n;prev=Math.Min(n,4);
        }
        while(p<end) {
            int tag=src[p++],count,distance,tail;
            if(tag<16 && prev==0) {
                int n=3+(tag==0?Extended(src,ref p,15):tag);
                if(q+n>limit || p+n>end) throw new InvalidDataException("Invalid literal length.");
                Buffer.BlockCopy(src,p,dst,q,n); p+=n;q+=n;prev=4;continue;
            }
            if(tag<16) {
                count=prev==4?3:2;
                distance=1+(tag>>2)+4*src[p++]+(prev==4?2048:0); tail=tag&3;
            } else if(tag>=64) {
                count=(tag>>5)+1;
                distance=1+((tag>>2)&7)+8*src[p++];tail=tag&3;
            } else {
                int mask=tag>=32?31:7;
                count=2+((tag&mask)==0?Extended(src,ref p,mask):tag&mask);
                int pair=src[p]+256*src[p+1];p+=2;
                tail=pair&3;distance=pair>>2;
                if(tag>=32) distance++;
                else {
                    distance+=(tag&8)<<11;
                    if(distance==0) {
                        if(p==end && q==limit && count==3) return;
                        throw new InvalidDataException("Invalid end of block.");
                    }
                    distance+=16384;
                }
            }
            if(q-distance<start || q+count+tail>limit || p+tail>end) throw new InvalidDataException("Invalid texture block.");
            for(int i=0;i<count;i++) { dst[q]=dst[q-distance];q++; }
            for(int i=0;i<tail;i++) dst[q++]=src[p++];
            prev=tail;
        }
        throw new InvalidDataException("Incomplete compressed data.");
    }
    static void Chunk(byte[] src,int off,byte[] dst,int at,int length) {
        int blockSize=Int(src,off+4);
        if(Int(src,off)!=unchecked((int)0x9e2a83c1) || Int(src,off+12)!=length || blockSize!=131072)
            throw new InvalidDataException("Unsupported game texture data.");
        int blocks=(length+blockSize-1)/blockSize,p=off+16+8*blocks;
        for(int i=0;i<blocks;i++) {
            int c=Int(src,off+16+8*i),n=Int(src,off+20+8*i);
            Block(src,p,p+c,dst,at,n);p+=c;at+=n;
        }
    }
    public static byte[] Complete(string cooked,byte[] dll,Manifest m) {
        string boot=Path.Combine(cooked,"Startup_int.xxx");
        string cache=Path.Combine(cooked,"coalesced.tfc");
        if(!File.Exists(boot) || Setup.Sha(boot)!="f008f32f452476efca81e9cc6c23d7c01cb525af0972a0eea5528c7482cb41ae")
            throw new InvalidDataException("Restore the original PC file WGame\\CookedPC\\Startup_int.xxx before installing.");
        var src=File.ReadAllBytes(boot);
        var expanded=new byte[32*1024*1024];
        for(int i=0;i<Int(src,97);i++) {
            int j=101+i*16;
            Chunk(src,Int(src,j+8),expanded,Int(src,j),Int(src,j+4));
        }
        using(var reader=new BinaryReader(File.OpenRead(cache))) {
            foreach(object[] row in m.textures) {
                int pos=(int)row[1],length=(int)row[2],off=(int)row[3],count=(int)row[4];
                if(count==0) Buffer.BlockCopy(expanded,off,dll,pos,length);
                else {
                    reader.BaseStream.Position=off;
                    var buf=reader.ReadBytes(count);
                    if(Setup.Sha(buf)!=(string)row[5]) throw new InvalidDataException("Restore the original coalesced.tfc texture cache.");
                    Chunk(buf,0,dll,pos,length);
                }
                if(Setup.Sha(dll,pos,length)!=(string)row[6]) throw new InvalidDataException("Texture mismatch on "+row[0]);
            }
        }
        if(Setup.Sha(dll)!=m.installedRuntime) throw new InvalidDataException("Runtime checksum mismatch.");
        return dll;
    }
}
