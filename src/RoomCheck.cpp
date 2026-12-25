// Local two-participant test using only the public matchmaking interface.
#include <windows.h>
#include <stdio.h>
#include <stdint.h>
#include <wchar.h>
#include <string.h>
#include <stdarg.h>
using ID=uint64_t;
static FILE *out;
static ULONGLONG epoch;
static void logLine(const char *fmt,...) {
    va_list a; va_start(a,fmt);
    fprintf(out,"%llu ms  ",GetTickCount64()-epoch);
    vfprintf(out,fmt,a); va_end(a); fputc('\n',out); fflush(out);
}
struct Created { int result; ID id; };
struct Found { uint32_t count; };
struct Entered {ID id;uint32_t rights;bool locked;uint32_t response;};
#define LOAD(name,ret,...) auto name=(ret(*)(__VA_ARGS__))GetProcAddress(lib,#name); if(!name){logLine("missing " #name);return 3;}
#define MM(name,ret,...) LOAD(SteamAPI_ISteamMatchmaking_##name,ret,void*,__VA_ARGS__) auto name=SteamAPI_ISteamMatchmaking_##name;
int WINAPI WinMain(HINSTANCE,HINSTANCE,LPSTR args,int){
    if (strcmp(args,"-host") && strcmp(args,"-join")) return 1;
    const bool host=(strcmp(args,"-host")==0);
    WCHAR base[1000]; if(!GetModuleFileNameW(NULL,base,1000))return 1;
    WCHAR *slash=wcsrchr(base,L'\\');if(!slash)return 1; *slash=0;
    if(!SetCurrentDirectoryW(base)||fopen_s(&out,"Room.log","w"))return 1;
    epoch=GetTickCount64();
    logLine("DS3 LAN connection test: %s",host?"host":"guest");
    char tag[40]={}, remote[24]={};
    FILE *input=nullptr;
    if (fopen_s(&input,"test.txt","r") || !input) return 1;
    if (!fgets(tag,sizeof(tag),input) || !fgets(remote,sizeof(remote),input)) return 1;
    fclose(input);
    tag[strcspn(tag,"\r\n")]=0;
    const ID expected=_strtoui64(remote,nullptr,10);
    if (!expected || strlen(tag)!=32) return 1;
    HMODULE lib=LoadLibraryW(L".\\steam_api64.dll");
    if(!lib){logLine("load error %lu",GetLastError());return 2;}
    LOAD(SteamAPI_Init,bool)
    LOAD(SteamAPI_RunCallbacks,void)
    LOAD(SteamAPI_Shutdown,void)
    LOAD(SteamAPI_SteamMatchmaking_v009,void*)
    LOAD(SteamAPI_SteamUtils_v009,void*)
    LOAD(SteamAPI_ISteamUtils_GetAppID,uint32_t,void*)
    LOAD(SteamAPI_ISteamUtils_IsAPICallCompleted,bool,void*,ID,bool*)
    LOAD(SteamAPI_ISteamUtils_GetAPICallResult,bool,void*,ID,void*,int,int,bool*)
    MM(CreateLobby,ID,int,int)
    MM(SetLobbyData,bool,ID,const char*,const char*)
    MM(GetLobbyData,const char*,ID,const char*)
    LOAD(SteamAPI_ISteamMatchmaking_RequestLobbyList,ID,void*)
    MM(GetLobbyByIndex,ID,int)
    MM(GetLobbyOwner,ID,ID)
    MM(JoinLobby,ID,ID)
    MM(GetNumLobbyMembers,int,ID)
    MM(SetLobbyMemberData,void,ID,const char*,const char*)
    MM(GetLobbyMemberByIndex,ID,ID,int)
    MM(GetLobbyMemberData,const char*,ID,ID,const char*)
    MM(LeaveLobby,void,ID)
    if(!SteamAPI_Init()){logLine("Init failed");return 4;}
    auto m=SteamAPI_SteamMatchmaking_v009(),u=SteamAPI_SteamUtils_v009();
    logLine("MM=%d Utils=%d ID=%u",m!=nullptr,u!=nullptr,u?SteamAPI_ISteamUtils_GetAppID(u):0);
    if(!m||!u||SteamAPI_ISteamUtils_GetAppID(u)!=14447791){logLine("unexpected test environment");SteamAPI_Shutdown();return 5;}
    logLine("LAN bridge ready. Test app 14447791.");
    auto pump=[&](int ms){
        ULONGLONG end=GetTickCount64()+ms;
        do {SteamAPI_RunCallbacks();Sleep(40);}while(GetTickCount64()<end);
    };
    auto waitResult=[&](ID call,void *buffer,int bytes,int cb){
        bool failed=false;
        ULONGLONG end=GetTickCount64()+9000;
        while(GetTickCount64()<end){
            pump(50);
            if(SteamAPI_ISteamUtils_IsAPICallCompleted(u,call,&failed)){
                if(!failed&&SteamAPI_ISteamUtils_GetAPICallResult(u,call,buffer,bytes,cb,&failed)&&!failed)return true;
                logLine("callback %d failure, size %d",cb,bytes);return false;
            }
        }
        logLine("callback %d timeout",cb);return false;
    };
    ID room=0;
    ULONGLONG deadline=epoch+45000;
    if(host){
        Created got{};
        if(waitResult(CreateLobby(m,2,2),&got,sizeof(got),513)&&got.result==1){
            room=got.id;
            if(!SetLobbyData(m,room,"ds3lan-test",tag)){logLine("cannot set tag");room=0;}
            else logLine("Created lobby for 2");
        }else logLine("CreateLobby result %d",got.result);
    }else while(!room&&GetTickCount64()<deadline){
        Found list{};
        if(!waitResult(SteamAPI_ISteamMatchmaking_RequestLobbyList(m),&list,sizeof(list),510))break;
        logLine("Search found %u",list.count);
        for(uint32_t i=0;i<list.count&&i<50;i++){
            ID candidate=GetLobbyByIndex(m,i);
            auto value=GetLobbyData(m,candidate,"ds3lan-test");
            if(!value||strcmp(value,tag)||GetLobbyOwner(m,candidate)!=expected)continue;
            logLine("Matched test tag");
            Entered entry{};
            if(waitResult(JoinLobby(m,candidate),&entry,sizeof(entry),504)&&entry.response==1&&entry.id==candidate){
                logLine("JoinLobby succeeded");room=candidate;
            }else logLine("JoinLobby response %u",entry.response);
            break;
        }
        pump(550);
    }
    bool ack=false,success=false;
    int last=-1;
    while(room&&GetTickCount64()<deadline){
        pump(200);
        int members=GetNumLobbyMembers(m,room);
        if(last!=members){logLine("Members %d",members);last=members;}
        if(members!=2)continue;
        if(host){
            for(int i=0;i<members;i++){
                if(GetLobbyMemberByIndex(m,room,i)!=expected)continue;
                auto v=GetLobbyMemberData(m,room,expected,"device");
                if(v&&strcmp(v,"guest")==0){
                    success=SetLobbyData(m,room,"seen","guest");break;
                }
            }
        }else{
            if(!ack){SetLobbyMemberData(m,room,"device","guest");ack=true;}
            auto v=GetLobbyData(m,room,"seen");success=v&&strcmp(v,"guest")==0;
        }
        if(success){logLine("Two participants and application message OK");pump(2300);break;}
    }
    if(room){LeaveLobby(m,room);pump(300);}
    logLine("Outcome %s",success?"PASS":"INCOMPLETE");
    SteamAPI_Shutdown();fclose(out);
    return success ? 0 : room ? 7 : 6;
}
