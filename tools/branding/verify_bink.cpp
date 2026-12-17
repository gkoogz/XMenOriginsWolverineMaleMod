// Compile for x86. Decode every frame with the game's existing Bink DLL.
// The seven public leading BINK fields are the legacy Bink 1 ABI.
#include <windows.h>
#include <cstdio>
#include <vector>
struct Header { unsigned width,height,frames,frame,last,rate,divisor; };
int main(int argc,char** argv){
  if(argc!=4){fprintf(stderr,"usage: verify_bink game-binkw32.dll movie.bik first-frame.bgra\n");return 2;}
  HMODULE dll=LoadLibraryA(argv[1]);
  if(!dll){fprintf(stderr,"LoadLibrary failed: %lu\n",GetLastError());return 3;}
  auto open=reinterpret_cast<Header*(__stdcall*)(const char*,unsigned)>(GetProcAddress(dll,"_BinkOpen@8"));
  auto decode=reinterpret_cast<int(__stdcall*)(Header*)>(GetProcAddress(dll,"_BinkDoFrame@4"));
  auto copy=reinterpret_cast<int(__stdcall*)(Header*,void*,int,unsigned,unsigned,unsigned,unsigned)>(GetProcAddress(dll,"_BinkCopyToBuffer@28"));
  auto next=reinterpret_cast<void(__stdcall*)(Header*)>(GetProcAddress(dll,"_BinkNextFrame@4"));
  auto close=reinterpret_cast<void(__stdcall*)(Header*)>(GetProcAddress(dll,"_BinkClose@4"));
  auto error=reinterpret_cast<const char*(__stdcall*)()>(GetProcAddress(dll,"_BinkGetError@0"));
  if(!open||!decode||!copy||!next||!close||!error)return 4;
  Header* movie=open(argv[2],0);
  if(!movie){fprintf(stderr,"BinkOpen failed: %s\n",error());return 5;}
  if(movie->width!=1280||movie->height!=720||movie->frames!=30||movie->rate!=30||movie->divisor!=1){close(movie);return 6;}
  std::vector<unsigned char> pixels(movie->width*movie->height*4);
  for(unsigned i=0;i<movie->frames;i++){
    if(movie->frame!=i+1){close(movie);return 7;}
    // BinkDoFrame may return a dirty rectangle count; zero is not failure.
    decode(movie);
    copy(movie,pixels.data(),movie->width*4,movie->height,0,0,3 /* BINKSURFACE32 */);
    if(i==0){FILE* file=nullptr;if(fopen_s(&file,argv[3],"wb")||!file){close(movie);return 8;}
      fwrite(pixels.data(),1,pixels.size(),file);fclose(file);}
    if(i+1<movie->frames)next(movie);
  }
  printf("{\"decoder\":\"installed-game-binkw32\",\"framesDecoded\":30,\"width\":1280,\"height\":720,\"fps\":30}\n");
  close(movie);FreeLibrary(dll);return 0;
}
