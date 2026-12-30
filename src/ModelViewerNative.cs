// QCL Studio by mijkeeee - native Quake Champions / Quake Live model viewer
using System;
using System.IO;
using System.Text;
using System.Linq;
using System.Drawing;
using System.Drawing.Imaging;
using System.Collections.Generic;
using System.Diagnostics;
using System.Net;
using System.Runtime.InteropServices;
using System.Reflection;
using System.Windows.Forms;

[assembly: AssemblyTitle("QCL Studio by mijkeeee")]
[assembly: AssemblyDescription("QCL Studio - native OpenGL model viewer and Quake Live MD3 converter for Quake Champions weapon and champion assets")]
[assembly: AssemblyCompany("mijkeeee")]
[assembly: AssemblyProduct("QCL Studio by mijkeeee")]
[assembly: AssemblyCopyright("Copyright (c) 2026 mijkeeee. All rights reserved.")]
[assembly: AssemblyTrademark("")]
[assembly: AssemblyCulture("")]
[assembly: ComVisible(false)]
[assembly: AssemblyVersion("1.4.4.0")]
[assembly: AssemblyFileVersion("1.4.4.0")]
[assembly: AssemblyInformationalVersion("1.4.4")]

class GL {
    [DllImport("opengl32.dll")] public static extern IntPtr wglCreateContext(IntPtr hdc);
    [DllImport("opengl32.dll")] public static extern bool wglMakeCurrent(IntPtr hdc, IntPtr hglrc);
    [DllImport("opengl32.dll")] public static extern bool wglDeleteContext(IntPtr hglrc);
    [DllImport("opengl32.dll")] public static extern void glClearColor(float r,float g,float b,float a);
    [DllImport("opengl32.dll")] public static extern void glClear(uint mask);
    [DllImport("opengl32.dll")] public static extern void glViewport(int x,int y,int w,int h);
    [DllImport("opengl32.dll")] public static extern void glBegin(uint mode);
    [DllImport("opengl32.dll")] public static extern void glEnd();
    [DllImport("opengl32.dll")] public static extern void glVertex3f(float x,float y,float z);
    [DllImport("opengl32.dll")] public static extern void glNormal3f(float nx,float ny,float nz);
    [DllImport("opengl32.dll")] public static extern void glColor3f(float r,float g,float b);
    [DllImport("opengl32.dll")] public static extern void glTexCoord2f(float u,float v);
    [DllImport("opengl32.dll")] public static extern void glRotatef(float a,float x,float y,float z);
    [DllImport("opengl32.dll")] public static extern void glMatrixMode(uint mode);
    [DllImport("opengl32.dll")] public static extern void glLoadIdentity();
    [DllImport("opengl32.dll")] public static extern void glFrustum(double l,double r,double b,double t,double n,double f);
    [DllImport("opengl32.dll")] public static extern void glTranslatef(float x,float y,float z);
    [DllImport("opengl32.dll")] public static extern void glEnable(uint cap);
    [DllImport("opengl32.dll")] public static extern void glDisable(uint cap);
    [DllImport("opengl32.dll")] public static extern void glGenTextures(int n, uint[] ids);
    [DllImport("opengl32.dll")] public static extern void glBindTexture(uint target, uint id);
    [DllImport("opengl32.dll")] public static extern void glTexImage2D(uint target,int level,int internalFormat,int width,int height,int border,uint format,uint type, byte[] pixels);
    [DllImport("opengl32.dll")] public static extern void glTexParameteri(uint target,uint pname,int param);
    [DllImport("opengl32.dll")] public static extern void glPushMatrix();
    [DllImport("opengl32.dll")] public static extern void glPopMatrix();
    [DllImport("opengl32.dll")] public static extern void glScalef(float x,float y,float z);
    [DllImport("opengl32.dll")] public static extern void glMultMatrixf(float[] m);
    [DllImport("opengl32.dll")] public static extern void glReadPixels(int x,int y,int width,int height,uint format,uint type, byte[] pixels);
    [DllImport("opengl32.dll")] public static extern void glFlush();
    [DllImport("opengl32.dll")] public static extern void glFinish();
    [DllImport("opengl32.dll")] public static extern void glReadBuffer(uint mode);
    [DllImport("opengl32.dll")] public static extern void glGetDoublev(uint pname, double[] data);
    [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr hdc);
    public const uint FRONT=0x0404, BACK=0x0405;
    [DllImport("opengl32.dll")] public static extern void glBlendFunc(uint sfactor,uint dfactor);
    [DllImport("opengl32.dll")] public static extern void glDepthMask(bool flag);
    [DllImport("opengl32.dll")] public static extern void glColor4f(float r,float g,float b,float a);
    [DllImport("opengl32.dll")] public static extern void glLineWidth(float w);
    [DllImport("opengl32.dll")] public static extern IntPtr wglGetProcAddress(string name);
    public const uint COLOR_BUFFER_BIT=0x00004000, DEPTH_BUFFER_BIT=0x00000100, TRIANGLES=0x0004, LINES=0x0001, PROJECTION=0x1701, MODELVIEW=0x1700, DEPTH_TEST=0x0B71, TEXTURE_2D=0x0DE1, RGBA=0x1908, UNSIGNED_BYTE=0x1401, LINEAR=0x2601, LINEAR_MIPMAP_LINEAR=0x2703, TEXTURE_MIN_FILTER=0x2801, TEXTURE_MAG_FILTER=0x2800, GENERATE_MIPMAP=0x8191, TEXTURE0=0x84C0, TEXTURE1=0x84C1, TEXTURE2=0x84C2, TEXTURE3=0x84C3, TEXTURE4=0x84C4, BLEND=0x0BE2, SRC_ALPHA=0x0302, ONE_MINUS_SRC_ALPHA=0x0303, ONE=1, QUADS=0x0007, LINE_STRIP=0x0003, LINE_LOOP=0x0002, POINTS=0x0000, CULL_FACE=0x0B44;
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate uint CreateShaderFn(uint type);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void ShaderSourceFn(uint shader, int count, IntPtr[] str, IntPtr length);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void CompileShaderFn(uint shader);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void GetShaderivFn(uint shader, uint pname, out int param);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void GetShaderInfoLogFn(uint shader, int maxLength, out int length, StringBuilder infoLog);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate uint CreateProgramFn();
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void AttachShaderFn(uint program, uint shader);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void LinkProgramFn(uint program);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void GetProgramivFn(uint program, uint pname, out int param);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void GetProgramInfoLogFn(uint program, int maxLength, out int length, StringBuilder infoLog);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void UseProgramFn(uint program);
    [UnmanagedFunctionPointer(CallingConvention.StdCall, CharSet=CharSet.Ansi)] public delegate int GetUniformLocationFn(uint program, string name);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void Uniform1iFn(int location, int value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void Uniform1fFn(int location, float value);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void Uniform3fFn(int location, float x, float y, float z);
    [UnmanagedFunctionPointer(CallingConvention.StdCall)] public delegate void ActiveTextureFn(uint texture);
    public static T Proc<T>(string name) where T : class {
        try {
            IntPtr p = wglGetProcAddress(name);
            if (p == IntPtr.Zero) return null;
            return (T)(object)Marshal.GetDelegateForFunctionPointer(p, typeof(T));
        } catch { return null; }
    }
}
class Gdi {
    [DllImport("gdi32.dll")] public static extern IntPtr ChoosePixelFormat(IntPtr hdc, ref PIXELFORMATDESCRIPTOR pfd);
    [DllImport("gdi32.dll")] public static extern bool SetPixelFormat(IntPtr hdc, int format, ref PIXELFORMATDESCRIPTOR pfd);
    [DllImport("gdi32.dll")] public static extern bool SwapBuffers(IntPtr hdc);
    [DllImport("user32.dll")] public static extern IntPtr GetDC(IntPtr hwnd);
    [StructLayout(LayoutKind.Sequential)] public struct PIXELFORMATDESCRIPTOR {
        public ushort nSize, nVersion; public uint dwFlags; public byte iPixelType,cColorBits,cRedBits,cRedShift,cGreenBits,cGreenShift,cBlueBits,cBlueShift,cAlphaBits,cAlphaShift,cAccumBits,cAccumRedBits,cAccumGreenBits,cAccumBlueBits,cAccumAlphaBits,cDepthBits,cStencilBits,cAuxBuffers,iLayerType,bReserved; public uint dwLayerMask,dwVisibleMask,dwDamageMask;
    }
}

class Surface {
    public string Name=""; public List<float[]> Verts=new List<float[]>();
    public string MaterialName="";
    public List<float[][]> Frames=new List<float[][]>();
    public List<float[]> UVs=new List<float[]>(); public List<int[]> Tris=new List<int[]>();
    public uint TexId=0; public string TexName=""; public uint NormalId=0; public string NormalName="";
    public uint SpecId=0; public string SpecName=""; public uint EmissiveId=0; public string EmissiveName="";
    public string MetaNormal=""; public string MetaSpec=""; public string MetaEmissive="";
    public float[] Tint = new float[]{1f,1f,1f,1f};
    public float NormalScale = 1f;
    public float[] EmissiveTint = new float[]{1f,1f,1f,1f};
    public bool Visible=true;
    public bool IsFx=false; public int FxKind=0; public bool IsLiquid=false; public bool DarkOrb=false;
    public float FxR=1f, FxG=1f, FxB=1f, FxA=0.75f;
    public float FxScrollU=0f, FxScrollV=0f, FxSpin=1f, FxPhase=0f;
    public float FxCx=0.5f, FxCy=0.5f, FxRx=0.5f, FxRy=0.5f;
    public float UvTileU=1f, UvTileV=1f;
    public string Role="body"; public bool HitOnly=false;
    public string AnimType="", AnimAxis="";
    public float AnimCx=0, AnimCy=0, AnimCz=0, AnimSpeed=0, AnimAmp=0, AnimPhase=0, AnimDu=0, AnimDv=0;
    public float AnimAx=0, AnimAy=1, AnimAz=0;
    public string OriginalTexName=""; public uint OriginalTexId=0;
    public string ColorMaskName=""; public uint ColorMaskId=0; public bool UseColor=false;
    public bool Companion=false;
    public bool Accessory=false;
    public bool Hoverboard=false;
    public bool IsHair=false;
    public int PartRole=0;
    public float[] HairSway=null;
    public int AnimNode=-1;
    public List<float[]> Normals=new List<float[]>();
    public float[] RestFlat=null; public byte[] VBone=null; public byte[] VWeight=null;
    static long PosKey(float x,float y,float z){
        int qx=(int)Math.Round(x*1024f), qy=(int)Math.Round(y*1024f), qz=(int)Math.Round(z*1024f);
        return ((long)(qx & 0x1FFFFF) << 42) | ((long)(qy & 0x1FFFFF) << 21) | (long)(qz & 0x1FFFFF);
    }
    public void ComputeNormals(){
        // Crease-aware smooth normals across duplicate/UV-seam vertices: QC meshes store
        // split vertices per triangle/UV island, so per-index normals look faceted.
        int n=Verts.Count; if(n<=0){ Normals.Clear(); return; }
        int nt=Tris.Count;
        var fn=new float[nt*3];
        var posFaces=new Dictionary<long,List<int>>(Math.Max(64,nt));
        var vref=new float[n*3];
        long[] vkey=new long[n];
        for(int i=0;i<n;i++){ var v=Verts[i]; vkey[i]=PosKey(v[0],v[1],v[2]); }
        for(int fi=0;fi<nt;fi++){
            var t=Tris[fi]; if(t==null||t.Length<3) continue;
            int a=t[0],b=t[1],c=t[2];
            if(a<0||b<0||c<0||a>=n||b>=n||c>=n) continue;
            var pa=Verts[a]; var pb=Verts[b]; var pc=Verts[c];
            float ux=pb[0]-pa[0], uy=pb[1]-pa[1], uz=pb[2]-pa[2];
            float vx=pc[0]-pa[0], vy=pc[1]-pa[1], vz=pc[2]-pa[2];
            float nx=uy*vz-uz*vy, ny=uz*vx-ux*vz, nz=ux*vy-uy*vx;
            fn[fi*3]=nx; fn[fi*3+1]=ny; fn[fi*3+2]=nz;
            int[] vs={a,b,c};
            for(int k=0;k<3;k++){
                int vi=vs[k];
                vref[vi*3]+=nx; vref[vi*3+1]+=ny; vref[vi*3+2]+=nz;
                long key=vkey[vi]; List<int> list;
                if(!posFaces.TryGetValue(key,out list)){ list=new List<int>(); posFaces[key]=list; }
                if(list.Count==0 || list[list.Count-1]!=fi) list.Add(fi);
            }
        }
        float cosCrease=0.4226f; // ~65 degrees
        Normals.Clear(); Normals.Capacity=n;
        for(int i=0;i<n;i++){
            float rx=vref[i*3], ry=vref[i*3+1], rz=vref[i*3+2];
            float rl=(float)Math.Sqrt(rx*rx+ry*ry+rz*rz);
            if(rl>1e-8f){ rx/=rl; ry/=rl; rz/=rl; } else { rx=0f; ry=1f; rz=0f; }
            float sx=0f, sy=0f, sz=0f;
            List<int> cand;
            if(posFaces.TryGetValue(vkey[i],out cand)){
                for(int c=0;c<cand.Count;c++){
                    int fi=cand[c]; float nx=fn[fi*3], ny=fn[fi*3+1], nz=fn[fi*3+2];
                    float nl=(float)Math.Sqrt(nx*nx+ny*ny+nz*nz); if(nl<1e-10f) continue;
                    float dot=(nx*rx+ny*ry+nz*rz)/nl;
                    if(dot>=cosCrease){ sx+=nx; sy+=ny; sz+=nz; }
                }
            }
            float len=(float)Math.Sqrt(sx*sx+sy*sy+sz*sz);
            if(len<1e-8f){ Normals.Add(new[]{rx,ry,rz}); }
            else Normals.Add(new[]{sx/len,sy/len,sz/len});
        }
    }
    public void SetFrame(int frame){ if(Frames.Count==0) return; if(frame<0) frame=0; if(frame>=Frames.Count) frame=Frames.Count-1; Verts = new List<float[]>(Frames[frame]); ComputeNormals(); }
}
class Model {
    public List<Surface> Surfaces=new List<Surface>(); public string Name=""; public string Path=""; public string DisplayTag="";
    public float MinX,MinY,MinZ,MaxX,MaxY,MaxZ; public int FrameCount=1; public int CurrentFrame=0;
    public int FireAxis=-1; public int FireDir=1; public float[] FireMuzzle=null;
    public float[] TagFlash=null; public float[] TagWeapon=null;
    public List<Dictionary<string,float[]>> FrameTags=new List<Dictionary<string,float[]>>();
    public AnimData Anim=null;
    public ChampRig Rig=null;
    public void CalcBounds(){ MinX=MinY=MinZ=1e9f; MaxX=MaxY=MaxZ=-1e9f; foreach(var s in Surfaces) foreach(var v in s.Verts){ if(v[0]<MinX)MinX=v[0]; if(v[1]<MinY)MinY=v[1]; if(v[2]<MinZ)MinZ=v[2]; if(v[0]>MaxX)MaxX=v[0]; if(v[1]>MaxY)MaxY=v[1]; if(v[2]>MaxZ)MaxZ=v[2]; } if(MinX>MaxX){MinX=MinY=MinZ=-1;MaxX=MaxY=MaxZ=1;} }
    public float Radius(){ return (float)Math.Sqrt((MaxX-MinX)*(MaxX-MinX)+(MaxY-MinY)*(MaxY-MinY)+(MaxZ-MinZ)*(MaxZ-MinZ))/2f; }
    public float[] Center(){ return new[]{(MinX+MaxX)/2f,(MinY+MaxY)/2f,(MinZ+MaxZ)/2f}; }
    public void SetFrame(int frame){ if(FrameCount<=0) FrameCount=1; if(frame<0) frame=0; if(frame>=FrameCount) frame=FrameCount-1; CurrentFrame=frame; foreach(var s in Surfaces) s.SetFrame(frame); }
    public bool HasGauntletAnim(){ foreach(var s in Surfaces){ if((!string.IsNullOrEmpty(s.Role) && s.Role!="body") || s.HitOnly || !string.IsNullOrEmpty(s.AnimType)) return true; } return false; }
}
class ChampRig {
    public string Token=""; public string[] Names=null; public int N=0; public int[] Parent=null; public float[] Pos=null; public float[] BindQ=null;
    public bool[] Skip=null; public float[][] BindInv=null; public float[][] World=null;
}
class ChampClipEntry { public string File=""; public string Category=""; }
class ChampClipData {
    public float Fps=30f, Duration=1f; public int SampleCount=0;
    public int[] StaticIdx=null; public float[][] StaticRot=null; public int[] DynIdx=null; public float[][][] Frames=null;
    public int[] StaticTIdx=null; public int[] DynTIdx=null; public float[][] StaticT=null; public float[][][] TransFrames=null;
}

class QlAnimClip { public string Name=""; public int Start=0, Num=1, Loop=0, Fps=15; }
class QlPlayerState {
    public bool Active=false; public string Dir="", Name="";
    public Model Lower=null, Upper=null, Head=null;
    public bool UseTags=false;
    public List<QlAnimClip> Clips=new List<QlAnimClip>();
    public List<string> Skins=new List<string>();
    public string CurrentSkin="";
    public QlAnimClip CurrentClip=null;
    public int ClipFrame=0; public double ClipTime=0; public bool Playing=false;
    public int TorsoStart=-1, LegsStart=-1, Skip=0;
    public int HoldLowerCfg=0, HoldUpperCfg=0;
    public int LowerFrame=-1, UpperFrame=-1, HeadFrame=-1;
}
class AccessoryDef { public string Item=""; public string Slot=""; public float Scale=1f; public string Kind="item"; }
class AnimClip { public string Name=""; public float Start,End,Len,Time; }
class AnimObject { public float[] T=new float[]{0,0,0}; public float[] R=new float[]{1,0,0,0}; public float[] S=new float[]{1,1,1}; public float[] PT,PR,PS; public float V=1f; public float[] PV; }
class AnimNodeData { public int Parent=-1; public int Obj=-1; public float[] Bind=new float[]{1,0,0,0,0,1,0,0,0,0,1,0,0,0,0,1}; }
static class AnimMath {
    public static float[] Identity(){ return new float[]{1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,0,1}; }
    public static float[] Mul(float[] a,float[] b){ var o=new float[16]; for(int r=0;r<4;r++) for(int c=0;c<4;c++){ float s=0; for(int k=0;k<4;k++) s+=a[r*4+k]*b[k*4+c]; o[r*4+c]=s; } return o; }
    public static float[] Inv(float[] m){
        float a00=m[0],a01=m[1],a02=m[2],a10=m[4],a11=m[5],a12=m[6],a20=m[8],a21=m[9],a22=m[10];
        float b01=a22*a11-a12*a21, b11=-a22*a10+a12*a20, b21=a21*a10-a11*a20;
        double det=(double)a00*b01+(double)a01*b11+(double)a02*b21; if(Math.Abs(det)<1e-30) return Identity(); float id=(float)(1.0/det);
        float r00=b01*id, r01=(-a22*a01+a02*a21)*id, r02=(a12*a01-a02*a11)*id;
        float r10=b11*id, r11=(a22*a00-a02*a20)*id, r12=(-a12*a00+a02*a10)*id;
        float r20=b21*id, r21=(-a21*a00+a01*a20)*id, r22=(a11*a00-a01*a10)*id;
        float tx=m[3], ty=m[7], tz=m[11];
        var o=Identity();
        o[0]=r00;o[1]=r01;o[2]=r02;o[4]=r10;o[5]=r11;o[6]=r12;o[8]=r20;o[9]=r21;o[10]=r22;
        o[3]=-(r00*tx+r01*ty+r02*tz); o[7]=-(r10*tx+r11*ty+r12*tz); o[11]=-(r20*tx+r21*ty+r22*tz);
        return o;
    }
    public static float[] Compose(float[] t,float[] q,float[] s){
        float w=(q!=null&&q.Length>=4)?q[0]:1f, x=(q!=null&&q.Length>=4)?q[1]:0f, y=(q!=null&&q.Length>=4)?q[2]:0f, z=(q!=null&&q.Length>=4)?q[3]:0f;
        float n=(float)Math.Sqrt(w*w+x*x+y*y+z*z); if(n<1e-8f){ w=1;x=y=z=0;n=1; } w/=n;x/=n;y/=n;z/=n;
        // Saber animation quaternions use the row-vector convention; transpose for column-vector math.
        x=-x; y=-y; z=-z;
        float sx=(s!=null&&s.Length>=3)?s[0]:1f, sy=(s!=null&&s.Length>=3)?s[1]:1f, sz=(s!=null&&s.Length>=3)?s[2]:1f;
        float tx=(t!=null&&t.Length>=3)?t[0]:0f, ty=(t!=null&&t.Length>=3)?t[1]:0f, tz=(t!=null&&t.Length>=3)?t[2]:0f;
        float r00=1-2*(y*y+z*z), r01=2*(x*y-w*z), r02=2*(x*z+w*y);
        float r10=2*(x*y+w*z), r11=1-2*(x*x+z*z), r12=2*(y*z-w*x);
        float r20=2*(x*z-w*y), r21=2*(y*z+w*x), r22=1-2*(x*x+y*y);
        var o=Identity();
        o[0]=r00*sx; o[1]=r01*sy; o[2]=r02*sz; o[3]=tx;
        o[4]=r10*sx; o[5]=r11*sy; o[6]=r12*sz; o[7]=ty;
        o[8]=r20*sx; o[9]=r21*sy; o[10]=r22*sz; o[11]=tz;
        return o;
    }
    public static float[] ToGl(float[] m){
        // row-major M (v' = M*v) -> OpenGL column-major array
        return new float[]{ m[0],m[4],m[8],m[12], m[1],m[5],m[9],m[13], m[2],m[6],m[10],m[14], m[3],m[7],m[11],m[15] };
    }
}
class AnimData {
    public List<AnimClip> Clips=new List<AnimClip>();
    public List<AnimObject> Objs=new List<AnimObject>();
    public List<AnimNodeData> Nodes=new List<AnimNodeData>();
    public int[] SubNodes=new int[0]; public int Frames=0;
    public float[][] StaticLocal; public float[][] BindInv; public bool[] Visible; public float UnitScale=1f;
    public void Prepare(){
        int n=Nodes.Count; StaticLocal=new float[n][]; BindInv=new float[n][];
        // meta.nodes[].b is the WORLD bind matrix (OGM prop 9, column-vector after transpose);
        // derive each static node's local matrix relative to its parent.
        for(int i=0;i<n;i++) BindInv[i]=AnimMath.Inv(Nodes[i].Bind);
        for(int i=0;i<n;i++){
            if(Nodes[i].Obj>=0){ StaticLocal[i]=null; continue; }
            int p=Nodes[i].Parent;
            StaticLocal[i] = (p>=0 && p<n) ? AnimMath.Mul(BindInv[p], Nodes[i].Bind) : (float[])Nodes[i].Bind.Clone();
        }
    }
    public AnimClip Find(string name){ foreach(var c in Clips) if(string.Equals(c.Name,name,StringComparison.OrdinalIgnoreCase)) return c; return null; }
    static float SampleComp(float[] arr,int dim,int comp,float f){
        if(arr==null || arr.Length<dim) return 0f;
        int keys=arr.Length/dim; if(keys<=0) return 0f;
        if(f<0) f=0; if(f>keys-1) f=keys-1; int i0=(int)Math.Floor(f); int i1=Math.Min(keys-1,i0+1); float u=f-i0;
        float v0=arr[i0*dim+comp], v1=arr[i1*dim+comp]; return v0+(v1-v0)*u;
    }
    public float[] LocalAt(AnimObject o,float f){
        float[] t=o.T, q=o.R, s=o.S;
        if(o.PT!=null && o.PT.Length>=3) t=new float[]{ SampleComp(o.PT,3,0,f), SampleComp(o.PT,3,1,f), SampleComp(o.PT,3,2,f) };
        if(o.PR!=null && o.PR.Length>=4) q=new float[]{ SampleComp(o.PR,4,0,f), SampleComp(o.PR,4,1,f), SampleComp(o.PR,4,2,f), SampleComp(o.PR,4,3,f) };
        if(o.PS!=null && o.PS.Length>=3) s=new float[]{ SampleComp(o.PS,3,0,f), SampleComp(o.PS,3,1,f), SampleComp(o.PS,3,2,f) };
        return AnimMath.Compose(t,q,s);
    }
    public float[][] ComputeDeltas(float frame){
        int n=Nodes.Count;
        // animOBJ_ANIM stores WORLD transforms; nodes[].b is the WORLD bind matrix.
        // Static leaf nodes rigidly follow the nearest animated ancestor.
        var animDelta=new float[n][]; var animVis=new bool[n]; var hasAnim=new bool[n];
        for(int i=0;i<n;i++){
            int oi=Nodes[i].Obj;
            if(oi>=0 && oi<Objs.Count){
                var o=Objs[oi]; var d=AnimMath.Mul(LocalAt(o,frame),BindInv[i]);
                if(UnitScale>0f && Math.Abs(UnitScale-1f)>1e-6f){ d[3]*=UnitScale; d[7]*=UnitScale; d[11]*=UnitScale; }
                bool vis=true; if(o.PV!=null && o.PV.Length>0) vis=SampleComp(o.PV,1,0,frame)>0.35f; else vis=o.V>0.35f;
                animDelta[i]=d; animVis[i]=vis; hasAnim[i]=true;
            }
        }
        var deltas=new float[n][]; Visible=new bool[n];
        for(int i=0;i<n;i++){
            if(hasAnim[i]){ deltas[i]=animDelta[i]; Visible[i]=animVis[i]; continue; }
            int a=Nodes[i].Parent, guard=0; bool found=false; bool vis=true;
            while(a>=0 && a<n && guard++<256){ if(hasAnim[a]){ found=true; vis=animVis[a]; break; } a=Nodes[a].Parent; }
            if(found){ deltas[i]=animDelta[a]; Visible[i]=vis; }
            else { deltas[i]=AnimMath.Identity(); Visible[i]=true; }
        }
        return deltas;
    }
}
class MiniJson {
    string s; int p;
    public static object Parse(string text){ var j=new MiniJson(); j.s=text; j.p=0; return j.Value(); }
    void Ws(){ while(p<s.Length && char.IsWhiteSpace(s[p])) p++; }
    object Value(){
        Ws(); if(p>=s.Length) return null; char c=s[p];
        if(c=='{'){ p++; var d=new Dictionary<string,object>(); Ws(); if(p<s.Length && s[p]=='}'){ p++; return d; } while(true){ Ws(); string k=Key(); Ws(); if(p<s.Length && s[p]==':') p++; object v=Value(); d[k]=v; Ws(); if(p<s.Length && s[p]==','){ p++; continue; } if(p<s.Length && s[p]=='}'){ p++; } break; } return d; }
        if(c=='['){ p++; var l=new List<object>(); Ws(); if(p<s.Length && s[p]==']'){ p++; return l; } while(true){ l.Add(Value()); Ws(); if(p<s.Length && s[p]==','){ p++; continue; } if(p<s.Length && s[p]==']'){ p++; } break; } return l; }
        if(c=='"') return Str();
        if(c=='t'){ p+=4; return true; } if(c=='f'){ p+=5; return false; } if(c=='n'){ p+=4; return null; }
        int st=p; while(p<s.Length && (char.IsDigit(s[p])||s[p]=='-'||s[p]=='+'||s[p]=='.'||s[p]=='e'||s[p]=='E')) p++;
        double dv=0; double.TryParse(s.Substring(st,p-st), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out dv); return dv;
    }
    string Key(){ Ws(); if(p<s.Length && s[p]=='"') return Str(); int st=p; while(p<s.Length && s[p]!=':' && s[p]!=',' && s[p]!='}') p++; return s.Substring(st,p-st).Trim(); }
    string Str(){
        if(p<s.Length && s[p]=='"') p++;
        var sb=new StringBuilder();
        while(p<s.Length && s[p]!='"'){
            char c=s[p++];
            if(c=='\\' && p<s.Length){
                char e=s[p++];
                switch(e){
                    case 'n': sb.Append('\n'); break;
                    case 'r': sb.Append('\r'); break;
                    case 't': sb.Append('\t'); break;
                    case 'b': sb.Append('\b'); break;
                    case 'f': sb.Append('\f'); break;
                    case 'u':
                        if(p+4<=s.Length){
                            int code=0; bool ok=true;
                            for(int u=0;u<4;u++){ char hc=s[p+u]; int hv=-1; if(hc>='0'&&hc<='9') hv=hc-'0'; else if(hc>='a'&&hc<='f') hv=10+hc-'a'; else if(hc>='A'&&hc<='F') hv=10+hc-'A'; else { ok=false; break; } code=(code<<4)|hv; }
                            if(ok){ sb.Append((char)code); p+=4; } else sb.Append('u');
                        } else sb.Append('u');
                        break;
                    case '"': sb.Append('"'); break;
                    case '\\': sb.Append('\\'); break;
                    case '/': sb.Append('/'); break;
                    default: sb.Append(e); break;
                }
            } else if(c!='\r') sb.Append(c);
        }
        if(p<s.Length && s[p]=='"') p++;
        return sb.ToString();
    }
    public static Dictionary<string,object> AsDict(object o){ return o as Dictionary<string,object>; }
    public static List<object> AsList(object o){ return o as List<object>; }
    public static float Num(Dictionary<string,object> d,string k,float def){ if(d==null || !d.ContainsKey(k)) return def; object v=d[k]; if(v is double) return (float)(double)v; if(v is bool) return ((bool)v)?1f:0f; return def; }
    public static int Int(Dictionary<string,object> d,string k,int def){ if(d==null || !d.ContainsKey(k)) return def; object v=d[k]; if(v is double) return (int)Math.Round((double)v); return def; }
    public static string StrVal(Dictionary<string,object> d,string k,string def){ if(d==null || !d.ContainsKey(k)) return def; return d[k] as string ?? def; }
    public static float[] Floats(object o){ var l=o as List<object>; if(l==null) return null; var a=new float[l.Count]; for(int i=0;i<l.Count;i++){ object v=l[i]; a[i]= v is double ? (float)(double)v : 0f; } return a; }
}

class QcSoundItem { public string Bank=""; public string Name=""; public uint LengthMs=0; public int Part=0; public int Index=0; }
class QcSoundLib {
    [DllImport("kernel32.dll", CharSet=CharSet.Unicode, SetLastError=true)] static extern IntPtr LoadLibrary(string path);
    [DllImport("kernel32.dll", CharSet=CharSet.Ansi, SetLastError=true)] static extern IntPtr GetProcAddress(IntPtr module, string name);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSystemCreate(out IntPtr sys, uint ver);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSystemInit(IntPtr sys, int maxch, uint flags, IntPtr extra);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSystemCreateSound(IntPtr sys, [MarshalAs(UnmanagedType.LPStr)] string name, uint mode, IntPtr exinfo, out IntPtr sound);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSoundGetNumSubSounds(IntPtr sound, out int num);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSoundGetSubSound(IntPtr sound, int idx, out IntPtr sub);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSoundGetName(IntPtr sound, byte[] name, int namelen);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSoundGetLength(IntPtr sound, out uint len, uint type);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSystemPlaySound(IntPtr sys, IntPtr sound, IntPtr group, int paused, out IntPtr channel);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnChannelStop(IntPtr channel);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSystemUpdate(IntPtr sys);
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate int FnSoundRelease(IntPtr sound);
    FnSystemCreate sysCreate; FnSystemInit sysInit; FnSystemCreateSound createSound; FnSoundGetNumSubSounds getNumSub; FnSoundGetSubSound getSub; FnSoundGetName getName; FnSoundGetLength getLength; FnSystemPlaySound playSound; FnChannelStop channelStop; FnSystemUpdate sysUpdate; FnSoundRelease soundRelease;
    IntPtr system=IntPtr.Zero, module=IntPtr.Zero, channel=IntPtr.Zero;
    List<IntPtr> parents=new List<IntPtr>();
    Dictionary<long,IntPtr> subs=new Dictionary<long,IntPtr>();
    public bool Ready=false; public string Error=""; public string DllPath="";
    T Bind<T>(string name) where T:class { IntPtr p=GetProcAddress(module,name); if(p==IntPtr.Zero) throw new Exception("FMOD export not found: "+name); return (T)(object)Marshal.GetDelegateForFunctionPointer(p,typeof(T)); }
    public bool Init(string exeDir){
        try{
            var cands=new List<string>();
            string env=Environment.GetEnvironmentVariable("QC_FMOD_DLL"); if(!string.IsNullOrEmpty(env)) cands.Add(env);
            if(!string.IsNullOrEmpty(exeDir)) cands.Add(Path.Combine(exeDir,"fmod.dll"));
            cands.Add(@"D:\SteamLibrary\steamapps\common\quakechampions\client\bin\pc\fmod.dll");
            foreach(var c in cands){ if(File.Exists(c)){ DllPath=c; break; } }
            if(string.IsNullOrEmpty(DllPath)){ Error="fmod.dll not found (place it next to QCL Studio or set QC_FMOD_DLL)"; return false; }
            module=LoadLibrary(DllPath); if(module==IntPtr.Zero){ Error="LoadLibrary failed: "+DllPath; return false; }
            sysCreate=Bind<FnSystemCreate>("FMOD5_System_Create"); sysInit=Bind<FnSystemInit>("FMOD5_System_Init"); createSound=Bind<FnSystemCreateSound>("FMOD5_System_CreateSound");
            getNumSub=Bind<FnSoundGetNumSubSounds>("FMOD5_Sound_GetNumSubSounds"); getSub=Bind<FnSoundGetSubSound>("FMOD5_Sound_GetSubSound"); getName=Bind<FnSoundGetName>("FMOD5_Sound_GetName");
            getLength=Bind<FnSoundGetLength>("FMOD5_Sound_GetLength"); playSound=Bind<FnSystemPlaySound>("FMOD5_System_PlaySound"); channelStop=Bind<FnChannelStop>("FMOD5_Channel_Stop");
            sysUpdate=Bind<FnSystemUpdate>("FMOD5_System_Update"); soundRelease=Bind<FnSoundRelease>("FMOD5_Sound_Release");
            int r=sysCreate(out system,0x00020216u); if(r!=0 || system==IntPtr.Zero){ Error="FMOD5_System_Create failed ("+r+")"; return false; }
            r=sysInit(system,32,0u,IntPtr.Zero); if(r!=0){ Error="FMOD5_System_Init failed ("+r+")"; return false; }
            Ready=true; return true;
        }catch(Exception ex){ Error=ex.Message; return false; }
    }
    public void Update(){ if(Ready && system!=IntPtr.Zero){ try{ sysUpdate(system); }catch{} } }
    public void Stop(){ if(Ready && channel!=IntPtr.Zero){ try{ channelStop(channel); }catch{} channel=IntPtr.Zero; } }
    public void ReleaseBank(){
        Stop();
        if(Ready){ foreach(var p in parents){ try{ soundRelease(p); }catch{} } }
        parents.Clear(); subs.Clear();
    }
    static int FindBytes(byte[] b,int start,int len,byte[] pat){ int end=start+len; for(int i=start;i<=end-pat.Length;i++){ bool ok=true; for(int k=0;k<pat.Length;k++) if(b[i+k]!=pat[k]){ ok=false; break; } if(ok) return i; } return -1; }
    static List<byte[]> ExtractFsbParts(byte[] bank, out List<string> tags){
        var parts=new List<byte[]>(); tags=new List<string>();
        byte[] fsb={0x46,0x53,0x42,0x35};
        if(bank.Length<12 || bank[0]!=(byte)'R' || bank[1]!=(byte)'I' || bank[2]!=(byte)'F' || bank[3]!=(byte)'F') return parts;
        int pos=12; int part=0;
        while(pos+8<=bank.Length){
            string id=Encoding.ASCII.GetString(bank,pos,4); int sz=BitConverter.ToInt32(bank,pos+4); if(sz<0) break;
            int d0=pos+8; if(d0+sz>bank.Length) sz=bank.Length-d0;
            if(id=="SND "){
                int scan=d0;
                while(scan<d0+sz){
                    int at=FindBytes(bank,scan,d0+sz-scan,fsb); if(at<0) break;
                    int len=d0+sz-at; byte[] buf=new byte[len]; Buffer.BlockCopy(bank,at,buf,0,len); parts.Add(buf); tags.Add(part.ToString()); part++;
                    scan=at+4;
                }
            }
            pos=d0+sz+(sz&1);
        }
        return parts;
    }
    public List<QcSoundItem> LoadBank(string bankPath,string cacheDir,out string err){
        err=""; var items=new List<QcSoundItem>(); ReleaseBank();
        if(!Ready){ err=Error; return items; }
        try{
            string bank=Path.GetFileNameWithoutExtension(bankPath);
            byte[] raw=File.ReadAllBytes(bankPath); List<string> tags; var parts=ExtractFsbParts(raw,out tags);
            if(parts.Count==0){ err="No FSB5 data in "+Path.GetFileName(bankPath); return items; }
            Directory.CreateDirectory(cacheDir);
            for(int pi=0;pi<parts.Count;pi++){
                string fp=Path.Combine(cacheDir,bank+"_fsb"+pi+".fsb");
                File.WriteAllBytes(fp,parts[pi]);
                IntPtr parent; int r=createSound(system,fp,0x00000200u,IntPtr.Zero,out parent);
                if(r!=0 || parent==IntPtr.Zero){ r=createSound(system,fp,0u,IntPtr.Zero,out parent); }
                if(r!=0 || parent==IntPtr.Zero){ err="FMOD createSound failed ("+r+") for "+fp; continue; }
                parents.Add(parent);
                int n; getNumSub(parent,out n);
                byte[] nb=new byte[512];
                for(int i=0;i<n;i++){
                    IntPtr sub; if(getSub(parent,i,out sub)!=0 || sub==IntPtr.Zero) continue;
                    subs[((long)pi<<32)|(uint)i]=sub;
                    Array.Clear(nb,0,nb.Length); if(getName(sub,nb,nb.Length)!=0) continue;
                    int z=0; while(z<nb.Length && nb[z]!=0) z++;
                    string nm=Encoding.UTF8.GetString(nb,0,z); if(nm.Length==0) nm="sample_"+i;
                    uint ms=0; getLength(sub,out ms,2u);
                    items.Add(new QcSoundItem{Bank=bank,Name=nm,LengthMs=ms,Part=pi,Index=i});
                }
            }
            return items;
        }catch(Exception ex){ err=ex.Message; return items; }
    }
    public int Play(QcSoundItem it){
        if(!Ready || it==null) return -99; Stop();
        IntPtr sub; long key=((long)it.Part<<32)|(uint)it.Index; if(!subs.TryGetValue(key,out sub)) return -98;
        int r=playSound(system,sub,IntPtr.Zero,0,out channel); if(r!=0){ channel=IntPtr.Zero; }
        return r;
    }
}
class UpdateInfo {
    public string Tag="", Version="", Name="", Body="", HtmlUrl="", PublishedAt="", DownloadUrl="";
    public bool Newer=false;
}
class ViewerForm : Form, IMessageFilter {
    public const string AppName = "QCL Studio";
    public const string AppBrand = "by mijkeeee";
    public const string AppDisplayName = AppName + " " + AppBrand;
    public const string AppVersion = "1.4.4";
    public const string AppAuthor = "mijkeeee";
    public const string AppCopyright = "Copyright (c) 2026 mijkeeee";
    public const string AppLicense = "PolyForm Noncommercial 1.0.0 (non-commercial use with attribution)";
    public const string AppOrigin = "https://github.com/dvmikeeee/QCL-Studio";
    public const string AppSiteUrl = "https://qlivers.ru/";
    public const string AppDonateUrl = "https://www.donationalerts.com/r/mijkeeee";
    public const string AppReleasesApiUrl = "https://api.github.com/repos/dvmikeeee/QCL-Studio/releases/latest";
    public const string AppRawExeUrl = "https://raw.githubusercontent.com/dvmikeeee/QCL-Studio/{0}/ModelViewerNative.exe";
    public bool PreFilterMessage(ref Message m){ const int WM_XBUTTONUP=0x020C; if(m.Msg==WM_XBUTTONUP){ int hi=(m.WParam.ToInt32()>>16)&0xffff; if(hi==1){ NavBack(); return true; } if(hi==2){ NavForward(); return true; } } return false; }
    IntPtr hdc, hglrc; Timer timer; float yaw=35f,pitch=20f,dist=60f, panX=0f, panY=0f; Point lastMouse; bool dragging, dragPan; Model model; string exeDir, logPath, currentDir="", qcRoot="D:\\QC";
    int fpsFrames=0; DateTime fpsLast=DateTime.UtcNow; double fpsValue=0;
    MenuStrip menu; StatusStrip status; ToolStripStatusLabel statusLabel, donateLabel, updateLabel;
    Panel left, glHost, bottom, detailsPanel, skinsPanel, toolsPanel, accessoriesPanel, animPanel; ListBox files, variants, skinsList, animList; CheckedListBox details, accessoriesList; bool fillingAccessories=false; bool fillingAnimList=false; Label animTitleLbl, animHintLbl;
    QlPlayerState qlPlayer=null; string startupQlSkin="", startupQlAnim=""; float startupQlFrame=-1f; List<AccessoryDef> accessoryDefs=new List<AccessoryDef>(); Dictionary<string,string> activeAccessorySlot=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase); Dictionary<string,List<Surface>> activeAccessorySurfaces=new Dictionary<string,List<Surface>>(StringComparer.OrdinalIgnoreCase); CheckBox chkTextures, chkFirstPerson, chkWorldModels; string lastScanKind=null; TextBox pathBox,qcBox, logBox; Label info; int selectedSurface=-1; bool showTextures=true; bool fillingDetails=false;
    string currentModelPath=""; string currentSkin=""; int lastFxRemoved=0; bool[] animVisible=null;
    Color themeBg = Color.FromArgb(24,28,34);
    Color themePanel = Color.FromArgb(40,40,46);
    Color themeText = Color.Gainsboro;
    Color themeAccent = Color.LightGreen;
    string themeName = "Dark";
    List<string> history = new List<string>(); int historyIndex=-1;
    bool animPlaying=false; double animFps=10; DateTime animLast=DateTime.UtcNow; Label animLabel; Button btnAnimPlay; Button btnHit; Button btnFire; Button btnReload;
    // --- TPL-baked weapon animation (reload / shoot / idle) ---
    AnimData animCur=null; AnimClip clipCur=null; double clipStartTime=0; bool clipLoop=false; string playKind="idle"; float animFrameNow=0f; float[][] animDeltas=null;
    string clipIdleName="", clipShootName=""; List<AnimClip> clipReloadSeq=null; int reloadSeqIdx=0; bool startupReload=false; string startupAnimClip=""; string startupAccessory="";
    // --- champion skeletal animation (QCM1 rig + QC .nsa clips) ---
    bool champAnim=false; bool champRestPose=false; string champToken=""; string champIdleFile="", champMoveFile="", champShootFile="", champJumpFile="";
    List<ChampClipEntry> champEntries=null;
    ChampClipData champClip=null; string champClipFile=""; double champClipStart=0; bool champClipLoop=true; int champLastFrame=-1; double champLastPos=-1; float champAnimSpeed=0.5f;
    Dictionary<string,ChampClipData> champClipCache=new Dictionary<string,ChampClipData>(StringComparer.OrdinalIgnoreCase);
    float[][] champSkin=null;
    // --- QC companions (Strogg recon drone / Engineer turret) ---
    Model companion=null; string companionName="", companionToken="", companionType="", companionVariant="auto", companionIdleClip="", companionClipFile="";
    ChampRig companionRig=null; ChampClipData compClip=null; double compClipStart=0; bool compClipLoop=true; int compLastFrame=-1; double compLastPos=-1; double compLastPose=0;
    float companionScale=1f, companionDx=0, companionDy=0, companionDz=0, compMoveX=0, compMoveY=0, compHover=0;
    float[] companionMuzzleLocal=new float[]{0,0,0};
    List<Surface> companionSurfaces=new List<Surface>(); float[][] compSkin=null;
    int compAction=0, compShotsFired=0; double compActionStart=0, compNextShot=0, compDeadUntil=0; bool compDead=false;
    bool cliCompAction=false, cliCompBreak=false; string startupCompSkin="";
    // --- GitHub release update checker ---
    bool updateChecking=false, updateInstalling=false, cliUpdateCheck=false, cliNoUpdateCheck=false; UpdateInfo latestUpdate=null;
    QcSoundLib compSfxLib=null, compVoLib=null; List<QcSoundItem> compSfxItems=null, compVoItems=null;
    string auditDir="", auditOut="", shotsDir=""; bool auditStarted=false; float startupAnimFrame=-1f; float startupDist=0f, startupYaw=float.NaN, startupPitch=float.NaN; bool showFirstPerson=true, showWorldModels=true, showCompanion=true;
    Dictionary<uint,string> texIdPath=new Dictionary<uint,string>();

    bool autoAttack=false; DateTime lastAutoHit=DateTime.MinValue; DateTime lastHit=DateTime.MinValue; DateTime animStart=DateTime.UtcNow; const double HitDuration=0.42;
    // --- per-weapon firing simulation ---
    bool autoFire=false; DateTime nextFire=DateTime.MinValue; DateTime lastShot=DateTime.MinValue; double burstNext=0; int burstLeft=0;
    int weaponAxis=2; float weaponDir=1f; float[] muzzleLocal=new float[]{0,0,0}; float[] shellLocal=null, shellLeft=null, shellRight=null, lightLocal=null; float modelR=1f; float weaponKick=0f;
    WProfile wProfile=null;
    List<WFxProj> wProjs=new List<WFxProj>(); List<WFxBeam> wBeams=new List<WFxBeam>(); List<WFxFlash> wFlashes=new List<WFxFlash>(); List<WFxShell> wShells=new List<WFxShell>();
    class WProfile { public string Kind="bullet"; public float Interval=0.25f; public int Burst=1; public float BurstGap=0.07f; public float Speed=4.5f; public float Gravity=0f; public float Size=0.10f; public float R=1f,G=0.82f,B=0.45f; public float Recoil=1.0f; public bool Shells=false; public bool Pump=false; public float Spread=0.04f; public float Life=0.65f; public float TrailSize=0.09f; public string Model=""; public float ModelScale=0.25f; public float Spin=0f; public float Pulse=0f; public float PulseRate=8f; public float Glow=1f; public int Pellets=9; public string Label=""; }
    class WFxProj { public float X,Y,Z,VX,VY,VZ,AX,AY,AZ,Age,Life,Size,R,G,B; public string Kind="ball"; public float Seed; public bool Explode=true; public bool HitFlash=true; public string ModelName=""; public float ModelScale=0.25f; public float Spin=0f; public float Pulse=0f; public float PulseRate=8f; public float Glow=1f; }
    class ProjInfo { public Model M=null; public List<Surface> Parts=new List<Surface>(); public float MinX,MinY,MinZ,MaxX,MaxY,MaxZ; }
    Dictionary<string,ProjInfo> projModels=new Dictionary<string,ProjInfo>(StringComparer.OrdinalIgnoreCase);
    uint glowTexId=0;
    class WFxBeam { public float X1,Y1,Z1,X2,Y2,Z2,Age,Life,Width,R,G,B,Seed; public string Kind="tracer"; }
    class WFxFlash { public float X,Y,Z,Age,Life,Size,R,G,B,VX,VY,VZ; public string Kind="muzzle"; }
    class WFxShell { public float X,Y,Z,VX,VY,VZ,Age,Life,Rot,RotSpeed,AX,AY,AZ; }
    bool useLighting=true, useNormalMaps=true, invertNormalY=true, useOriginalScale=false;
    bool cliBatchQl=false, cliBatchKeepFx=false; string cliBatchOut="", cliSoundTest=""; QcSoundLib qcSounds=null;
    ToolStripMenuItem miSkinsMenu, miCompanionMenu, miAccessoriesMenu, miAnimationsMenu; Dictionary<string,uint> texLookupCache = new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
    Dictionary<string, Dictionary<string,string>> texIndexByRoot = new Dictionary<string, Dictionary<string,string>>(StringComparer.OrdinalIgnoreCase);
    Dictionary<string,string> GetTexIndex(string root){
        lock(texIndexByRoot){ Dictionary<string,string> hit; if(texIndexByRoot.TryGetValue(root, out hit)) return hit; }
        var idx = new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        try{
            foreach(var f in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories)){
                var fl = f.ToLowerInvariant();
                if(fl.Contains("recycle.bin") || fl.Contains("system volume information")) continue;
                var fn = Path.GetFileName(f);
                if(!idx.ContainsKey(fn)) idx[fn] = f;
            }
        }catch(Exception ex){ Log("TEX INDEX WARN "+ex.Message); }
        lock(texIndexByRoot){ texIndexByRoot[root] = idx; }
        return idx;
    }
    Dictionary<string,uint> texCache = new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
    bool shaderOk=false; uint shaderProg=0, whiteTexId=0;
    bool fxOk=false; uint fxProg=0;
    int fxU_Tex=-1,fxU_Color=-1,fxU_Alpha=-1,fxU_Time=-1,fxU_Mode=-1,fxU_Spin=-1,fxU_Phase=-1,fxU_ScrollU=-1,fxU_ScrollV=-1,fxU_UvCx=-1,fxU_UvCy=-1,fxU_UvRx=-1,fxU_UvRy=-1;
    int uOrbCenter=-1;
    int uAlbedo=-1,uNormalMap=-1,uHasNormal=-1,uFlipY=-1,uNormalStrength=-1,uLightDir=-1,uFillDir=-1,uTint=-1,uEmissiveTint=-1,uSpecMap=-1,uEmissiveMap=-1,uHasSpec=-1,uHasEmissive=-1,uOpacity=-1,uUseAlbedoAlpha=-1,uAlphaTest=-1,uTime=-1,uIsHair=-1,uHairAmp=-1,uColorMask=-1,uUseColorMask=-1,uColorA=-1,uColorB=-1,uDarkOrb=-1,uLightMul=-1;
    GL.CreateShaderFn fCreateShader; GL.ShaderSourceFn fShaderSource; GL.CompileShaderFn fCompileShader; GL.GetShaderivFn fGetShaderiv; GL.GetShaderInfoLogFn fGetShaderInfoLog;
    GL.CreateProgramFn fCreateProgram; GL.AttachShaderFn fAttachShader; GL.LinkProgramFn fLinkProgram; GL.GetProgramivFn fGetProgramiv; GL.GetProgramInfoLogFn fGetProgramInfoLog;
    GL.UseProgramFn fUseProgram; GL.GetUniformLocationFn fGetUniformLocation; GL.Uniform1iFn fUniform1i; GL.Uniform1fFn fUniform1f; GL.Uniform3fFn fUniform3f; GL.ActiveTextureFn fActiveTexture;
    void ShowAppInfo(string section){
        var dlg = new Form{Text=AppDisplayName + " v" + AppVersion, Width=700, Height=620, StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false, BackColor=Color.FromArgb(24,28,34), ForeColor=Color.Gainsboro, Font=new Font("Segoe UI",9f)};
        var title = new Label{Text=AppDisplayName + " v" + AppVersion, Font=new Font("Segoe UI",16f,FontStyle.Bold), ForeColor=Color.White, Left=20, Top=14, Width=640, Height=34};
        var subtitle = new Label{Text="Native OpenGL model viewer and Quake Live MD3 converter for Quake Champions assets", ForeColor=Color.FromArgb(170,200,220), Left=20, Top=48, Width=640, Height=22};
        var tabs = new TabControl{Left=20, Top=78, Width=646, Height=450};
        var descPage = new TabPage("Description"){BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        string description =
            "DESCRIPTION\r\n" +
            "QCL Studio is a lightweight native Windows (C# WinForms + OpenGL 2) application for viewing, inspecting and converting Quake Champions third-person weapons and champion models.\r\n\r\n" +
            "FEATURES\r\n" +
            " - Open and inspect .qcm1 and .md3 models natively (no WebView2/HTML).\r\n" +
            " - 106 third-person weapons and all 17 champions (head/upper/lower parts).\r\n" +
            " - Champion skins, vanity accessories, companions, hoverboard skins and hair (alpha cutout, wind sway).\r\n" +
            " - Original rigged companions: Strogg & Peeker Recon Drone (Default/Angelic/Lore variants, 34/18/23-bone rigs) and Eisen/Engineer Turret (45-bone rig), with real Morpheme locomotion/idle/deploy/shoot animations.\r\n" +
            " - Companion interaction: View -> Companion action (drone deploy/fly/shoot plasma, turret unfold/fire burst), destroy/break with explosion and respawn; original muzzle locators, projectile FX and original drone/turret sounds + champion VO (View -> Companion drone variant).\r\n" +
            " - CLI companion diagnostics: --compaction, --compbreak, --compskin <auto|default|angelic|lore>.\r\n" +
            " - Built-in GitHub updater: automatic update check on startup and Help/Tools -> Check for updates..., new-version notification with full release notes/description, status-bar update badge, one-click download + automatic exe replacement and restart; CLI: --updatecheck, --noupdatecheck.\r\n" +
            " - Rig/skin animation playback, rest pose, idle/shoot/reload weapon animation.\r\n" +
            " - Full QC animation library: all original Morpheme clips for 17 champions in a clip panel (menu + gameplay + abilities + taunts).\r\n" +
            " - Weapon animation clip browser: all TPL-baked clips per weapon (shoot, muzzle, QD_*, reload, barrel, zoom, empty).\r\n" +
            " - Quake Live player assembly (lower/upper/head parts + tags), game skins panel and animation.cfg clip panel (BOTH/TORSO/LEGS tracks).\r\n" +
            " - Correct assembly: LOD0 selection, authored block-bound placement, animation bind matrices, winding.\r\n" +
            " - Smooth crease-aware normals, normal/specular/emissive maps, studio lighting.\r\n" +
            " - Character rules: hair/feather/plume surfaces alpha-cutout (not forced opaque); QL players/rigged characters 1.5x game-style lighting; full-detail hands/fingers preserved for animated players.\r\n" +
            " - Original Quake Live players (26 from pak00.pk3): raw MD3 V-flip UV correction, hide l_board hoverboard unless riding, PNG/JPG/TGA (RLE) texture loading, skin token-order and default-skin fallback.\r\n" +
            " - Internal FX/liquid shader (portal, energy fields, water tanks, lava, dark-matter orb layers); external FX filtered.\r\n" +
            " - Accurate fire origins from QL tag_flash/tag_weapon (MD3), QCM1 offsets, and original QC TPL locators (muzzle_tip/tip/tip_muzzle/tip1..3).\r\n" +
            " - Original QC locator data for shell ejection (shells/shells_l/shells_r) and tip light/charge FX points.\r\n" +
            " - Original QC sound & voice browser: loads embedded FSB5 banks from all 30 FMOD desktop banks via local fmod.dll and plays weapon sounds, champion VO, announcer lines, SFX and map ambience.\r\n" +
            " - Blender-like camera, original-scale toggle, F12 screenshots with annotations, clipboard menus.\r\n" +
            " - Batch converter: QCM1 library -> QL-style MD3 pack (quality presets, smart atlas merge, scopes, keep-FX). CLI: --batchql [--batchout dir] [--keepfx].\r\n" +
            " - CLI audit mode (--audit, --shots, --auditout) for automated checks and screenshots.\r\n\r\n" +
            "ДОНАТЫ / DONATIONS (по желанию / optional)\r\n" +
            " Донаты добровольные и по желанию. Средства идут на поддержку сайта https://qlivers.ru/ и развитие приложения QCL Studio.\r\n" +
            " Donations are optional; funds support https://qlivers.ru/ and QCL Studio development.\r\n" +
            " Donate: https://www.donationalerts.com/r/mijkeeee\r\n\r\n" +
            "QUICK START\r\n" +
            " Open File -> Open MD3/QCM1... or File -> Open folder..., pick a model, then orbit with left mouse drag, pan with middle drag/Shift, zoom with wheel. F12 saves an annotated screenshot. Batch conversion is in Tools -> Batch convert -> QL MD3...\r\n\r\n" +
            "VERSIONING\r\n" +
            " Semantic Versioning: MAJOR for breaking changes, MINOR for new features, PATCH for fixes. Each release updates VERSION, CHANGELOG.md and assembly metadata.";
        var descBox = new TextBox{Multiline=true, ReadOnly=true, ScrollBars=ScrollBars.Vertical, WordWrap=true, Dock=DockStyle.Fill, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro, BorderStyle=BorderStyle.None, Font=new Font("Consolas",9f), Text=description};
        descPage.Controls.Add(descBox);
        var aboutPage = new TabPage("About us"){BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        string aboutText =
            "ABOUT US\r\n" +
            "QCL Studio by mijkeeee is an independent, unofficial fan-made project created and maintained by mijkeeee.\r\n\r\n" +
            "Author: mijkeeee\r\n" +
            "Copyright: " + AppCopyright + ". All rights reserved.\r\n" +
            "Version: " + AppVersion + "\r\n" +
            "License: " + AppLicense + "\r\n" +
            "Original repository: " + AppOrigin + "\r\n\r\n" +
            "LICENSE AND ATTRIBUTION\r\n" +
            " Non-commercial use only. Modification, creation of your own non-commercial variants/forks, improvements, patches, pull requests, bug reports and feature suggestions are allowed.\r\n" +
            " Any use, copy, modification, fork or distribution must retain LICENSE and NOTICE, credit the original author mijkeeee, and include a link to the original repository above.\r\n" +
            " Commercial use is prohibited without prior written permission from the copyright holder.\r\n\r\n" +
            "CONTRIBUTIONS AND FEEDBACK\r\n" +
            " Improvement proposals, fixes and new feature ideas are welcome: open an issue or pull request in the original repository, or contact the author there.\r\n" +
            " Donations are optional: https://www.donationalerts.com/r/mijkeeee (supports https://qlivers.ru/ and QCL Studio).\r\n\r\n" +
            "LEGAL NOTICE\r\n" +
            " This is an unofficial fan tool and is not affiliated with, sponsored by or endorsed by id Software, Bethesda Softworks, ZeniMax Media or any game publisher. Quake Champions, Quake Live, Quake and all related names/assets are the property of their respective owners. No game assets are included in this application or repository; the viewer reads assets from the user's own local game installation.";
        var aboutBox = new TextBox{Multiline=true, ReadOnly=true, ScrollBars=ScrollBars.Vertical, WordWrap=true, Left=0, Top=0, Width=638, Height=365, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro, BorderStyle=BorderStyle.None, Font=new Font("Consolas",9f), Text=aboutText};
        var link = new LinkLabel{Text=AppOrigin, Left=4, Top=376, Width=620, Height=22, LinkColor=Color.FromArgb(120,190,255), ActiveLinkColor=Color.White, LinkBehavior=LinkBehavior.HoverUnderline};
        link.LinkClicked += (s,e) => { try { Process.Start(new ProcessStartInfo(AppOrigin){UseShellExecute=true}); } catch {} };
        aboutPage.Controls.Add(aboutBox); aboutPage.Controls.Add(link);
        tabs.TabPages.Add(descPage); tabs.TabPages.Add(aboutPage);
        if(section=="about") tabs.SelectedIndex=1;
        var btnGit = new Button{Text="Open GitHub", Left=20, Top=538, Width=130, Height=30, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(40,40,46), ForeColor=Color.Gainsboro};
        btnGit.Click += (s,e) => { try { Process.Start(new ProcessStartInfo(AppOrigin){UseShellExecute=true}); } catch {} };
        var btnCopy = new Button{Text="Copy link", Left=160, Top=538, Width=100, Height=30, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(40,40,46), ForeColor=Color.Gainsboro};
        btnCopy.Click += (s,e) => { try { Clipboard.SetText(AppOrigin); SetStatus("Copied: " + AppOrigin); } catch {} };
        var btnDonate = new Button{Text="♥ Donate", Left=270, Top=538, Width=120, Height=30, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(78,52,38), ForeColor=Color.FromArgb(255,214,120)};
        btnDonate.Click += (s,e) => { try { Process.Start(new ProcessStartInfo(AppDonateUrl){UseShellExecute=true}); SetStatus("Donate: " + AppDonateUrl); } catch {} };
        var btnClose = new Button{Text="Close", Left=556, Top=538, Width=110, Height=30, DialogResult=DialogResult.OK, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(40,40,46), ForeColor=Color.Gainsboro};
        dlg.Controls.AddRange(new Control[]{title, subtitle, tabs, btnGit, btnCopy, btnDonate, btnClose});
        dlg.AcceptButton=btnClose; dlg.CancelButton=btnClose;
        dlg.ShowDialog(this);
    }
    public ViewerForm(string[] args){
        Text = AppDisplayName + " v" + AppVersion + " - Native Model Viewer"; Width=1500; Height=900; StartPosition=FormStartPosition.CenterScreen; BackColor=Color.FromArgb(30,34,40); ForeColor=Color.Gainsboro; Font=new Font("Segoe UI",9f);
        exeDir = Path.GetDirectoryName(System.Reflection.Assembly.GetExecutingAssembly().Location);
        logPath = Path.Combine(exeDir, "ModelViewerNative.log"); Log("START " + AppDisplayName + " v" + AppVersion + " | " + AppCopyright + " | " + AppLicense);
        menu = new MenuStrip();
        var file = new ToolStripMenuItem("File");
        var open = new ToolStripMenuItem("Open MD3/QCM1..."); open.Click+=(s,e)=>OpenDialog();
        var openFolder = new ToolStripMenuItem("Open folder..."); openFolder.Click+=(s,e)=>PickFolder();
        var shot = new ToolStripMenuItem("Save screenshot (F12)"); shot.Click+=(s,e)=>SaveScreenshot();
        var quit = new ToolStripMenuItem("Exit"); quit.Click+=(s,e)=>Close();
        file.DropDownItems.Add(open); file.DropDownItems.Add(openFolder); file.DropDownItems.Add(shot); file.DropDownItems.Add(quit); menu.Items.Add(file);
        var help = new ToolStripMenuItem("Help");
        var updItem = new ToolStripMenuItem("Check for updates...");
        updItem.Click += (s,e) => StartUpdateCheck(true);
        var descItem = new ToolStripMenuItem("Description...");
        descItem.Click += (s,e) => ShowAppInfo("desc");
        var about = new ToolStripMenuItem("About us...");
        about.Click += (s,e) => ShowAppInfo("about");
        help.DropDownItems.Add(updItem); help.DropDownItems.Add(new ToolStripSeparator()); help.DropDownItems.Add(descItem); help.DropDownItems.Add(about);
        Controls.Add(menu); MainMenuStrip=menu;
        status=new StatusStrip();
        statusLabel=new ToolStripStatusLabel("Ready"){Spring=true, TextAlign=ContentAlignment.MiddleLeft};
        donateLabel=new ToolStripStatusLabel("♥ Donate"){Alignment=ToolStripItemAlignment.Right, BackColor=Color.FromArgb(214,75,42), ForeColor=Color.White, Font=new Font("Segoe UI",9f,FontStyle.Bold), Padding=new Padding(8,2,8,2), Margin=new Padding(4,1,4,1), ToolTipText="Donate (optional) — support https://qlivers.ru/ and QCL Studio"};
        donateLabel.Click += (s,e) => { try { Process.Start(new ProcessStartInfo(AppDonateUrl){UseShellExecute=true}); SetStatus("Donate: " + AppDonateUrl); } catch {} };
        donateLabel.Paint += (s,e) => { try { using(var b=new SolidBrush(Color.FromArgb(214,75,42))) e.Graphics.FillRectangle(b, new Rectangle(0,0,donateLabel.Width,donateLabel.Height)); TextRenderer.DrawText(e.Graphics, donateLabel.Text, donateLabel.Font, new Rectangle(0,0,donateLabel.Width,donateLabel.Height), Color.White, TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter); } catch {} };
        updateLabel=new ToolStripStatusLabel("Update available"){Alignment=ToolStripItemAlignment.Right, Visible=false, BackColor=Color.FromArgb(38,112,72), ForeColor=Color.White, Font=new Font("Segoe UI",9f,FontStyle.Bold), Padding=new Padding(8,2,8,2), Margin=new Padding(4,1,4,1), ToolTipText="New QCL Studio release available - click to view release notes"};
        updateLabel.Click += (s,e)=>{ if(latestUpdate!=null && latestUpdate.Newer) ShowUpdateDialog(latestUpdate, true); else StartUpdateCheck(true); };
        updateLabel.Paint += (s,e) => { try{ using(var b=new SolidBrush(Color.FromArgb(38,112,72))) e.Graphics.FillRectangle(b, new Rectangle(0,0,updateLabel.Width,updateLabel.Height)); TextRenderer.DrawText(e.Graphics, updateLabel.Text, updateLabel.Font, new Rectangle(0,0,updateLabel.Width,updateLabel.Height), Color.White, TextFormatFlags.HorizontalCenter|TextFormatFlags.VerticalCenter); } catch {} };
        status.Items.Add(statusLabel); status.Items.Add(updateLabel); status.Items.Add(donateLabel); Controls.Add(status);
        bottom = new Panel{Dock=DockStyle.Bottom, Height=140, BackColor=Color.FromArgb(18,20,24)};
        var logTop = new Panel{Dock=DockStyle.Top, Height=28};
        var lblLog = new Label{Text="Log", ForeColor=Color.Gainsboro, Dock=DockStyle.Left, Width=80};
        var btnOpenLog = new Button{Text="Open log", Dock=DockStyle.Right, Width=170};
        btnOpenLog.Click+=(s,e)=>{ try{ if(File.Exists(logPath)) Process.Start("notepad.exe", logPath); }catch{} };
        var btnClearLog = new Button{Text="Clear", Dock=DockStyle.Right, Width=120};
        btnClearLog.Click+=(s,e)=>{ logBox.Clear(); };
        logTop.Controls.Add(btnClearLog); logTop.Controls.Add(btnOpenLog); logTop.Controls.Add(lblLog);
        logBox = new TextBox{Dock=DockStyle.Fill, Multiline=true, ScrollBars=ScrollBars.Both, ReadOnly=true, BackColor=Color.FromArgb(12,14,18), ForeColor=Color.Gainsboro, Font=new Font("Consolas",9f), WordWrap=false};
        bottom.Controls.Add(logBox); bottom.Controls.Add(logTop);
        bottom.Controls.SetChildIndex(logBox, 0);
        bottom.Controls.SetChildIndex(logTop, 1);

        // Browser panel (folders/files)
        left = new Panel{Width=360, Height=420, BackColor=Color.FromArgb(235,24,28,34), AutoScroll=false, BorderStyle=BorderStyle.FixedSingle};
        var browserTitle = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        var browserTitleLbl = new Label{Text="  Browser / Files", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        browserTitle.Controls.Add(browserTitleLbl);
        var lblPath=new Label{Text="Path", ForeColor=Color.Gainsboro, Dock=DockStyle.Top, Height=18};
        pathBox=new TextBox{Dock=DockStyle.Top, Text="" , Height=24};
        var navPanel=new Panel{Dock=DockStyle.Top, Height=28};
        var btnBack=new Button{Text="< Back", Dock=DockStyle.Left, Width=100};
        var btnFwd=new Button{Text="Forward >", Dock=DockStyle.Left, Width=100};
        btnBack.Click+=(ss,e)=>NavUp(); btnFwd.Click+=(ss,e)=>NavForward();
        navPanel.Controls.Add(btnFwd); navPanel.Controls.Add(btnBack);
        navPanel.Controls.SetChildIndex(btnFwd, 0);
        navPanel.Controls.SetChildIndex(btnBack, 1);
        var btnOpen=new Button{Text="Open folder", Dock=DockStyle.Top, Height=28};
        btnOpen.Click+=(ss,e)=>{ var t=pathBox.Text; if(t=="This PC / Drives"||t=="::drives") GoToDir("::drives",true); else if(Directory.Exists(t)) GoToDir(t,true); else PickFolder(); };
        files=new ListBox{Dock=DockStyle.Fill, IntegralHeight=false, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        files.DoubleClick+=(ss,e)=>OpenSelected();
        var filesMenu = new ContextMenuStrip();
        var miDelete = new ToolStripMenuItem("Удалить с диска");
        miDelete.Click += (ss,e)=>DeleteSelectedFile();
        filesMenu.Items.Add(miDelete);
        files.ContextMenuStrip = filesMenu;
        AttachCopyMenu(files, filesMenu);
        files.MouseDown += (ss,e)=>{ if(e.Button==MouseButtons.Right){ int idx = files.IndexFromPoint(e.Location); if(idx>=0) files.SelectedIndex = idx; } };
        files.MouseUp+=(ss,e)=>{ if(e.Button==MouseButtons.XButton1) NavBack(); if(e.Button==MouseButtons.XButton2) NavForward(); };

        var filterBar = new Panel{Dock=DockStyle.Top, Height=24, BackColor=Color.FromArgb(40,40,46)};
        chkFirstPerson = new CheckBox{Text="First-person", Checked=true, Dock=DockStyle.Left, Width=112, ForeColor=Color.Gainsboro, BackColor=Color.FromArgb(40,40,46)};
        chkWorldModels = new CheckBox{Text="World (_tp)", Checked=true, Dock=DockStyle.Left, Width=110, ForeColor=Color.Gainsboro, BackColor=Color.FromArgb(40,40,46)};
        chkFirstPerson.CheckedChanged+=(ss,e)=>{ showFirstPerson=chkFirstPerson.Checked; ReloadBrowser(); };
        chkWorldModels.CheckedChanged+=(ss,e)=>{ showWorldModels=chkWorldModels.Checked; ReloadBrowser(); };
        filterBar.Controls.Add(chkFirstPerson);
        filterBar.Controls.Add(chkWorldModels);

        left.Controls.Add(browserTitle);
        left.Controls.Add(lblPath);
        left.Controls.Add(pathBox);
        left.Controls.Add(navPanel);
        left.Controls.Add(filterBar);
        left.Controls.Add(btnOpen);
        left.Controls.Add(files);
        // z-order: lower z-order (higher index) is docked FIRST (topmost). Fill must be index 0.
        left.Controls.SetChildIndex(files, 0);
        left.Controls.SetChildIndex(btnOpen, 1);
        left.Controls.SetChildIndex(filterBar, 2);
        left.Controls.SetChildIndex(navPanel, 3);
        left.Controls.SetChildIndex(pathBox, 4);
        left.Controls.SetChildIndex(lblPath, 5);
        left.Controls.SetChildIndex(browserTitle, 6);

        // Tools panel (QC/actions/variants)
        toolsPanel = new Panel{Width=360, Height=420, BackColor=Color.FromArgb(235,24,28,34), AutoScroll=false, BorderStyle=BorderStyle.FixedSingle};
        var toolsTitle = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        var toolsTitleLbl = new Label{Text="  Tools / Actions", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        toolsTitle.Controls.Add(toolsTitleLbl);

        var toolsBody = new Panel{Dock=DockStyle.Fill};
        var toolsTop = new Panel{Dock=DockStyle.Top, AutoSize=true, AutoSizeMode=AutoSizeMode.GrowAndShrink, BackColor=Color.FromArgb(235,24,28,34)};
        var lblQc=new Label{Text="QC root", ForeColor=Color.Gainsboro, Dock=DockStyle.Top, Height=18};
        qcBox=new TextBox{Dock=DockStyle.Top, Text=qcRoot};
        var btnScanWeapons=new Button{Text="QC weapons", Dock=DockStyle.Top, Height=26};
        btnScanWeapons.Click+=(ss,e)=>{ qcRoot=qcBox.Text.Trim(); ScanQc("weapons"); };
        var btnScanChamps=new Button{Text="QC champions", Dock=DockStyle.Top, Height=26};
        btnScanChamps.Click+=(ss,e)=>{ qcRoot=qcBox.Text.Trim(); ScanQc("champions"); };
        var btnVariants=new Button{Text="Find variants / skins", Dock=DockStyle.Top, Height=26};
        btnVariants.Click+=(ss,e)=>FindVariants();
        var btnExportQcm1=new Button{Text="Export QCM1", Dock=DockStyle.Top, Height=24};
        btnExportQcm1.Click+=(ss,e)=>ExportCurrent("qcm1");
        var btnExportMd3=new Button{Text="Export MD3/QL", Dock=DockStyle.Top, Height=24};
        btnExportMd3.Click+=(ss,e)=>ExportCurrent("md3");
        var btnExportObj=new Button{Text="Export OBJ", Dock=DockStyle.Top, Height=24};
        btnExportObj.Click+=(ss,e)=>ExportCurrent("obj");
        var btnBatch=new Button{Text="Batch export (MD3+QCM1)", Dock=DockStyle.Top, Height=24};
        btnBatch.Click+=(ss,e)=>BatchExport();
        var btnToggle=new Button{Text="Hide/Show selected surface", Dock=DockStyle.Top, Height=24};
        btnToggle.Click+=(ss,e)=>ToggleSelectedSurface();
        var btnScreenshot=new Button{Text="Screenshot (F12)", Dock=DockStyle.Top, Height=24};
        btnScreenshot.Click+=(ss,e)=>SaveScreenshot();
        var btnBatchQl=new Button{Text="Batch convert → QL MD3...", Dock=DockStyle.Top, Height=24};
        btnBatchQl.Click+=(ss,e)=>ShowBatchQlDialog();
        var btnSounds=new Button{Text="QC Sounds & VO...", Dock=DockStyle.Top, Height=24};
        btnSounds.Click+=(ss,e)=>ShowQcSoundBrowser();
        var btnUpdates=new Button{Text="Check for updates...", Dock=DockStyle.Top, Height=24};
        btnUpdates.Click+=(ss,e)=>StartUpdateCheck(true);
        info=new Label{Text="Open .md3/.qcm1 or select QC root", ForeColor=Color.LightGreen, Dock=DockStyle.Top, Height=60};

        toolsTop.Controls.Add(btnBatchQl);
        toolsTop.Controls.Add(btnSounds);
        toolsTop.Controls.Add(btnUpdates);
        toolsTop.Controls.Add(btnScreenshot);
        toolsTop.Controls.Add(btnToggle);
        toolsTop.Controls.Add(btnBatch);
        toolsTop.Controls.Add(btnExportObj);
        toolsTop.Controls.Add(btnExportMd3);
        toolsTop.Controls.Add(btnExportQcm1);
        toolsTop.Controls.Add(btnVariants);
        toolsTop.Controls.Add(info);
        toolsTop.Controls.Add(btnScanChamps);
        toolsTop.Controls.Add(btnScanWeapons);
        toolsTop.Controls.Add(qcBox);
        toolsTop.Controls.Add(lblQc);
        toolsTop.Controls.SetChildIndex(btnBatchQl,0);
        toolsTop.Controls.SetChildIndex(btnScreenshot,1);
        toolsTop.Controls.SetChildIndex(btnToggle,2);
        toolsTop.Controls.SetChildIndex(btnBatch,3);
        toolsTop.Controls.SetChildIndex(btnExportObj,4);
        toolsTop.Controls.SetChildIndex(btnExportMd3,5);
        toolsTop.Controls.SetChildIndex(btnExportQcm1,6);
        toolsTop.Controls.SetChildIndex(btnVariants,7);
        toolsTop.Controls.SetChildIndex(info,8);
        toolsTop.Controls.SetChildIndex(btnScanChamps,9);
        toolsTop.Controls.SetChildIndex(btnScanWeapons,10);
        toolsTop.Controls.SetChildIndex(qcBox,11);
        toolsTop.Controls.SetChildIndex(lblQc,12);

        variants=new ListBox{Dock=DockStyle.Fill, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        variants.DoubleClick+=(ss,e)=>ApplyVariant();
        AttachCopyMenu(variants);

        toolsBody.Controls.Add(variants);
        toolsBody.Controls.Add(toolsTop);
        toolsBody.Controls.SetChildIndex(variants,0);
        toolsBody.Controls.SetChildIndex(toolsTop,1);

        toolsPanel.Controls.Add(toolsBody);
        toolsPanel.Controls.Add(toolsTitle);
        toolsPanel.Controls.SetChildIndex(toolsBody,0);
        toolsPanel.Controls.SetChildIndex(toolsTitle,1);

        detailsPanel = new Panel{Width=320, Height=260, BackColor=Color.FromArgb(235,24,28,34), BorderStyle=BorderStyle.FixedSingle};
        var detailsTop = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        chkTextures = new CheckBox{Text="Textures", Checked=true, Dock=DockStyle.Left, Width=90, ForeColor=Color.Gainsboro, BackColor=Color.FromArgb(40,40,46)};
        chkTextures.CheckedChanged+=(ss,e)=>{ showTextures=chkTextures.Checked; glHost.Invalidate(); };
        var lblDet = new Label{Text="  Surfaces / Textures", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        detailsTop.Controls.Add(lblDet); detailsTop.Controls.Add(chkTextures);
        detailsTop.Controls.SetChildIndex(lblDet, 0);
        detailsTop.Controls.SetChildIndex(chkTextures, 1);
        details=new CheckedListBox{Dock=DockStyle.Fill, CheckOnClick=true, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro, BorderStyle=BorderStyle.None};
        details.ItemCheck+=(ss,e)=>{ try{ if(fillingDetails || model==null) return; int idx=e.Index; if(idx>=0 && idx<model.Surfaces.Count){ model.Surfaces[idx].Visible = (e.NewValue==CheckState.Checked); glHost.Invalidate(); } }catch{} };
        details.SelectedIndexChanged+=(ss,e)=>{ try{ if(model==null) return; int idx=details.SelectedIndex; if(idx>=0 && idx<model.Surfaces.Count){ selectedSurface=idx; } }catch{} };
        AttachCopyMenu(details);
        var animBar = new Panel{Dock=DockStyle.Bottom, Height=28, BackColor=Color.FromArgb(40,40,46)};
        var btnPrev=new Button{Text="<", Dock=DockStyle.Left, Width=24, FlatStyle=FlatStyle.Flat}; btnPrev.Click+=(ss,e)=>{ StepAnim(-1); };
        btnAnimPlay=new Button{Text="Play", Dock=DockStyle.Left, Width=42, FlatStyle=FlatStyle.Flat}; btnAnimPlay.Click+=(ss,e)=>{ ToggleAnim(); };
        var btnRestPose=new Button{Text="Rest", Dock=DockStyle.Left, Width=40, FlatStyle=FlatStyle.Flat}; btnRestPose.Click+=(ss,e)=>{ ShowStandardPose(); };
        var btnNext=new Button{Text=">", Dock=DockStyle.Left, Width=24, FlatStyle=FlatStyle.Flat}; btnNext.Click+=(ss,e)=>{ StepAnim(1); };
        btnHit=new Button{Text="Hit", Dock=DockStyle.Left, Width=38, FlatStyle=FlatStyle.Flat}; btnHit.Click+=(ss,e)=>{ TriggerHit(); };
        btnFire=new Button{Text="Fire", Dock=DockStyle.Left, Width=46, FlatStyle=FlatStyle.Flat}; btnFire.Click+=(ss,e)=>{ FireWeapon(); };
        btnReload=new Button{Text="Reload", Dock=DockStyle.Left, Width=46, FlatStyle=FlatStyle.Flat}; btnReload.Click+=(ss,e)=>{ ReloadWeapon(); };
        animLabel=new Label{Text="Frame 0/0", Dock=DockStyle.Fill, ForeColor=Color.Gainsboro, TextAlign=ContentAlignment.MiddleLeft};
        animBar.Controls.Add(animLabel); animBar.Controls.Add(btnReload); animBar.Controls.Add(btnFire); animBar.Controls.Add(btnHit); animBar.Controls.Add(btnNext); animBar.Controls.Add(btnRestPose); animBar.Controls.Add(btnAnimPlay); animBar.Controls.Add(btnPrev);
        detailsPanel.Controls.Add(details); detailsPanel.Controls.Add(animBar); detailsPanel.Controls.Add(detailsTop);
        detailsPanel.Controls.SetChildIndex(details, 0);
        detailsPanel.Controls.SetChildIndex(animBar, 1);
        detailsPanel.Controls.SetChildIndex(detailsTop, 2);

        glHost = new Panel{Dock=DockStyle.Fill, BackColor=Color.Black};
        Controls.Add(glHost); glHost.BringToFront();
        glHost.MouseDown+=(ss,e)=>{ if(e.Button==MouseButtons.Left || e.Button==MouseButtons.Middle){ dragging=true; lastMouse=e.Location; dragPan=((ModifierKeys & Keys.Shift)==Keys.Shift); glHost.Focus(); glHost.Cursor = dragPan ? Cursors.SizeAll : Cursors.Default; } };
        glHost.MouseUp+=(ss,e)=>{ dragging=false; dragPan=false; glHost.Cursor=Cursors.Default; };
        glHost.MouseClick+=(ss,e)=>{ if(e.Button==MouseButtons.Right) { PickAt(e.X,e.Y); ShowSurfaceMenu(e.Location); } };
        glHost.MouseMove+=(ss,e)=>{ if(!dragging) return; int dx=e.X-lastMouse.X, dy=e.Y-lastMouse.Y; bool shift=((ModifierKeys & Keys.Shift)==Keys.Shift); if(dragPan || shift){ float k=Math.Max(0.05f,dist)*0.0016f; panX += dx*k; panY -= dy*k; } else { yaw += dx*0.5f; pitch += dy*0.5f; if(pitch>89)pitch=89; if(pitch<-89)pitch=-89; } lastMouse=e.Location; glHost.Invalidate(); };
        glHost.MouseWheel+=(ss,e)=>{ dist *= (e.Delta>0?0.9f:1.1f); if(dist<1)dist=1; if(dist>5000)dist=5000; glHost.Invalidate(); };
        glHost.Paint+=(ss,e)=>RenderGL(); glHost.Resize+=(ss2,e2)=>{ if(hdc!=IntPtr.Zero){ SetupProjection(); glHost.Invalidate(); } };

        AllowDrop=true; DragEnter+=(ss,e)=>{ if(e.Data.GetDataPresent(DataFormats.FileDrop)) e.Effect=DragDropEffects.Copy; };
        DragDrop+=(ss,e)=>{ var fs=(string[])e.Data.GetData(DataFormats.FileDrop); if(fs!=null && fs.Length>0){ if(Directory.Exists(fs[0])){ if(IsQlPlayerDir(fs[0])){ TryLoad(fs[0]); } GoToDir(fs[0], true); } else if(File.Exists(fs[0])) { TryLoad(fs[0]); GoToDir(Path.GetDirectoryName(fs[0]), true); } } };

        // Skins panel (shown for champions)
        skinsPanel = new Panel{Width=320, Height=260, BackColor=Color.FromArgb(235,24,28,34), AutoScroll=false, BorderStyle=BorderStyle.FixedSingle, Visible=false};
        var skinsTitle = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        var skinsTitleLbl = new Label{Text="  Skins / Variants", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        skinsTitle.Controls.Add(skinsTitleLbl);
        skinsList = new ListBox{Dock=DockStyle.Fill, IntegralHeight=false, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        skinsList.DoubleClick += (ss,e)=>ApplySelectedSkin();
        AttachCopyMenu(skinsList);
        var skinsHint = new Label{Text="Double-click skin to apply", Dock=DockStyle.Top, Height=18, ForeColor=Color.DarkGray};
        skinsPanel.Controls.Add(skinsList); skinsPanel.Controls.Add(skinsHint); skinsPanel.Controls.Add(skinsTitle);
        skinsPanel.Controls.SetChildIndex(skinsList,0); skinsPanel.Controls.SetChildIndex(skinsHint,1); skinsPanel.Controls.SetChildIndex(skinsTitle,2);

        // Accessories panel (per-champion vanity items attached to skeleton bones)
        accessoriesPanel = new Panel{Width=320, Height=240, BackColor=Color.FromArgb(235,24,28,34), AutoScroll=false, BorderStyle=BorderStyle.FixedSingle, Visible=false};
        var accTitle = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        var accTitleLbl = new Label{Text="  Accessories (vanity items)", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        accTitle.Controls.Add(accTitleLbl);
        accessoriesList = new CheckedListBox{Dock=DockStyle.Fill, CheckOnClick=true, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro, BorderStyle=BorderStyle.None};
        accessoriesList.ItemCheck += (ss,e)=>{ if(fillingAccessories) return; int idx=e.Index; if(idx<0 || idx>=accessoryDefs.Count) return; try{ ToggleAccessory(idx, e.NewValue==CheckState.Checked); }catch(Exception ex){ Log("ACC TOGGLE ERR "+ex.Message); } };
        AttachCopyMenu(accessoriesList);
        var accHint = new Label{Text="Check one item per slot (head/back/hand/board)", Dock=DockStyle.Top, Height=18, ForeColor=Color.DarkGray};
        accessoriesPanel.Controls.Add(accessoriesList); accessoriesPanel.Controls.Add(accHint); accessoriesPanel.Controls.Add(accTitle);
        accessoriesPanel.Controls.SetChildIndex(accessoriesList,0); accessoriesPanel.Controls.SetChildIndex(accHint,1); accessoriesPanel.Controls.SetChildIndex(accTitle,2);

        // Animations panel (Quake Live player / QC champion / baked weapon clips)
        animPanel = new Panel{Width=320, Height=260, BackColor=Color.FromArgb(235,24,28,34), AutoScroll=false, BorderStyle=BorderStyle.FixedSingle, Visible=false};
        var animTitle = new Panel{Dock=DockStyle.Top, Height=28, BackColor=Color.FromArgb(40,40,46)};
        animTitleLbl = new Label{Text="  Animations (Quake Live)", Dock=DockStyle.Fill, ForeColor=Color.White, Font=new Font("Segoe UI", 9, FontStyle.Bold), TextAlign=ContentAlignment.MiddleLeft};
        animTitle.Controls.Add(animTitleLbl);
        animList = new ListBox{Dock=DockStyle.Fill, IntegralHeight=false, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro};
        animList.SelectedIndexChanged += (ss,e)=>{ PlayAnimListSelection(); };
        animList.DoubleClick += (ss,e)=>{ PlayAnimListSelection(); };
        AttachCopyMenu(animList);
        animHintLbl = new Label{Text="Click clip to play (game animation.cfg)", Dock=DockStyle.Top, Height=18, ForeColor=Color.DarkGray};
        animPanel.Controls.Add(animList); animPanel.Controls.Add(animHintLbl); animPanel.Controls.Add(animTitle);
        animPanel.Controls.SetChildIndex(animList,0); animPanel.Controls.SetChildIndex(animHintLbl,1); animPanel.Controls.SetChildIndex(animTitle,2);

        Controls.Add(detailsPanel);
        Controls.Add(bottom);
        Controls.Add(left);
        Controls.Add(toolsPanel);
        Controls.Add(skinsPanel);
        Controls.Add(animPanel);
        Controls.Add(accessoriesPanel);

        Action resetLayout = ()=>{ try{
            left.Size=new Size(340, Math.Max(260, this.ClientSize.Height-260));
            left.Location=new Point(10,40);
            bottom.Size=new Size(Math.Max(500, this.ClientSize.Width-740), 180);
            bottom.Location=new Point(360, Math.Max(60, this.ClientSize.Height-bottom.Height-60));
            // Tools panel has 15 stacked controls (~425 px content + 28 px title). Keep the full action list visible;
            // fit above the log panel when the window allows it, otherwise keep the required minimum height.
            int toolsH = Math.Min(500, Math.Max(430, bottom.Location.Y - 50));
            toolsPanel.Size=new Size(340, toolsH);
            toolsPanel.Location=new Point(360,40);
            detailsPanel.Size=new Size(320,260);
            detailsPanel.Location=new Point(Math.Max(10,this.ClientSize.Width-detailsPanel.Width-10),40);
            skinsPanel.Size=new Size(320,220);
            skinsPanel.Location=new Point(Math.Max(10,this.ClientSize.Width-skinsPanel.Width-10), 310);
            animPanel.Size=new Size(320,240);
            animPanel.Location=new Point(Math.Max(10,this.ClientSize.Width-animPanel.Width-10), 540);
            accessoriesPanel.Size=new Size(320,240);
            accessoriesPanel.Location=new Point(Math.Max(10,this.ClientSize.Width-accessoriesPanel.Width-10), 540);
            left.Visible=bottom.Visible=detailsPanel.Visible=toolsPanel.Visible=true;
            // skinsPanel / accessoriesPanel / animPanel visibility controlled by model type
            SetDoubleBuffered(left); SetDoubleBuffered(bottom); SetDoubleBuffered(detailsPanel); SetDoubleBuffered(toolsPanel); SetDoubleBuffered(skinsPanel); SetDoubleBuffered(accessoriesPanel); SetDoubleBuffered(animPanel);
            left.BringToFront(); toolsPanel.BringToFront(); detailsPanel.BringToFront(); skinsPanel.BringToFront(); animPanel.BringToFront(); accessoriesPanel.BringToFront(); bottom.BringToFront();
            Log("LAYOUT files="+files.Items.Count);
        }catch(Exception ex){ Log("LAYOUT ERR "+ex.Message); } };
        this.Shown += (ss,e)=>resetLayout();
        this.Resize += (ss,e)=>{ try{ detailsPanel.Location = new Point(Math.Max(10, this.ClientSize.Width - detailsPanel.Width - 10), 40); bottom.Location = new Point(bottom.Location.X, Math.Max(60, this.ClientSize.Height - bottom.Height - 60)); detailsPanel.BringToFront(); bottom.BringToFront(); }catch{} };

        MakeDraggable(detailsPanel, detailsTop);
        MakeDraggable(bottom, logTop);
        MakeDraggable(left, browserTitle);
        MakeDraggable(toolsPanel, toolsTitle);
        MakeDraggable(skinsPanel, skinsTitle);
        MakeDraggable(animPanel, animTitle);
        MakeDraggable(accessoriesPanel, accTitle);

        // View menu
        var view = new ToolStripMenuItem("View");
        var miFiles = new ToolStripMenuItem("Browser panel") { Checked = true, CheckOnClick = true };
        var miTools = new ToolStripMenuItem("Tools panel") { Checked = true, CheckOnClick = true };
        var miLog = new ToolStripMenuItem("Log panel") { Checked = true, CheckOnClick = true };
        var miDetails = new ToolStripMenuItem("Surfaces / Textures panel") { Checked = true, CheckOnClick = true };
        var miSkins = new ToolStripMenuItem("Skins panel") { Checked = false, CheckOnClick = true };
        var miCompanion = new ToolStripMenuItem("Companion (drone / turret)") { Checked = showCompanion, CheckOnClick = true };
        var miAccessories = new ToolStripMenuItem("Accessories panel") { Checked = false, CheckOnClick = true };
        var miAnimations = new ToolStripMenuItem("Animations panel") { Checked = false, CheckOnClick = true };
        miSkinsMenu = miSkins;
        miCompanionMenu = miCompanion;
        miAccessoriesMenu = miAccessories;
        miAnimationsMenu = miAnimations;
        miAnimations.CheckedChanged += (ss,e)=>{ if(animPanel!=null) animPanel.Visible = miAnimations.Checked; if(animPanel!=null) animPanel.BringToFront(); };
        miAccessories.CheckedChanged += (ss,e)=>{ if(accessoriesPanel!=null) accessoriesPanel.Visible = miAccessories.Checked; if(accessoriesPanel!=null) accessoriesPanel.BringToFront(); };
        miCompanion.CheckedChanged += (ss,e)=>{ showCompanion = miCompanion.Checked; UpdateCompanionVisibility(); };
        var miCompAction = new ToolStripMenuItem("Companion action (deploy / fire)");
        miCompAction.Click += (ss,e)=>{ TriggerCompanionAction(); };
        var miCompBreak = new ToolStripMenuItem("Companion destroy / break");
        miCompBreak.Click += (ss,e)=>{ TriggerCompanionBreak(); };
        var miCompSkin = new ToolStripMenuItem("Companion drone variant");
        var miCompSkinAuto = new ToolStripMenuItem("Auto (from body skin)") { Checked = true };
        var miCompSkinDefault = new ToolStripMenuItem("Default") { Checked = false };
        var miCompSkinAngelic = new ToolStripMenuItem("Angelic") { Checked = false };
        var miCompSkinLore = new ToolStripMenuItem("Lore") { Checked = false };
        Action<string> setCompVariant = (v)=>{
            companionVariant=v;
            miCompSkinAuto.Checked=(v=="auto"); miCompSkinDefault.Checked=(v=="default"); miCompSkinAngelic.Checked=(v=="angelic"); miCompSkinLore.Checked=(v=="lore");
            if(model!=null){
                string mn=(model.Name??"").ToLowerInvariant();
                if(mn=="cc_strogg_infiltrator" || mn=="mm_strogg_infiltrator") TryLoad(currentModelPath);
            }
        };
        miCompSkinAuto.Click += (ss,e)=>setCompVariant("auto");
        miCompSkinDefault.Click += (ss,e)=>setCompVariant("default");
        miCompSkinAngelic.Click += (ss,e)=>setCompVariant("angelic");
        miCompSkinLore.Click += (ss,e)=>setCompVariant("lore");
        miCompSkin.DropDownItems.Add(miCompSkinAuto); miCompSkin.DropDownItems.Add(miCompSkinDefault); miCompSkin.DropDownItems.Add(miCompSkinAngelic); miCompSkin.DropDownItems.Add(miCompSkinLore);
        miFiles.CheckedChanged += (ss,e)=>{ left.Visible = miFiles.Checked; };
        miTools.CheckedChanged += (ss,e)=>{ toolsPanel.Visible = miTools.Checked; };
        miLog.CheckedChanged += (ss,e)=>{ bottom.Visible = miLog.Checked; };
        miDetails.CheckedChanged += (ss,e)=>{ detailsPanel.Visible = miDetails.Checked; };
        miSkins.CheckedChanged += (ss,e)=>{ skinsPanel.Visible = miSkins.Checked; };
        view.DropDownItems.Add(miFiles);
        view.DropDownItems.Add(miTools);
        view.DropDownItems.Add(miLog);
        view.DropDownItems.Add(miDetails);
        view.DropDownItems.Add(miSkins);
        view.DropDownItems.Add(miAnimations);
        view.DropDownItems.Add(miCompanion);
        view.DropDownItems.Add(miCompAction);
        view.DropDownItems.Add(miCompBreak);
        view.DropDownItems.Add(miCompSkin);
        view.DropDownItems.Add(miAccessories);
        view.DropDownItems.Add(new ToolStripSeparator());
        var miReset = new ToolStripMenuItem("Reset panel layout");
        miReset.Click += (ss,e)=>{ resetLayout(); miFiles.Checked=miTools.Checked=miLog.Checked=miDetails.Checked=true; miSkins.Checked=false; miAnimations.Checked=false; };
        view.DropDownItems.Add(miReset);
        view.DropDownItems.Add(new ToolStripSeparator());
        var miLighting = new ToolStripMenuItem("Lighting / normal-map shading") { Checked = true, CheckOnClick = true };
        miLighting.CheckedChanged += (ss,e)=>{ useLighting = miLighting.Checked; glHost.Invalidate(); };
        var miNormalMaps = new ToolStripMenuItem("Normal maps") { Checked = true, CheckOnClick = true };
        miNormalMaps.CheckedChanged += (ss,e)=>{ useNormalMaps = miNormalMaps.Checked; glHost.Invalidate(); };
        var miFlipNormal = new ToolStripMenuItem("Invert normal-map Y (DirectX)") { Checked = true, CheckOnClick = true };
        miFlipNormal.CheckedChanged += (ss,e)=>{ invertNormalY = miFlipNormal.Checked; glHost.Invalidate(); };
        var miOriginalScale = new ToolStripMenuItem("Original scale (1:1, no auto-fit)") { Checked = false, CheckOnClick = true };
        miOriginalScale.CheckedChanged += (ss,e)=>{ useOriginalScale = miOriginalScale.Checked; if(model!=null && useOriginalScale){ float rr=model.Radius(); if(rr>0.0001f && dist < rr*2.5f) dist = rr*2.5f; } glHost.Invalidate(); };
        view.DropDownItems.Add(miLighting);
        view.DropDownItems.Add(miNormalMaps);
        view.DropDownItems.Add(miFlipNormal);
        view.DropDownItems.Add(miOriginalScale);
        menu.Items.Add(view);

        var settings = new ToolStripMenuItem("Settings");
        var miDark = new ToolStripMenuItem("Dark theme"); miDark.Click+=(ss,e)=>{ themeName="Dark"; themeBg=Color.FromArgb(24,28,34); themePanel=Color.FromArgb(40,40,46); themeText=Color.Gainsboro; themeAccent=Color.LightGreen; ApplyTheme(); };
        var miLight = new ToolStripMenuItem("Light theme"); miLight.Click+=(ss,e)=>{ themeName="Light"; themeBg=Color.FromArgb(240,240,240); themePanel=Color.FromArgb(225,225,225); themeText=Color.Black; themeAccent=Color.DarkGreen; ApplyTheme(); };
        var miFont = new ToolStripMenuItem("Font..."); miFont.Click+=(ss,e)=>{ try{ using(var fd=new FontDialog()){ fd.Font=this.Font; if(fd.ShowDialog()==DialogResult.OK){ this.Font=fd.Font; ApplyTheme(); } } }catch{} };
        var miBg = new ToolStripMenuItem("Custom background color..."); miBg.Click+=(ss,e)=>{ using(var cd=new ColorDialog()){ cd.Color=themeBg; if(cd.ShowDialog()==DialogResult.OK){ themeBg=cd.Color; themeName="Custom"; ApplyTheme(); } } };
        var miPanel = new ToolStripMenuItem("Custom panel color..."); miPanel.Click+=(ss,e)=>{ using(var cd=new ColorDialog()){ cd.Color=themePanel; if(cd.ShowDialog()==DialogResult.OK){ themePanel=cd.Color; themeName="Custom"; ApplyTheme(); } } };
        var miText = new ToolStripMenuItem("Custom text color..."); miText.Click+=(ss,e)=>{ using(var cd=new ColorDialog()){ cd.Color=themeText; if(cd.ShowDialog()==DialogResult.OK){ themeText=cd.Color; themeName="Custom"; ApplyTheme(); } } };
        settings.DropDownItems.Add(miDark);
        settings.DropDownItems.Add(miLight);
        settings.DropDownItems.Add(new ToolStripSeparator());
        settings.DropDownItems.Add(miFont);
        settings.DropDownItems.Add(miBg);
        settings.DropDownItems.Add(miPanel);
        settings.DropDownItems.Add(miText);
        menu.Items.Add(settings);
        menu.Items.Add(help); // Help is always the last top-level menu

        timer=new Timer{Interval=16}; timer.Tick+=(ss,e)=>{ if(qcSounds!=null) qcSounds.Update(); TickAnim(); glHost.Invalidate(); MaybeRunAudit(); }; timer.Start();
        KeyPreview=true; KeyDown+=(ss,e)=>{ if(e.KeyCode==Keys.Space || e.KeyCode==Keys.Enter){ if(model!=null && wProfile!=null && wProfile.Kind!="melee") FireWeapon(); else TriggerHit(); e.Handled=true; } else if(e.KeyCode==Keys.F){ FireWeapon(); e.Handled=true; } else if(e.KeyCode==Keys.R){ ReloadWeapon(); e.Handled=true; } else if(e.KeyCode==Keys.F12){ SaveScreenshot(); e.Handled=true; } else if(e.KeyCode==Keys.Home){ yaw=35f; pitch=20f; dist=11.5f; panX=0f; panY=0f; glHost.Invalidate(); e.Handled=true; } };
        try{ if(args!=null){ for(int ai=0; ai+1<args.Length; ai++){ if(args[ai]=="--wskin"){ startupWeaponSkin=args[ai+1]; ai++; } else if(args[ai]=="--wcolor"){ int cp; if(int.TryParse(args[ai+1], out cp)) startupColorPreset=cp; ai++; } else if(args[ai]=="--fire"){ startupAutoFire=true; } else if(args[ai]=="--reload"){ startupReload=true; } else if(args[ai]=="--anim"){ startupAnimClip=args[ai+1]; ai++; } else if(args[ai]=="--animframe"){ float af; if(float.TryParse(args[ai+1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out af)) startupAnimFrame=af; ai++; } else if(args[ai]=="--accessory"){ startupAccessory=args[ai+1]; ai++; } else if(args[ai]=="--qlskin"){ startupQlSkin=args[ai+1]; ai++; } else if(args[ai]=="--qlanim"){ startupQlAnim=args[ai+1]; ai++; } else if(args[ai]=="--qlframe"){ float qf; if(float.TryParse(args[ai+1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out qf)) startupQlFrame=qf; ai++; } else if(args[ai]=="--nocompanion"){ showCompanion=false; } else if(args[ai]=="--audit"){ auditDir=args[ai+1]; ai++; } else if(args[ai]=="--auditout"){ auditOut=args[ai+1]; ai++; } else if(args[ai]=="--shots"){ shotsDir=args[ai+1]; ai++; } else if(args[ai]=="--dist"){ float dv; if(float.TryParse(args[ai+1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out dv)) startupDist=dv; ai++; } else if(args[ai]=="--yaw"){ float yv; if(float.TryParse(args[ai+1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out yv)) startupYaw=yv; ai++; } else if(args[ai]=="--pitch"){ float pv; if(float.TryParse(args[ai+1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out pv)) startupPitch=pv; ai++; } } if(args!=null && args.Length>1 && args[args.Length-1]=="--fire") startupAutoFire=true; if(args!=null && args.Length>1 && args[args.Length-1]=="--reload") startupReload=true; if(args!=null && args.Length>1 && args[args.Length-1]=="--nocompanion") showCompanion=false; } }catch{} if(!showCompanion && miCompanionMenu!=null) miCompanionMenu.Checked=false;
        try{ if(args!=null) for(int ai=0; ai<args.Length; ai++){ if(args[ai]=="--batchql") cliBatchQl=true; else if(args[ai]=="--keepfx") cliBatchKeepFx=true; else if(args[ai]=="--soundtest" && ai+1<args.Length){ cliSoundTest=args[ai+1]; ai++; } else if(args[ai]=="--batchout" && ai+1<args.Length){ cliBatchOut=args[ai+1]; ai++; } else if(args[ai]=="--compaction") cliCompAction=true; else if(args[ai]=="--compbreak") cliCompBreak=true; else if(args[ai]=="--compskin" && ai+1<args.Length){ startupCompSkin=args[ai+1]; ai++; } else if(args[ai]=="--updatecheck") cliUpdateCheck=true; else if(args[ai]=="--noupdatecheck") cliNoUpdateCheck=true; } }catch{}
        if(cliBatchQl){ this.Shown += (ss,e)=>{ try{ RunBatchQlCli(); }catch(Exception ex){ Log("CLI BATCHQL ERR "+ex.Message); } try{ this.Close(); }catch{} }; }
        if(!string.IsNullOrEmpty(cliSoundTest)){ this.Shown += (ss,e)=>{ try{ RunSoundTestCli(cliSoundTest); }catch(Exception ex){ Log("CLI SOUNDTEST ERR "+ex.Message); } try{ this.Close(); }catch{} }; }
        if(cliUpdateCheck){ this.Shown += (ss,e)=>{ try{ RunUpdateCheckCli(); }catch(Exception ex){ Log("CLI UPDATECHECK ERR "+ex.Message); } try{ this.Close(); }catch{} }; }
        if(!cliNoUpdateCheck && !cliUpdateCheck && !cliBatchQl && string.IsNullOrEmpty(cliSoundTest) && string.IsNullOrEmpty(auditDir)){
            this.Shown += (ss,e)=>{
                var ut=new Timer{Interval=1500};
                ut.Tick += (s2,e2)=>{ ut.Stop(); ut.Dispose(); StartUpdateCheck(false); };
                ut.Start();
            };
        }
        if(args!=null && args.Length>0 && File.Exists(args[0])) { this.Shown += (ss,e)=>{ try{ TryLoad(args[0]); GoToDir(Path.GetDirectoryName(args[0]), true); }catch(Exception ex){ Log("STARTLOAD ERR "+ex.Message); } }; } else if(args!=null && args.Length>0 && Directory.Exists(args[0]) && IsQlPlayerDir(args[0])) { this.Shown += (ss,e)=>{ try{ TryLoad(args[0]); GoToDir(Path.GetDirectoryName(args[0]), true); }catch(Exception ex){ Log("STARTLOAD ERR "+ex.Message); } }; } else { GoToDir("::drives", true); }
    }
    void Log(string msg){ try{ var line = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff ") + msg; File.AppendAllText(logPath, line + Environment.NewLine); if(logBox!=null){ if(logBox.InvokeRequired) logBox.BeginInvoke((Action)(()=>{ logBox.AppendText(line+Environment.NewLine); })); else logBox.AppendText(line+Environment.NewLine); } }catch{} }
    void SetStatus(string s){ statusLabel.Text=s; Log(s); }
    static string NormVersion(string s){
        s=(s??"").Trim();
        if(s.StartsWith("v",StringComparison.OrdinalIgnoreCase)) s=s.Substring(1);
        int cut=s.IndexOfAny(new[]{'-','+'}); if(cut>=0) s=s.Substring(0,cut);
        return s;
    }
    static int[] VersionParts(string s){
        s=NormVersion(s); var a=new int[4]; var parts=s.Split('.');
        for(int i=0;i<parts.Length && i<4;i++){ int n; int.TryParse(parts[i], out n); a[i]=n; }
        return a;
    }
    static int CompareVersions(string a,string b){
        var x=VersionParts(a); var y=VersionParts(b);
        for(int i=0;i<4;i++){ if(x[i]!=y[i]) return x[i]>y[i]?1:-1; }
        return 0;
    }
    static string JsonStr(Dictionary<string,object> d,string k){
        if(d==null || !d.ContainsKey(k)) return "";
        object v=d[k]; return v==null?"":Convert.ToString(v);
    }
    static string FormatReleaseDate(string iso){
        DateTime dt;
        if(DateTime.TryParse(iso, System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.RoundtripKind, out dt)) return dt.ToLocalTime().ToString("yyyy-MM-dd HH:mm");
        return iso??"";
    }
    UpdateInfo FetchLatestUpdate(){
        try{ ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | (SecurityProtocolType)3072; }catch{}
        string json="";
        try{
            var req=(HttpWebRequest)WebRequest.Create(AppReleasesApiUrl);
            req.UserAgent="QCLStudio/"+AppVersion+" ("+AppOrigin+")";
            req.Accept="application/vnd.github+json";
            req.Timeout=12000; req.ReadWriteTimeout=12000;
            req.AutomaticDecompression=DecompressionMethods.GZip|DecompressionMethods.Deflate;
            using(var resp=req.GetResponse())
            using(var sr=new StreamReader(resp.GetResponseStream(),Encoding.UTF8)){ json=sr.ReadToEnd(); }
        }catch(WebException we){
            string msg=we.Message;
            try{
                if(we.Response!=null){
                    var hr=(HttpWebResponse)we.Response;
                    using(var sr=new StreamReader(hr.GetResponseStream(),Encoding.UTF8)){ string eb=sr.ReadToEnd(); if(!string.IsNullOrEmpty(eb) && eb.Length<300) msg += " - " + eb; }
                }
            }catch{}
            throw new Exception(msg);
        }
        var root=MiniJson.AsDict(MiniJson.Parse(json));
        if(root==null) throw new Exception("Invalid release JSON from GitHub");
        var u=new UpdateInfo();
        u.Tag=JsonStr(root,"tag_name"); u.Name=JsonStr(root,"name"); u.Body=JsonStr(root,"body");
        u.HtmlUrl=JsonStr(root,"html_url"); u.PublishedAt=JsonStr(root,"published_at");
        u.Version=NormVersion(u.Tag); if(string.IsNullOrEmpty(u.Version)) u.Version=NormVersion(u.Name);
        if(string.IsNullOrEmpty(u.HtmlUrl)) u.HtmlUrl=AppOrigin+"/releases";
        u.Newer=CompareVersions(u.Version,AppVersion)>0;
        var assets=MiniJson.AsList(root.ContainsKey("assets")?root["assets"]:null);
        if(assets!=null){
            foreach(var a in assets){
                var ad=MiniJson.AsDict(a); if(ad==null) continue;
                if(string.Equals(JsonStr(ad,"name"),"ModelViewerNative.exe",StringComparison.OrdinalIgnoreCase)){ u.DownloadUrl=JsonStr(ad,"browser_download_url"); if(!string.IsNullOrEmpty(u.DownloadUrl)) break; }
            }
        }
        if(string.IsNullOrEmpty(u.DownloadUrl)){
            string tag=string.IsNullOrEmpty(u.Tag)?("v"+u.Version):u.Tag;
            u.DownloadUrl=string.Format(AppRawExeUrl, Uri.EscapeDataString(tag));
        }
        return u;
    }
    static string UpdateStatePath(){
        try{
            string b=Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            if(string.IsNullOrEmpty(b)) b=Path.GetTempPath();
            string d=Path.Combine(b,"QCLStudio"); Directory.CreateDirectory(d);
            return Path.Combine(d,"update_state.txt");
        }catch{ return Path.Combine(Path.GetTempPath(),"qcl_update_state.txt"); }
    }
    static string GetDismissedUpdateVersion(){
        try{ string p=UpdateStatePath(); if(File.Exists(p)) return File.ReadAllText(p).Trim(); }catch{}
        return "";
    }
    static void SetDismissedUpdateVersion(string v){
        try{ File.WriteAllText(UpdateStatePath(), v??""); }catch{}
    }
    void RunUpdateCheckCli(){
        try{
            Log("UPDATECHECK current="+AppVersion);
            var info=FetchLatestUpdate();
            Log("UPDATECHECK latest="+info.Tag+" version="+info.Version+" newer="+info.Newer+" name="+info.Name+" url="+info.HtmlUrl+" download="+info.DownloadUrl+" notesLen="+(info.Body==null?0:info.Body.Length));
            if(!string.IsNullOrEmpty(info.Body)){
                Log("UPDATECHECK NOTES BEGIN");
                foreach(var line in info.Body.Replace("\r\n","\n").Replace("\r","\n").Split('\n')) Log("UPDATECHECK | "+line);
                Log("UPDATECHECK NOTES END");
            }
        }catch(Exception ex){ Log("UPDATECHECK ERR "+ex.Message); }
    }
    void StartUpdateCheck(bool manual){
        if(updateChecking || updateInstalling){ if(manual) SetStatus("Update check already in progress..."); return; }
        updateChecking=true;
        if(manual){ SetStatus("Checking GitHub releases for updates..."); try{ if(updateLabel!=null) updateLabel.Text="Checking..."; }catch{} }
        var th=new System.Threading.Thread(()=>{
            UpdateInfo info=null; string err=null;
            try{ info=FetchLatestUpdate(); }catch(Exception ex){ err=ex.Message; }
            try{ BeginInvoke((Action)(()=>{ updateChecking=false; OnUpdateCheckDone(info,err,manual); })); }catch{}
        });
        th.IsBackground=true; th.Start();
    }
    void OnUpdateCheckDone(UpdateInfo info,string err,bool manual){
        if(IsDisposed) return;
        if(err!=null || info==null){
            string e=err??"unknown error";
            Log("UPDATE CHECK ERR "+e);
            if(manual) MessageBox.Show(this,"Could not check for updates:\r\n"+e+"\r\n\r\nYou can check releases manually:\r\n"+AppOrigin+"/releases","QCL Studio - update check",MessageBoxButtons.OK,MessageBoxIcon.Warning);
            return;
        }
        latestUpdate=info;
        Log("UPDATE CHECK current="+AppVersion+" latest="+info.Tag+" version="+info.Version+" newer="+info.Newer+" name="+info.Name);
        if(updateLabel!=null){
            updateLabel.Visible=info.Newer;
            if(info.Newer) updateLabel.Text="Update v"+info.Version+" available";
        }
        if(info.Newer){
            string dismissed=GetDismissedUpdateVersion();
            if(manual || !string.Equals(dismissed,info.Version,StringComparison.OrdinalIgnoreCase)){
                if(manual) SetStatus("Update available: v"+info.Version);
                ShowUpdateDialog(info, manual);
            }
        } else if(manual){
            SetStatus("QCL Studio is up to date (v"+AppVersion+")");
            ShowUpdateDialog(info, true);
        }
    }
    void ShowUpdateDialog(UpdateInfo info,bool manual){
        if(info==null || IsDisposed) return;
        bool newer=info.Newer;
        var dlg=new Form{Text=(newer?"Update available":"Up to date")+" - "+AppDisplayName, Width=770, Height=620, StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false, ShowInTaskbar=false, BackColor=Color.FromArgb(24,28,34), ForeColor=Color.Gainsboro, Font=new Font("Segoe UI",9f)};
        var title=new Label{Text=newer?("New version available: v"+info.Version):("You have the latest version"), Font=new Font("Segoe UI",15f,FontStyle.Bold), ForeColor=Color.White, Left=20, Top=14, Width=710, Height=32};
        string pub=FormatReleaseDate(info.PublishedAt);
        string subText="Installed: v"+AppVersion+"    |    Latest: "+(string.IsNullOrEmpty(info.Tag)?("v"+info.Version):info.Tag)+(string.IsNullOrEmpty(pub)?"":("  ("+pub+")"));
        var sub=new Label{Text=subText, ForeColor=Color.FromArgb(170,200,220), Left=20, Top=50, Width=710, Height=22};
        string heading=string.IsNullOrEmpty(info.Name)?("Release "+(string.IsNullOrEmpty(info.Tag)?("v"+info.Version):info.Tag)):info.Name;
        var relTitle=new Label{Text=heading, Font=new Font("Segoe UI",10f,FontStyle.Bold), ForeColor=Color.White, Left=20, Top=80, Width=710, Height=24};
        string body=string.IsNullOrEmpty(info.Body)?"(No release description provided.)":info.Body.Replace("\r\n","\n").Replace("\r","\n");
        var notes=new TextBox{Multiline=true, ReadOnly=true, ScrollBars=ScrollBars.Vertical, WordWrap=true, Left=20, Top=110, Width=710, Height=342, BackColor=Color.FromArgb(18,20,24), ForeColor=Color.Gainsboro, BorderStyle=BorderStyle.FixedSingle, Font=new Font("Consolas",9.5f), Text=body};
        var statusLbl=new Label{Text=newer?("Click 'Install update' to download v"+info.Version+" and restart QCL Studio automatically."):("You are running the latest release (v"+AppVersion+")."), ForeColor=Color.FromArgb(170,200,220), Left=20, Top=464, Width=710, Height=38};
        Func<string,int,int,Button> mkBtn=(txt,x,w)=>{ var b=new Button{Text=txt, Left=x, Top=516, Width=w, Height=30, FlatStyle=FlatStyle.Flat, BackColor=Color.FromArgb(40,40,46), ForeColor=Color.Gainsboro}; b.FlatAppearance.BorderColor=Color.FromArgb(90,90,100); return b; };
        var btnRelease=mkBtn("Open release page",newer?180:20,newer?180:180);
        btnRelease.Click += (s,e)=>{ try{ Process.Start(new ProcessStartInfo(info.HtmlUrl){UseShellExecute=true}); }catch{} };
        Button btnInstall=null, btnLater=null;
        bool installRequested=false;
        if(newer){
            btnInstall=mkBtn("Install update",20,150);
            btnInstall.BackColor=Color.FromArgb(38,112,72); btnInstall.ForeColor=Color.White; btnInstall.Font=new Font("Segoe UI",9f,FontStyle.Bold);
            btnLater=mkBtn("Later",560,150);
            btnInstall.Click += (s,e)=>{ installRequested=true; StartUpdateInstall(info,dlg,statusLbl,btnInstall,btnRelease,btnLater); };
            btnLater.Click += (s,e)=>{ dlg.Close(); };
            dlg.Controls.Add(btnInstall); dlg.Controls.Add(btnLater);
        } else {
            var btnClose=mkBtn("Close",560,150); btnClose.DialogResult=DialogResult.OK;
            dlg.Controls.Add(btnClose); dlg.AcceptButton=btnClose; dlg.CancelButton=btnClose;
        }
        dlg.FormClosing += (s,e)=>{ if(updateInstalling) e.Cancel=true; };
        dlg.Controls.AddRange(new Control[]{title,sub,relTitle,notes,statusLbl,btnRelease});
        try{ dlg.ShowDialog(this); }catch{}
        try{ dlg.Dispose(); }catch{}
        if(newer && !installRequested) SetDismissedUpdateVersion(info.Version);
    }
    void StartUpdateInstall(UpdateInfo info,Form dlg,Label statusLbl,Button btnInstall,Button btnRelease,Button btnLater){
        if(updateInstalling) return;
        updateInstalling=true;
        btnInstall.Enabled=false; btnRelease.Enabled=false; btnLater.Enabled=false;
        statusLbl.Text="Downloading update v"+info.Version+"... please wait.";
        string stagedBat=null; string err=null;
        var th=new System.Threading.Thread(()=>{
            try{ stagedBat=PrepareUpdateInstaller(info); }catch(Exception ex){ err=ex.Message; }
            try{
                BeginInvoke((Action)(()=>{
                    updateInstalling=false;
                    if(err!=null){
                        statusLbl.Text="Update failed: "+err;
                        btnInstall.Enabled=true; btnRelease.Enabled=true; btnLater.Enabled=true;
                        Log("UPDATE DOWNLOAD ERR "+err);
                        MessageBox.Show(dlg,"Could not download or prepare the update:\r\n"+err+"\r\n\r\nYou can open the release page and download it manually:\r\n"+info.HtmlUrl,"QCL Studio - update",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return;
                    }
                    Log("UPDATE INSTALL staged "+info.Version+" bat="+stagedBat);
                    try{
                        var psi=new ProcessStartInfo("cmd.exe","/c \""+stagedBat+"\"");
                        psi.WindowStyle=ProcessWindowStyle.Hidden; psi.CreateNoWindow=true; psi.UseShellExecute=false;
                        Process.Start(psi);
                    }catch(Exception ex2){
                        updateInstalling=false;
                        statusLbl.Text="Update failed: "+ex2.Message;
                        btnInstall.Enabled=true; btnRelease.Enabled=true; btnLater.Enabled=true;
                        Log("UPDATE INSTALL LAUNCH ERR "+ex2.Message);
                        MessageBox.Show(dlg,"Could not start the updater:\r\n"+ex2.Message+"\r\n\r\nYou can download it manually:\r\n"+info.HtmlUrl,"QCL Studio - update",MessageBoxButtons.OK,MessageBoxIcon.Error);
                        return;
                    }
                    statusLbl.Text="Restarting QCL Studio...";
                    try{ dlg.Close(); }catch{}
                    try{ this.Close(); }catch{}
                    try{ Application.Exit(); }catch{}
                }));
            }catch{}
        });
        th.IsBackground=true; th.Start();
    }
    void DownloadUpdateFile(string url,string dest){
        try{ ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | (SecurityProtocolType)3072; }catch{}
        var req=(HttpWebRequest)WebRequest.Create(url);
        req.UserAgent="QCLStudio/"+AppVersion;
        req.Timeout=30000; req.ReadWriteTimeout=30000; req.AllowAutoRedirect=true;
        using(var resp=req.GetResponse()) using(var rs=resp.GetResponseStream()) using(var fs=File.Create(dest)){ rs.CopyTo(fs); }
    }
    string PrepareUpdateInstaller(UpdateInfo info){
        try{ ServicePointManager.SecurityProtocol = ServicePointManager.SecurityProtocol | (SecurityProtocolType)3072; }catch{}
        string target=Application.ExecutablePath;
        string appDir=Path.GetDirectoryName(target);
        string probe=Path.Combine(appDir,".qcl_update_write_test");
        try{ File.WriteAllText(probe,""); File.Delete(probe); }catch{ throw new Exception("No write access to application folder: "+appDir); }
        string tmpDir=Path.Combine(Path.GetTempPath(),"QCLStudio_update");
        Directory.CreateDirectory(tmpDir);
        string newExe=Path.Combine(tmpDir,"ModelViewerNative.exe.new");
        string url=info.DownloadUrl;
        if(string.IsNullOrEmpty(url)) throw new Exception("No download URL in release");
        Log("UPDATE DOWNLOAD "+url+" -> "+newExe);
        try{ DownloadUpdateFile(url,newExe); }
        catch(Exception ex){
            string fallback=string.Format(AppRawExeUrl,"main");
            if(string.Equals(url,fallback,StringComparison.OrdinalIgnoreCase)) throw new Exception("Download failed: "+ex.Message);
            Log("UPDATE DOWNLOAD fallback "+fallback);
            try{ DownloadUpdateFile(fallback,newExe); }
            catch(Exception ex2){ throw new Exception("Download failed: "+ex.Message+" / fallback: "+ex2.Message); }
        }
        var fi=new FileInfo(newExe);
        if(fi.Length<50000) throw new Exception("Downloaded file is too small ("+fi.Length+" bytes)");
        byte[] hdr=new byte[2]; using(var fs=File.OpenRead(newExe)){ fs.Read(hdr,0,2); }
        if(hdr[0]!=(byte)'M' || hdr[1]!=(byte)'Z') throw new Exception("Downloaded file is not a Windows executable");
        try{ var vi=FileVersionInfo.GetVersionInfo(newExe); Log("UPDATE DOWNLOADED size="+fi.Length+" version="+(vi.FileVersion??"?")); }catch{}
        string bat=Path.Combine(tmpDir,"apply_update.cmd");
        var sb=new StringBuilder();
        sb.AppendLine("@echo off");
        sb.AppendLine("setlocal");
        sb.AppendLine("set \"PID="+Process.GetCurrentProcess().Id+"\"");
        sb.AppendLine("set \"TGT="+target+"\"");
        sb.AppendLine("set \"NEW="+newExe+"\"");
        sb.AppendLine("set \"APPDIR="+appDir+"\"");
        sb.AppendLine(":wait");
        sb.AppendLine("tasklist /FI \"PID eq %PID%\" /NH 2>NUL | find \"%PID%\" >NUL");
        sb.AppendLine("if not errorlevel 1 (");
        sb.AppendLine("  ping -n 2 127.0.0.1 >NUL");
        sb.AppendLine("  goto wait");
        sb.AppendLine(")");
        sb.AppendLine("copy /Y \"%NEW%\" \"%TGT%\" >NUL");
        sb.AppendLine("if errorlevel 1 exit /b 1");
        sb.AppendLine("start \"\" /D \"%APPDIR%\" \"%TGT%\"");
        sb.AppendLine("del \"%~f0\" >NUL 2>NUL");
        File.WriteAllText(bat,sb.ToString(),Encoding.Default);
        return bat;
    }
    void PushHistory(string path){ if(string.IsNullOrEmpty(path)) return; if(historyIndex>=0 && historyIndex<history.Count && history[historyIndex]==path) return; if(historyIndex < history.Count-1) history.RemoveRange(historyIndex+1, history.Count-historyIndex-1); history.Add(path); historyIndex=history.Count-1; }
    List<string> dirHistory = new List<string>(); int dirHistoryIndex = -1;
    void PushDirHistory(string dir){
        if(string.IsNullOrEmpty(dir)) return;
        if(dir != "::drives") dir = Path.GetFullPath(dir);
        if(dirHistoryIndex>=0 && dirHistoryIndex<dirHistory.Count && string.Equals(dirHistory[dirHistoryIndex], dir, StringComparison.OrdinalIgnoreCase)) return;
        if(dirHistoryIndex < dirHistory.Count-1) dirHistory.RemoveRange(dirHistoryIndex+1, dirHistory.Count-dirHistoryIndex-1);
        dirHistory.Add(dir); dirHistoryIndex = dirHistory.Count-1;
    }
    void GoToDir(string dir, bool push){
        try{
            if(string.IsNullOrEmpty(dir) || dir=="::drives"){
                currentDir="::drives"; pathBox.Text="This PC / Drives";
                if(push) PushDirHistory(currentDir);
                LoadFileList();
                Log("NAV drives hist=" + dirHistoryIndex + "/" + dirHistory.Count);
                return;
            }
            if(!Directory.Exists(dir)) { SetStatus("No dir: "+dir); Log("NAV no dir "+dir); return; }
            currentDir = Path.GetFullPath(dir);
            pathBox.Text = currentDir;
            if(push) PushDirHistory(currentDir);
            LoadFileList();
            Log("NAV dir=" + currentDir + " hist=" + dirHistoryIndex + "/" + dirHistory.Count);
        }catch(Exception ex){ Log("NAV ERR "+ex); SetStatus(ex.Message); }
    }
    void NavBack(){
        try{
            // mouse4: folder history back
            if(dirHistoryIndex > 0){
                dirHistoryIndex--;
                GoToDir(dirHistory[dirHistoryIndex], false);
                return;
            }
            SetStatus("No back history");
        }catch(Exception ex){ Log("NAV BACK ERR "+ex); SetStatus(ex.Message); }
    }
    void NavForward(){
        try{
            // mouse5 / forward: folder history forward
            if(dirHistoryIndex >= 0 && dirHistoryIndex < dirHistory.Count-1){
                dirHistoryIndex++;
                GoToDir(dirHistory[dirHistoryIndex], false);
                return;
            }
            SetStatus("No forward folder");
        }catch(Exception ex){ Log("NAV FWD ERR "+ex); SetStatus(ex.Message); }
    }
    void NavUp(){
        try{
            if(string.IsNullOrEmpty(currentDir) || currentDir=="::drives") { SetStatus("Already at drives"); return; }
            var parent = Directory.GetParent(currentDir);
            if(parent == null) { GoToDir("::drives", true); return; }
            var parentPath = parent.FullName;
            if(dirHistoryIndex > 0 && string.Equals(dirHistory[dirHistoryIndex-1], Path.GetFullPath(parentPath), StringComparison.OrdinalIgnoreCase)){
                dirHistoryIndex--;
                GoToDir(dirHistory[dirHistoryIndex], false);
                return;
            }
            GoToDir(parentPath, true);
        }catch(Exception ex){ Log("NAV UP ERR "+ex); SetStatus(ex.Message); }
    }
    protected override void WndProc(ref Message m){ const int WM_XBUTTONUP=0x020C; if(m.Msg==WM_XBUTTONUP){ int hi=(m.WParam.ToInt32()>>16)&0xffff; if(hi==1) NavBack(); if(hi==2) NavForward(); } base.WndProc(ref m); }
    protected override void OnMouseUp(MouseEventArgs e){ base.OnMouseUp(e); if(e.Button==MouseButtons.XButton1) NavBack(); if(e.Button==MouseButtons.XButton2) NavForward(); }
    void OpenDialog(){ using(var d=new OpenFileDialog()){ d.Filter="Models|*.md3;*.qcm1|MD3|*.md3|QCM1|*.qcm1|All|*.*"; if(d.ShowDialog()==DialogResult.OK) TryLoad(d.FileName); } }
    void PickFolder(){ using(var d=new FolderBrowserDialog()){ d.SelectedPath = Directory.Exists(pathBox.Text)?pathBox.Text:exeDir; if(d.ShowDialog()==DialogResult.OK){ GoToDir(d.SelectedPath, true); } } }
    bool ModelVisibleByView(string name){
        var n=(name??"").ToLowerInvariant();
        if(!n.StartsWith("wpn_")) return true;
        bool isTp=System.Text.RegularExpressions.Regex.IsMatch(n, @"_tp$");
        return isTp ? showWorldModels : showFirstPerson;
    }
    void ReloadBrowser(){ try{ if(!string.IsNullOrEmpty(lastScanKind)) ScanQc(lastScanKind); else LoadFileList(); }catch{} }
    void LoadFileList(){ try{ files.Items.Clear();
        if(string.IsNullOrEmpty(currentDir) || currentDir=="::drives"){
            currentDir = "::drives";
            pathBox.Text = "This PC / Drives";
            foreach(var d in DriveInfo.GetDrives()){
                try{ files.Items.Add("[DIR] " + d.Name); }catch{}
            }
            SetStatus("Select drive ("+files.Items.Count+")"); Log("Drives list"); return;
        }
        if(!Directory.Exists(currentDir)) { currentDir="::drives"; LoadFileList(); return; }
        foreach(var d in Directory.GetDirectories(currentDir).OrderBy(x=>x)) files.Items.Add("[DIR] "+Path.GetFileName(d));
        foreach(var f in Directory.GetFiles(currentDir).OrderBy(x=>x)) { var ext=Path.GetExtension(f).ToLowerInvariant(); if(ext==".md3"||ext==".qcm1"||ext==".tpl"){ if(!ModelVisibleByView(Path.GetFileNameWithoutExtension(f))) continue; files.Items.Add(Path.GetFileName(f)); } }
        SetStatus("Folder: "+currentDir+" ("+files.Items.Count+" items)"); Log("Folder: "+currentDir+" ("+files.Items.Count+" items)");
    }catch(Exception ex){ Log("LIST ERR "+ex); SetStatus(ex.Message);} }
    void OpenSelected(){ if(files.SelectedItem==null) return; var t=files.SelectedItem.ToString(); if(t.StartsWith("=== ")) return; if(t.StartsWith("[DIR] ")){ var name=t.Substring(6); string nd; if(currentDir=="::drives") nd = name; else nd = Path.Combine(currentDir,name); if(Directory.Exists(nd)){ GoToDir(nd, true); } return; } var pth=Path.IsPathRooted(t)?t:Path.Combine(currentDir,t); if(File.Exists(pth)) TryLoad(pth); }
    void DeleteSelectedFile(){
        try{
            if(files.SelectedItem==null) return;
            var t=files.SelectedItem.ToString();
            if(t.StartsWith("=== ")) return;
            string target=null; bool isDir=false;
            if(t.StartsWith("[DIR] ")){
                var name=t.Substring(6);
                target = (currentDir=="::drives") ? name : Path.Combine(currentDir,name);
                isDir = Directory.Exists(target);
            } else {
                target = Path.IsPathRooted(t)?t:Path.Combine(currentDir,t);
                isDir = Directory.Exists(target);
                if(!isDir && !File.Exists(target)){ SetStatus("Not found: "+target); return; }
            }
            if(string.IsNullOrEmpty(target)) return;
            var msg = "Удалить с диска?\n\n" + target;
            if(MessageBox.Show(msg, "Удаление", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes) return;
            if(isDir) Directory.Delete(target, true); else File.Delete(target);
            files.Items.Remove(files.SelectedItem);
            SetStatus("Deleted: " + target);
            Log("DELETE " + target);
        }catch(Exception ex){ Log("DELETE ERR "+ex.Message); MessageBox.Show(ex.Message, "Delete error"); }
    }
    string GuessQcGroup(string name){
        var n=(name??"").ToLowerInvariant();
        if(n.StartsWith("cc_")){
            // group champions by character/class name: cc_<name>_...
            var parts=n.Split('_');
            if(parts.Length>=2) return "champion/" + parts[1];
            return "champions";
        }
        if(n.StartsWith("mm_")){
            var parts=n.Split('_');
            if(parts.Length>=2) return "champion/" + parts[1];
            return "champions";
        }
        if(n.StartsWith("wpn_")){ string ru; return "weapon/" + CanonicalWeapon(n, out ru); }
        return "weapon/other";
    }
    // Canonical in-game weapon names (Quake Champions / Quake Live / classic Quake series),
    // English + Russian, used to group all art variants under one weapon.
    static string CanonicalWeapon(string name, out string ru){
        string n=(name??"").ToLowerInvariant(); ru="Оружие";
        if(n.StartsWith("cc_")||n.StartsWith("mm_")){ ru="Чемпион"; return "Champion"; }
        if(n.Contains("gauntlet")){ ru="Перчатка"; return "Gauntlet"; }
        if(n.Contains("darkmatter")){ ru="Генератор тёмной материи"; return "Dark Matter Generator"; }
        if(n.Contains("disruptor")){ ru="Дезинтегратор"; return "Disruptor"; }
        if(n.Contains("bfg")){ ru="BFG-10K"; return "BFG-10K"; }
        if(n.Contains("rail")){ ru="Рельсотрон"; return "Railgun"; }
        if(n.Contains("lightning")||n.Contains("lightgun")||n.Contains("shaft")){ ru="Пушка-молния"; return "Lightning Gun"; }
        if(n.Contains("rocket")||n.Contains("rl_")){ ru="Ракетница"; return "Rocket Launcher"; }
        if(n.Contains("grenade")||n.Contains("gl_")){ ru="Гранатомёт"; return "Grenade Launcher"; }
        if(n.Contains("crossbow")||n.Contains("xbow")){ ru="Арбалет"; return "Crossbow"; }
        if(n.Contains("tribolt")){ ru="Триболт"; return "Tribolt"; }
        if(n.Contains("shotgun")||n.Contains("ssg")){
            if(n.Contains("supper")||n.Contains("super")){ ru="Супердробовик"; return "Super Shotgun"; }
            ru="Дробовик"; return "Shotgun";
        }
        if(n.Contains("nail")){ ru="Гвоздемёт"; return "Nailgun"; }
        if(n.Contains("chaingun")||n.Contains("machine")||n.Contains("hmg")||n.Contains("mg_")||n.Contains("vulkan")||n.Contains("heavy")){ ru="Тяжёлый пулемёт"; return "Heavy Machine Gun"; }
        if(n.Contains("plasma")||n.Contains("hyperblaster")||n.Contains("phalanx")){ ru="Плазменная пушка"; return "Plasma Gun"; }
        if(n.Contains("ice_gun")||n.Contains("iceball")){ ru="Ледяная пушка"; return "Ice Gun"; }
        if(n.Contains("napalm")||n.Contains("flame")){ ru="Напалм"; return "Napalm Launcher"; }
        if(n.Contains("water")||n.Contains("bubble")){ ru="Водяная пушка"; return "Water Gun"; }
        if(n.Contains("strogg_pistol")||n.Contains("quake4_pistol")){ ru="Пистолет"; return "Pistol"; }
        if(n.Contains("armagon_laser")||n.Contains("laser")){ ru="Лазер"; return "Laser"; }
        if(n.Contains("etf_rif")){ ru="Винтовка ETF"; return "ETF Rifle"; }
        if(n.Contains("ripper")){ ru="Риппер"; return "Ripper"; }
        if(n.Contains("blaster")){ ru="Бластер"; return "Blaster"; }
        if(n.Contains("shambler")){ ru="Рука шамблера"; return "Shambler Hand"; }
        if(n.Contains("organic")){ ru="Органическая пушка"; return "Organic Gun"; }
        return "Weapon";
    }
    void ScanQc(string kind){ lastScanKind=kind; try{ files.Items.Clear(); var root=qcBox.Text.Trim(); if(!Directory.Exists(root)){ SetStatus("QC root not found: "+root); return; } var exts=new HashSet<string>(StringComparer.OrdinalIgnoreCase){".tpl",".qcm1",".md3"}; var items=new List<string>();
        foreach(var f in Directory.EnumerateFiles(root,"*.*",SearchOption.AllDirectories)){ var ext=Path.GetExtension(f).ToLowerInvariant(); if(!exts.Contains(ext)) continue; if(f.IndexOf("[database]",StringComparison.OrdinalIgnoreCase)>=0) continue; var name=Path.GetFileNameWithoutExtension(f); if(name.StartsWith("_")) continue; bool isW=name.StartsWith("wpn_",StringComparison.OrdinalIgnoreCase); bool isC=name.StartsWith("cc_",StringComparison.OrdinalIgnoreCase) || name.StartsWith("mm_",StringComparison.OrdinalIgnoreCase); if(kind=="weapons" && !isW) continue; if(kind=="champions" && !isC) continue; if(!ModelVisibleByView(name)) continue; items.Add(f); if(items.Count>5000) break; }
        var groups = items.GroupBy(f=>GuessQcGroup(Path.GetFileNameWithoutExtension(f))).OrderBy(g=>g.Key);
        foreach(var g in groups){ files.Items.Add("=== "+g.Key+" ("+g.Count()+") ==="); foreach(var f in g.OrderBy(x=>x)) files.Items.Add(f); }
        currentDir = Path.GetFullPath(root); pathBox.Text = currentDir; PushDirHistory(currentDir);
        SetStatus("QC scan "+kind+": "+items.Count+" grouped"); Log("QC scan "+kind+": "+items.Count+" grouped"); }catch(Exception ex){ Log("SCAN ERR "+ex); SetStatus(ex.Message);} }
    void FindVariants(){
        try{
            variants.Items.Clear();
            if(model==null) { SetStatus("No model loaded"); return; }
            var baseName = model.Name;
            var root = qcBox.Text.Trim();
            var exts=new HashSet<string>(StringComparer.OrdinalIgnoreCase){".png",".jpg",".jpeg",".tga",".dds",".skin",".tpl",".qcm1",".md3"};
            var keys = new List<string>{baseName.ToLowerInvariant()};
            var norm = System.Text.RegularExpressions.Regex.Replace(baseName, @"(_tp|_\d\d)$", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase).ToLowerInvariant();
            if(!keys.Contains(norm)) keys.Add(norm);
            var norm2 = System.Text.RegularExpressions.Regex.Replace(norm, @"^wpn_", "", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if(!keys.Contains(norm2)) keys.Add(norm2);
            var searchRoots = new List<string>();
            if(!string.IsNullOrEmpty(currentDir) && Directory.Exists(currentDir)) searchRoots.Add(currentDir);
            if(!string.IsNullOrEmpty(root) && Directory.Exists(root)) searchRoots.Add(root);
            foreach(var sr in searchRoots){
                foreach(var f in Directory.EnumerateFiles(sr,"*.*",SearchOption.AllDirectories)){
                    var ext=Path.GetExtension(f).ToLowerInvariant(); if(!exts.Contains(ext)) continue;
                    var fn=Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
                    bool match=false; foreach(var k in keys){ if(string.IsNullOrEmpty(k)) continue; if(fn==k||fn.StartsWith(k+"_")||fn.Contains(k)) { match=true; break; } }
                    if(!match) continue;
                    variants.Items.Add(f);
                    if(variants.Items.Count>500) break;
                }
                if(variants.Items.Count>500) break;
            }
            SetStatus("Variants: "+variants.Items.Count);
        }catch(Exception ex){ Log("VAR ERR "+ex); SetStatus(ex.Message); }
    }
    void ApplyVariant(){
        if(variants.SelectedItem==null || model==null) return;
        var pth=variants.SelectedItem.ToString();
        var ext=Path.GetExtension(pth).ToLowerInvariant();
        try{
            if(ext==".md3"||ext==".qcm1"||ext==".tpl"){ TryLoad(pth); return; }
            if(ext==".skin"){ ApplySkinFile(pth); return; }
            var texName=Path.GetFileNameWithoutExtension(pth);
            var tex=LoadTexture(pth);
            if(tex!=0){
                bool matched=false;
                foreach(var srf in model.Surfaces){
                    var sn=(srf.Name??"").ToLowerInvariant();
                    var tn=texName.ToLowerInvariant();
                    if(sn.Length>0 && (tn.Contains(sn) || sn.Contains(tn) || tn.Contains(Path.GetFileNameWithoutExtension(sn)))){
                        srf.TexId=tex; srf.TexName=texName; srf.NormalId=0; matched=true;
                    }
                }
                if(!matched){ foreach(var srf in model.Surfaces){ srf.TexId=tex; srf.TexName=texName; srf.NormalId=0; } }
                ResolveNormals();
                FillDetails();
                glHost.Invalidate(); SetStatus("Applied texture: "+pth + (matched?" (matched slots)":" (all surfaces)"));
            }
        }catch(Exception ex){ Log("APPLY ERR "+ex); SetStatus(ex.Message); }
    }
    void ApplySkinFile(string skinPath){
        try{
            var dir=Path.GetDirectoryName(skinPath);
            var map=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(var line in File.ReadAllLines(skinPath)){
                var m=line; int c=m.IndexOf(','); if(c<0) continue; var k=m.Substring(0,c).Trim(); var v=m.Substring(c+1).Trim(); if(k.Length>0) map[k]=v;
            }
            foreach(var srf in model.Surfaces){
                if(srf.Companion) continue;
                string v=null; var key=srf.Name??""; var keyBase=Path.GetFileNameWithoutExtension(key.Replace('\\','/'));
                if(!map.TryGetValue(key,out v)) map.TryGetValue(keyBase,out v);
                if(v==null) continue;
                var texName=Path.GetFileNameWithoutExtension(v.Replace('\\','/'));
                uint id=TryLoadTexture(dir, texName, texName);
                if(id!=0){ srf.TexId=id; srf.TexName=texName; srf.NormalId=0; }
            }
            ResolveNormals();
            FillDetails();
            glHost.Invalidate(); SetStatus("Applied skin: "+skinPath);
        }catch(Exception ex){ Log("SKIN ERR "+ex); SetStatus(ex.Message); }
    }
    string ChampionToken(string modelName){
        var n=(modelName??"").Trim(); if(n.Length==0) return "";
        var low=n.ToLowerInvariant();
        foreach(var pfx in new[]{"cc_","mm_","ch_"}){
            if(low.StartsWith(pfx)){ var rest=n.Substring(pfx.Length); var parts=rest.Split('_'); return parts.Length>0?parts[0].ToLowerInvariant():""; }
        }
        return "";
    }
    static string ChampFilePrefix(string token){
        switch((token??"").ToLowerInvariant()){
            case "anarki": return "ANARKI"; case "athena": return "ATHENA"; case "bj_blazkovicz": return "BJ_BLAZKOVICZ";
            case "clutch": return "CLUTCH"; case "doom_marine": return "DOOM"; case "engineer": return "ENGINEER";
            case "hell_knight": return "HELL_KNIGHT"; case "keel": return "KEEL"; case "nyx": return "NYX";
            case "ranger": return "RANGER"; case "scalebearer": return "SCALEBEARER"; case "slash": return "SLASH";
            case "sorlag": return "SORLAG"; case "strogg_infiltrator": return "STROGG"; case "unholy_paladin": return "PALADIN";
            case "visor": return "VISOR"; case "wrack": return "WRACK"; default: return (token??"").ToUpperInvariant();
        }
    }
    void RefreshChampionSkins(string modelPath){
        try{
            if(qlPlayer!=null){ RefreshQlPlayerSkins(); RefreshQlPlayerAnimPanel(); return; }
            if(skinsList==null) return;
            skinsList.Items.Clear();
            var baseName = model!=null ? (model.Name ?? Path.GetFileNameWithoutExtension(modelPath)) : Path.GetFileNameWithoutExtension(modelPath);
            var token = ChampionToken(baseName);
            bool isChampion = !string.IsNullOrEmpty(token) && (baseName.ToLowerInvariant().StartsWith("cc_") || baseName.ToLowerInvariant().StartsWith("mm_") || baseName.ToLowerInvariant().StartsWith("ch_"));
            if(!isChampion){ RefreshWeaponSkins(modelPath); RefreshWeaponAnimPanel(); return; }
            if(miSkinsMenu!=null) miSkinsMenu.Checked=true;
            if(skinsPanel!=null) { skinsPanel.Visible=true; skinsPanel.BringToFront(); }

            var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            Action<string> add = (v)=>{ if(string.IsNullOrEmpty(v)) return; if(seen.Add(v)) skinsList.Items.Add(v); };

            // 1) sidecar / folder .skin files
            var dir = Path.GetDirectoryName(modelPath);
            if(!string.IsNullOrEmpty(dir) && Directory.Exists(dir)){
                foreach(var f in Directory.GetFiles(dir, "*.skin").OrderBy(x=>x)){
                    var fn=Path.GetFileNameWithoutExtension(f).ToLowerInvariant();
                    if(fn.Contains(token) || fn.StartsWith(baseName.ToLowerInvariant())) add("[skin] " + f);
                }
            }

            // 2) QC textures for this champion (ch_<token>_*)
            var root = qcBox!=null ? qcBox.Text.Trim() : qcRoot;
            var texRoots = new List<string>();
            if(!string.IsNullOrEmpty(root)){
                texRoots.Add(Path.Combine(root, "[textures]"));
                texRoots.Add(Path.Combine(root, "textures"));
            }
            var skinKeys = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var tr in texRoots){
                if(!Directory.Exists(tr)) continue;
                foreach(var f in Directory.EnumerateFiles(tr, "*.*", SearchOption.AllDirectories)){
                    var ext=Path.GetExtension(f).ToLowerInvariant();
                    if(ext!=".pct" && ext!=".png" && ext!=".jpg" && ext!=".tga" && ext!=".dds") continue;
                    var fn=Path.GetFileNameWithoutExtension(f);
                    var low=fn.ToLowerInvariant();
                    if(!(low.StartsWith("ch_"+token+"_") || low.StartsWith("ch_"+token))) continue;
                    // group by skin prefix like ch_anarki_01
                    var m = System.Text.RegularExpressions.Regex.Match(low, @"^(ch_" + System.Text.RegularExpressions.Regex.Escape(token) + @"(?:_[a-z0-9]+)?)");
                    if(m.Success) skinKeys.Add(m.Groups[1].Value);
                    else skinKeys.Add(fn);
                    if(skinKeys.Count>200) break;
                }
                if(skinKeys.Count>200) break;
            }
            foreach(var k in skinKeys.OrderBy(x=>x)) add("[tex] " + k);

            // 3) common fallback
            if(skinsList.Items.Count==0) add("(no skins found for " + token + ")");

            Log("SKINS " + token + ": " + skinsList.Items.Count);
            RefreshQcChampAnimPanel();
        }catch(Exception ex){ Log("SKINS ERR "+ex.Message); }
    }
    float[] wColorA = new float[]{0.16f,0.45f,0.95f};
    float[] wColorB = new float[]{0.95f,0.48f,0.16f};
    string startupWeaponSkin=""; int startupColorPreset=-1; bool startupAutoFire=false;
    string QcRootDir(){ var r = qcBox!=null ? qcBox.Text.Trim() : qcRoot; if(string.IsNullOrEmpty(r) || !Directory.Exists(r)) r = qcRoot; return r; }
    bool QcHasTexture(string baseName){
        try{
            if(string.IsNullOrEmpty(baseName)) return false;
            var root = QcRootDir(); if(string.IsNullOrEmpty(root) || !Directory.Exists(root)) return false;
            var idx = GetTexIndex(root);
            foreach(var ext in new[]{".pct",".png",".jpg",".jpeg",".tga",".dds"}){
                string p; if(idx.TryGetValue(baseName+ext, out p)) return true;
            }
        }catch{}
        return false;
    }
    string[] WeaponSkinFamilyPrefixes(string baseLower){
        var list = new List<string>();
        string b = baseLower;
        // Gauntlet family (includes QC asset typos gaunlet/guantlet).
        if(b.Contains("gauntlet") || b.Contains("gaunlet") || b.Contains("guantlet")){ list.Add("wpn_gauntlet"); list.Add("wpn_gaunlet"); list.Add("wpn_guantlet"); }
        if(b.StartsWith("wpn_classic_shotgun")){ list.Add("wpn_classic_shotgun"); }
        if(b.StartsWith("wpn_lightning_gun") || b.StartsWith("wpn_classic_lightning_gun") || b.StartsWith("wpn_q3_lightgun") || b.StartsWith("wpn_quake2_lightgun")){ list.Add("wpn_lightning_gun"); }
        if(b.StartsWith("wpn_railgun") || b.StartsWith("wpn_classic_railgun") || b.StartsWith("wpn_classic_q4railgun")){ list.Add("wpn_railgun"); }
        if(b.StartsWith("wpn_rocket_launcher") || b.StartsWith("wpn_classic_rocket_launcher") || b.StartsWith("wpn_q1_rocket_launcher") || b.StartsWith("wpn_q2_rocketlauncher")){ list.Add("wpn_rocket_launcher"); }
        if(b.StartsWith("wpn_shotgun")){ list.Add("wpn_shotgun"); }
        if(b.StartsWith("wpn_super_shotgun") || b.StartsWith("wpn_ssg_") || b.StartsWith("wpn_classic_super_shotgun") || b.StartsWith("wpn_supper_shotgun") || b.StartsWith("wpn_q4_supper_shotgun")){ list.Add("wpn_super_shotgun"); list.Add("wpn_supper_shotgun"); }
        if(b.StartsWith("wpn_classic_q4_machinegun_01")){ list.Add("wpn_machinegun_04"); }
        if(b.StartsWith("wpn_machinegun") || b.StartsWith("wpn_classic_machinegun") || b.StartsWith("wpn_q2_machinegun") || b.StartsWith("wpn_machine_gun_etqw") || b.StartsWith("wpn_machine_gun")){ list.Add("wpn_machinegun"); list.Add("wpn_mg_"); list.Add("wpn_machimegun"); }
        if(b.StartsWith("wpn_qlive_heavymachinegun")){ list.Add("wpn_hmg_"); }
        bool superNail = b.StartsWith("wpn_nailgun_super") || b.StartsWith("wpn_classic_super_nailgun") || b.StartsWith("wpn_super_nailgun_");
        if(superNail){ list.Add("wpn_nailgun_super"); list.Add("wpn_super_nailgun"); list.Add("wpn_classic_super_nailgun"); }
        if(!superNail && (b.StartsWith("wpn_nailgun") || b.StartsWith("wpn_classic_nailgun") || b.StartsWith("wpn_q3_arena_nailgun"))){ list.Add("wpn_nailgun"); }
        if(b.StartsWith("wpn_tribolt") || b.StartsWith("wpn_super_tribolt") || b.StartsWith("wpn_q3_tribolt") || b.StartsWith("wpn_q4_tribolt")){ list.Add("wpn_tribolt"); list.Add("wpn_super_tribolt"); }
        return list.ToArray();
    }
    void RefreshWeaponSkins(string modelPath){
        try{
            if(skinsList==null) return;
            skinsList.Items.Clear();
            if(model==null) return;
            var baseNames = new List<string>();
            var seenBase = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach(var srf in model.Surfaces){
                if(srf.HitOnly) continue;
                if(srf.Role=="fx_trail" || srf.Role=="fx_blood" || srf.Role=="fx_flash" || srf.Role=="chain_blade" || srf.Role=="chain_blood" || srf.Role=="blade_blood") continue;
                var bn = Path.GetFileNameWithoutExtension((srf.OriginalTexName ?? "").Replace('\\','/')).Trim();
                if(bn.Length==0) continue;
                if(!bn.StartsWith("wpn_", StringComparison.OrdinalIgnoreCase) && System.Text.RegularExpressions.Regex.IsMatch(bn, @"(^|_)(trl_q_|effect|fx|sfx|energy_field|water_rings|rocket_glow|bloodfall|red$|lightning_|chain_|gauntlet_blood|gauntlet_knife)", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) continue;
                if(seenBase.Add(bn)) baseNames.Add(bn);
            }
            if(baseNames.Count==0){ if(miSkinsMenu!=null) miSkinsMenu.Checked=false; if(skinsPanel!=null) skinsPanel.Visible=false; return; }
            var root = QcRootDir();
            if(string.IsNullOrEmpty(root) || !Directory.Exists(root)){ if(miSkinsMenu!=null) miSkinsMenu.Checked=false; if(skinsPanel!=null) skinsPanel.Visible=false; return; }
            var idx = GetTexIndex(root);
            var texNames = new List<string>();
            foreach(var kv in idx){
                if(!kv.Key.EndsWith(".pct", StringComparison.OrdinalIgnoreCase)) continue;
                var tn0 = Path.GetFileNameWithoutExtension(kv.Key);
                if(System.Text.RegularExpressions.Regex.IsMatch(tn0, @"_(nm|spec|cc|em|emissive|g|hdetm|a|a_cc)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) continue;
                texNames.Add(tn0);
            }
            var skinRe = new System.Text.RegularExpressions.Regex(@"^(.+?)(_skin_\d+|_s\d+(?:_[a-z]+)?|_(?:gold|carbonfiber|whitered|wood|krieger|digitalcamo)(?:_\d+)?|_proleague|_proleage)$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            var entries = new List<string>();
            var seenEntry = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            bool hasCC = false;
            foreach(var bn in baseNames){
                var low = bn.ToLowerInvariant();
                if(QcHasTexture(bn + "_a_cc") || QcHasTexture(bn + "_cc")) hasCC = true;
                var fams = WeaponSkinFamilyPrefixes(low);
                var cand = new List<string>();
                foreach(var tn in texNames){
                    var tl = tn.ToLowerInvariant();
                    if(tl == low) continue;
                    var m = skinRe.Match(tl);
                    if(!m.Success) continue;
                    bool ok = false;
                    string stem = m.Groups[1].Value.ToLowerInvariant();
                    // Same-base colour variant (base_skin_N, base_sN, base_gold, base_digitalcamo_01, base_whitered...).
                    if(string.Equals(stem, low, StringComparison.OrdinalIgnoreCase)) ok = true;
                    // Family colour variants (e.g. wpn_shotgun_gold for base wpn_shotgun_01, wpn_hmg_gold for wpn_qlive_heavymachinegun).
                    if(!ok){
                        foreach(var pf in fams){
                            if(pf=="wpn_nailgun" && (tl.StartsWith("wpn_nailgun_super") || tl.StartsWith("wpn_nailgun_hyperblaster") || tl.StartsWith("wpn_nailgun_qc"))) continue;
                            if(tl.StartsWith(pf)) { ok = true; break; }
                        }
                    }
                    if(!ok) continue;
                    string suffix = m.Groups[2].Value.TrimStart('_').ToLowerInvariant();
                    string label = suffix.Replace("_", " ");
                    string item = "[tex] " + label + " | " + tn + " | " + bn;
                    if(seenEntry.Add(item)) cand.Add(item);
                }
                cand.Sort(StringComparer.OrdinalIgnoreCase);
                foreach(var it in cand) if(!entries.Contains(it)) entries.Add(it);
            }
            if(entries.Count==0 && !hasCC){ if(miSkinsMenu!=null) miSkinsMenu.Checked=false; if(skinsPanel!=null) skinsPanel.Visible=false; return; }
            skinsList.Items.Add("[orig] Оригинал");
            foreach(var e in entries.Take(80)) skinsList.Items.Add(e);
            if(hasCC){
                string[] presets = { "Синий / Оранжевый", "Красный / Белый", "Зелёный / Золото", "Фиолетовый / Серебро", "Голубой / Красный", "Чёрный / Золото" };
                for(int i=0;i<presets.Length;i++) skinsList.Items.Add("[cc] " + i + " " + presets[i]);
            }
            if(miSkinsMenu!=null) miSkinsMenu.Checked=true;
            if(skinsPanel!=null){ skinsPanel.Visible=true; skinsPanel.BringToFront(); }
            Log("WEAPON SKINS " + model.Name + ": " + (skinsList.Items.Count-1) + " entries, cc=" + hasCC + ", bases=" + string.Join(",", baseNames));
        }catch(Exception ex){ Log("WEAPON SKINS ERR "+ex.Message); }
    }
    void ApplyWeaponOriginal(){
        if(model==null) return;
        foreach(var srf in model.Surfaces){
            srf.UseColor=false; srf.ColorMaskId=0; srf.ColorMaskName="";
            if(!string.IsNullOrEmpty(srf.OriginalTexName)){ srf.TexName=srf.OriginalTexName; srf.TexId=srf.OriginalTexId; }
        }
        ResolveNormals(); FillDetails(); glHost.Invalidate(); SetStatus("Weapon skin: original");
    }
    void ApplyWeaponSkin(string skinName,string targetBase){
        try{
            if(model==null) return;
            var root = QcRootDir();
            int applied=0;
            foreach(var srf in model.Surfaces){
                if(!string.Equals(srf.OriginalTexName, targetBase, StringComparison.OrdinalIgnoreCase)) continue;
                uint id=TryLoadTexture(root, skinName, skinName);
                if(id!=0){ srf.TexId=id; srf.TexName=skinName; srf.UseColor=false; srf.ColorMaskId=0; srf.ColorMaskName=""; applied++; }
            }
            ResolveNormals(); FillDetails(); glHost.Invalidate();
            SetStatus("Weapon skin: "+skinName+" ("+applied+" surfaces)"); Log("WPN SKIN "+skinName+" base="+targetBase+" applied="+applied);
        }catch(Exception ex){ Log("WPN SKIN ERR "+ex.Message); }
    }
    void ApplyWeaponColor(int preset){
        try{
            if(model==null) return;
            var palettes = new float[][]{
                new[]{0.16f,0.45f,0.95f, 0.95f,0.48f,0.16f},
                new[]{0.90f,0.12f,0.12f, 0.92f,0.92f,0.92f},
                new[]{0.15f,0.75f,0.35f, 0.95f,0.78f,0.20f},
                new[]{0.55f,0.25f,0.85f, 0.75f,0.78f,0.82f},
                new[]{0.10f,0.75f,0.90f, 0.90f,0.20f,0.20f},
                new[]{0.12f,0.12f,0.14f, 0.95f,0.78f,0.20f}
            };
            if(preset<0 || preset>=palettes.Length) return;
            var p = palettes[preset];
            wColorA = new[]{p[0],p[1],p[2]}; wColorB = new[]{p[3],p[4],p[5]};
            var root = QcRootDir();
            int masked=0, usedGray=0;
            foreach(var srf in model.Surfaces){
                string orig = srf.OriginalTexName ?? "";
                bool isFx = srf.HitOnly || srf.Role=="fx_trail" || srf.Role=="fx_blood" || srf.Role=="fx_flash" || srf.Role=="chain_blade" || srf.Role=="chain_blood" || srf.Role=="blade_blood";
                if(orig.Length==0 || isFx){ srf.UseColor=false; srf.ColorMaskId=0; continue; }
                string maskName = null;
                if(QcHasTexture(orig + "_a_cc")) maskName = orig + "_a_cc";
                else if(QcHasTexture(orig + "_cc")) maskName = orig + "_cc";
                if(maskName == null){
                    srf.UseColor=false; srf.ColorMaskId=0; srf.ColorMaskName="";
                    if(!string.Equals(srf.TexName, orig, StringComparison.OrdinalIgnoreCase)){ srf.TexName=orig; srf.TexId=srf.OriginalTexId; }
                    continue;
                }
                uint maskId = TryLoadTexture(root, maskName, maskName);
                if(maskId==0){ srf.UseColor=false; continue; }
                if(QcHasTexture(orig + "_a")){
                    uint aid = TryLoadTexture(root, orig + "_a", orig + "_a");
                    if(aid!=0){ srf.TexId=aid; srf.TexName=orig + "_a"; usedGray++; }
                    else { srf.TexId=srf.OriginalTexId; srf.TexName=orig; }
                } else { srf.TexId=srf.OriginalTexId; srf.TexName=orig; }
                srf.ColorMaskId=maskId; srf.ColorMaskName=maskName; srf.UseColor=true; masked++;
            }
            ResolveNormals(); FillDetails(); glHost.Invalidate();
            SetStatus("Weapon color preset "+preset+": masked="+masked+" grayBase="+usedGray);
            Log("WPN COLOR "+preset+" masked="+masked+" grayBase="+usedGray);
        }catch(Exception ex){ Log("WPN COLOR ERR "+ex.Message); }
    }
    void ApplySelectedSkin(){
        try{
            if(skinsList==null || skinsList.SelectedItem==null || model==null) return;
            var sel = skinsList.SelectedItem.ToString();
            if(sel.StartsWith("(no skins")) return;
            if(sel.StartsWith("[orig]")){ ApplyWeaponOriginal(); return; }
            if(sel.StartsWith("[cc] ")){
                var parts = sel.Substring(5).Trim().Split(' ');
                int pi; if(parts.Length>0 && int.TryParse(parts[0], out pi)) ApplyWeaponColor(pi);
                return;
            }
            if(qlPlayer!=null && sel.StartsWith("[qlskin] ")){
                ApplyQlPlayerSkin(sel.Substring(9).Trim());
                return;
            }
            if(sel.StartsWith("[skin] ")){
                var pth = sel.Substring(7).Trim();
                if(File.Exists(pth)) { ApplySkinFile(pth); FillDetails(); SetStatus("Skin applied: "+pth); }
                return;
            }
            if(sel.StartsWith("[tex] ")){
                var rest = sel.Substring(6).Trim();
                if(rest.Contains(" | ")){
                    var wp = rest.Split(new[]{" | "}, StringSplitOptions.None);
                    if(wp.Length>=3){ ApplyWeaponSkin(wp[1], wp[2]); return; }
                }
                var skinPrefix = rest;
                // Full rebuild for QC TPL champions (uses server/lib/qc-models.js via tpl-to-qcm1.mjs --skin)
                var src = currentModelPath;
                if(!string.IsNullOrEmpty(src) && File.Exists(src)){
                    var ext = Path.GetExtension(src).ToLowerInvariant();
                    if(ext == ".tpl" || ext == ".qcm1"){
                        currentSkin = skinPrefix;
                        SetStatus("Rebuilding with skin: " + skinPrefix + "...");
                        TryLoad(src);
                        SetStatus("Skin rebuilt: " + skinPrefix);
                        return;
                    }
                }
                ApplyChampionTextureSkin(skinPrefix);
                return;
            }
        }catch(Exception ex){ Log("APPLY SKIN ERR "+ex.Message); SetStatus(ex.Message); }
    }
    void ApplyChampionTextureSkin(string skinPrefix){
        // Try to remap current surface textures by replacing ch_<token>_<old> prefix with selected one.
        if(model==null) return;
        var root = qcBox!=null ? qcBox.Text.Trim() : qcRoot;
        var dir = currentDir;
        int applied=0;
        foreach(var srf in model.Surfaces){
            if(srf.Companion) continue;
            var baseName = (srf.TexName ?? Path.GetFileNameWithoutExtension(srf.Name ?? "") ?? "").Trim();
            if(baseName.Length==0) continue;
            var low = baseName.ToLowerInvariant();
            // replace leading ch_<token>_<digits/variant> with selected prefix
            var repl = System.Text.RegularExpressions.Regex.Replace(low, @"^(ch_[a-z0-9]+_[a-z0-9]+)", skinPrefix.ToLowerInvariant());
            if(repl == low) repl = skinPrefix.ToLowerInvariant() + "_" + low;
            var candidates = new []{ repl, skinPrefix.ToLowerInvariant(), low };
            uint id=0; string used="";
            foreach(var c in candidates){ if(string.IsNullOrEmpty(c)) continue; id = TryLoadTexture(string.IsNullOrEmpty(dir)?"":dir, c, c); if(id!=0){ used=c; break; } }
            if(id!=0){ srf.TexId=id; srf.TexName=used; srf.NormalId=0; applied++; }
        }
        ResolveNormals(); FillDetails(); glHost.Invalidate();
        SetStatus("Skin textures applied: "+skinPrefix+" ("+applied+" surfaces)");
        Log("SKIN TEX "+skinPrefix+" applied="+applied);
    }
    void ToggleSelectedSurface(){
        if(model==null || selectedSurface<0 || selectedSurface>=model.Surfaces.Count) { SetStatus("No selected surface"); return; }
        model.Surfaces[selectedSurface].Visible = !model.Surfaces[selectedSurface].Visible;
        FillDetails(); glHost.Invalidate(); SetStatus("Toggled surface #"+selectedSurface);
    }
    string FindScript(string fileName){
        var candidates = new []{
            Path.Combine(exeDir, "app", "scripts", fileName),
            Path.Combine(exeDir, "scripts", fileName),
            Path.Combine(exeDir, "..", "..", "scripts", fileName),
            Path.Combine(@"D:\prj\qlive\scripts", fileName)
        };
        foreach(var c in candidates){ try{ var full=Path.GetFullPath(c); if(File.Exists(full)) return full; }catch{} }
        return null;
    }
    void RunBatchQlCli(){
        string proj=FindProjectRoot();
        string lib=Path.Combine(proj,"dist","weapon-archives","qc-rebuild-qcm1-md3","qcm1");
        string outDir=string.IsNullOrEmpty(cliBatchOut)?Path.Combine(proj,"dist","weapon-archives","ql-md3-pack"):cliBatchOut;
        if(!Directory.Exists(lib) && !File.Exists(lib)) throw new Exception("QCM1 library not found: "+lib);
        string script=FindScript("qc-to-ql-md3.mjs"); if(script==null) throw new Exception("scripts/qc-to-ql-md3.mjs not found");
        string node="node"; string nodeExe=Path.Combine(exeDir,"app","node","node.exe"); if(File.Exists(nodeExe)) node=nodeExe;
        string a="\""+script+"\" --lib \""+lib+"\" --out \""+outDir+"\" --quality high --merge smart --scope all --include-champions"+(cliBatchKeepFx?" --keep-fx":"");
        Log("CLI BATCH QL CMD "+a);
        var psi=new ProcessStartInfo(node,a); psi.WorkingDirectory=proj; psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
        var p=Process.Start(psi); var soT=p.StandardOutput.ReadToEndAsync(); var seT=p.StandardError.ReadToEndAsync(); p.WaitForExit();
        string so=soT.Result, se=seT.Result;
        Log("CLI BATCH QL OUT "+so.Trim()); if(!string.IsNullOrEmpty(se)) Log("CLI BATCH QL ERR "+se.Trim());
        try{ Directory.CreateDirectory(outDir); File.WriteAllText(Path.Combine(outDir,"batch-convert.log"), "exit="+p.ExitCode+"\n"+so+"\n"+se); }catch{}
    }
    void ShowQcSoundBrowser(){
        try{
            if(qcSounds==null){
                qcSounds=new QcSoundLib();
                if(!qcSounds.Init(exeDir)){ MessageBox.Show(qcSounds.Error,"QC Sounds",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
            }
            string soundDir=Path.Combine(QcRootDir(),"[sound]","desktop");
            if(!Directory.Exists(soundDir)){ MessageBox.Show("Sound folder not found: "+soundDir,"QC Sounds",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
            Func<string,int> rank=f=>{ string n=Path.GetFileNameWithoutExtension(f).ToLowerInvariant(); if(n=="qk_weapon") return 0; if(n=="qk_characters") return 1; if(n=="qk_vo") return 2; if(n=="qk_sfx") return 3; if(n.StartsWith("qk_vo_announcer")) return 4; if(n.StartsWith("qk_ambient")) return 5; if(n=="test") return 9; return 6; };
            var bankFiles=Directory.GetFiles(soundDir,"*.bank").OrderBy(rank).ThenBy(x=>x,StringComparer.OrdinalIgnoreCase).ToList();
            if(bankFiles.Count==0){ MessageBox.Show("No .bank files in "+soundDir); return; }
            string cacheDir=Path.Combine(Path.GetTempPath(),"qlive-modelviewer","qc-fsb");
            var dlg=new Form{Text="QC Sounds & Voice (FMOD banks)",Width=960,Height=660,StartPosition=FormStartPosition.CenterParent,BackColor=Color.FromArgb(24,28,34),ForeColor=Color.Gainsboro,Font=new Font("Segoe UI",9f)};
            var top=new Panel{Dock=DockStyle.Top,Height=78,BackColor=Color.FromArgb(34,38,46)};
            var lblBank=new Label{Text="Bank:",Left=10,Top=12,Width=42,ForeColor=Color.Gainsboro};
            var bankCombo=new ComboBox{Left=54,Top=8,Width=330,DropDownStyle=ComboBoxStyle.DropDownList};
            foreach(var bf in bankFiles) bankCombo.Items.Add(Path.GetFileNameWithoutExtension(bf));
            var searchBox=new TextBox{Left=400,Top=8,Width=290,BackColor=Color.FromArgb(18,20,24),ForeColor=Color.Gainsboro,BorderStyle=BorderStyle.FixedSingle};
            var countLbl=new Label{Left=700,Top=12,Width=230,ForeColor=Color.LightGreen,Text="0 sounds"};
            var btnPlay=new Button{Text="▶ Play",Left=10,Top=40,Width=92,Height=26,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(52,120,72),ForeColor=Color.White};
            var btnStop=new Button{Text="■ Stop",Left=108,Top=40,Width=82,Height=26,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(90,52,52),ForeColor=Color.White};
            var btnCopy=new Button{Text="Copy name",Left=196,Top=40,Width=92,Height=26,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(48,52,62),ForeColor=Color.Gainsboro};
            var stat=new Label{Left=304,Top=44,Width=630,Height=20,ForeColor=Color.Gainsboro,Text="Select a bank; all original FSB5 sounds are playable via local fmod.dll."};
            top.Controls.AddRange(new Control[]{lblBank,bankCombo,searchBox,countLbl,btnPlay,btnStop,btnCopy,stat});
            var list=new ListBox{Dock=DockStyle.Fill,IntegralHeight=false,BackColor=Color.FromArgb(18,20,24),ForeColor=Color.Gainsboro,BorderStyle=BorderStyle.FixedSingle,Font=new Font("Consolas",9.5f)};
            dlg.Controls.Add(list); dlg.Controls.Add(top);
            List<QcSoundItem> allItems=new List<QcSoundItem>(); List<QcSoundItem> viewItems=new List<QcSoundItem>();
            bool loading=false;
            Action refresh=()=>{
                if(loading) return;
                string q=(searchBox.Text??"").Trim().ToLowerInvariant(); viewItems.Clear();
                list.BeginUpdate(); list.Items.Clear();
                foreach(var it in allItems){ if(q.Length>0 && it.Name.ToLowerInvariant().IndexOf(q,StringComparison.Ordinal) < 0) continue; viewItems.Add(it); list.Items.Add(it.Name+"   ["+(it.LengthMs/1000.0).ToString("0.0")+"s]"); }
                list.EndUpdate(); countLbl.Text=viewItems.Count+" / "+allItems.Count+" sounds";
            };
            Action playSelected=()=>{
                int i=list.SelectedIndex; if(i<0 || i>=viewItems.Count) return;
                var it=viewItems[i]; int r=qcSounds.Play(it); stat.ForeColor=r==0?Color.LightGreen:Color.OrangeRed;
                stat.Text=(r==0?"Playing: ":"FMOD error "+r+": ")+it.Name+" ("+(it.LengthMs/1000.0).ToString("0.0")+"s)";
                Log("SOUND PLAY "+it.Bank+"/"+it.Name+" len="+it.LengthMs+"ms res="+r);
            };
            bankCombo.SelectedIndexChanged+=(ss,e)=>{
                if(loading || bankCombo.SelectedIndex<0) return;
                loading=true; string bp=bankFiles[bankCombo.SelectedIndex]; stat.ForeColor=Color.Gainsboro; stat.Text="Loading "+Path.GetFileName(bp)+"..."; dlg.Cursor=Cursors.WaitCursor; Application.DoEvents();
                try{ string err; allItems=qcSounds.LoadBank(bp,cacheDir,out err); if(!string.IsNullOrEmpty(err)) stat.Text="Load warning: "+err; refresh(); if(viewItems.Count>0) list.SelectedIndex=0; stat.ForeColor=Color.Gainsboro; if(qcSounds.Ready) stat.Text="Loaded "+allItems.Count+" sounds from "+Path.GetFileName(bp); Log("SOUND BANK "+Path.GetFileName(bp)+" items="+allItems.Count+" err="+err); }
                catch(Exception ex){ stat.Text="Error: "+ex.Message; }
                finally{ loading=false; dlg.Cursor=Cursors.Default; }
            };
            searchBox.TextChanged+=(ss,e)=>refresh();
            btnPlay.Click+=(ss,e)=>playSelected();
            btnStop.Click+=(ss,e)=>{ qcSounds.Stop(); stat.ForeColor=Color.Gainsboro; stat.Text="Stopped"; };
            btnCopy.Click+=(ss,e)=>{ int i=list.SelectedIndex; if(i>=0 && i<viewItems.Count){ try{ Clipboard.SetText(viewItems[i].Name); stat.Text="Copied: "+viewItems[i].Name; }catch{} } };
            list.DoubleClick+=(ss,e)=>playSelected();
            dlg.FormClosed+=(ss,e)=>{ try{ qcSounds.Stop(); qcSounds.ReleaseBank(); }catch{} };
            if(bankFiles.Count>0) bankCombo.SelectedIndex=0;
            dlg.ShowDialog(this);
        }catch(Exception ex){ Log("SOUND UI ERR "+ex.Message); MessageBox.Show(ex.Message,"QC Sounds"); }
    }
    void RunSoundTestCli(string bank){
        try{
            var lib=new QcSoundLib(); bool ok=lib.Init(exeDir); Log("SOUNDTEST init="+ok+" err="+lib.Error+" dll="+lib.DllPath);
            if(!ok) return;
            string dir=Path.Combine(QcRootDir(),"[sound]","desktop");
            var banks=new List<string>(); if(bank=="all"){ banks.Add("qk_weapon.bank"); banks.Add("qk_vo.bank"); banks.Add("qk_characters.bank"); banks.Add("qk_vo_announcer_ru.bank"); } else banks.Add(bank);
            foreach(var b in banks){
                string path=Path.Combine(dir,b); string err="";
                var items=lib.LoadBank(path,Path.Combine(Path.GetTempPath(),"qlive-modelviewer","qc-fsb"),out err);
                Log("SOUNDTEST BANK "+b+" items="+items.Count+" err="+err+" first="+(items.Count>0?items[0].Name:"-"));
                if(items.Count>0){ int r=lib.Play(items[0]); Log("SOUNDTEST PLAY "+items[0].Name+" res="+r); System.Threading.Thread.Sleep(250); lib.Stop(); }
            }
            lib.Stop(); lib.ReleaseBank();
        }catch(Exception ex){ Log("SOUNDTEST EX "+ex.Message); }
    }
    void ShowBatchQlDialog(){
        try{
            var dlg=new Form{Text="Batch convert QC -> Quake Live MD3", Width=720, Height=380, StartPosition=FormStartPosition.CenterParent, FormBorderStyle=FormBorderStyle.FixedDialog, MaximizeBox=false, MinimizeBox=false, BackColor=Color.FromArgb(30,34,40), ForeColor=Color.Gainsboro};
            string proj=FindProjectRoot();
            dlg.Controls.Add(new Label{Text="Библиотека QCM1 (папка или .zip архив):", Left=12, Top=10, Width=660, ForeColor=Color.Gainsboro});
            var txtLib=new TextBox{Left=12, Top=30, Width=560, Text=Path.Combine(proj,"dist","weapon-archives","qc-rebuild-qcm1-md3","qcm1")};
            var btnLib=new Button{Text="Папка...", Left=580, Top=28, Width=110, Height=24};
            btnLib.Click+=(s,e)=>{ using(var f=new FolderBrowserDialog()){ if(Directory.Exists(txtLib.Text)) f.SelectedPath=txtLib.Text; if(f.ShowDialog(dlg)==DialogResult.OK) txtLib.Text=f.SelectedPath; } };
            var btnZip=new Button{Text="Архив...", Left=580, Top=56, Width=110, Height=24};
            btnZip.Click+=(s,e)=>{ using(var f=new OpenFileDialog()){ f.Filter="QCM1 library|*.zip;*.pk3|All files|*.*"; if(f.ShowDialog(dlg)==DialogResult.OK) txtLib.Text=f.FileName; } };
            dlg.Controls.Add(new Label{Text="Куда сохранить пак MD3 + textures + report.json:", Left=12, Top=72, Width=660, ForeColor=Color.Gainsboro});
            var txtOut=new TextBox{Left=12, Top=92, Width=560, Text=Path.Combine(proj,"dist","weapon-archives","ql-md3-pack")};
            var btnOut=new Button{Text="Папка...", Left=580, Top=90, Width=110, Height=24};
            btnOut.Click+=(s,e)=>{ using(var f=new FolderBrowserDialog()){ if(Directory.Exists(txtOut.Text)) f.SelectedPath=txtOut.Text; if(f.ShowDialog(dlg)==DialogResult.OK) txtOut.Text=f.SelectedPath; } };
            dlg.Controls.Add(new Label{Text="Точность / размер:", Left=12, Top=130, Width=210, ForeColor=Color.Gainsboro});
            var cbQuality=new ComboBox{Left=12, Top=150, Width=205, DropDownStyle=ComboBoxStyle.DropDownList}; cbQuality.Items.AddRange(new object[]{"high — максимум качества","medium — баланс","low — минимальный размер"}); cbQuality.SelectedIndex=0;
            dlg.Controls.Add(new Label{Text="Объединение деталей:", Left=230, Top=130, Width=250, ForeColor=Color.Gainsboro});
            var cbMerge=new ComboBox{Left=230, Top=150, Width=255, DropDownStyle=ComboBoxStyle.DropDownList}; cbMerge.Items.AddRange(new object[]{"smart — атлас + свечение отдельно","texture — по текстурам","none — все детали отдельно"}); cbMerge.SelectedIndex=0;
            dlg.Controls.Add(new Label{Text="Что конвертировать:", Left=500, Top=130, Width=200, ForeColor=Color.Gainsboro});
            var cbScope=new ComboBox{Left=500, Top=150, Width=190, DropDownStyle=ComboBoxStyle.DropDownList}; cbScope.Items.AddRange(new object[]{"all — оружие + чемпионы","weapons — только _tp","players — только чемпионы"}); cbScope.SelectedIndex=0;
            var chkChamps=new CheckBox{Text="Добавить 17 чемпионов из TPL (генерирует QCM1)", Left=12, Top=190, Width=620, Checked=true, ForeColor=Color.Gainsboro};
            var chkDropFx=new CheckBox{Text="Убирать внешние FX/молнии (energy/portal/beam/trails — только внутри оружия)", Left=12, Top=210, Width=680, Checked=true, ForeColor=Color.Gainsboro};
            var lblStatus=new Label{Text="Третье лицо: оружие *_tp (без частей), чемпионы cc_* (без рук).", Left=12, Top=238, Width=680, Height=36, ForeColor=Color.LightGreen};
            cbScope.SelectedIndexChanged+=(s,e)=>{ if(cbScope.SelectedIndex==1){ chkChamps.Checked=false; chkChamps.Enabled=false; } else if(cbScope.SelectedIndex==2){ chkChamps.Checked=true; chkChamps.Enabled=false; } else chkChamps.Enabled=true; };
            var btnRun=new Button{Text="Конвертировать", Left=430, Top=285, Width=140, Height=30};
            var btnClose=new Button{Text="Закрыть", Left=580, Top=285, Width=100, Height=30, DialogResult=DialogResult.Cancel};
            btnRun.Click+=(s,e)=>{
                try{
                    string lib=txtLib.Text.Trim(), outDir=txtOut.Text.Trim();
                    if(!File.Exists(lib) && !Directory.Exists(lib)){ MessageBox.Show("Библиотека не найдена: "+lib,"Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
                    if(string.IsNullOrEmpty(outDir)){ MessageBox.Show("Укажите папку вывода","Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Warning); return; }
                    string script=FindScript("qc-to-ql-md3.mjs"); if(script==null){ MessageBox.Show("scripts/qc-to-ql-md3.mjs не найден","Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Error); return; }
                    string node="node"; string nodeExe=Path.Combine(exeDir,"app","node","node.exe"); if(File.Exists(nodeExe)) node=nodeExe;
                    string quality=cbQuality.SelectedIndex==0?"high":cbQuality.SelectedIndex==1?"medium":"low";
                    string merge=cbMerge.SelectedIndex==0?"smart":cbMerge.SelectedIndex==1?"texture":"none";
                    string scope=cbScope.SelectedIndex==0?"all":cbScope.SelectedIndex==1?"weapons":"players";
                    string a="\""+script+"\" --lib \""+lib+"\" --out \""+outDir+"\" --quality "+quality+" --merge "+merge+" --scope "+scope+(chkChamps.Checked?" --include-champions":"")+(chkDropFx.Checked?"":" --keep-fx");
                    btnRun.Enabled=false; btnClose.Enabled=false; lblStatus.Text="Конвертация... это может занять несколько минут"; Application.DoEvents();
                    var psi=new ProcessStartInfo(node,a); psi.WorkingDirectory=proj; psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
                    var p=Process.Start(psi); var soT=p.StandardOutput.ReadToEndAsync(); var seT=p.StandardError.ReadToEndAsync(); p.WaitForExit();
                    string so=soT.Result, se=seT.Result;
                    Log("BATCH QL CMD "+a); Log("BATCH QL OUT "+so.Trim()); if(!string.IsNullOrEmpty(se)) Log("BATCH QL ERR "+se.Trim());
                    if(p.ExitCode==0){ SetStatus("QL MD3 pack: "+so.Trim()); lblStatus.Text="Готово: "+outDir; MessageBox.Show("Готово!\n"+outDir+"\n\n"+so.Trim(),"Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Information); }
                    else { lblStatus.Text="Ошибка конвертации"; MessageBox.Show("Ошибка ("+p.ExitCode+")\n"+se+"\n"+so,"Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Error); }
                }catch(Exception ex){ Log("BATCH QL ERR "+ex.Message); MessageBox.Show(ex.Message,"Batch QL MD3",MessageBoxButtons.OK,MessageBoxIcon.Error); }
                finally { btnRun.Enabled=true; btnClose.Enabled=true; }
            };
            dlg.Controls.AddRange(new Control[]{txtLib,btnLib,btnZip,txtOut,btnOut,cbQuality,cbMerge,cbScope,chkChamps,chkDropFx,lblStatus,btnRun,btnClose});
            dlg.AcceptButton=btnRun; dlg.CancelButton=btnClose;
            dlg.ShowDialog(this);
        }catch(Exception ex){ Log("BATCH QL DIALOG ERR "+ex.Message); }
    }
    void BatchExport(){
        try{
            if(string.IsNullOrEmpty(currentDir) || !Directory.Exists(currentDir)){ SetStatus("No folder selected"); return; }
            var outBase = Path.Combine(exeDir, "exports_batch"); Directory.CreateDirectory(outBase);
            var node = "node"; var nodeExe = Path.Combine(exeDir, "app", "node", "node.exe"); if(File.Exists(nodeExe)) node = nodeExe;
            var script = FindScript("save-qcm1-as-ql.mjs");
            if(script==null) { SetStatus("Script not found: save-qcm1-as-ql.mjs"); return; }
            int ok=0,fail=0;
            foreach(var it in files.Items){
                var t=it.ToString(); if(t.StartsWith("[DIR] ")) continue;
                var src = Path.IsPathRooted(t)?t:Path.Combine(currentDir,t);
                if(!File.Exists(src)) continue;
                var name = Path.GetFileNameWithoutExtension(src);
                var psi = new ProcessStartInfo(node, "\""+script+"\" \""+src+"\" --name \""+name+"\" --out \""+outBase+"\"");
                psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
                var p=Process.Start(psi); p.WaitForExit();
                if(p.ExitCode==0) ok++; else fail++;
            }
            SetStatus("Batch export done. ok="+ok+" fail="+fail+" out="+outBase);
        }catch(Exception ex){ Log("BATCH ERR "+ex); SetStatus(ex.Message); }
    }
    void ExportCurrent(string kind){
        try{
            if(model==null){ SetStatus("No model"); return; }
            var src = (files.SelectedItem!=null) ? (Path.IsPathRooted(files.SelectedItem.ToString())?files.SelectedItem.ToString():Path.Combine(currentDir, files.SelectedItem.ToString())) : model.Path;
            if(string.IsNullOrEmpty(src) || !File.Exists(src)){ SetStatus("Select source model file"); return; }
            var outBase = Path.Combine(exeDir, "exports"); Directory.CreateDirectory(outBase);
            var name = model.Name;
            var node = "node"; var nodeExe = Path.Combine(exeDir, "app", "node", "node.exe"); if(File.Exists(nodeExe)) node = nodeExe;
            var scriptName = kind=="qcm1" ? "save-qcm1.mjs" : (kind=="obj" ? "qcm1-to-obj.mjs" : "save-qcm1-as-ql.mjs");
            var script = FindScript(scriptName);
            if(script==null) { SetStatus("Script not found: "+scriptName); return; }
            string cliArgs;
            if(kind=="obj"){
                var srcForObj = src;
                if(srcForObj.EndsWith(".tpl", StringComparison.OrdinalIgnoreCase)) srcForObj = ConvertTplToQcm1(srcForObj);
                cliArgs = "\""+script+"\" \""+srcForObj+"\" --out \""+Path.Combine(outBase, name + ".obj")+"\"";
            } else {
                cliArgs = "\""+script+"\" \""+src+"\" --name \""+name+"\" --out \""+outBase+"\"";
            }
            var psi = new ProcessStartInfo(node, cliArgs);
            psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
            var p=Process.Start(psi); var so=p.StandardOutput.ReadToEnd(); var se=p.StandardError.ReadToEnd(); p.WaitForExit();
            if(p.ExitCode!=0){ Log("EXPORT ERR "+se+" "+so); SetStatus("Export error"); MessageBox.Show(se+"\n"+so); return; }
            if(kind=="md3"){ try{ int tc=CopyExportTextures(Path.Combine(outBase, name), model); Log("EXPORT TEXTURES "+name+" copied="+tc); }catch(Exception texEx){ Log("EXPORT TEX ERR "+texEx.Message); } }
            SetStatus("Exported: "+so.Trim());
        }catch(Exception ex){ Log("EXPORT ERR "+ex); SetStatus(ex.Message); }
    }
    int CopyExportTextures(string outDir, Model m){
        try{
            if(m==null || string.IsNullOrEmpty(outDir)) return 0;
            string texOut=Path.Combine(outDir,"textures"); Directory.CreateDirectory(texOut);
            var byName=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
            foreach(var s in m.Surfaces){
                if(s==null) continue;
                string src=null;
                foreach(var id in new[]{s.TexId, s.OriginalTexId}){
                    if(id==0) continue;
                    string p; if(texIdPath.TryGetValue(id, out p) && !string.IsNullOrEmpty(p) && File.Exists(p)){ src=p; break; }
                }
                if(src==null) continue;
                foreach(var raw in new[]{s.TexName, s.Name, s.OriginalTexName}){
                    if(string.IsNullOrEmpty(raw)) continue;
                    string key=Path.GetFileNameWithoutExtension(raw.Replace('\\','/'));
                    if(!string.IsNullOrEmpty(key) && !byName.ContainsKey(key)) byName[key]=src;
                }
            }
            var used=new HashSet<string>(StringComparer.OrdinalIgnoreCase); int copied=0;
            string skinPath=Path.Combine(outDir, Path.GetFileName(outDir)+".skin");
            if(File.Exists(skinPath)){
                foreach(var line in File.ReadAllLines(skinPath)){
                    int c=line.IndexOf(','); if(c<0) continue;
                    string dest=line.Substring(c+1).Trim().Replace('\\','/');
                    if(dest.StartsWith("textures/", StringComparison.OrdinalIgnoreCase)) dest=dest.Substring(9);
                    string key=Path.GetFileNameWithoutExtension(dest); if(string.IsNullOrEmpty(key)) continue;
                    string src; if(!byName.TryGetValue(key, out src)) continue;
                    if(!File.Exists(src)) continue;
                    string ext=Path.GetExtension(src); if(string.IsNullOrEmpty(ext)) ext=".png";
                    string target=Path.Combine(texOut, key+ext);
                    if(!File.Exists(target) || new FileInfo(target).Length!=new FileInfo(src).Length) File.Copy(src, target, true);
                    used.Add(key); copied++;
                }
            }
            // Fallback/extra: copy any albedo textures resolved for this model (e.g. when skin names differ from surface names).
            var aliases=byName.ToList().OrderBy(kv=>kv.Key.StartsWith(m.Name??"", StringComparison.OrdinalIgnoreCase)?1:0).ToList();
            foreach(var kv in aliases){
                if(used.Contains(kv.Key)) continue;
                if(!File.Exists(kv.Value)) continue;
                string ext=Path.GetExtension(kv.Value); if(string.IsNullOrEmpty(ext)) ext=".png";
                string target=Path.Combine(texOut, kv.Key+ext);
                if(!File.Exists(target)) File.Copy(kv.Value, target, true);
                used.Add(kv.Key); copied++;
            }
            return copied;
        }catch(Exception ex){ Log("EXPORT TEX ERR "+ex.Message); return 0; }
    }
    void TryLoad(string path){ try {
        if(!string.Equals(currentModelPath, path, StringComparison.OrdinalIgnoreCase)) currentSkin = "";
        currentModelPath = path;
        if(!string.IsNullOrEmpty(startupCompSkin)) companionVariant=startupCompSkin;
        model = LoadModel(path);
        dist = 11.5f; yaw=35f; pitch=20f; panX=0f; panY=0f;
        if(startupDist>0f) dist=startupDist;
        if(!float.IsNaN(startupYaw)) yaw=startupYaw;
        if(!float.IsNaN(startupPitch)) pitch=startupPitch;
        SetupProjection();
        if(qlPlayer!=null){
            currentModelPath=qlPlayer.Dir;
            if(float.IsNaN(startupYaw)) yaw=-65f;
            if(float.IsNaN(startupPitch)) pitch=12f;
            wProfile=null; animCur=null; clipCur=null; animDeltas=null; animVisible=null; champAnim=false; champClip=null; autoFire=false; autoAttack=false; animPlaying=false;
            if(!string.IsNullOrEmpty(startupQlSkin)) ApplyQlPlayerSkin(startupQlSkin);
            if(!string.IsNullOrEmpty(startupQlAnim) && qlPlayer.Clips.Count>0){
                QlAnimClip hit=null;
                foreach(var cc in qlPlayer.Clips){ if(string.Equals(cc.Name,startupQlAnim,StringComparison.OrdinalIgnoreCase) || cc.Name.IndexOf(startupQlAnim,StringComparison.OrdinalIgnoreCase)>=0){ hit=cc; break; } }
                if(hit!=null) PlayQlClip(hit,true);
            }
            if(startupQlFrame>=0f && qlPlayer.CurrentClip!=null){ qlPlayer.Playing=false; ApplyQlPlayerClipFrame((int)Math.Round(startupQlFrame)); }
            activeAccessorySlot.Clear(); activeAccessorySurfaces.Clear(); accessoryDefs.Clear();
            if(accessoriesPanel!=null) accessoriesPanel.Visible=false;
            if(miAccessoriesMenu!=null) miAccessoriesMenu.Checked=false;
            FillDetails();
            RefreshQlPlayerSkins(); RefreshQlPlayerAnimPanel();
            if(btnAnimPlay!=null) btnAnimPlay.Text = qlPlayer.Playing?"Pause":"Play";
            animLast=DateTime.UtcNow;
            UpdateAnimLabel(); glHost.Invalidate();
            SetStatus("QL Player: "+qlPlayer.Name+" | surfaces="+model.Surfaces.Count+" | tris="+model.Surfaces.Sum(sr=>sr.Tris.Count)+" | clips="+qlPlayer.Clips.Count+" | skin="+qlPlayer.CurrentSkin);
            Log("QL LOADED "+qlPlayer.Name+" skin="+qlPlayer.CurrentSkin+" clip="+(qlPlayer.CurrentClip!=null?qlPlayer.CurrentClip.Name:"-")+" playing="+qlPlayer.Playing);
            return;
        }
        AutoApplySkinsAndMaterials(path);
        InitWeaponFire(model);
        InitAnim();
        if(cliCompBreak && companion!=null) TriggerCompanionBreak(); else if(cliCompAction && companion!=null) TriggerCompanionAction();
        FillDetails();
        RefreshChampionSkins(path);
        RefreshAccessories();
        try{
            if(!string.IsNullOrEmpty(startupWeaponSkin) && skinsList!=null){
                foreach(var it in skinsList.Items){ var s=it.ToString(); if(s.Contains(" | " + startupWeaponSkin + " | ")){ skinsList.SelectedItem=it; ApplySelectedSkin(); break; } }
            }
            if(startupColorPreset>=0 && skinsList!=null){
                foreach(var it in skinsList.Items){ var s=it.ToString(); if(s.StartsWith("[cc] " + startupColorPreset + " ")){ skinsList.SelectedItem=it; ApplySelectedSkin(); break; } }
            }
        }catch{}
        autoFire = startupAutoFire && wProfile!=null && wProfile.Kind!="melee";
        if(autoFire){ nextFire=DateTime.MinValue; if(btnAnimPlay!=null) btnAnimPlay.Text="Pause"; FireWeapon(); }
        if(champAnim){ if(!champRestPose && champClip!=null){ animPlaying=true; if(btnAnimPlay!=null) btnAnimPlay.Text="Pause"; } else { animPlaying=false; if(btnAnimPlay!=null) btnAnimPlay.Text="Play"; } }
        else { animPlaying = model!=null && model.FrameCount>1; if(btnAnimPlay!=null && !autoFire) btnAnimPlay.Text = animPlaying?"Pause":"Play"; }
        animLast = DateTime.UtcNow;
        UpdateAnimLabel();
        glHost.Invalidate();
        SetStatus("Loaded: "+Path.GetFileName(path)+" | surfaces="+model.Surfaces.Count+" | tris="+model.Surfaces.Sum(sr=>sr.Tris.Count)+" | frames="+model.FrameCount);
        try{
            string ru; string canon=CanonicalWeapon(model.Name, out ru);
            bool isTp=System.Text.RegularExpressions.Regex.IsMatch(model.Name??"", @"_tp$", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            string view = isTp ? "world/third-person" : "first-person";
            Log("CANONICAL "+model.Name+" -> "+canon+" / "+ru+" ["+view+"]");
            if(model.Name.StartsWith("wpn_", StringComparison.OrdinalIgnoreCase)) model.DisplayTag = canon+" / "+ru+" ["+view+"]";
        }catch{}
    } catch(Exception ex){ Log("ERR "+ex); MessageBox.Show(ex.Message, "Load error"); SetStatus("Error: "+ex.Message); } }

    void AutoApplySkinsAndMaterials(string modelPath){
        try{
            if(model==null) return;
            var dir = Path.GetDirectoryName(modelPath);
            var baseName = Path.GetFileNameWithoutExtension(modelPath);
            // 1) sidecar .skin with same name
            var skinSame = Path.Combine(dir, baseName + ".skin");
            if(File.Exists(skinSame)) { ApplySkinFile(skinSame); Log("AUTO skin "+skinSame); return; }
            // 2) any .skin in folder that matches model base prefix
            try{
                var skins = Directory.GetFiles(dir, "*.skin");
                var best = skins.FirstOrDefault(x=>string.Equals(Path.GetFileNameWithoutExtension(x), baseName, StringComparison.OrdinalIgnoreCase))
                        ?? skins.FirstOrDefault(x=>Path.GetFileNameWithoutExtension(x).StartsWith(baseName, StringComparison.OrdinalIgnoreCase))
                        ?? (skins.Length==1 ? skins[0] : null);
                if(best!=null){ ApplySkinFile(best); Log("AUTO skin "+best); return; }
            }catch{}
            // 3) manifest/meta json next to model
            try{
                foreach(var mf in new[]{ Path.Combine(dir, baseName+".manifest.json"), Path.Combine(dir, baseName+".meta.json"), Path.Combine(dir, baseName+".json"), Path.Combine(dir, "manifest.json") }){
                    if(!File.Exists(mf)) continue;
                    ApplyManifestTextures(mf, dir);
                    Log("AUTO manifest "+mf);
                    ResolveNormals();
                    return;
                }
            }catch{}
            // 4) second pass: resolve missing textures using surface material/texture names
            foreach(var srf in model.Surfaces){
                if(srf.TexId != 0) continue;
                var candidates = new List<string>();
                if(!string.IsNullOrEmpty(srf.TexName)) candidates.Add(srf.TexName);
                if(!string.IsNullOrEmpty(srf.Name)) candidates.Add(srf.Name);
                foreach(var c in candidates){
                    uint id = TryLoadTexture(dir, c, c);
                    if(id!=0){ srf.TexId=id; break; }
                }
            }
            ResolveNormals();
        }catch(Exception ex){ Log("AUTO SKIN ERR "+ex.Message); }
    }

    void ApplyManifestTextures(string manifestPath, string modelDir){
        try{
            var txt = File.ReadAllText(manifestPath);
            // simple heuristic parse: look for "material"/"texture"/"shader" values
            var pairs = new List<KeyValuePair<string,string>>();
            var keys = new[]{"name","surface","slot","material","texture","shader"};
            foreach(var key in keys){
                var needle = "\"" + key + "\"";
                int pos=0;
                while((pos = txt.IndexOf(needle, pos, StringComparison.OrdinalIgnoreCase)) >= 0){
                    int colon = txt.IndexOf(':', pos+needle.Length); if(colon<0) break;
                    int q1 = txt.IndexOf('"', colon+1); if(q1<0) break;
                    int q2 = txt.IndexOf('"', q1+1); if(q2<0) break;
                    var val = txt.Substring(q1+1, q2-q1-1);
                    pairs.Add(new KeyValuePair<string,string>(key.ToLowerInvariant(), val));
                    pos = q2+1;
                }
            }
            var texVals = pairs.Where(p=>p.Key=="texture"||p.Key=="shader").Select(p=>p.Value).Distinct().ToList();
            if(texVals.Count>0 && model.Surfaces.Count>0){
                for(int i=0;i<model.Surfaces.Count && i<texVals.Count;i++){
                    if(model.Surfaces[i].TexId==0) model.Surfaces[i].TexId = TryLoadTexture(modelDir, texVals[i], texVals[i]);
                }
            }
        }catch(Exception ex){ Log("MANIFEST ERR "+ex.Message); }
    }
    void ApplyTextureByName(string surfaceOrMaterial, string texName, string modelDir){
        if(model==null) return;
        foreach(var srf in model.Surfaces){
            if(string.Equals(srf.Name, surfaceOrMaterial, StringComparison.OrdinalIgnoreCase) ||
               string.Equals(srf.TexName, surfaceOrMaterial, StringComparison.OrdinalIgnoreCase) ||
               srf.Name.IndexOf(surfaceOrMaterial, StringComparison.OrdinalIgnoreCase)>=0){
                uint id = TryLoadTexture(modelDir, texName, texName);
                if(id!=0) srf.TexId = id;
            }
        }
    }
    void FillDetails(){
        fillingDetails=true;
        details.Items.Clear();
        if(model==null){ fillingDetails=false; return; }
        for(int i=0;i<model.Surfaces.Count;i++){
            var srf=model.Surfaces[i];
            string label = "#"+i+" "+srf.Name+" ("+srf.Tris.Count+" tris)"+(string.IsNullOrEmpty(srf.TexName)?"":" tex="+srf.TexName)+(srf.NormalId!=0?" +nm":"");
            details.Items.Add(label, srf.Visible);
        }
        // summary in status/title
        try { info.Text = model.Name + " | " + model.Surfaces.Count + " surfaces | " + model.Surfaces.Sum(s=>s.Tris.Count) + " tris | frames=" + model.FrameCount; } catch {}
        fillingDetails=false;
    }
    /* ---------- Quake Live player models: lower/upper/head parts, skins, animation.cfg ---------- */
    static bool IsQlPlayerDir(string dir){
        try{
            if(string.IsNullOrEmpty(dir) || !Directory.Exists(dir)) return false;
            return File.Exists(Path.Combine(dir,"lower.md3")) && File.Exists(Path.Combine(dir,"upper.md3")) && File.Exists(Path.Combine(dir,"head.md3"));
        }catch{ return false; }
    }
    string FindQlPlayerDir(string path){
        try{
            if(string.IsNullOrEmpty(path)) return null;
            if(Directory.Exists(path)) return IsQlPlayerDir(path)?Path.GetFullPath(path):null;
            var dir=Path.GetDirectoryName(path); if(!IsQlPlayerDir(dir)) return null;
            var fn=Path.GetFileNameWithoutExtension(path).ToLowerInvariant();
            if(fn=="lower"||fn=="upper"||fn=="head"||fn.StartsWith("lower_")||fn.StartsWith("upper_")||fn.StartsWith("head_")) return Path.GetFullPath(dir);
        }catch{}
        return null;
    }
    static float[] QlIdentity(){ return new float[]{1,0,0,0, 0,1,0,0, 0,0,1,0, 0,0,0,1}; }
    static float[] QlMatMul(float[] a,float[] b){
        var o=new float[16];
        for(int r=0;r<4;r++) for(int c=0;c<4;c++){ float sum=0; for(int k=0;k<4;k++) sum+=a[r*4+k]*b[k*4+c]; o[r*4+c]=sum; }
        return o;
    }
    static void QlXform(float[] m,float x,float y,float z,out float ox,out float oy,out float oz){
        ox=m[0]*x+m[1]*y+m[2]*z+m[3]; oy=m[4]*x+m[5]*y+m[6]*z+m[7]; oz=m[8]*x+m[9]*y+m[10]*z+m[11];
    }
    float[] QlTagMat(Model m,int frame,string name){
        if(m!=null && m.FrameTags!=null && m.FrameTags.Count>0){
            int fi=Math.Max(0,Math.Min(m.FrameTags.Count-1,frame)); var d=m.FrameTags[fi]; float[] mat;
            if(d!=null && d.TryGetValue(name,out mat)) return mat;
        }
        return QlIdentity();
    }
    static float[] ConvertQlTagMat(float[] m){
        // Coordinate change is cyclic Z-up -> Y-up: p' = R p, (x,y,z) -> (y,z,x).
        // A transform in the new space is M' = R * M * R^T.
        float[] R ={0,1,0,0, 0,0,1,0, 1,0,0,0, 0,0,0,1};
        float[] Rt={0,0,1,0, 1,0,0,0, 0,1,0,0, 0,0,0,1};
        return QlMatMul(QlMatMul(R,m),Rt);
    }
    static void ConvertQlPartToYUp(Model part){
        if(part==null) return;
        foreach(var s in part.Surfaces){
            foreach(var fr in s.Frames){
                for(int i=0;i<fr.Length;i++){
                    var v=fr[i]; float x=v[0],y=v[1],z=v[2]; v[0]=y; v[1]=z; v[2]=x;
                }
            }
            if(s.Frames.Count>0) s.Verts=new List<float[]>(s.Frames[0]);
            s.ComputeNormals();
        }
        foreach(var dict in part.FrameTags){
            if(dict==null) continue;
            foreach(var key in new List<string>(dict.Keys)) dict[key]=ConvertQlTagMat(dict[key]);
        }
        part.CalcBounds();
    }
    Dictionary<string,string> ParseQlSkinMap(string path){
        var map=new Dictionary<string,string>(StringComparer.OrdinalIgnoreCase);
        try{
            if(!File.Exists(path)) return map;
            foreach(var raw in File.ReadAllLines(path)){
                var line=raw; int c=line.IndexOf(','); if(c<0) continue;
                var k=line.Substring(0,c).Trim(); var v=line.Substring(c+1).Trim();
                if(k.Length==0 || v.Length==0) continue;
                map[k]=v; map[Path.GetFileNameWithoutExtension(k)]=v;
            }
        }catch(Exception ex){ Log("QL SKIN READ ERR "+path+" "+ex.Message); }
        return map;
    }
    void ParseQlAnimationCfg(QlPlayerState q){
        try{
            string cfg=Path.Combine(q.Dir,"animation.cfg"); if(!File.Exists(cfg)) return;
            foreach(var raw in File.ReadAllLines(cfg)){
                var line=raw.Trim(); if(line.Length==0 || line.StartsWith("//")) continue;
                var mm=System.Text.RegularExpressions.Regex.Match(line, @"^(\d+)\s+(\d+)\s+(\d+)\s+(\d+)\s*(?://\s*(\S+))?");
                if(!mm.Success) continue;
                int st,nu,lo,fs;
                if(!int.TryParse(mm.Groups[1].Value, out st)) continue;
                if(!int.TryParse(mm.Groups[2].Value, out nu)) continue;
                if(!int.TryParse(mm.Groups[3].Value, out lo)) continue;
                if(!int.TryParse(mm.Groups[4].Value, out fs)) continue;
                var c=new QlAnimClip{Start=st, Num=Math.Max(1,nu), Loop=Math.Max(0,lo), Fps=Math.Max(1,fs), Name=mm.Groups[5].Success?mm.Groups[5].Value.Trim():("CLIP_"+q.Clips.Count)};
                q.Clips.Add(c);
            }
            foreach(var c in q.Clips){
                var up=c.Name.ToUpperInvariant();
                if(up.StartsWith("TORSO_") && q.TorsoStart<0) q.TorsoStart=c.Start;
                if(up.StartsWith("LEGS_") && q.LegsStart<0) q.LegsStart=c.Start;
            }
            if(q.TorsoStart>=0 && q.LegsStart>q.TorsoStart) q.Skip=q.LegsStart-q.TorsoStart;
            QlAnimClip idle=null, stand=null, stand2=null, anyLegs=null, anyTorso=null;
            foreach(var c in q.Clips){
                var up=c.Name.ToUpperInvariant();
                if(up=="LEGS_IDLE" && idle==null) idle=c;
                if(up=="TORSO_STAND" && stand==null) stand=c;
                if(up=="TORSO_STAND2" && stand2==null) stand2=c;
                if(up.StartsWith("LEGS_") && anyLegs==null) anyLegs=c;
                if(up.StartsWith("TORSO_") && anyTorso==null) anyTorso=c;
            }
            q.HoldLowerCfg = idle!=null?idle.Start:(anyLegs!=null?anyLegs.Start:0);
            q.HoldUpperCfg = stand!=null?stand.Start:(stand2!=null?stand2.Start:(anyTorso!=null?anyTorso.Start:0));
            Log("QL ANIMCFG "+q.Name+" clips="+q.Clips.Count+" torsoStart="+q.TorsoStart+" legsStart="+q.LegsStart+" skip="+q.Skip+" holdLower="+q.HoldLowerCfg+" holdUpper="+q.HoldUpperCfg);
        }catch(Exception ex){ Log("QL ANIMCFG ERR "+ex.Message); }
    }
    QlAnimClip PickQlIdleClip(QlPlayerState q){
        if(q==null || q.Clips==null || q.Clips.Count==0) return null;
        QlAnimClip firstLegs=null, firstTorso=null;
        foreach(var c in q.Clips){
            var up=c.Name.ToUpperInvariant();
            if(up=="LEGS_IDLE") return c;
            if(up.StartsWith("LEGS_") && firstLegs==null) firstLegs=c;
            if(up.StartsWith("TORSO_") && firstTorso==null) firstTorso=c;
        }
        return firstLegs ?? firstTorso ?? q.Clips[0];
    }
    void BuildQlPlayerSkins(QlPlayerState q){
        q.Skins.Clear(); var seen=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var role in new[]{"lower","upper","head"}){
            try{
                foreach(var f in Directory.GetFiles(q.Dir, role+"_*.skin")){
                    var fn=Path.GetFileNameWithoutExtension(f);
                    if(fn.Length<=role.Length+1) continue;
                    var suffix=fn.Substring(role.Length+1);
                    if(seen.Add(suffix)) q.Skins.Add(suffix);
                }
                if(File.Exists(Path.Combine(q.Dir,role+".skin")) && seen.Add("default")) q.Skins.Add("default");
            }catch{}
        }
        q.Skins.Sort(delegate(string a,string b){
            if(string.Equals(a,"default",StringComparison.OrdinalIgnoreCase)) return -1;
            if(string.Equals(b,"default",StringComparison.OrdinalIgnoreCase)) return 1;
            return StringComparer.OrdinalIgnoreCase.Compare(a,b);
        });
    }
    string FindQlPlayerSkinFile(QlPlayerState q,string role,string skin){
        try{
            string p=Path.Combine(q.Dir, role+"_"+skin+".skin");
            if(File.Exists(p)) return p;
            string single=Path.Combine(q.Dir, role+".skin");
            if(File.Exists(single) && (string.Equals(skin,"default",StringComparison.OrdinalIgnoreCase) || q.Skins.Count<=1)) return single;
            string def=Path.Combine(q.Dir, role+"_default.skin");
            if(File.Exists(def)) return def;
            if(File.Exists(single)) return single;
        }catch{}
        return null;
    }
    int MapQlLowerCfg(QlPlayerState q,int cfg){
        int f=cfg; if(q.Skip>0 && cfg>=q.LegsStart) f=cfg-q.Skip;
        return Math.Max(0,Math.Min(q.Lower.FrameCount-1,f));
    }
    uint LoadQlSurfaceTexture(QlPlayerState qp, Surface srf, string refPath, out string texName){
        texName = Path.GetFileNameWithoutExtension((refPath??"").Replace('\\','/'));
        if(string.IsNullOrEmpty(texName)) return 0;
        string tpath=FindQlTextureFlexible(qp.Dir, refPath, srf.Name);
        if(tpath==null) return 0;
        return srf.IsHair ? LoadTexture(tpath) : LoadTextureOpaque(tpath);
    }
    void ApplyQlPlayerSkin(string skin){
        var qp=qlPlayer; if(qp==null || model==null || string.IsNullOrEmpty(skin)) return;
        int applied=0, missing=0;
        var defMaps=new Dictionary<string,Dictionary<string,string>>();
        foreach(var role0 in new[]{"lower","upper","head"}){
            var dp=FindQlPlayerSkinFile(qp,role0,"default");
            defMaps[role0]=(dp!=null)?ParseQlSkinMap(dp):new Dictionary<string,string>();
        }
        foreach(var role in new[]{"lower","upper","head"}){
            int roleId=role=="lower"?0:(role=="upper"?1:2);
            var skinPath=FindQlPlayerSkinFile(qp,role,skin);
            var map=string.IsNullOrEmpty(skinPath)?new Dictionary<string,string>():ParseQlSkinMap(skinPath);
            foreach(var srf in model.Surfaces){
                if(srf.PartRole!=roleId) continue;
                string v=null; var key=srf.Name??"";
                map.TryGetValue(key,out v);
                if(v==null && !map.TryGetValue(Path.GetFileNameWithoutExtension(key),out v)) v=null;
                if(v==null) { var sh=srf.TexName??""; if(sh.Length>0 && map.TryGetValue(sh,out v)){} else v=null; }
                uint id=0; string texName="";
                if(v!=null){ id=LoadQlSurfaceTexture(qp,srf,v,out texName); if(id==0) Log("QL TEX FALLBACK "+qp.Name+" "+key+" ref="+v); }
                if(id==0){
                    var dm=defMaps[role]; string dv=null;
                    if(!dm.TryGetValue(key,out dv)) dm.TryGetValue(Path.GetFileNameWithoutExtension(key),out dv);
                    if(dv!=null) id=LoadQlSurfaceTexture(qp,srf,dv,out texName);
                }
                if(id==0){ id=LoadQlSurfaceTexture(qp,srf,key,out texName); }
                if(id!=0){
                    srf.TexId=id; srf.TexName=texName; srf.OriginalTexId=id; srf.OriginalTexName=texName; srf.NormalId=0; applied++;
                } else {
                    srf.TexId=0; missing++; Log("QL TEX MISS "+qp.Name+" surf="+key+" skin="+skin);
                }
            }
        }
        qp.CurrentSkin=skin;
        FillDetails();
        glHost.Invalidate();
        SetStatus("QL skin: "+skin+" ("+applied+" surfaces)");
        Log("QL SKIN "+qp.Name+" skin="+skin+" applied="+applied+" missing="+missing);
    }
    void RefreshQlPlayerSkins(){
        try{
            if(skinsList==null || qlPlayer==null) return;
            skinsList.Items.Clear();
            if(qlPlayer.Skins.Count==0){ if(miSkinsMenu!=null) miSkinsMenu.Checked=false; if(skinsPanel!=null) skinsPanel.Visible=false; return; }
            int sel=-1;
            for(int i=0;i<qlPlayer.Skins.Count;i++){
                var s=qlPlayer.Skins[i]; skinsList.Items.Add("[qlskin] "+s);
                if(string.Equals(s, qlPlayer.CurrentSkin, StringComparison.OrdinalIgnoreCase)) sel=i;
            }
            if(sel>=0) skinsList.SelectedIndex=sel;
            if(miSkinsMenu!=null) miSkinsMenu.Checked=true;
            if(skinsPanel!=null){ skinsPanel.Visible=true; skinsPanel.BringToFront(); }
            Log("QL SKINS "+qlPlayer.Name+": "+string.Join(",", qlPlayer.Skins.ToArray()));
        }catch(Exception ex){ Log("QL SKINS ERR "+ex.Message); }
    }
    void RefreshQlPlayerAnimPanel(){
        try{
            if(animPanel==null || animList==null) return;
            fillingAnimList=true;
            animList.Items.Clear();
            if(qlPlayer==null || qlPlayer.Clips.Count==0){
                animPanel.Visible=false; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=false; fillingAnimList=false; return;
            }
            int sel=-1;
            for(int i=0;i<qlPlayer.Clips.Count;i++){
                var c=qlPlayer.Clips[i];
                animList.Items.Add(c.Name+"   ["+c.Start+".."+(c.Start+c.Num-1)+"] "+c.Fps+"fps"+(c.Loop>0?" loop="+c.Loop:" once"));
                if(qlPlayer.CurrentClip!=null && ReferenceEquals(c, qlPlayer.CurrentClip)) sel=i;
            }
            if(sel<0 && qlPlayer.CurrentClip!=null) sel=qlPlayer.Clips.IndexOf(qlPlayer.CurrentClip);
            if(animTitleLbl!=null) animTitleLbl.Text="  Animations (Quake Live)";
            if(animHintLbl!=null) animHintLbl.Text="Click clip to play (game animation.cfg)";
            if(sel>=0) animList.SelectedIndex=sel;
            animPanel.Visible=true; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=true;
            animPanel.BringToFront();
            fillingAnimList=false;
        }catch(Exception ex){ fillingAnimList=false; Log("QL ANIM PANEL ERR "+ex.Message); }
    }
    void PlayAnimListSelection(){
        try{
            if(fillingAnimList || animList==null) return;
            int i=animList.SelectedIndex; if(i<0) return;
            if(qlPlayer!=null){ if(i<qlPlayer.Clips.Count) PlayQlClip(qlPlayer.Clips[i], true); return; }
            if(champAnim && champEntries!=null){ if(i<champEntries.Count){ PlayChampClipFile(champEntries[i].File,true); Log("QC ANIM UI "+champEntries[i].File); } return; }
            if(animCur!=null && model!=null && i<animCur.Clips.Count){
                var c=animCur.Clips[i]; StartClip(c,true,"custom"); animPlaying=true; if(btnAnimPlay!=null) btnAnimPlay.Text="Pause"; EnsureAnimUpdated(); UpdateAnimLabel(); Log("WEAPON ANIM UI "+c.Name+" dur="+c.Time.ToString("0.###")); glHost.Invalidate();
            }
        }catch(Exception ex){ Log("ANIM LIST ERR "+ex.Message); }
    }
    void RefreshQcChampAnimPanel(){
        try{
            if(animPanel==null || animList==null) return;
            if(!champAnim || champEntries==null || champEntries.Count==0){ animPanel.Visible=false; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=false; return; }
            fillingAnimList=true; animList.Items.Clear();
            int sel=-1;
            for(int i=0;i<champEntries.Count;i++){
                var e=champEntries[i];
                string cat=ChampClipCategory(e);
                string b=(e.File??"").Replace(".nsa","");
                animList.Items.Add("["+cat+"] "+b);
                if(e.File==champClipFile) sel=i;
            }
            if(animTitleLbl!=null) animTitleLbl.Text="  Animations (QC "+champToken+")";
            if(animHintLbl!=null) animHintLbl.Text="Click clip to play ("+champEntries.Count+" original QC clips)";
            if(sel>=0) animList.SelectedIndex=sel;
            animPanel.Visible=true; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=true; animPanel.BringToFront();
            fillingAnimList=false;
            Log("QC ANIM PANEL "+champToken+" clips="+champEntries.Count);
        }catch(Exception ex){ fillingAnimList=false; Log("QC ANIM PANEL ERR "+ex.Message); }
    }
    void RefreshWeaponAnimPanel(){
        try{
            if(animPanel==null || animList==null) return;
            if(animCur==null || animCur.Clips.Count==0 || (model==null || (model.Rig!=null))){ animPanel.Visible=false; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=false; return; }
            fillingAnimList=true; animList.Items.Clear(); int sel=-1;
            for(int i=0;i<animCur.Clips.Count;i++){
                var c=animCur.Clips[i];
                animList.Items.Add(c.Name+"   ["+c.Start.ToString("0")+".."+c.End.ToString("0")+"] "+c.Time.ToString("0.###")+"s");
                if(clipCur!=null && clipCur.Name==c.Name) sel=i;
            }
            if(animTitleLbl!=null) animTitleLbl.Text="  Animations (QC weapon: "+animCur.Clips.Count+")";
            if(animHintLbl!=null) animHintLbl.Text="Click clip to play original QC weapon animation";
            if(sel>=0) animList.SelectedIndex=sel;
            animPanel.Visible=true; if(miAnimationsMenu!=null) miAnimationsMenu.Checked=true; animPanel.BringToFront();
            fillingAnimList=false;
        }catch(Exception ex){ fillingAnimList=false; Log("WEAPON ANIM PANEL ERR "+ex.Message); }
    }
    void ApplyQlPlayerPose(int lf,int uf,int hf){
        var qp=qlPlayer; if(qp==null || model==null) return;
        lf=Math.Max(0,Math.Min(qp.Lower.FrameCount-1,lf));
        uf=Math.Max(0,Math.Min(qp.Upper.FrameCount-1,uf));
        hf=Math.Max(0,Math.Min(qp.Head.FrameCount-1,hf));
        bool lchg=lf!=qp.LowerFrame, uchg=uf!=qp.UpperFrame, hchg=hf!=qp.HeadFrame;
        qp.LowerFrame=lf; qp.UpperFrame=uf; qp.HeadFrame=hf;
        float[] mTorso=null, mHeadComb=null;
        if(qp.UseTags){
            mTorso=QlTagMat(qp.Lower, lf, "tag_torso");
            var mh=QlTagMat(qp.Upper, uf, "tag_head");
            mHeadComb=QlMatMul(mTorso, mh);
        }
        foreach(var s in model.Surfaces){
            int role=s.PartRole;
            int pf=role==0?lf:(role==1?uf:hf);
            bool changed=role==0?lchg:(role==1?(uchg||lchg):(hchg||uchg||lchg));
            if(!changed && s.Verts.Count>0) continue;
            float[][] fr=null;
            if(s.Frames!=null && s.Frames.Count>0) fr=s.Frames[Math.Min(s.Frames.Count-1,pf)];
            if(fr==null) continue;
            if(!qp.UseTags || role==0){
                s.Verts=new List<float[]>(fr);
            } else {
                var mat=role==1?mTorso:mHeadComb;
                var nv=new List<float[]>(fr.Length);
                for(int i=0;i<fr.Length;i++){ var v=fr[i]; float x,y,z; QlXform(mat, v[0],v[1],v[2], out x,out y,out z); nv.Add(new[]{x,y,z}); }
                s.Verts=nv;
            }
            s.ComputeNormals();
        }
        model.CalcBounds();
    }
    void ApplyQlPlayerClipFrame(int frameIdx){
        var qp=qlPlayer; if(qp==null) return; var c=qp.CurrentClip;
        if(c==null){ ApplyQlPlayerPose(0,0,0); return; }
        int idx=Math.Max(0,Math.Min(Math.Max(0,c.Num-1),frameIdx));
        qp.ClipFrame=idx;
        int cfg=c.Start+idx; string nm=(c.Name??"").ToUpperInvariant();
        int lcfg=cfg, ucfg=cfg;
        if(nm.StartsWith("TORSO")){ ucfg=cfg; lcfg=qp.HoldLowerCfg; }
        else if(nm.StartsWith("LEGS")){ lcfg=cfg; ucfg=qp.HoldUpperCfg; }
        ApplyQlPlayerPose(MapQlLowerCfg(qp,lcfg), ucfg, 0);
    }
    void PlayQlClip(QlAnimClip c,bool play){
        var qp=qlPlayer; if(qp==null || c==null || model==null) return;
        qp.CurrentClip=c; qp.ClipTime=0; qp.ClipFrame=0; qp.Playing=play; animLast=DateTime.UtcNow;
        ApplyQlPlayerClipFrame(0);
        if(btnAnimPlay!=null) btnAnimPlay.Text=play?"Pause":"Play";
        UpdateAnimLabel(); glHost.Invalidate();
        Log("QL ANIM "+c.Name+" start="+c.Start+" num="+c.Num+" loop="+c.Loop+" fps="+c.Fps);
    }
    void TickQlPlayerAnim(){
        var qp=qlPlayer; if(qp==null || !qp.Playing || qp.CurrentClip==null) return;
        var now=DateTime.UtcNow; double dt=(now-animLast).TotalSeconds; if(dt<=0) return;
        animLast=now;
        var c=qp.CurrentClip; double fps=Math.Max(1,c.Fps);
        qp.ClipTime+=dt;
        int raw=(int)Math.Floor(qp.ClipTime*fps);
        int idx;
        if(raw < c.Num){ idx=raw; }
        else if(c.Loop>0){
            int loopFrames=Math.Max(1,Math.Min(c.Num,c.Loop));
            int loopStart=c.Num-loopFrames;
            double t2=qp.ClipTime - (double)c.Num/fps;
            int lo=(int)Math.Floor(Math.Max(0.0,t2)*fps) % loopFrames;
            idx=loopStart+lo;
        } else {
            idx=c.Num-1; qp.Playing=false; if(btnAnimPlay!=null) btnAnimPlay.Text="Play";
        }
        if(idx!=qp.ClipFrame){ ApplyQlPlayerClipFrame(idx); UpdateAnimLabel(); glHost.Invalidate(); }
    }
    Model LoadQlPlayerModel(string dir, out QlPlayerState qp){
        var q=new QlPlayerState{Active=true, Dir=Path.GetFullPath(dir), Name=Path.GetFileName(Path.GetFullPath(dir).TrimEnd('\\','/'))};
        bool rawQl=IsRawQlMd3Path(Path.Combine(q.Dir,"lower.md3")) || IsRawQlMd3Path(Path.Combine(q.Dir,"head.md3"));
        var lm=LoadMd3(Path.Combine(q.Dir,"lower.md3"), rawQl);
        var um=LoadMd3(Path.Combine(q.Dir,"upper.md3"), rawQl);
        var hm=LoadMd3(Path.Combine(q.Dir,"head.md3"), rawQl);
        bool worldAligned=(hm.MinZ > lm.MaxZ - 2f && um.MaxZ > lm.MaxZ - 2f);
        ConvertQlPartToYUp(lm); ConvertQlPartToYUp(um); ConvertQlPartToYUp(hm);
        if(rawQl){
            foreach(var part in new[]{lm,um,hm}) foreach(var s in part.Surfaces){
                if(System.Text.RegularExpressions.Regex.IsMatch((s.Name??"")+" "+(s.TexName??""), @"(^|[^a-z])l_board([^a-z]|$)|hoverboard", System.Text.RegularExpressions.RegexOptions.IgnoreCase)){ s.Visible=false; s.Hoverboard=true; }
            }
        }
        q.Lower=lm; q.Upper=um; q.Head=hm; q.UseTags=!worldAligned;
        ParseQlAnimationCfg(q);
        BuildQlPlayerSkins(q);
        var m=new Model{Name=q.Name, Path=Path.Combine(q.Dir,"lower.md3"), FrameCount=1};
        int r=0;
        foreach(var part in new[]{lm,um,hm}){ foreach(var s in part.Surfaces){ s.PartRole=r; m.Surfaces.Add(s); } r++; }
        qlPlayer=q; model=m;
        string def=q.Skins.Contains("default")?"default":(q.Skins.Count>0?q.Skins[0]:"");
        if(def!="") ApplyQlPlayerSkin(def);
        else {
            foreach(var s in m.Surfaces){ if(s.TexId==0){ s.TexId=TryLoadTexture(q.Dir, s.TexName, s.Name); if(s.TexId!=0){ s.OriginalTexId=s.TexId; s.OriginalTexName=s.TexName; } } }
            FillDetails(); glHost.Invalidate();
        }
        var idle=PickQlIdleClip(q);
        q.CurrentClip=idle; q.ClipFrame=0; q.ClipTime=0; q.Playing=idle!=null;
        if(idle!=null) ApplyQlPlayerClipFrame(0); else ApplyQlPlayerPose(0,0,0);
        m.CalcBounds();
        Log("QL PLAYER "+q.Name+" parts="+lm.Surfaces.Count+"/"+um.Surfaces.Count+"/"+hm.Surfaces.Count+" frames="+lm.FrameCount+"/"+um.FrameCount+"/"+hm.FrameCount+" useTags="+q.UseTags+" clips="+q.Clips.Count+" skins="+string.Join(",",q.Skins.ToArray()));
        qp=q; return m;
    }
    Model LoadModel(string path){
        string qlDir=FindQlPlayerDir(path);
        if(qlDir!=null){ QlPlayerState qp; var pm=LoadQlPlayerModel(qlDir, out qp); lastFxRemoved=0; return pm; }
        qlPlayer=null; ResetCompanionState();
        var ext = Path.GetExtension(path).ToLowerInvariant();
        string loadPath = path;
        if(ext==".tpl"){
            loadPath = ConvertTplToQcm1(path);
            ext = ".qcm1";
        }
        Model m = ext==".qcm1" ? LoadQcm1(loadPath) : LoadMd3(loadPath, IsRawQlMd3Path(loadPath));
        m.Name = Path.GetFileNameWithoutExtension(path); m.Path = path;
        lastFxRemoved=0;
        if(System.Text.RegularExpressions.Regex.IsMatch(m.Name??"","^wpn_",System.Text.RegularExpressions.RegexOptions.IgnoreCase)){
            // Non-weapon junk sprites only; FX/liquid containment is classified after textures
            // resolve (ClassifyWeaponFx from ResolveNormals) so MD3 skins are considered too.
            m.Surfaces.RemoveAll(delegate(Surface s){
                string t=(((s.TexName??"")+"/"+(s.Name??"")).ToLowerInvariant());
                return t.Contains("planet_dark")||t.Contains("pickup_object_01")||t.Contains("ropot")||t.Contains("target_lightninggun_icon");
            });
        }
        m.CalcBounds();
        var dir = Path.GetDirectoryName(path);
        foreach(var s in m.Surfaces) {
            if(string.IsNullOrEmpty(s.OriginalTexName)) s.OriginalTexName = s.TexName;
            s.TexId = TryLoadTexture(dir, s.TexName, s.Name);
            s.OriginalTexId = s.TexId;
            if(IsHairSurfaceName((s.Name??"")+" "+(s.TexName??"")+" "+(s.OriginalTexName??""))) s.IsHair=true;
        }
        model = m;
        hasBloodBlade=false; int animSurf=0, hitSurf=0;
        foreach(var s in m.Surfaces){ if(s.Role=="blade_blood") hasBloodBlade=true; if(!string.IsNullOrEmpty(s.AnimType)) animSurf++; if(s.HitOnly) hitSurf++; }
        if(animSurf>0 || hitSurf>0) Log("GAUNTLET FX animSurfaces="+animSurf+" hitOnly="+hitSurf+" bloodBlade="+hasBloodBlade);
        foreach(var s in m.Surfaces) if(System.Text.RegularExpressions.Regex.IsMatch((s.Name??"")+"/"+(s.TexName??""), "hoverboard", System.Text.RegularExpressions.RegexOptions.IgnoreCase)) s.Hoverboard=true;
        ComputeModelHairSway(m,false);
        ResolveNormals();
        AttachCompanionIfAny(m);
        return m;
    }
    static bool IsHairSurfaceName(string s){
        if(string.IsNullOrEmpty(s)) return false;
        return System.Text.RegularExpressions.Regex.IsMatch(s, @"(^|[^a-z])hair([^a-z]|$)|(^|[^a-z])(fur|beard|mustache|eyelash|eyebrow|fuzz|feather|feathers|plume|plumes)([^a-z]|$)", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }
    void ComputeHairSwaySurface(Surface s, float px, float py, float pz){
        if(s==null || !s.IsHair) return;
        int n=s.Verts.Count; if(n<=0){ s.HairSway=null; return; }
        var ds=new float[n]; float mn=1e9f, mx=-1e9f;
        for(int i=0;i<n;i++){
            float x,y,z;
            if(s.RestFlat!=null && i*3+2<s.RestFlat.Length){ x=s.RestFlat[i*3]; y=s.RestFlat[i*3+1]; z=s.RestFlat[i*3+2]; }
            else { var v=s.Verts[i]; x=v[0]; y=v[1]; z=v[2]; }
            float d=(float)Math.Sqrt((x-px)*(x-px)+(y-py)*(y-py)+(z-pz)*(z-pz));
            ds[i]=d; if(d<mn)mn=d; if(d>mx)mx=d;
        }
        float range=Math.Max(0.04f, mx-mn);
        var sw=new float[n];
        for(int i=0;i<n;i++){ float k=(ds[i]-mn)/range; if(k<0f)k=0f; if(k>1f)k=1f; sw[i]=(float)Math.Pow(k,1.35); }
        s.HairSway=sw;
    }
    float[] HeadBindPivot(Model m){
        if(m!=null && m.Rig!=null && m.Rig.World!=null && m.Rig.Names!=null){
            int hi=FindRigBone(m.Rig,new[]{"HEAD","phy_bone","NECK"});
            if(hi>=0 && hi<m.Rig.World.Length && m.Rig.World[hi]!=null){ var w=m.Rig.World[hi]; return new[]{w[3],w[7],w[11]}; }
        }
        if(m!=null){ float[] hb=UnionBox(m,"head|hair"); if(hb!=null) return new[]{(hb[0]+hb[3])*0.5f,(hb[1]+hb[4])*0.5f,(hb[2]+hb[5])*0.5f}; }
        return new[]{0f,1.6f,0f};
    }
    void ComputeModelHairSway(Model m, bool onlyMissing){
        if(m==null) return;
        var p=HeadBindPivot(m);
        foreach(var s in m.Surfaces){ if(s==null || !s.IsHair) continue; if(onlyMissing && s.HairSway!=null && s.HairSway.Length==s.Verts.Count) continue; ComputeHairSwaySurface(s,p[0],p[1],p[2]); }
    }
    string CompanionModelFor(string modelName, string skin){
        string n=(modelName??"").Trim().ToLowerInvariant();
        if(n.EndsWith(".tpl", StringComparison.Ordinal)) n=n.Substring(0,n.Length-4);
        if(n=="cc_engineer" || n=="mm_engineer") return "cc_engineer_turret";
        if(n=="cc_strogg_infiltrator" || n=="mm_strogg_infiltrator"){
            string v=(companionVariant??"auto").ToLowerInvariant();
            if(v=="angelic") return "cc_drone_angelic";
            if(v=="lore") return "cc_drone_lore";
            if(v=="default") return "cc_drone";
            string s=(skin??"").ToLowerInvariant();
            if(s.Contains("angelic")) return "cc_drone_angelic";
            if(s.Contains("lore")) return "cc_drone_lore";
            return "cc_drone";
        }
        return null;
    }
    string CompanionTokenFor(string compName){
        string n=(compName??"").ToLowerInvariant();
        if(n=="cc_drone") return "companion_drone";
        if(n=="cc_drone_angelic") return "companion_drone_angelic";
        if(n=="cc_drone_lore") return "companion_drone_lore";
        if(n=="cc_engineer_turret") return "companion_turret";
        return "";
    }
    string FindCompanionQcm1(string compName){
        var cands=new List<string>();
        cands.Add(Path.Combine(exeDir,"companions",compName+".qcm1"));
        cands.Add(Path.Combine(exeDir,"..","companions",compName+".qcm1"));
        cands.Add(Path.Combine(@"D:\prj\qlive\dist\weapon-archives\ModelViewerNative\companions",compName+".qcm1"));
        foreach(var c in cands){ try{ var f=Path.GetFullPath(c); if(File.Exists(f)) return f; }catch{} }
        return null;
    }
    string FindCompanionTpl(string compName){
        var roots=new List<string>();
        string root=QcRootDir(); if(!string.IsNullOrEmpty(root)) roots.Add(root);
        if(!string.IsNullOrEmpty(currentDir)) roots.Add(currentDir);
        if(model!=null && !string.IsNullOrEmpty(model.Path)){ try{ roots.Add(Path.GetDirectoryName(model.Path)); }catch{} }
        foreach(var r in roots){
            if(string.IsNullOrEmpty(r)) continue;
            foreach(var p in new[]{ Path.Combine(r,"[tpl]",compName+".tpl"), Path.Combine(r,compName+".tpl") }){
                try{ if(File.Exists(p)) return p; }catch{}
            }
        }
        if(!string.IsNullOrEmpty(root) && Directory.Exists(root)){
            try{ var hit=Directory.EnumerateFiles(root, compName+".tpl", SearchOption.AllDirectories).FirstOrDefault(); if(hit!=null) return hit; }catch{}
        }
        return null;
    }
    void ResetCompanionState(){
        try{ if(compSfxLib!=null) compSfxLib.Stop(); if(compVoLib!=null) compVoLib.Stop(); }catch{}
        companion=null; companionName=""; companionToken=""; companionType=""; companionIdleClip=""; companionClipFile=""; companionRig=null; compClip=null; compLastFrame=-1; compLastPos=-1;
        companionSurfaces.Clear(); compAction=0; compShotsFired=0; compMoveX=0f; compMoveY=0f; compHover=0f; compDead=false; compDeadUntil=0; compNextShot=0; compActionStart=0;
    }
    Model LoadCompanionModel(string compName, string tplPath){
        Model cm=null;
        try{
            string qcm=FindCompanionQcm1(compName);
            if(!string.IsNullOrEmpty(qcm)){ cm=LoadQcm1(qcm); Log("COMPANION QCM "+qcm+" rig="+(cm!=null && cm.Rig!=null?"yes":"no")); }
        }catch(Exception ex){ Log("COMPANION QCM ERR "+ex.Message); cm=null; }
        if(cm==null){ string qcm=ConvertTplToQcm1(tplPath, false); cm=LoadQcm1(qcm); }
        cm.Name=compName; cm.Path=tplPath;
        string dir=Path.GetDirectoryName(tplPath);
        foreach(var s in cm.Surfaces){
            s.Companion=true; s.Role="body"; s.HitOnly=false; s.AnimType="";
            if(string.IsNullOrEmpty(s.OriginalTexName)) s.OriginalTexName=s.TexName;
            s.TexId=TryLoadTexture(dir, s.TexName, s.Name);
            s.OriginalTexId=s.TexId;
        }
        cm.CalcBounds();
        return cm;
    }
    void AttachCompanionIfAny(Model m){
        ResetCompanionState();
        if(m==null) return;
        try{
            string compName=CompanionModelFor(m.Name, currentSkin);
            if(string.IsNullOrEmpty(compName)) return;
            string tpl=FindCompanionTpl(compName);
            if(string.IsNullOrEmpty(tpl)){ Log("COMPANION missing tpl "+compName); return; }
            var cm=LoadCompanionModel(compName, tpl);
            bool drone=compName.StartsWith("cc_drone", StringComparison.OrdinalIgnoreCase);
            float cs=drone?0.58f:0.78f;
            float mcz=(m.MinZ+m.MaxZ)*0.5f;
            float ccz=(cm.MinZ+cm.MaxZ)*0.5f;
            float dx=drone ? (m.MaxX + 0.12f - cs*cm.MinX) : (m.MaxX + 0.18f - cs*cm.MinX);
            float dy=drone ? (1.05f - cs*cm.MinY) : (-cs*cm.MinY);
            float dz=mcz - cs*ccz;
            companion=cm; companionRig=cm.Rig; companionName=compName; companionToken=CompanionTokenFor(compName); companionType=drone?"drone":"turret";
            companionScale=cs; companionDx=dx; companionDy=dy; companionDz=dz;
            if(drone){
                if(compName.EndsWith("_angelic", StringComparison.OrdinalIgnoreCase)) companionMuzzleLocal=new float[]{0f,0.76f,0.637f};
                else if(compName.EndsWith("_lore", StringComparison.OrdinalIgnoreCase)) companionMuzzleLocal=new float[]{0.499f,0.052f,0f};
                else companionMuzzleLocal=new float[]{0f,0.624f,0.487f};
            } else companionMuzzleLocal=new float[]{0f,0.569f,0f};
            companionSurfaces.Clear();
            foreach(var s in cm.Surfaces){ s.Companion=true; s.Visible=showCompanion; companionSurfaces.Add(s); m.Surfaces.Add(s); }
            companionIdleClip = drone ? (compName.EndsWith("_angelic", StringComparison.OrdinalIgnoreCase)?"IDLE.nsa":"IDLE_1.nsa") : "TURREL_IDLE.nsa";
            var ci=System.Globalization.CultureInfo.InvariantCulture;
            if(companionRig!=null){
                bool ok=PlayCompClip(companionIdleClip,true);
                Log("COMPANION "+m.Name+" <- "+compName+" rig="+companionRig.N+" surfaces="+companionSurfaces.Count+" scale="+cs.ToString("0.##",ci)+" offset="+dx.ToString("0.##",ci)+","+dy.ToString("0.##",ci)+","+dz.ToString("0.##",ci)+" idle="+companionIdleClip+" ok="+ok);
            } else {
                foreach(var s in cm.Surfaces) for(int i=0;i<s.Verts.Count;i++){ var v=s.Verts[i]; s.Verts[i]=new[]{ v[0]*cs+dx, v[1]*cs+dy, v[2]*cs+dz }; }
                Log("COMPANION "+m.Name+" <- "+compName+" static surfaces="+companionSurfaces.Count);
            }
            m.CalcBounds();
        }catch(Exception ex){ Log("COMPANION ERR "+ex.Message); }
    }
    void UpdateCompanionVisibility(){
        if(model==null) return;
        foreach(var s in companionSurfaces) s.Visible=showCompanion && !compDead;
        foreach(var s in model.Surfaces) if(s.Companion && companionSurfaces.IndexOf(s)<0) s.Visible=showCompanion && !compDead;
        FillDetails(); glHost.Invalidate();
    }
    QcSoundItem FindCompSoundEvent(List<QcSoundItem> items, string[] names){
        if(items==null || names==null) return null;
        foreach(var nm in names){ foreach(var it in items) if(string.Equals(it.Name,nm,StringComparison.OrdinalIgnoreCase)) return it; }
        foreach(var nm in names){ string low=nm.ToLowerInvariant(); foreach(var it in items) if(it.Name.ToLowerInvariant().StartsWith(low)) return it; }
        return null;
    }
    void EnsureCompSfx(){
        if(compSfxItems!=null) return;
        if(compSfxLib==null){ compSfxLib=new QcSoundLib(); if(!compSfxLib.Init(exeDir)){ Log("COMP SFX init err "+compSfxLib.Error); compSfxItems=new List<QcSoundItem>(); return; } }
        string bank=Path.Combine(QcRootDir(),"[sound]","desktop","qk_characters.bank"); string err="";
        compSfxItems=compSfxLib.LoadBank(bank,Path.Combine(Path.GetTempPath(),"qlive-modelviewer","qc-fsb"),out err);
        if(!string.IsNullOrEmpty(err)) Log("COMP SFX load "+err);
    }
    void EnsureCompVo(){
        if(compVoItems!=null) return;
        if(compVoLib==null){ compVoLib=new QcSoundLib(); if(!compVoLib.Init(exeDir)){ Log("COMP VO init err "+compVoLib.Error); compVoItems=new List<QcSoundItem>(); return; } }
        string bank=Path.Combine(QcRootDir(),"[sound]","desktop","qk_vo.bank"); string err="";
        compVoItems=compVoLib.LoadBank(bank,Path.Combine(Path.GetTempPath(),"qlive-modelviewer","qc-fsb"),out err);
        if(!string.IsNullOrEmpty(err)) Log("COMP VO load "+err);
    }
    void PlayCompSfx(params string[] names){
        try{ EnsureCompSfx(); var it=FindCompSoundEvent(compSfxItems,names); if(it==null){ Log("COMP SFX missing "+string.Join("/",names)); return; } int r=compSfxLib.Play(it); Log("COMP SFX "+it.Name+" res="+r); }catch(Exception ex){ Log("COMP SFX err "+ex.Message); }
    }
    void PlayCompVo(params string[] names){
        try{ EnsureCompVo(); var it=FindCompSoundEvent(compVoItems,names); if(it==null){ Log("COMP VO missing "+string.Join("/",names)); return; } int r=compVoLib.Play(it); Log("COMP VO "+it.Name+" res="+r); }catch(Exception ex){ Log("COMP VO err "+ex.Message); }
    }
    ChampClipData LoadChampClipFor(string token,string file){
        token=string.IsNullOrEmpty(token)?"":token;
        string key=token+"/"+file;
        ChampClipData hit; if(champClipCache.TryGetValue(key,out hit)) return hit;
        try{
            string script=FindScript("champion-clip.mjs"); if(script==null){ Log("CLIP script not found"); return null; }
            string node="node"; string nodeExe=Path.Combine(exeDir,"app","node","node.exe"); if(File.Exists(nodeExe)) node=nodeExe;
            string outDir=Path.Combine(Path.GetTempPath(),"modelviewer_native"); Directory.CreateDirectory(outDir);
            string outPath=Path.Combine(outDir,"clip_"+SanitizeFileToken(token+"_"+file)+".qca");
            var psi=new ProcessStartInfo(node,"\""+script+"\" \""+token+"\" \""+file+"\" \""+outPath+"\"");
            psi.WorkingDirectory=Path.GetDirectoryName(script); psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
            var p=Process.Start(psi); var se=p.StandardError.ReadToEnd(); var so=p.StandardOutput.ReadToEnd(); p.WaitForExit();
            if(p.ExitCode!=0 || !File.Exists(outPath)){ Log("CLIP ERR "+token+"/"+file+" "+se+" "+so); return null; }
            var b=File.ReadAllBytes(outPath);
            if(b.Length<32 || Encoding.ASCII.GetString(b,0,4)!="QCA1") return null;
            int fCount=BitConverter.ToInt32(b,4), sC=BitConverter.ToInt32(b,8), dC=BitConverter.ToInt32(b,12);
            int sT=BitConverter.ToInt32(b,24), dT=BitConverter.ToInt32(b,28);
            var c=new ChampClipData(); c.SampleCount=fCount; c.Fps=BitConverter.ToSingle(b,16); c.Duration=BitConverter.ToSingle(b,20);
            int p2=32;
            c.StaticIdx=new int[sC]; for(int i=0;i<sC;i++){ c.StaticIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.DynIdx=new int[dC]; for(int i=0;i<dC;i++){ c.DynIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.StaticTIdx=new int[sT]; for(int i=0;i<sT;i++){ c.StaticTIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.DynTIdx=new int[dT]; for(int i=0;i<dT;i++){ c.DynTIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.StaticRot=new float[sC][]; for(int i=0;i<sC;i++){ c.StaticRot[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8),BitConverter.ToSingle(b,p2+12)}; p2+=16; }
            c.Frames=new float[fCount][][];
            for(int f=0;f<fCount;f++){ var row=new float[dC][]; for(int i=0;i<dC;i++){ row[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8),BitConverter.ToSingle(b,p2+12)}; p2+=16; } c.Frames[f]=row; }
            if(c.StaticTIdx!=null && c.StaticTIdx.Length>0){ c.StaticT=new float[sT][]; for(int i=0;i<sT;i++){ c.StaticT[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8)}; p2+=12; } }
            if(c.DynTIdx!=null && c.DynTIdx.Length>0){ c.TransFrames=new float[fCount][][]; for(int f=0;f<fCount;f++){ var trow=new float[dT][]; for(int i=0;i<dT;i++){ trow[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8)}; p2+=12; } c.TransFrames[f]=trow; } }
            champClipCache[key]=c; return c;
        }catch(Exception ex){ Log("CLIP EX "+ex.Message); return null; }
    }
    void ApplyCompanionPose(float frame){
        if(companion==null || companionRig==null || compClip==null) return;
        var rig=companionRig; var clip=compClip; int n=rig.N; if(n<=0 || rig.World==null) return;
        var lq=new float[n][]; var lt=new float[n][];
        for(int i=0;i<n;i++){ lq[i]=new float[]{rig.BindQ[i*4],rig.BindQ[i*4+1],rig.BindQ[i*4+2],rig.BindQ[i*4+3]}; lt[i]=new float[]{rig.Pos[i*3],rig.Pos[i*3+1],rig.Pos[i*3+2]}; }
        for(int k=0;k<clip.StaticIdx.Length;k++){ int bi=clip.StaticIdx[k]; if(bi<0 || bi>=n || (rig.Skip!=null && rig.Skip[bi])) continue; lq[bi]=clip.StaticRot[k]; }
        if(clip.StaticTIdx!=null && clip.StaticT!=null){ for(int k=0;k<clip.StaticTIdx.Length && k<clip.StaticT.Length;k++){ int bi=clip.StaticTIdx[k]; if(bi<0 || bi>=n || (rig.Skip!=null && rig.Skip[bi])) continue; lt[bi]=new float[]{clip.StaticT[k][0],clip.StaticT[k][1],clip.StaticT[k][2]}; } }
        float maxF=Math.Max(0,clip.SampleCount-1); float ff=Math.Max(0f,Math.Min(maxF,frame));
        int f0=(int)Math.Floor(ff); if(f0<0) f0=0; if(f0>=clip.SampleCount) f0=clip.SampleCount-1; int f1=Math.Min(clip.SampleCount-1,f0+1); float ft=ff-f0; if(f1==f0) ft=0f;
        if(clip.SampleCount>0 && clip.Frames!=null){
            var row=clip.Frames[f0]; var row1=clip.Frames[f1];
            for(int k=0;k<clip.DynIdx.Length && k<row.Length;k++){
                int bi=clip.DynIdx[k]; if(bi<0 || bi>=n || (rig.Skip!=null && rig.Skip[bi])) continue;
                var bq=new float[]{rig.BindQ[bi*4],rig.BindQ[bi*4+1],rig.BindQ[bi*4+2],rig.BindQ[bi*4+3]};
                float[] q0=row[k]; float[] q1=(row1!=null && k<row1.Length)?row1[k]:q0;
                float[] dq=(ft>0.0001f)?QSlerp(q0,q1,ft):q0;
                lq[bi]=QMul(bq,dq);
            }
        }
        if(clip.TransFrames!=null && clip.DynTIdx!=null){
            var trow=clip.TransFrames[f0]; var trow1=clip.TransFrames[f1];
            for(int k=0;k<clip.DynTIdx.Length && k<trow.Length;k++){
                int bi=clip.DynTIdx[k]; if(bi<0 || bi>=n || (rig.Skip!=null && rig.Skip[bi])) continue;
                float x=trow[k][0], y=trow[k][1], z=trow[k][2];
                if(ft>0.0001f && trow1!=null && k<trow1.Length){ x+=(trow1[k][0]-x)*ft; y+=(trow1[k][1]-y)*ft; z+=(trow1[k][2]-z)*ft; }
                lt[bi][0]+=x; lt[bi][1]+=y; lt[bi][2]+=z;
            }
        }
        var world=new float[n][];
        for(int i=0;i<n;i++){ var local=MatTR(lq[i],lt[i][0],lt[i][1],lt[i][2]); int p=rig.Parent[i]; world[i]=(p>=0 && p<n && world[p]!=null)?MMul(world[p],local):local; }
        if(compSkin==null || compSkin.Length!=n) compSkin=new float[n][];
        for(int i=0;i<n;i++) compSkin[i]=MMul(world[i],rig.BindInv[i]);
        float cs=companionScale; float dx=companionDx+compMoveX, dy=companionDy+compMoveY+compHover, dz=companionDz;
        foreach(var srf in companionSurfaces){
            if(srf.RestFlat==null || srf.VBone==null || srf.VWeight==null) continue;
            int nv=srf.VWeight.Length/4;
            for(int i=0;i<nv;i++){
                if(i>=srf.Verts.Count) break;
                float x=srf.RestFlat[i*3], y=srf.RestFlat[i*3+1], z=srf.RestFlat[i*3+2];
                float ox=0f,oy=0f,oz=0f; float wsum=0f;
                for(int k=0;k<4;k++){ int wb=srf.VWeight[i*4+k]; if(wb==0) continue; int b=srf.VBone[i*4+k]; if(b<0 || b>=n) b=0; var mtx=compSkin[b]; float w=wb/255f; wsum+=w; ox+=w*(mtx[0]*x+mtx[1]*y+mtx[2]*z+mtx[3]); oy+=w*(mtx[4]*x+mtx[5]*y+mtx[6]*z+mtx[7]); oz+=w*(mtx[8]*x+mtx[9]*y+mtx[10]*z+mtx[11]); }
                if(wsum<=1e-5f){ ox=x; oy=y; oz=z; } else { ox/=wsum; oy/=wsum; oz/=wsum; }
                var v=srf.Verts[i]; v[0]=ox*cs+dx; v[1]=oy*cs+dy; v[2]=oz*cs+dz;
            }
            srf.ComputeNormals();
        }
        compLastFrame=f0;
    }
    bool PlayCompClip(string file,bool loop){
        if(companion==null || companionRig==null || string.IsNullOrEmpty(file)) return false;
        var clip=LoadChampClipFor(companionToken,file); if(clip==null || clip.SampleCount<=0) return false;
        compClip=clip; companionClipFile=file; compClipLoop=loop; compClipStart=NowSeconds(); compLastFrame=-1; compLastPos=-1; compLastPose=0;
        compMoveX=0f; compMoveY=0f;
        ApplyCompanionPose(0f);
        Log("COMP CLIP "+companionToken+"/"+file+" frames="+clip.SampleCount+" dur="+clip.Duration.ToString("0.###")+" fps="+clip.Fps.ToString("0.#"));
        return true;
    }
    void EnsureCompClip(string file,bool loop){ if(companionClipFile!=file) PlayCompClip(file,loop); }
    float[] CompanionMuzzlePoint(){
        float cs=companionScale;
        return new[]{ companionMuzzleLocal[0]*cs+companionDx+compMoveX, companionMuzzleLocal[1]*cs+companionDy+compMoveY+compHover, companionMuzzleLocal[2]*cs+companionDz };
    }
    void TriggerCompanionAction(){
        if(companion==null || compDead) return;
        double now=NowSeconds();
        compAction=1; compActionStart=now; compShotsFired=0; compMoveX=0f; compMoveY=0f;
        compNextShot=now+(companionType=="drone"?0.55:1.86);
        if(companionType=="drone"){
            PlayCompClip("START_FWD.nsa",false);
            PlayCompSfx("qk_char_strogg_ability_drone_start","qk_char_strogg_ability_drone_start_02");
            PlayCompVo("qk_vo_strogginfiltrator_ability_activate_01","qk_vo_strogginfiltrator_ability_activate_02");
            Log("COMPANION ACTION "+companionName+" start");
        } else {
            PlayCompClip("TURRET_START.nsa",false);
            PlayCompSfx("qk_char_engineer_ability_turret_activate_01","qk_char_engineer_ability_turret_activate_02");
            PlayCompVo("qk_vo_terada_ability_activate_01","qk_vo_terada_ability_activate_02");
            Log("COMPANION ACTION "+companionName+" deploy");
        }
        glHost.Invalidate();
    }
    void TriggerCompanionBreak(){
        if(companion==null || compDead) return;
        double now=NowSeconds();
        compDead=true; compDeadUntil=now+2.4; compAction=2; compMoveX=0f; compMoveY=0f; compShotsFired=0;
        foreach(var s in companionSurfaces) s.Visible=false;
        var cc=companion.Center(); float cs=companionScale;
        float cx=cc[0]*cs+companionDx, cy=cc[1]*cs+companionDy, cz=cc[2]*cs+companionDz;
        for(int i=0;i<12;i++){
            float ox=RandR(-0.22f,0.22f), oy=RandR(-0.18f,0.28f), oz=RandR(-0.18f,0.18f);
            AddFlash(cx+ox,cy+oy,cz+oz,RandR(0.25f,0.55f),RandR(0.045f,0.12f),1f,RandR(0.45f,0.85f),RandR(0.08f,0.3f),"explosion");
        }
        if(companionType=="drone"){
            PlayCompSfx("qk_char_strogg_ability_drone_explosion_sfx_01","qk_char_strogg_ability_drone_death_01");
        } else {
            PlayCompSfx("qk_char_engineer_ability_turret_destroy_01","qk_char_engineer_ability_turret_destroy_02");
        }
        Log("COMPANION BREAK "+companionName);
        glHost.Invalidate();
    }
    void TryCompanionShots(double now,int maxShots,float gap){
        if(compShotsFired>=maxShots || now<compNextShot) return;
        bool drone=companionType=="drone";
        compShotsFired++; compNextShot=now+gap;
        var mp=CompanionMuzzlePoint();
        float cr=drone?0.35f:1f, cg=drone?0.85f:0.5f, cb=drone?1f:0.15f;
        AddFlash(mp[0],mp[1],mp[2],0.10f,0.085f,cr,cg,cb,"muzzle");
        AddFlash(mp[0],mp[1],mp[2],0.16f,0.045f,1f,1f,1f,"flash");
        AddBeam(mp[0],mp[1],mp[2],mp[0]+5.5f,mp[1],mp[2],"tracer",0.16f,0.018f,cr,cg,cb);
        // Drone uses its original plasma model; turret's wpn_turret_plaster_shot template is a placeholder box, so use procedural plasma glow for it.
        wProjs.Add(new WFxProj{X=mp[0],Y=mp[1],Z=mp[2],VX=drone?8f:14f,VY=0f,VZ=0f,AX=0,AY=0,AZ=0,Age=0f,Life=drone?0.75f:0.45f,Size=drone?0.05f:0.045f,R=cr,G=cg,B=cb,Kind="plasma",Seed=RandR(0f,10f),Explode=true,ModelName=drone?"wpn_drone_plasma":"",ModelScale=drone?0.30f:0.24f,Spin=drone?260f:0f,Pulse=0.18f,PulseRate=12f,Glow=1f});
        try{
            if(drone){ string[] sn={"qk_char_strogg_ability_drone_shot_01","qk_char_strogg_ability_drone_shot_02","qk_char_strogg_ability_drone_shot_03"}; PlayCompSfx(sn[(compShotsFired-1)%sn.Length]); }
            else { string[] sn={"qk_char_engineer_ability_turret_shot_body_01","qk_char_engineer_ability_turret_shot_body_02","qk_char_engineer_ability_turret_shot_body_03"}; PlayCompSfx(sn[(compShotsFired-1)%sn.Length]); }
        }catch{}
        var ci=System.Globalization.CultureInfo.InvariantCulture;
        Log("COMP SHOT "+companionName+" #"+compShotsFired+" at "+mp[0].ToString("0.##",ci)+","+mp[1].ToString("0.##",ci)+","+mp[2].ToString("0.##",ci));
    }
    void TickCompanionAnim(){
        if(companion==null) return;
        double now=NowSeconds();
        if(compDead){ if(now>=compDeadUntil){ compDead=false; compAction=0; foreach(var s in companionSurfaces) s.Visible=showCompanion; PlayCompClip(companionIdleClip,true); Log("COMPANION RESPAWN "+companionName); } return; }
        if(companionRig==null) return;
        if(compAction==1){
            double el=now-compActionStart;
            if(companionType=="drone"){
                if(el<0.45){ EnsureCompClip("START_FWD.nsa",false); float k=(float)(el/0.45); compMoveX=0.32f*k; compMoveY=0.05f*k; }
                else if(el<1.55){ EnsureCompClip("FWD.nsa",true); compMoveX=0.32f; compMoveY=0.05f; TryCompanionShots(now,3,0.18f); }
                else if(el<1.95){ EnsureCompClip("STOP_FWD.nsa",false); float k=(float)((el-1.55)/0.4); compMoveX=0.32f*(1f-k); compMoveY=0.05f*(1f-k); }
                else { compAction=0; compMoveX=0f; compMoveY=0f; PlayCompClip(companionIdleClip,true); Log("COMPANION ACTION END "+companionName); }
            } else {
                if(el<1.833){ EnsureCompClip("TURRET_START.nsa",false); }
                else if(el<1.833+0.78){ EnsureCompClip("TURRET_SHOOT.nsa",true); TryCompanionShots(now,3,0.17f); }
                else { compAction=0; PlayCompClip(companionIdleClip,true); Log("COMPANION ACTION END "+companionName); }
            }
        }
        if(compClip==null) return;
        compHover=(companionType=="drone" && compAction==0)?0.025f*(float)Math.Sin(now*2.3):0f;
        double el2=now-compClipStart; double fps=Math.Max(1f,compClip.Fps), dur=Math.Max(0.03,compClip.Duration);
        double pos;
        if(compClipLoop) { double e=el2%dur; if(e<0) e=0; pos=e*fps; }
        else pos=Math.Min(Math.Max(0,compClip.SampleCount-1),Math.Max(0,el2*fps));
        bool need=compAction==1 || companionType=="drone" && Math.Abs(now-compLastPose)>0.033 || Math.Abs(pos-compLastPos)>0.02;
        if(need){ compLastPos=pos; compLastPose=now; ApplyCompanionPose((float)pos); glHost.Invalidate(); }
    }
    static string HeroKey(string modelName){
        string n=(modelName??"").Trim().ToLowerInvariant();
        if(n.EndsWith(".tpl", StringComparison.Ordinal)) n=n.Substring(0,n.Length-4);
        if(n.StartsWith("cc_", StringComparison.Ordinal)) n=n.Substring(3);
        else if(n.StartsWith("mm_", StringComparison.Ordinal)) n=n.Substring(3);
        return n;
    }
    string FindQcTpl(string name){
        string root=QcRootDir(); if(string.IsNullOrEmpty(root)) return null;
        foreach(var p in new[]{ Path.Combine(root,"[tpl]",name+".tpl"), Path.Combine(root,name+".tpl") }){
            try{ if(File.Exists(p)) return p; }catch{}
        }
        return null;
    }
    static string AccessorySlot(string item, string rawSlot){
        string n=(item??"").ToLowerInvariant(); string s=(rawSlot??"").ToLowerInvariant();
        if(n.StartsWith("vi_anarki_skate", StringComparison.Ordinal)) return "board";
        if(s=="head") return "head";
        if(s=="hand") return "hand";
        if(s=="back" || n.Contains("belt") || n.Contains("tutu")) return "back";
        return "";
    }
    void GrowBox(ref float[] b, float x, float y, float z){
        if(b==null) b=new[]{x,y,z,x,y,z};
        else { if(x<b[0])b[0]=x; if(y<b[1])b[1]=y; if(z<b[2])b[2]=z; if(x>b[3])b[3]=x; if(y>b[4])b[4]=y; if(z>b[5])b[5]=z; }
    }
    float[] UnionBox(Model m, string pattern){
        float[] b=null;
        foreach(var s in m.Surfaces){
            if(s==null || s.Companion || s.Accessory) continue;
            string nm=s.Name??""; if(!System.Text.RegularExpressions.Regex.IsMatch(nm, pattern, System.Text.RegularExpressions.RegexOptions.IgnoreCase)) continue;
            if(s.RestFlat!=null){ int n=s.RestFlat.Length/3; for(int i=0;i<n;i++) GrowBox(ref b, s.RestFlat[i*3], s.RestFlat[i*3+1], s.RestFlat[i*3+2]); }
            else foreach(var v in s.Verts) GrowBox(ref b, v[0], v[1], v[2]);
        }
        return b;
    }
    float[] BaseBox(Model m){
        float[] b=null;
        foreach(var s in m.Surfaces){
            if(s==null || s.Companion || s.Accessory) continue;
            if(s.RestFlat!=null){ int n=s.RestFlat.Length/3; for(int i=0;i<n;i++) GrowBox(ref b, s.RestFlat[i*3], s.RestFlat[i*3+1], s.RestFlat[i*3+2]); }
            else foreach(var v in s.Verts) GrowBox(ref b, v[0], v[1], v[2]);
        }
        return b;
    }
    float[] HoverboardBox(Model m){
        float[] b=null;
        foreach(var s in m.Surfaces){
            if(s==null || s.Accessory || !s.Hoverboard) continue;
            if(s.RestFlat!=null){ int n=s.RestFlat.Length/3; for(int i=0;i<n;i++) GrowBox(ref b, s.RestFlat[i*3], s.RestFlat[i*3+1], s.RestFlat[i*3+2]); }
            else foreach(var v in s.Verts) GrowBox(ref b, v[0], v[1], v[2]);
        }
        return b;
    }
    int FindRigBone(ChampRig rig, params string[] names){
        if(rig==null || rig.Names==null) return -1;
        foreach(var nm in names){
            for(int i=0;i<rig.N && i<rig.Names.Length;i++) if(string.Equals(rig.Names[i], nm, StringComparison.OrdinalIgnoreCase)) return i;
        }
        return -1;
    }
    void RefreshAccessories(){
        if(accessoriesPanel==null || accessoriesList==null) return;
        fillingAccessories=true;
        accessoriesList.Items.Clear(); accessoryDefs.Clear(); activeAccessorySlot.Clear(); activeAccessorySurfaces.Clear();
        string hero=model!=null?HeroKey(model.Name):"";
        int added=0;
        try{
            string tsv=Path.Combine(FindProjectRoot(),"reports","CUSTOM_ITEM_SCALE_AUDIT.tsv");
            if(!string.IsNullOrEmpty(hero) && File.Exists(tsv)){
                foreach(var line in File.ReadAllLines(tsv)){
                    if(string.IsNullOrEmpty(line)) continue;
                    var c=line.Split('\t'); if(c.Length<10 || c[0]=="hero") continue;
                    if(!string.Equals(c[0],hero,StringComparison.OrdinalIgnoreCase)) continue;
                    string item=c[1]; string slot=AccessorySlot(item,c[2]); if(slot=="") continue;
                    if(string.IsNullOrEmpty(FindQcTpl(item))) continue;
                    float itemMax=0f, finalMax=0f;
                    float.TryParse(c[6], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out itemMax);
                    float.TryParse(c[9], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out finalMax);
                    float sc=(itemMax>0.0001f && finalMax>0.0001f)? finalMax/itemMax : 1f;
                    if(sc<0.005f) sc=0.005f; if(sc>20f) sc=20f;
                    accessoryDefs.Add(new AccessoryDef{Item=item,Slot=slot,Scale=sc});
                    accessoriesList.Items.Add("["+slot+"] "+item,false); added++;
                }
            }
            if(string.Equals(hero,"anarki",StringComparison.OrdinalIgnoreCase) && model!=null){
                string curBoard=DetectHoverboardSkin(model);
                foreach(var bs in new[]{"ch_anarki_01","ch_anarki_04","ch_anarki_05"}){
                    string full=bs+"_hoverboard";
                    accessoryDefs.Add(new AccessoryDef{Item=full,Slot="boardskin",Scale=1f,Kind="boardskin"});
                    accessoriesList.Items.Add("[board-skin] "+bs,false);
                    if(curBoard!=null && curBoard.StartsWith(bs,StringComparison.OrdinalIgnoreCase)) accessoriesList.SetItemChecked(accessoriesList.Items.Count-1,true);
                    added++;
                }
            }
        }catch(Exception ex){ Log("ACC LIST ERR "+ex.Message); }
        fillingAccessories=false;
        bool any=accessoryDefs.Count>0;
        accessoriesPanel.Visible=any; if(any) accessoriesPanel.BringToFront();
        if(miAccessoriesMenu!=null) miAccessoriesMenu.Checked=any;
        Log("ACCESSORIES "+(string.IsNullOrEmpty(hero)?"-":hero)+" items="+added);
    }
    bool LookupAccessoryDef(string item, out AccessoryDef def){
        def=null; string hero=model!=null?HeroKey(model.Name):"";
        if(string.IsNullOrEmpty(hero) || string.IsNullOrEmpty(item)) return false;
        if(string.Equals(hero,"anarki",StringComparison.OrdinalIgnoreCase) && System.Text.RegularExpressions.Regex.IsMatch(item,"^ch_anarki_(01|04|05)_hoverboard$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)){
            def=new AccessoryDef{Item=item,Slot="boardskin",Scale=1f,Kind="boardskin"}; return true;
        }
        try{
            string tsv=Path.Combine(FindProjectRoot(),"reports","CUSTOM_ITEM_SCALE_AUDIT.tsv");
            if(!File.Exists(tsv)) return false;
            foreach(var line in File.ReadAllLines(tsv)){
                if(string.IsNullOrEmpty(line)) continue;
                var c=line.Split('\t'); if(c.Length<10 || c[0]=="hero") continue;
                if(!string.Equals(c[0],hero,StringComparison.OrdinalIgnoreCase) || !string.Equals(c[1],item,StringComparison.OrdinalIgnoreCase)) continue;
                string slot=AccessorySlot(c[1],c[2]); if(slot=="") return false;
                float itemMax=0f, finalMax=0f;
                float.TryParse(c[6], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out itemMax);
                float.TryParse(c[9], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out finalMax);
                float sc=(itemMax>0.0001f && finalMax>0.0001f)? finalMax/itemMax : 1f;
                if(sc<0.005f) sc=0.005f; if(sc>20f) sc=20f;
                def=new AccessoryDef{Item=item,Slot=slot,Scale=sc};
                return true;
            }
        }catch(Exception ex){ Log("ACC LOOKUP ERR "+ex.Message); }
        return false;
    }
    string DetectHoverboardSkin(Model m){
        if(m==null) return null;
        foreach(var s in m.Surfaces){
            if(s==null || s.Accessory || !s.Hoverboard) continue;
            var mt=System.Text.RegularExpressions.Regex.Match(s.TexName??"", "(ch_anarki_\\d+)_hoverboard", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if(mt.Success) return mt.Groups[1].Value.ToLowerInvariant();
        }
        return null;
    }
    string ActiveBoardSkinTexture(){
        if(accessoriesList==null) return null;
        for(int i=0;i<accessoryDefs.Count && i<accessoriesList.Items.Count;i++){
            if(accessoryDefs[i].Kind=="boardskin" && accessoriesList.GetItemChecked(i)) return accessoryDefs[i].Item;
        }
        return null;
    }
    void ApplyHoverboardSkin(string texFull){
        if(model==null || string.IsNullOrEmpty(texFull)) return;
        string dir=QcRootDir(); int applied=0;
        foreach(var s in model.Surfaces){
            bool builtin=s.Hoverboard && !s.Accessory;
            bool ext=s.Accessory && System.Text.RegularExpressions.Regex.IsMatch(s.OriginalTexName??s.TexName??"", "hoverboard", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
            if(!builtin && !ext) continue;
            s.TexName=texFull;
            s.TexId=TryLoadTexture(dir, texFull, texFull);
            s.NormalId=0; s.SpecId=0; s.EmissiveId=0;
            applied++;
        }
        if(applied>0){ ResolveNormals(); Log("BOARD SKIN "+texFull+" surfaces="+applied); }
    }
    void RemoveAccessory(string item){
        if(model==null || string.IsNullOrEmpty(item)) return;
        List<Surface> list;
        if(activeAccessorySurfaces.TryGetValue(item, out list)){
            foreach(var s in list) model.Surfaces.Remove(s);
            activeAccessorySurfaces.Remove(item);
        }
        var slots=new List<string>(); foreach(var kv in activeAccessorySlot) if(string.Equals(kv.Value,item,StringComparison.OrdinalIgnoreCase)) slots.Add(kv.Key);
        foreach(var k in slots) activeAccessorySlot.Remove(k);
        bool boardActive=false; foreach(var kv in activeAccessorySlot) if(kv.Key=="board") boardActive=true;
        if(!boardActive) foreach(var s in model.Surfaces) if(s.Hoverboard && !s.Accessory) s.Visible=true;
        if(champAnim && champClip!=null && champLastPos>=0) ApplyChampFrame((float)champLastPos);
    }
    void AttachAccessory(AccessoryDef def){
        if(model==null || model.Rig==null || def==null) return;
        string tpl=FindQcTpl(def.Item); if(string.IsNullOrEmpty(tpl)){ Log("ACC missing tpl "+def.Item); return; }
        string qcm=ConvertTplToQcm1(tpl,false);
        var im=LoadQcm1(qcm);
        float[] ib=null;
        foreach(var s in im.Surfaces) foreach(var v in s.Verts){
            if(ib==null) ib=new[]{v[0],v[1],v[2],v[0],v[1],v[2]};
            else { if(v[0]<ib[0])ib[0]=v[0]; if(v[1]<ib[1])ib[1]=v[1]; if(v[2]<ib[2])ib[2]=v[2]; if(v[0]>ib[3])ib[3]=v[0]; if(v[1]>ib[4])ib[4]=v[1]; if(v[2]>ib[5])ib[5]=v[2]; }
        }
        if(ib==null) return;
        float icx=(ib[0]+ib[3])*0.5f, icy=(ib[1]+ib[4])*0.5f, icz=(ib[2]+ib[5])*0.5f;
        float ih=ib[4]-ib[1], id=ib[5]-ib[2];
        string il=def.Item.ToLowerInvariant();
        string anchor="back"; string[] bones;
        if(def.Slot=="head"){ anchor="head"; bones=new[]{"HEAD","phy_bone","NECK"}; }
        else if(def.Slot=="hand"){
            bool left=System.Text.RegularExpressions.Regex.IsMatch(il,"shield|sword|knife|chainsaw");
            anchor=left?"handL":"handR"; bones=left?new[]{"HANDL","forearm_L","ARM2L"}:new[]{"HANDR","forearm_R","ARM2R"};
        } else if(def.Slot=="board"){ anchor="board"; bones=new[]{"board","ROOT","CENTRE"}; }
        else if(il.Contains("belt") || il.Contains("tutu")){ anchor="centre"; bones=new[]{"CENTRE","BACKdown","ROOT"}; }
        else if(il.Contains("chandelier")){ anchor="back"; bones=new[]{"BACKmiddle","BACKup","CHEST"}; }
        else { anchor="back"; bones=new[]{"BACKup","BACKmiddle","CHEST"}; }
        int bone=FindRigBone(model.Rig,bones); if(bone<0) bone=0;
        string boneName=(model.Rig.Names!=null && bone<model.Rig.Names.Length)?model.Rig.Names[bone]:bones[0];
        float cs=def.Scale;
        float[] baseBox=BaseBox(model);
        float[] torso=UnionBox(model,"torso|body|chest"); if(torso==null) torso=baseBox;
        float[] head=UnionBox(model,"head|hair|helm|face|mask"); if(head==null) head=baseBox;
        float[] legs=UnionBox(model,"leg"); if(legs==null) legs=baseBox;
        if(torso==null || head==null || legs==null) return;
        float tx,ty,tz;
        if(anchor=="head"){
            float hh=Math.Max(0.01f,head[4]-head[1]), hd=Math.Max(0.01f,head[5]-head[2]);
            tx=(head[0]+head[3])*0.5f; ty=(head[1]+head[4])*0.5f; tz=(head[2]+head[5])*0.5f;
            if(System.Text.RegularExpressions.Regex.IsMatch(il,"mask|visor|digitalface|rebreather|catmask|dollface")){ tz+=hd*0.22f; ty+=hh*0.02f; }
            else ty=head[4]-hh*0.05f;
        } else if(anchor=="handL" || anchor=="handR"){
            var w=model.Rig.World[bone]; tx=w[3]; ty=w[7]; tz=w[11];
        } else if(anchor=="board"){
            float[] hb=HoverboardBox(model);
            if(hb!=null){ tx=(hb[0]+hb[3])*0.5f; ty=(hb[1]+hb[4])*0.5f; tz=(hb[2]+hb[5])*0.5f; }
            else { tx=(legs[0]+legs[3])*0.5f; ty=legs[1]-ih*cs*0.5f; tz=(legs[2]+legs[5])*0.5f; }
        } else if(anchor=="centre"){
            float th=Math.Max(0.01f,torso[4]-torso[1]);
            tx=(torso[0]+torso[3])*0.5f; ty=torso[1]+0.25f*th; tz=(torso[2]+torso[5])*0.5f;
        } else {
            float td=Math.Max(0.01f,torso[5]-torso[2]);
            tx=(torso[0]+torso[3])*0.5f; ty=(torso[1]+torso[4])*0.5f; tz=torso[2]-0.05f*td-id*cs*0.15f;
        }
        float dx=tx-cs*icx, dy=ty-cs*icy, dz=tz-cs*icz;
        string dir=Path.GetDirectoryName(tpl);
        var added=new List<Surface>();
        var hp=HeadBindPivot(model);
        foreach(var s in im.Surfaces){
            int nv=s.Verts.Count;
            s.RestFlat=new float[nv*3]; s.VBone=new byte[nv*4]; s.VWeight=new byte[nv*4];
            for(int i=0;i<nv;i++){
                var v=s.Verts[i]; float px=v[0]*cs+dx, py=v[1]*cs+dy, pz=v[2]*cs+dz;
                s.Verts[i]=new[]{px,py,pz};
                s.RestFlat[i*3]=px; s.RestFlat[i*3+1]=py; s.RestFlat[i*3+2]=pz;
                s.VBone[i*4]=(byte)Math.Max(0,Math.Min(255,bone)); s.VWeight[i*4]=255;
            }
            s.Accessory=true; s.Companion=false; s.Role="body"; s.HitOnly=false; s.AnimType=""; s.Visible=true;
            if(string.IsNullOrEmpty(s.OriginalTexName)) s.OriginalTexName=s.TexName;
            s.TexId=TryLoadTexture(dir,s.TexName,s.Name); s.OriginalTexId=s.TexId;
            s.ComputeNormals();
            if(s.IsHair) ComputeHairSwaySurface(s,hp[0],hp[1],hp[2]);
            model.Surfaces.Add(s); added.Add(s);
        }
        if(def.Slot=="board"){
            foreach(var s in model.Surfaces) if(s.Hoverboard && !s.Accessory) s.Visible=false;
            string bt=ActiveBoardSkinTexture(); if(!string.IsNullOrEmpty(bt)) ApplyHoverboardSkin(bt);
        }
        activeAccessorySurfaces[def.Item]=added; activeAccessorySlot[def.Slot]=def.Item;
        if(champAnim && champClip!=null) ApplyChampFrame((float)(champLastPos>=0?champLastPos:0));
        var ci=System.Globalization.CultureInfo.InvariantCulture;
        Log("ACCESSORY "+def.Item+" slot="+def.Slot+" bone="+boneName+" scale="+cs.ToString("0.###",ci)+" target="+tx.ToString("0.##",ci)+","+ty.ToString("0.##",ci)+","+tz.ToString("0.##",ci)+" surfaces="+added.Count);
    }
    void ToggleAccessory(int idx, bool on){
        if(model==null || idx<0 || idx>=accessoryDefs.Count) return;
        var def=accessoryDefs[idx];
        try{
            if(def.Kind=="boardskin"){
                if(!on) return;
                for(int i=0;i<accessoryDefs.Count;i++){
                    if(i==idx || accessoryDefs[i].Kind!="boardskin") continue;
                    if(accessoriesList.GetItemChecked(i)){ fillingAccessories=true; accessoriesList.SetItemChecked(i,false); fillingAccessories=false; }
                }
                ApplyHoverboardSkin(def.Item);
                FillDetails(); glHost.Invalidate();
                return;
            }
            if(on){
                string prev;
                if(activeAccessorySlot.TryGetValue(def.Slot,out prev) && !string.Equals(prev,def.Item,StringComparison.OrdinalIgnoreCase)){
                    RemoveAccessory(prev);
                    for(int i=0;i<accessoryDefs.Count;i++) if(string.Equals(accessoryDefs[i].Item,prev,StringComparison.OrdinalIgnoreCase)){
                        fillingAccessories=true; accessoriesList.SetItemChecked(i,false); fillingAccessories=false; break;
                    }
                }
                if(!activeAccessorySurfaces.ContainsKey(def.Item)) AttachAccessory(def);
            } else RemoveAccessory(def.Item);
            model.CalcBounds();
        }catch(Exception ex){ Log("ACC ERR "+def.Item+" "+ex.Message); }
        FillDetails(); glHost.Invalidate();
    }
    static string SanitizeFileToken(string s){ if(string.IsNullOrEmpty(s)) return ""; foreach(var c in Path.GetInvalidFileNameChars()) s=s.Replace(c,'_'); return s; }
    string ConvertTplToQcm1(string tplPath, bool applySkin = true){
        var node = "node"; var nodeExe = Path.Combine(exeDir, "app", "node", "node.exe"); if(File.Exists(nodeExe)) node = nodeExe;
        string script = null;
        foreach(var c in new []{ Path.Combine(exeDir,"app","scripts","tpl-to-qcm1.mjs"), Path.Combine(exeDir,"scripts","tpl-to-qcm1.mjs"), Path.Combine(exeDir,"..","..","scripts","tpl-to-qcm1.mjs"), @"D:\prj\qlive\scripts\tpl-to-qcm1.mjs" }){ var full=Path.GetFullPath(c); if(File.Exists(full)){ script=full; break; } }
        if(script==null) throw new Exception("tpl-to-qcm1.mjs not found");
        var outDir = Path.Combine(Path.GetTempPath(), "modelviewer_native"); Directory.CreateDirectory(outDir);
        string activeSkin = applySkin ? currentSkin : "";
        var skinTag = string.IsNullOrEmpty(activeSkin) ? "" : ("__" + SanitizeFileToken(activeSkin));
        var outPath = Path.Combine(outDir, Path.GetFileNameWithoutExtension(tplPath) + skinTag + ".qcm1");
        var skinArg = string.IsNullOrEmpty(activeSkin) ? "" : (" --skin \""+activeSkin.Replace("\"","")+"\"");
        var psi = new ProcessStartInfo(node, "\""+script+"\" \""+tplPath+"\" --out \""+outPath+"\"" + skinArg);
        psi.WorkingDirectory = Path.GetDirectoryName(script) != null ? Path.GetFullPath(Path.Combine(Path.GetDirectoryName(script), "..")) : exeDir;
        psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
        var p=Process.Start(psi); var so=p.StandardOutput.ReadToEnd(); var se=p.StandardError.ReadToEnd(); p.WaitForExit();
        if(p.ExitCode!=0) throw new Exception("TPL convert failed: "+se+" "+so);
        return outPath;
    }
    static string CStr(byte[] b, int off, int max){ int e=off; while(e<off+max && e<b.Length && b[e]!=0) e++; return Encoding.ASCII.GetString(b,off,e-off); }
    static int I32(byte[] b,int o){ return BitConverter.ToInt32(b,o); }
    static uint U32(byte[] b,int o){ return BitConverter.ToUInt32(b,o); }
    static short I16(byte[] b,int o){ return BitConverter.ToInt16(b,o); }
    static float F32(byte[] b,int o){ return BitConverter.ToSingle(b,o); }
    bool IsRawQlMd3Path(string path){
        try{
            string low=path.ToLowerInvariant();
            if(low.Contains("\\ql-original\\") || low.Contains("/ql-original/") || low.Contains("\\models\\players\\") || low.Contains("/models/players/")) return true;
            string dir=Path.GetDirectoryName(path); if(string.IsNullOrEmpty(dir)) return false;
            foreach(var f in new[]{"head_1.md3","upper_1.md3","lower_1.md3"}) if(File.Exists(Path.Combine(dir,f))) return true;
            foreach(var sk in Directory.GetFiles(dir,"*.skin")){ try{ var t=File.ReadAllText(sk).ToLowerInvariant(); if(t.Contains("models/players/") || t.Contains("models\\players\\")) return true; }catch{} }
        }catch{}
        return false;
    }
    Model LoadMd3(string path, bool flipV=false){
        var b=File.ReadAllBytes(path);
        if(b.Length < 108) throw new Exception("MD3 too small");
        if(Encoding.ASCII.GetString(b,0,4)!="IDP3") throw new Exception("Not MD3: " + Encoding.ASCII.GetString(b,0,4));
        int version = I32(b,4);
        int nFramesModel = I32(b,76); // MD3 header numFrames
        int nSurfs=I32(b,84);
        int ofsSurfs=I32(b,100);
        Log("MD3 open " + path + " ver=" + version + " frames=" + nFramesModel + " surfs=" + nSurfs + " ofsSurfs=" + ofsSurfs + " size=" + b.Length);
        var m=new Model();
        int so=ofsSurfs;
        for(int si=0; si<nSurfs; si++){
            if(so+108 > b.Length) break;
            var srf=new Surface();
            srf.Name=CStr(b,so+4,64);
            int nFrames=I32(b,so+72);
            int nShaders=I32(b,so+76);
            int nVerts=I32(b,so+80);
            int nTris=I32(b,so+84);
            int ofsTris=I32(b,so+88);
            int ofsShaders=I32(b,so+92);
            int ofsSt=I32(b,so+96);
            int ofsXyz=I32(b,so+100);
            int ofsEnd=I32(b,so+104);
            if(nShaders>0 && ofsShaders>0) srf.TexName = CStr(b, so+ofsShaders, 64);
            srf.IsHair=IsHairSurfaceName((srf.Name??"")+" "+(srf.TexName??""));

            // load all frames
            int frameCount = Math.Max(1, nFrames);
            for(int f=0; f<frameCount; f++){
                var frameVerts = new float[nVerts][];
                for(int i=0;i<nVerts;i++){
                    int vo = so + ofsXyz + (f*nVerts + i)*8;
                    int st = so + ofsSt + i*8;
                    if(vo+6 > b.Length){ frameVerts[i]=new float[]{0,0,0}; continue; }
                    float x = I16(b,vo) / 64f;
                    float y = I16(b,vo+2) / 64f;
                    float z = I16(b,vo+4) / 64f;
                    frameVerts[i]=new float[]{ x, y, z };
                    if(f==0){
                        if(st+8 <= b.Length) srf.UVs.Add(new[]{ F32(b,st), flipV ? (1f-F32(b,st+4)) : F32(b,st+4) });
                        else srf.UVs.Add(new[]{0f,0f});
                    }
                }
                srf.Frames.Add(frameVerts);
            }
            if(srf.Frames.Count>0) srf.Verts = new List<float[]>(srf.Frames[0]);

            for(int i=0;i<nTris;i++){
                int to = so + ofsTris + i*12;
                if(to+12 > b.Length) break;
                int a = I32(b,to);
                int bb = I32(b,to+4);
                int c = I32(b,to+8);
                srf.Tris.Add(new[]{ a, bb, c });
            }
            // MD3 stores lat/long encoded normals; use them instead of recomputing flat normals.
            bool hasStored=false;
            if(nVerts>0 && ofsXyz>=0){
                srf.Normals.Clear();
                for(int i=0;i<nVerts;i++){
                    int vo=so+ofsXyz+i*8;
                    if(vo+8>b.Length){ srf.Normals.Add(new[]{0f,1f,0f}); continue; }
                    int nv=((int)(byte)b[vo+6])|(((int)(byte)b[vo+7])<<8);
                    float lat=(nv&0xff)*(float)(2.0*Math.PI/255.0);
                    float lng=((nv>>8)&0xff)*(float)(2.0*Math.PI/255.0);
                    float sl=(float)Math.Sin(lng);
                    float nx=(float)(Math.Cos(lat)*sl), ny=(float)(Math.Sin(lat)*sl), nz=(float)Math.Cos(lng);
                    if(nx*nx+ny*ny+nz*nz>0.01f) hasStored=true;
                    srf.Normals.Add(new[]{nx,ny,nz});
                }
            }
            if(!hasStored) srf.ComputeNormals();
            Log("MD3 surf " + si + " name=" + srf.Name + " frames=" + srf.Frames.Count + " verts=" + nVerts + " tris=" + srf.Tris.Count + " tex=" + srf.TexName);
            m.Surfaces.Add(srf);
            if(ofsEnd <= 0) break;
            so += ofsEnd;
        }
        m.FrameCount = m.Surfaces.Count>0 ? m.Surfaces.Max(s=>s.Frames.Count) : 1;
        m.CurrentFrame = 0;
        m.CalcBounds();
        try{
            int nTags=I32(b,80), ofsTags=I32(b,96);
            m.FrameTags.Clear();
            if(nTags>0 && ofsTags>0 && nFramesModel>0){
                for(int f=0; f<nFramesModel; f++){
                    var fdict=new Dictionary<string,float[]>(StringComparer.OrdinalIgnoreCase);
                    for(int ti=0; ti<nTags; ti++){
                        int o=ofsTags+(f*nTags+ti)*112; if(o+112>b.Length) break;
                        string tn=CStr(b,o,64);
                        float ox=F32(b,o+64), oy=F32(b,o+68), oz=F32(b,o+72);
                        float a0=F32(b,o+76),a1=F32(b,o+80),a2=F32(b,o+84),a3=F32(b,o+88),a4=F32(b,o+92),a5=F32(b,o+96),a6=F32(b,o+100),a7=F32(b,o+104),a8=F32(b,o+108);
                        // MD3 tag axis rows are basis vectors (row-vector p*axis; Q3/QL semantics):
                        // row0=local X dir, row1=local Y dir, row2=local Z dir. Convert to column-vector matrix (transpose) for QlXform.
                        fdict[tn]=new float[]{a0,a3,a6,ox, a1,a4,a7,oy, a2,a5,a8,oz, 0,0,0,1};
                        if(f==0){
                            var org=new float[]{ ox, oy, oz };
                            if(tn=="tag_flash") m.TagFlash=org;
                            else if(tn=="tag_weapon") m.TagWeapon=org;
                        }
                    }
                    m.FrameTags.Add(fdict);
                }
                Log("MD3 tags frames="+m.FrameTags.Count+" tagsPerFrame="+nTags+" flash="+(m.TagFlash!=null?"yes":"no")+" weapon="+(m.TagWeapon!=null?"yes":"no"));
            }
        }catch{}
        Log("MD3 bounds " + m.MinX + "," + m.MinY + "," + m.MinZ + " -> " + m.MaxX + "," + m.MaxY + "," + m.MaxZ + " r=" + m.Radius() + " frames=" + m.FrameCount);
        return m;
    }
    static float[] QMul(float[] a,float[] b){
        return new[]{
            a[3]*b[0]+a[0]*b[3]+a[1]*b[2]-a[2]*b[1],
            a[3]*b[1]-a[0]*b[2]+a[1]*b[3]+a[2]*b[0],
            a[3]*b[2]+a[0]*b[1]-a[1]*b[0]+a[2]*b[3],
            a[3]*b[3]-a[0]*b[0]-a[1]*b[1]-a[2]*b[2]
        };
    }
    static float[] MatTR(float[] q,float x,float y,float z){
        float qx=q[0],qy=q[1],qz=q[2],qw=q[3];
        float xx=qx*qx,yy=qy*qy,zz=qz*qz,xy=qx*qy,xz=qx*qz,yz=qy*qz,wx=qw*qx,wy=qw*qy,wz=qw*qz;
        return new float[]{
            1-2*(yy+zz), 2*(xy-wz), 2*(xz+wy), x,
            2*(xy+wz), 1-2*(xx+zz), 2*(yz-wx), y,
            2*(xz-wy), 2*(yz+wx), 1-2*(xx+yy), z,
            0,0,0,1
        };
    }
    static float[] MMul(float[] a,float[] b){
        var o=new float[16];
        for(int r=0;r<4;r++) for(int c=0;c<4;c++){
            float s=0; for(int k=0;k<4;k++) s+=a[r*4+k]*b[k*4+c];
            o[r*4+c]=s;
        }
        return o;
    }
    static float[] MRigidInv(float[] m){
        var o=new float[16];
        for(int r=0;r<3;r++) for(int c=0;c<3;c++) o[r*4+c]=m[c*4+r];
        float tx=m[3],ty=m[7],tz=m[11];
        o[3]=-(o[0]*tx+o[1]*ty+o[2]*tz);
        o[7]=-(o[4]*tx+o[5]*ty+o[6]*tz);
        o[11]=-(o[8]*tx+o[9]*ty+o[10]*tz);
        o[15]=1f;
        return o;
    }
    ChampRig BuildChampRig(string json){
        try{
            var root=MiniJson.AsDict(MiniJson.Parse(json)); if(root==null) return null;
            var pL=MiniJson.AsList(root.ContainsKey("p")?root["p"]:null);
            var tL=MiniJson.AsList(root.ContainsKey("t")?root["t"]:null);
            var qL=MiniJson.AsList(root.ContainsKey("q")?root["q"]:null);
            if(pL==null||tL==null||qL==null||pL.Count==0) return null;
            var rig=new ChampRig(); rig.Token=MiniJson.StrVal(root,"token",""); rig.N=pL.Count;
            var nmL=MiniJson.AsList(root.ContainsKey("names")?root["names"]:null);
            if(nmL!=null){ rig.Names=new string[rig.N]; for(int i=0;i<rig.N && i<nmL.Count;i++) rig.Names[i]=Convert.ToString(nmL[i]); }
            rig.Parent=new int[rig.N]; rig.Pos=new float[rig.N*3]; rig.BindQ=new float[rig.N*4]; rig.Skip=new bool[rig.N];
            for(int i=0;i<rig.N;i++) rig.Parent[i]=Convert.ToInt32(pL[i]);
            for(int i=0;i<rig.N*3 && i<tL.Count;i++) rig.Pos[i]=(float)Convert.ToDouble(tL[i]);
            for(int i=0;i<rig.N*4 && i<qL.Count;i++) rig.BindQ[i]=(float)Convert.ToDouble(qL[i]);
            var skL=MiniJson.AsList(root.ContainsKey("skip")?root["skip"]:null);
            if(skL!=null) foreach(var v in skL){ int ix=Convert.ToInt32(v); if(ix>=0 && ix<rig.N) rig.Skip[ix]=true; }
            return rig;
        }catch(Exception ex){ Log("RIG PARSE ERR "+ex.Message); return null; }
    }
    void PrepareRigBind(ChampRig rig){
        for(int i=0;i<rig.N;i++){
            var q=new float[]{rig.BindQ[i*4],rig.BindQ[i*4+1],rig.BindQ[i*4+2],rig.BindQ[i*4+3]};
            var local=MatTR(q,rig.Pos[i*3],rig.Pos[i*3+1],rig.Pos[i*3+2]);
            int p=rig.Parent[i];
            rig.World[i]=(p>=0 && p<rig.N && rig.World[p]!=null)?MMul(rig.World[p],local):local;
        }
        for(int i=0;i<rig.N;i++) rig.BindInv[i]=MRigidInv(rig.World[i]);
    }
    Model LoadQcm1(string path){
        var b=File.ReadAllBytes(path); if(Encoding.ASCII.GetString(b,0,4)!="QCM1") throw new Exception("Not QCM1");
        int metaLen=I32(b,4), indexCount=I32(b,8), vertexCount=I32(b,12);
        string metaJson = Encoding.UTF8.GetString(b,16,metaLen);
        float scale = ParseJsonFloat(metaJson, "scale", 1f/512f);
        int off=16+metaLen;
        var pos=new float[vertexCount*3];
        for(int i=0;i<vertexCount*3;i++) pos[i]=BitConverter.ToInt16(b, off+i*2)*scale;
        off += vertexCount*6;
        var uv=new float[vertexCount*2];
        for(int i=0;i<vertexCount;i++){ uv[i*2]=BitConverter.ToInt16(b,off+i*4)/32767f; uv[i*2+1]=1f-BitConverter.ToInt16(b,off+i*4+2)/32767f; }
        off += vertexCount*4;
        int maxIdx=(b.Length-off)/4; if(indexCount>maxIdx){ Log("QCM1 TRUNC indices "+(indexCount-maxIdx)+" "+path); indexCount=maxIdx; }
        var indices=new int[indexCount]; for(int i=0;i<indexCount;i++) indices[i]=I32(b,off+i*4);
        ChampRig rig=null; byte[] rigBones=null; byte[] rigWeights=null;
        string rigJson=ExtractJsonObject(metaJson,"rig");
        if(!string.IsNullOrEmpty(rigJson)){
            rig=BuildChampRig(rigJson);
            if(rig!=null){
                int rigOff=off+indexCount*4;
                if(metaJson.IndexOf("\"skin\"",StringComparison.Ordinal)>=0) rigOff+=vertexCount*8;
                if(rigOff+vertexCount*8<=b.Length){
                    rigBones=new byte[vertexCount*4]; Buffer.BlockCopy(b,rigOff,rigBones,0,vertexCount*4);
                    rigWeights=new byte[vertexCount*4]; Buffer.BlockCopy(b,rigOff+vertexCount*4,rigWeights,0,vertexCount*4);
                }
                else { rig=null; }
            }
        }
        if(rig!=null){ rig.World=new float[rig.N][]; rig.BindInv=new float[rig.N][]; PrepareRigBind(rig); }
        var m=new Model();
        m.Rig=rig;
        var subs = ParseSubmeshes(metaJson);
        if(subs.Count==0) subs.Add(new SubInfo{texture=m.Name,vOff=0,vCount=vertexCount,iOff=0,iCount=indexCount});
        foreach(var sm in subs){
            var srf=new Surface(); srf.Name=sm.texture; srf.MaterialName=sm.materialName??""; srf.TexName=string.IsNullOrEmpty(sm.albedo)?sm.texture:sm.albedo;
            srf.IsHair=IsHairSurfaceName((srf.Name??"")+" "+(srf.TexName??""));
            for(int i=0;i<sm.vCount;i++){ int src=sm.vOff+i; srf.Verts.Add(new[]{pos[src*3],pos[src*3+1],pos[src*3+2]}); srf.UVs.Add(new[]{uv[src*2],uv[src*2+1]}); }
            if(rig!=null && rigBones!=null){
                srf.RestFlat=new float[sm.vCount*3]; srf.VBone=new byte[sm.vCount*4]; srf.VWeight=new byte[sm.vCount*4];
                for(int i=0;i<sm.vCount;i++){
                    int src=sm.vOff+i;
                    srf.RestFlat[i*3]=pos[src*3]; srf.RestFlat[i*3+1]=pos[src*3+1]; srf.RestFlat[i*3+2]=pos[src*3+2];
                    for(int k=0;k<4;k++){
                        srf.VBone[i*4+k]=(src>=0 && src*4+k<rigBones.Length)?rigBones[src*4+k]:(byte)0;
                        srf.VWeight[i*4+k]=(src>=0 && src*4+k<rigWeights.Length)?rigWeights[src*4+k]:(byte)0;
                    }
                }
            }
            for(int i=0;i+2<sm.iCount;i+=3){ int a=indices[sm.iOff+i]-sm.vOff; int c=indices[sm.iOff+i+1]-sm.vOff; int d=indices[sm.iOff+i+2]-sm.vOff; if(a>=0&&c>=0&&d>=0&&a<sm.vCount&&c<sm.vCount&&d<sm.vCount) srf.Tris.Add(new[]{a,c,d}); }
            srf.ComputeNormals();
            // material map hints from QCM1 meta (per-surface, original names)
            if(!string.IsNullOrEmpty(sm.normal)){ srf.NormalName = sm.normal; srf.MetaNormal = sm.normal; }
            if(!string.IsNullOrEmpty(sm.spec)){ srf.SpecName = sm.spec; srf.MetaSpec = sm.spec; }
            if(!string.IsNullOrEmpty(sm.emissive)){ srf.EmissiveName = sm.emissive; srf.MetaEmissive = sm.emissive; }
            if(sm.tint!=null && sm.tint.Length>=3) srf.Tint = new float[]{ sm.tint[0], sm.tint[1], sm.tint[2], sm.tint.Length>3?sm.tint[3]:1f };
            srf.UvTileU = sm.uvTileU>0f ? sm.uvTileU : 1f; srf.UvTileV = sm.uvTileV>0f ? sm.uvTileV : 1f;
            if(sm.normalScale>0) srf.NormalScale = sm.normalScale;
            if(sm.emissiveTint!=null && sm.emissiveTint.Length>=3) srf.EmissiveTint = new float[]{ sm.emissiveTint[0], sm.emissiveTint[1], sm.emissiveTint[2], sm.emissiveTint.Length>3?sm.emissiveTint[3]:1f };
            srf.Role = sm.role; srf.HitOnly = sm.hitOnly;
            srf.AnimType = sm.animType; srf.AnimAxis = sm.animAxis;
            srf.AnimCx = sm.animCx; srf.AnimCy = sm.animCy; srf.AnimCz = sm.animCz;
            srf.AnimSpeed = sm.animSpeed; srf.AnimAmp = sm.animAmp; srf.AnimPhase = sm.animPhase;
            srf.AnimDu = sm.animDu; srf.AnimDv = sm.animDv;
            srf.AnimAx = sm.animAx; srf.AnimAy = sm.animAy; srf.AnimAz = sm.animAz;
            m.Surfaces.Add(srf);
        }
        try{
            string fj = ExtractJsonObject(metaJson,"fire");
            if(!string.IsNullOrEmpty(fj)){
                int fa = ParseJsonInt(fj,"axis"); int fd = ParseJsonInt(fj,"dir");
                var fm = ParseJsonFloatArray(fj,"muzzle");
                if(fa>=0 && fa<3 && fm!=null && fm.Length>=3){ m.FireAxis=fa; m.FireDir=(fd>=0?1:-1); m.FireMuzzle=new float[]{fm[0],fm[1],fm[2]}; }
            }
        }catch{}
        try{
            string aj = ExtractAnimObject(metaJson);
            if(!string.IsNullOrEmpty(aj)){
                var ad = BuildAnimData(aj);
                if(ad!=null){
                    ad.Prepare();
                    m.Anim = ad;
                    for(int i=0;i<m.Surfaces.Count && i<ad.SubNodes.Length;i++) m.Surfaces[i].AnimNode = ad.SubNodes[i];
                    Log("ANIM parsed clips="+ad.Clips.Count+" objs="+ad.Objs.Count+" nodes="+ad.Nodes.Count+" frames="+ad.Frames);
                }
            }
        }catch(Exception ex){ Log("ANIM PARSE ERR "+ex.Message); }
        return m;
    }
    static string ExtractAnimObject(string json){
        try{
            int pos=0;
            while(true){
                int i=json.IndexOf("\"anim\"", pos, StringComparison.Ordinal); if(i<0) return "";
                int c=json.IndexOf(':', i+6); if(c<0) return "";
                int p=SkipWs(json,c+1); if(p<json.Length && json[p]=='{'){ int depth=0; for(int x=p;x<json.Length;x++){ if(json[x]=='{') depth++; else if(json[x]=='}'){ depth--; if(depth==0) return json.Substring(p,x-p+1); } } return ""; }
                pos=i+6;
            }
        }catch{ return ""; }
    }
    static AnimData BuildAnimData(string json){
        var root = MiniJson.AsDict(MiniJson.Parse(json)); if(root==null) return null;
        var ad = new AnimData();
        ad.Frames = MiniJson.Int(root, "frames", 0);
        ad.UnitScale = MiniJson.Num(root, "u", 1f);
        var clips = MiniJson.AsList(root.ContainsKey("clips") ? root["clips"] : null);
        if(clips!=null) foreach(var ci in clips){ var cd=MiniJson.AsDict(ci); if(cd==null) continue; var c=new AnimClip(); c.Name=MiniJson.StrVal(cd,"n",""); c.Start=MiniJson.Num(cd,"s",0); c.End=MiniJson.Num(cd,"e",0); c.Len=MiniJson.Num(cd,"l",0); c.Time=MiniJson.Num(cd,"t",0); if(!string.IsNullOrEmpty(c.Name)) ad.Clips.Add(c); }
        var objs = MiniJson.AsList(root.ContainsKey("objs") ? root["objs"] : null);
        if(objs!=null) foreach(var oi in objs){ var od=MiniJson.AsDict(oi); if(od==null) continue; var o=new AnimObject();
            var t=MiniJson.Floats(od.ContainsKey("t")?od["t"]:null); if(t!=null && t.Length>=3) o.T=t;
            var r=MiniJson.Floats(od.ContainsKey("r")?od["r"]:null); if(r!=null && r.Length>=4) o.R=r;
            var s=MiniJson.Floats(od.ContainsKey("s")?od["s"]:null); if(s!=null && s.Length>=3) o.S=s;
            o.PT=MiniJson.Floats(od.ContainsKey("pt")?od["pt"]:null); o.PR=MiniJson.Floats(od.ContainsKey("pr")?od["pr"]:null); o.PS=MiniJson.Floats(od.ContainsKey("ps")?od["ps"]:null);
            o.V=MiniJson.Num(od,"v",1); o.PV=MiniJson.Floats(od.ContainsKey("pv")?od["pv"]:null);
            ad.Objs.Add(o); }
        var nodes = MiniJson.AsList(root.ContainsKey("nodes") ? root["nodes"] : null);
        if(nodes!=null) foreach(var ni in nodes){ var nd=MiniJson.AsDict(ni); if(nd==null) continue; var n=new AnimNodeData(); n.Parent=MiniJson.Int(nd,"p",-1); n.Obj=MiniJson.Int(nd,"a",-1); var b=MiniJson.Floats(nd.ContainsKey("b")?nd["b"]:null); if(b!=null && b.Length>=16) n.Bind=b; ad.Nodes.Add(n); }
        var subNodes = MiniJson.AsList(root.ContainsKey("subNodes") ? root["subNodes"] : null);
        if(subNodes!=null){ var arr=new int[subNodes.Count]; for(int i=0;i<subNodes.Count;i++){ arr[i]=(subNodes[i] is double)?(int)Math.Round((double)subNodes[i]):-1; } ad.SubNodes=arr; }
        if(ad.Clips.Count==0 || ad.Nodes.Count==0) return null;
        return ad;
    }
    class SubInfo { public string texture=""; public string materialName=""; public int vOff,vCount,iOff,iCount; public string albedo=""; public string normal=""; public string spec=""; public string emissive=""; public float[] tint=null; public float normalScale=1f; public float[] emissiveTint=null;
        public string role="body"; public bool hitOnly=false; public string animType="", animAxis=""; public float animCx=0, animCy=0, animCz=0, animSpeed=0, animAmp=0, animPhase=0, animDu=0, animDv=0, animAx=0, animAy=1, animAz=0; public float uvTileU=1f, uvTileV=1f; }
    static bool ParseJsonBool(string json,string key,bool def=false){ try{ if(string.IsNullOrEmpty(json)) return def; var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return def; int c=json.IndexOf(':',i); if(c<0) return def; int p=SkipWs(json,c+1); if(p>=json.Length) return def; if(string.CompareOrdinal(json,p,"true",0,4)==0) return true; if(string.CompareOrdinal(json,p,"false",0,5)==0) return false; return def; }catch{ return def; } }
    static int SkipWs(string s,int p){ while(p<s.Length && (s[p]==' '||s[p]=='\t'||s[p]=='\r'||s[p]=='\n')) p++; return p; }
    static float ParseJsonFloat(string json,string key,float def){ try{ var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return def; int c=json.IndexOf(':',i); if(c<0) return def; int p=SkipWs(json,c+1); int j=p; while(j<json.Length && " -+0123456789.eE".IndexOf(json[j])>=0) j++; float v; if(j>p && float.TryParse(json.Substring(p,j-p).Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) return v; }catch{} return def; }
    static string ExtractJsonObject(string json,string key){ try{ var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return ""; int c=json.IndexOf(':',i); if(c<0) return ""; int p=json.IndexOf('{',c); if(p<0) return ""; int depth=0; for(int x=p;x<json.Length;x++){ if(json[x]=='{') depth++; else if(json[x]=='}'){ depth--; if(depth==0) return json.Substring(p,x-p+1); } } }catch{} return ""; }
    static List<SubInfo> ParseSubmeshes(string json){ var list=new List<SubInfo>(); try{ int arr=json.IndexOf("\"submeshes\""); if(arr<0) return list; arr=json.IndexOf('[',arr); if(arr<0) return list; int depth=0; int end=arr; for(int i=arr;i<json.Length;i++){ if(json[i]=='[')depth++; if(json[i]==']'){depth--; if(depth==0){end=i; break;} } } string a=json.Substring(arr,end-arr+1); int pos=0; while(true){ int o=a.IndexOf('{',pos); if(o<0) break; int depthObj=0; int c=o; for(int i=o;i<a.Length;i++){ if(a[i]=='{') depthObj++; else if(a[i]=='}'){ depthObj--; if(depthObj==0){ c=i; break; } } } if(c<=o) break; string obj=a.Substring(o,c-o+1); var sm=new SubInfo(); sm.texture = ParseJsonString(obj,"texture"); if(string.IsNullOrEmpty(sm.texture)) sm.texture=ParseJsonString(obj,"material"); sm.materialName=ParseJsonString(obj,"materialName"); sm.vOff=ParseJsonInt(obj,"vOff"); sm.vCount=ParseJsonInt(obj,"vCount"); sm.iOff=ParseJsonInt(obj,"iOff"); sm.iCount=ParseJsonInt(obj,"iCount"); string maps = ExtractJsonObject(obj,"maps"); sm.albedo = ParseJsonString(maps,"albedo"); sm.normal = ParseJsonString(maps,"normal"); sm.spec = ParseJsonString(maps,"spec"); sm.emissive = ParseJsonString(maps,"emissive"); if(string.IsNullOrEmpty(sm.emissive)) sm.emissive = ParseJsonString(maps,"glow"); if(string.IsNullOrEmpty(sm.normal)) sm.normal = ParseJsonString(obj,"normal"); sm.tint = ParseJsonFloatArray(obj,"tint"); sm.normalScale = ParseJsonFloat(obj,"normalScale",1f); sm.emissiveTint = ParseJsonFloatArray(obj,"emissiveTint");
            var utl=ParseJsonFloatArray(obj,"uvTiling"); if(utl!=null && utl.Length>=2){ sm.uvTileU=utl[0]; sm.uvTileV=utl[1]; }
            sm.role = ParseJsonString(obj,"role"); if(string.IsNullOrEmpty(sm.role)) sm.role="body";
            sm.hitOnly = ParseJsonBool(obj,"hitOnly",false);
            string anim = ExtractJsonObject(obj,"anim");
            if(!string.IsNullOrEmpty(anim)){
                sm.animType = ParseJsonString(anim,"type"); sm.animAxis = ParseJsonString(anim,"axis");
                sm.animCx = ParseJsonFloat(anim,"cx",0f); sm.animCy = ParseJsonFloat(anim,"cy",0f); sm.animCz = ParseJsonFloat(anim,"cz",0f);
                sm.animSpeed = ParseJsonFloat(anim,"speed",0f); sm.animAmp = ParseJsonFloat(anim,"amp",0f);
                sm.animPhase = ParseJsonFloat(anim,"phase",0f); sm.animDu = ParseJsonFloat(anim,"du",0f); sm.animDv = ParseJsonFloat(anim,"dv",0f);
                float axv=ParseJsonFloat(anim,"ax",0f), ayv=ParseJsonFloat(anim,"ay",1f), azv=ParseJsonFloat(anim,"az",0f);
                if(Math.Abs(axv)+Math.Abs(ayv)+Math.Abs(azv) > 1e-6f){ sm.animAx=axv; sm.animAy=ayv; sm.animAz=azv; }
                else if(sm.animAxis=="x"){ sm.animAx=1f; sm.animAy=0f; sm.animAz=0f; }
                else if(sm.animAxis=="z"){ sm.animAx=0f; sm.animAy=0f; sm.animAz=1f; }
            }
            list.Add(sm); pos=c+1; } }catch{} return list; }
    static string ParseJsonString(string json,string key){ try{ if(string.IsNullOrEmpty(json)) return ""; var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return ""; int c=json.IndexOf(':',i); if(c<0) return ""; int p=SkipWs(json,c+1); if(p>=json.Length || json[p]!='"') return ""; p++; int j=json.IndexOf('"',p); if(j<0) return ""; return json.Substring(p,j-p);}catch{} return ""; }
    static int ParseJsonInt(string json,string key){ try{ var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return 0; int c=json.IndexOf(':',i); if(c<0) return 0; int p=SkipWs(json,c+1); int j=p; while(j<json.Length && " -+0123456789".IndexOf(json[j])>=0) j++; int v; if(j>p && int.TryParse(json.Substring(p,j-p).Trim(), out v)) return v;}catch{} return 0; }
    static float[] ParseJsonFloatArray(string json,string key){ try{ var k="\""+key+"\""; int i=json.IndexOf(k); if(i<0) return null; int c=json.IndexOf(':',i); if(c<0) return null; int p=SkipWs(json,c+1); if(p>=json.Length || json[p]!='[') return null; int j=json.IndexOf(']',p); if(j<0) return null; var parts=json.Substring(p+1,j-p-1).Split(','); var list=new System.Collections.Generic.List<float>(); foreach(var prt in parts){ float v; if(float.TryParse(prt.Trim(), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)) list.Add(v); } if(list.Count>0) return list.ToArray(); }catch{} return null; }
    string PctCacheDir(){ var d = Path.Combine(Path.GetTempPath(), "qlive-modelviewer", "pct-cache"); Directory.CreateDirectory(d); return d; }
    string TryConvertPct(string pctPath){
        try{
            if(string.IsNullOrEmpty(pctPath) || !File.Exists(pctPath)) return null;
            var cache = Path.Combine(PctCacheDir(), Path.GetFileNameWithoutExtension(pctPath) + "_" + Math.Abs(pctPath.ToLowerInvariant().GetHashCode()).ToString("x8") + "_v2.png");
            if(File.Exists(cache) && new FileInfo(cache).Length > 64) return cache;
            // find converter script
            string[] scripts = {
                Path.Combine(exeDir, "scripts", "pct-to-png.mjs"),
                Path.Combine(exeDir, "..", "..", "..", "scripts", "pct-to-png.mjs"),
                @"D:\prj\qlive\scripts\pct-to-png.mjs"
            };
            string script = null;
            foreach(var sc in scripts){ var full = Path.GetFullPath(sc); if(File.Exists(full)){ script = full; break; } }
            if(script == null){ Log("PCT no converter for "+pctPath); return null; }
            var psi = new System.Diagnostics.ProcessStartInfo();
            psi.FileName = "node";
            psi.Arguments = "\"" + script.Replace("\\","/") + "\" \"" + pctPath.Replace("\\","/") + "\" \"" + cache.Replace("\\","/") + "\"";
            psi.UseShellExecute = false;
            psi.CreateNoWindow = true;
            psi.RedirectStandardOutput = true;
            psi.RedirectStandardError = true;
            using(var pr = System.Diagnostics.Process.Start(psi)){
                if(pr==null) return null;
                pr.WaitForExit(15000);
                var so = pr.StandardOutput.ReadToEnd();
                var se = pr.StandardError.ReadToEnd();
                if(pr.ExitCode == 0 && File.Exists(cache) && new FileInfo(cache).Length > 64){ Log("PCT OK "+pctPath+" -> "+cache); return cache; }
                Log("PCT FAIL "+pctPath+" code="+pr.ExitCode+" so="+so.Trim()+" se="+se.Trim());
            }
        }catch(Exception ex){ Log("PCT ERR "+pctPath+" "+ex.Message); }
        return null;
    }
    uint TryLoadTexture(string dir, string texName, string fallback, bool preferBase = true){
        var key = (dir??"") + "|" + (texName??"") + "|" + (fallback??"") + "|" + preferBase;
        uint hit; if(texLookupCache.TryGetValue(key, out hit)) return hit;
        uint res = TryLoadTextureCore(dir, texName, fallback, preferBase);
        texLookupCache[key] = res;
        return res;
    }
    uint TryLoadTextureCore(string dir, string texName, string fallback, bool preferBase = true){
        var names = new List<string>();
        string baseName = Path.GetFileNameWithoutExtension((texName??"").Replace('\\','/'));
        string fb = Path.GetFileNameWithoutExtension((fallback??"").Replace('\\','/'));
        if(!string.IsNullOrEmpty(baseName)) names.Add(baseName);
        if(!string.IsNullOrEmpty(fb) && fb!=baseName) names.Add(fb);
        // also try without common prefixes
        foreach(var n in names.ToArray()){
            var nn=n;
            if(nn.StartsWith("textures/")) { var x=Path.GetFileNameWithoutExtension(nn); if(!names.Contains(x)) names.Add(x); }
        }
        // prefer albedo/base texture: if name points to aux map (_nm/_spec/_em/_g), also try base name
        if(preferBase){
            foreach(var n in names.ToArray()){
                var lower=n.ToLowerInvariant();
                foreach(var suf in new[]{ "_nm","_spec","_em","_g","_glow","_mask","_ao","_cc" }){
                    if(lower.EndsWith(suf)){ var baseName2=n.Substring(0,n.Length-suf.Length); if(!names.Contains(baseName2)) names.Insert(0, baseName2); }
                }
            }
        }
        string[] exts = {".png",".jpg",".jpeg",".tga",".dds",".pct"};
        Func<string,uint> tryFile = (pth)=>{
            if(string.IsNullOrEmpty(pth) || !File.Exists(pth)) return 0u;
            var ext = Path.GetExtension(pth).ToLowerInvariant();
            if(ext==".pct"){
                var png = TryConvertPct(pth);
                if(png!=null && File.Exists(png)) return LoadTexture(png);
                return 0u;
            }
            return LoadTexture(pth);
        };

        // 1) model dir / model dir/textures
        foreach(var n in names){
            foreach(var e in exts){
                uint id=tryFile(Path.Combine(dir,n+e)); if(id!=0) return id;
                id=tryFile(Path.Combine(dir,"textures",n+e)); if(id!=0) return id;
            }
        }
        // 2) QC root (selected) only
        var roots = new List<string>();
        var root = qcBox!=null ? qcBox.Text.Trim() : "";
        if(!string.IsNullOrEmpty(root) && Directory.Exists(root)) roots.Add(Path.GetFullPath(root));
        // also try parent dir of model for textures folder (QC unpacked layout), but never a drive root
        try{
            var pdir = Directory.GetParent(dir);
            if(pdir!=null && pdir.Parent!=null) roots.Add(pdir.FullName);
        }catch{}
        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach(var r in roots){
            if(!seen.Add(r)) continue;
            // direct common QC locations first
            foreach(var n in names){
                foreach(var sub in new[]{ "", "textures", "textures/weapons", "[textures]", "[textures]/weapons" }){
                    var baseDir = string.IsNullOrEmpty(sub)? r : Path.Combine(r, sub.Replace('/','\\'));
                    foreach(var e in exts){ uint id=tryFile(Path.Combine(baseDir,n+e)); if(id!=0) return id; }
                }
            }
            // indexed search by basename over QC root (single cached tree walk per root)
            try{
                var idx = GetTexIndex(r);
                foreach(var n in names){ foreach(var e in exts){
                    string pth; if(idx.TryGetValue(n+e, out pth)){ uint id=tryFile(pth); if(id!=0) return id; }
                }}
                // fuzzy token search in indexed QC textures (material->texture name mismatch)
                foreach(var n in names){
                    var token = Path.GetFileNameWithoutExtension(n).ToLowerInvariant();
                    if(string.IsNullOrEmpty(token) || token.Length < 4) continue;
                    foreach(var kv in idx){
                        var fn = kv.Key.ToLowerInvariant();
                        if(fn.IndexOf(token, StringComparison.Ordinal) < 0) continue;
                        uint id=tryFile(kv.Value); if(id!=0) { Log("TEX FUZZY "+token+" -> "+kv.Value); return id; }
                    }
                }
            } catch(Exception ex) { Log("TEX SEARCH WARN "+ex.Message); }
        }
        Log("TEX MISS "+baseName+" (dir="+dir+")");
        return 0;
    }
    uint TryLoadAuxMap(string dir, string texName, string suffix){
        try{
            var clean = Path.GetFileNameWithoutExtension((texName??"").Replace('\\','/'));
            if(string.IsNullOrEmpty(clean)) return 0;
            if(clean.EndsWith(suffix, StringComparison.OrdinalIgnoreCase)) return 0;
            string nmName = clean + suffix;
            uint id = TryLoadTexture(dir, nmName, nmName, false);
            if(id!=0) Log("AUX "+suffix+" "+clean+" -> "+nmName);
            return id;
        }catch(Exception ex){ Log("AUX ERR "+suffix+" "+ex.Message); return 0; }
    }
    uint TryLoadNormalMap(string dir, string texName){ return TryLoadAuxMap(dir, texName, "_nm"); }
    static bool FxTexCandidate(string t){
        return System.Text.RegularExpressions.Regex.IsMatch(t??"", "trl_q_lghtn|energy_field|portal_|fireball_plate|hole_disc|water_rings|lava_stream|ocean_tint|wpn_q3_shotgun_beam|visor_wing|red_armor|green_armor|und_waves|water_waves|rocket_glow|part_q_fluid|trail_fluid|flame_|spark_|icegun_03_sfx|lightning_03", System.Text.RegularExpressions.RegexOptions.IgnoreCase);
    }
    void SetSurfaceFx(Surface s,int kind,float r,float g,float b,float a,float scrollU,float scrollV,float spin,float phase){
        s.IsFx=true; s.FxKind=kind; s.FxR=r; s.FxG=g; s.FxB=b; s.FxA=a;
        s.FxScrollU=scrollU; s.FxScrollV=scrollV; s.FxSpin=spin; s.FxPhase=phase;
        float u0=1e9f,v0=1e9f,u1=-1e9f,v1=-1e9f;
        foreach(var uv in s.UVs){ if(uv==null||uv.Length<2) continue; float u=uv[0],v=uv[1]; if(u<u0)u0=u; if(u>u1)u1=u; if(v<v0)v0=v; if(v>v1)v1=v; }
        if(u1<u0){ u0=0f;u1=1f;v0=0f;v1=1f; }
        s.FxCx=(u0+u1)*0.5f; s.FxCy=(v0+v1)*0.5f;
        s.FxRx=Math.Max(1e-4f,(u1-u0)*0.5f); s.FxRy=Math.Max(1e-4f,(v1-v0)*0.5f);
    }
    void ClassifyWeaponFx(){
        if(model==null) return;
        string mname=(model.Name??"").ToLowerInvariant();
        if(!mname.StartsWith("wpn_")) return;
        int n=model.Surfaces.Count; if(n==0) return;
        var tex=new string[n]; var cand=new bool[n];
        var sMnx=new float[n]; var sMny=new float[n]; var sMnz=new float[n];
        var sMxx=new float[n]; var sMxy=new float[n]; var sMxz=new float[n];
        float bmnx=1e9f,bmny=1e9f,bmnz=1e9f,bmxx=-1e9f,bmxy=-1e9f,bmxz=-1e9f;
        for(int i=0;i<n;i++){
            var s=model.Surfaces[i];
            string t=(((s.TexName??"")+"/"+(s.OriginalTexName??"")+"/"+(s.Name??"")).ToLowerInvariant());
            tex[i]=t; cand[i]=FxTexCandidate(t);
            float x0=1e9f,y0=1e9f,z0=1e9f,x1=-1e9f,y1=-1e9f,z1=-1e9f;
            foreach(var v in s.Verts){ if(v[0]<x0)x0=v[0]; if(v[1]<y0)y0=v[1]; if(v[2]<z0)z0=v[2]; if(v[0]>x1)x1=v[0]; if(v[1]>y1)y1=v[1]; if(v[2]>z1)z1=v[2]; }
            sMnx[i]=x0;sMny[i]=y0;sMnz[i]=z0;sMxx[i]=x1;sMxy[i]=y1;sMxz[i]=z1;
            if(!cand[i]){ if(x0<bmnx)bmnx=x0; if(y0<bmny)bmny=y0; if(z0<bmnz)bmnz=z0; if(x1>bmxx)bmxx=x1; if(y1>bmxy)bmxy=y1; if(z1>bmxz)bmxz=z1; }
        }
        if(bmnx>bmxx){ bmnx=1e9f;bmny=1e9f;bmnz=1e9f;bmxx=-1e9f;bmxy=-1e9f;bmxz=-1e9f;
            for(int i=0;i<n;i++){ if(sMnx[i]<bmnx)bmnx=sMnx[i]; if(sMny[i]<bmny)bmny=sMny[i]; if(sMnz[i]<bmnz)bmnz=sMnz[i]; if(sMxx[i]>bmxx)bmxx=sMxx[i]; if(sMxy[i]>bmxy)bmxy=sMxy[i]; if(sMxz[i]>bmxz)bmxz=sMxz[i]; } }
        float span=Math.Max(bmxx-bmnx,Math.Max(bmxy-bmny,bmxz-bmnz));
        float margin=span*0.05f+1e-3f;
        var drop=new bool[n]; bool anyDrop=false;
        for(int i=0;i<n;i++){
            if(!cand[i]) continue;
            bool inside=(sMnx[i]>=bmnx-margin && sMny[i]>=bmny-margin && sMnz[i]>=bmnz-margin && sMxx[i]<=bmxx+margin && sMxy[i]<=bmxy+margin && sMxz[i]<=bmxz+margin);
            bool beam=tex[i].Contains("wpn_q3_shotgun_beam");
            if(beam || !inside){ drop[i]=true; anyDrop=true; }
        }
        if(anyDrop){
            var keep=new List<Surface>();
            for(int i=0;i<n;i++){ if(drop[i]){ lastFxRemoved++; Log("WEAPON FX EXT DROP "+model.Name+" "+(model.Surfaces[i].TexName??model.Surfaces[i].Name)); } else keep.Add(model.Surfaces[i]); }
            if(keep.Count>0){ model.Surfaces.Clear(); model.Surfaces.AddRange(keep); model.CalcBounds(); }
        }
        int fxCount=0, liquidCount=0;
        for(int i=0;i<model.Surfaces.Count;i++){
            var s=model.Surfaces[i];
            string t=(((s.TexName??"")+"/"+(s.OriginalTexName??"")+"/"+(s.Name??"")).ToLowerInvariant());
            s.IsFx=false; s.IsLiquid=false; s.DarkOrb=false; s.FxKind=0; s.FxScrollU=0f; s.FxScrollV=0f; s.FxSpin=0f; s.FxPhase=0f;
            float x0=1e9f,y0=1e9f,z0=1e9f,x1=-1e9f,y1=-1e9f,z1=-1e9f;
            foreach(var v in s.Verts){ if(v[0]<x0)x0=v[0]; if(v[1]<y0)y0=v[1]; if(v[2]<z0)z0=v[2]; if(v[0]>x1)x1=v[0]; if(v[1]>y1)y1=v[1]; if(v[2]>z1)z1=v[2]; }
            float xs=x1-x0, ys=y1-y0, zs=z1-z0;
            bool thinX=xs<0.15f*Math.Max(ys,zs);
            float phase=i*0.93f;
            if(mname.Contains("darkmatter") && s.Tris.Count>=600 && s.Tris.Count<=3000 && t.Contains("wpn_strogg_darkmatter")){
                s.DarkOrb=true; s.Role="body"; s.HitOnly=false;
                Log("DARK ORB marked "+model.Name+" tris="+s.Tris.Count+" sz="+xs.ToString("F1")+"x"+ys.ToString("F1")+"x"+zs.ToString("F1"));
                continue;
            }
            if(t.Contains("fireball_plate")){ SetSurfaceFx(s,4,0.82f,0.36f,1.0f,0.95f,0f,0f,thinX?-0.75f:0.75f,phase); fxCount++; }
            else if(t.Contains("hole_disc")){ SetSurfaceFx(s,5,0.9f,0.9f,1.0f,0.9f,0f,0f,thinX?-0.15f:0.15f,phase); fxCount++; }
            else if(t.Contains("trl_q_lghtn_03")){ SetSurfaceFx(s,mname.Contains("darkmatter")?6:3,0.72f,0.5f,1.0f,1.0f,0f,0f,thinX?-0.8f:0.8f,phase); fxCount++; }
            else if(t.Contains("und_waves")||t.Contains("water_waves")||t.Contains("wpn_watergun_tank")||t.Contains("wpn_waterjet_gun_glass")||t.Contains("trail_fluid")||t.Contains("part_q_fluid")){ s.IsLiquid=true; SetSurfaceFx(s,2,0.35f,0.72f,1.0f,0.95f,0.045f,0.09f,0f,phase); fxCount++; liquidCount++; }
            else if(t.Contains("lava_stream")){ s.IsLiquid=true; SetSurfaceFx(s,2,1.0f,0.55f,0.25f,1.0f,0.06f,0.12f,0f,phase); fxCount++; liquidCount++; }
            else if(t.Contains("water_rings")){ s.IsLiquid=true; SetSurfaceFx(s,2,0.55f,0.8f,1.0f,0.95f,0.05f,0.08f,0f,phase); fxCount++; liquidCount++; }
            else if(t.Contains("trl_q_lghtn")||t.Contains("visor_wing")||t.Contains("lightning_03")){ SetSurfaceFx(s,3,0.72f,0.55f,1.0f,0.95f,0.01f,0.2f,0f,phase); fxCount++; }
            else if(t.Contains("portal_")){ SetSurfaceFx(s,1,0.55f,0.85f,1.0f,0.9f,0.12f,0.08f,0f,phase); fxCount++; }
            else if(t.Contains("energy_field")){ SetSurfaceFx(s,1,0.55f,0.72f,1.0f,0.8f,0.04f,0.03f,0f,phase); fxCount++; }
            else if(t.Contains("rocket_glow")||t.Contains("flame_")||t.Contains("spark_")){ SetSurfaceFx(s,1,1.0f,0.45f,0.16f,0.9f,0.02f,0.02f,0f,phase); fxCount++; }
            else if(t.Contains("ocean_tint")){ SetSurfaceFx(s,1,0.25f,1.0f,0.35f,0.6f,0.03f,0.02f,0f,phase); fxCount++; }
            else if(t.Contains("red_armor")||t.Contains("green_armor")){
                // Default-material armor plate is an opaque painted part (useLayerAlpha=0); only glow
                // variants (glowing_orange / moreglow) are additive FX shells.
                string mn=(s.MaterialName??"").Trim();
                if(mn.Length==0 || string.Equals(mn,"default",StringComparison.OrdinalIgnoreCase)) continue;
                SetSurfaceFx(s,1,1.0f,1.0f,1.0f,0.85f,0f,0f,0f,phase); fxCount++;
            }
            else if(t.Contains("icegun_03_sfx")){ s.IsLiquid=true; SetSurfaceFx(s,2,0.55f,0.82f,1.0f,0.9f,0.05f,0.1f,0f,phase); fxCount++; liquidCount++; }
        }
        if(fxCount>0||liquidCount>0) Log("WEAPON FX ATTACH "+model.Name+" fx="+fxCount+" liquid="+liquidCount+" removed="+lastFxRemoved);
    }
    void ResolveNormals(){
        if(model==null) return;
        try{
            string dir = string.IsNullOrEmpty(model.Path) ? currentDir : Path.GetDirectoryName(model.Path);
            var cacheN = new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
            var cacheS = new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
            var cacheE = new Dictionary<string,uint>(StringComparer.OrdinalIgnoreCase);
            foreach(var srf in model.Surfaces){
                srf.NormalId = 0; srf.SpecId = 0; srf.EmissiveId = 0;
                srf.NormalName = ""; srf.SpecName = ""; srf.EmissiveName = "";
                if(srf.TexId==0 || string.IsNullOrEmpty(srf.TexName)) continue;
                uint nid=0,sid=0,eid=0;
                string tn = srf.TexName;
                string orig = string.IsNullOrEmpty(srf.OriginalTexName) ? tn : srf.OriginalTexName;
                bool useMetaN = !string.IsNullOrEmpty(srf.MetaNormal) && srf.MetaNormal.StartsWith(tn, StringComparison.OrdinalIgnoreCase);
                bool useMetaS = !string.IsNullOrEmpty(srf.MetaSpec) && srf.MetaSpec.StartsWith(tn, StringComparison.OrdinalIgnoreCase);
                bool useMetaE = !string.IsNullOrEmpty(srf.MetaEmissive) && srf.MetaEmissive.StartsWith(tn, StringComparison.OrdinalIgnoreCase);
                if(useMetaN) nid = TryLoadTexture(dir, srf.MetaNormal, srf.MetaNormal, false);
                if(nid==0  && !cacheN.TryGetValue(tn, out nid)){ nid = TryLoadAuxMap(dir, tn, "_nm"); if(nid==0 && !string.Equals(orig,tn,StringComparison.OrdinalIgnoreCase)) nid = TryLoadAuxMap(dir, orig, "_nm"); cacheN[tn]=nid; }
                if(useMetaS) sid = TryLoadTexture(dir, srf.MetaSpec, srf.MetaSpec, false);
                if(sid==0  && !cacheS.TryGetValue(tn, out sid)){ sid = TryLoadAuxMap(dir, tn, "_spec"); if(sid==0 && !string.Equals(orig,tn,StringComparison.OrdinalIgnoreCase)) sid = TryLoadAuxMap(dir, orig, "_spec"); cacheS[tn]=sid; }
                if(useMetaE) eid = TryLoadTexture(dir, srf.MetaEmissive, srf.MetaEmissive, false);
                if(eid==0  && !cacheE.TryGetValue(tn, out eid)){ eid = TryLoadAuxMap(dir, tn, "_emissive"); if(eid==0) eid = TryLoadAuxMap(dir, tn, "_em"); if(eid==0) eid = TryLoadAuxMap(dir, tn, "_g"); if(eid==0 && !string.Equals(orig,tn,StringComparison.OrdinalIgnoreCase)){ eid = TryLoadAuxMap(dir, orig, "_emissive"); if(eid==0) eid = TryLoadAuxMap(dir, orig, "_em"); if(eid==0) eid = TryLoadAuxMap(dir, orig, "_g"); } cacheE[tn]=eid; }
                if(nid!=0){ srf.NormalId = nid; srf.NormalName = useMetaN ? srf.MetaNormal : (tn + "_nm"); }
                if(sid!=0){ srf.SpecId = sid; srf.SpecName = useMetaS ? srf.MetaSpec : (tn + "_spec"); }
                if(eid!=0){ srf.EmissiveId = eid; srf.EmissiveName = useMetaE ? srf.MetaEmissive : (tn + "_emissive"); }
            }
            ClassifyWeaponFx();
            bool hairChanged=false;
            foreach(var hs in model.Surfaces){ if(!hs.IsHair && IsHairSurfaceName((hs.Name??"")+" "+(hs.TexName??"")+" "+(hs.OriginalTexName??""))){ hs.IsHair=true; hairChanged=true; } }
            if(hairChanged) ComputeModelHairSway(model,true);
            int foundN = model.Surfaces.Count(s=>s.NormalId!=0); int foundS=model.Surfaces.Count(s=>s.SpecId!=0); int foundE=model.Surfaces.Count(s=>s.EmissiveId!=0);
            Log("MAPS normal="+foundN+" spec="+foundS+" emissive="+foundE+"/"+model.Surfaces.Count);
        }catch(Exception ex){ Log("NORMALS ERR "+ex.Message); }
    }
    string FindQlTexturePath(string dir,string texName){
        try{
            var rel=(texName??"").Replace('\\','/').TrimStart('/'); if(rel.Length==0) return null;
            var baseName=Path.GetFileNameWithoutExtension(rel);
            var cands=new List<string>();
            if(Path.IsPathRooted(rel)) cands.Add(rel);
            // Prefer decodable PNG/JPG next to the model even when the skin references .tga.
            foreach(var e in new[]{".png",".jpg",".jpeg",".tga"}){
                cands.Add(Path.Combine(dir, baseName+e));
                cands.Add(Path.Combine(dir, "textures", baseName+e));
            }
            cands.Add(Path.Combine(dir, rel.Replace('/','\\')));
            try{
                var d=new DirectoryInfo(dir);
                for(int i=0;i<5 && d!=null;i++){
                    foreach(var e in new[]{".png",".jpg",".jpeg",".tga"}) cands.Add(Path.Combine(d.FullName, baseName+e));
                    cands.Add(Path.Combine(d.FullName, rel.Replace('/','\\')));
                    var noext=Path.Combine(d.FullName, rel.Replace('/','\\'));
                    foreach(var e in new[]{".png",".jpg",".jpeg",".tga"}) cands.Add(Path.ChangeExtension(noext,e));
                    d=d.Parent;
                }
            }catch{}
            foreach(var c in cands){ if(!string.IsNullOrEmpty(c) && File.Exists(c)) return c; }
        }catch{}
        return null;
    }
    string FindQlTextureFlexible(string dir,string refPath,string surfaceName){
        string p=FindQlTexturePath(dir,refPath); if(p!=null) return p;
        try{
            string baseName=Path.GetFileNameWithoutExtension((refPath??"").Replace('\\','/'));
            var toks=new List<string>(baseName.Split('_'));
            var cands=new List<string>();
            for(int i=1;i<toks.Count;i++){
                if(System.Text.RegularExpressions.Regex.IsMatch(toks[i],@"^(blue|red|bright|sport|green|yellow)$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)){
                    var l=new List<string>(toks); var c=l[i]; l.RemoveAt(i); l.Add(c); cands.Add(string.Join("_",l));
                }
            }
            foreach(var c in cands) foreach(var e in new[]{".png",".jpg",".jpeg",".tga"}){
                var q=Path.Combine(dir, c+e); if(File.Exists(q)) return q;
            }
        }catch{}
        return null;
    }
    static bool TryDecodeTga(string path,out int w,out int h,out byte[] rgba){
        w=0; h=0; rgba=null;
        try{
            var b=File.ReadAllBytes(path); if(b.Length<18) return false;
            int idLen=b[0], cmapType=b[1], imgType=b[2];
            int width=b[12]|(b[13]<<8), height=b[14]|(b[15]<<8);
            int bpp=b[16], desc=b[17];
            if(width<=0 || height<=0 || cmapType!=0 || (imgType!=2 && imgType!=10) || (bpp!=24 && bpp!=32)) return false;
            int bytesPP=bpp/8, off=18+idLen, np=width*height;
            var pix=new byte[np*4]; int oi=0;
            if(imgType==2){
                if(off+np*bytesPP>b.Length) return false;
                for(int i=0;i<np;i++){
                    int si=off+i*bytesPP; byte bb=b[si], gg=b[si+1], rr=b[si+2], aa=bytesPP==4?b[si+3]:(byte)255;
                    pix[oi++]=rr; pix[oi++]=gg; pix[oi++]=bb; pix[oi++]=aa;
                }
            } else {
                int i=0;
                while(i<np){
                    if(off>=b.Length) return false;
                    int hdr=b[off++]; int cnt=(hdr&0x7f)+1;
                    if((hdr&0x80)!=0){
                        if(off+bytesPP>b.Length) return false;
                        byte bb=b[off], gg=b[off+1], rr=b[off+2], aa=bytesPP==4?b[off+3]:(byte)255; off+=bytesPP;
                        for(int k=0;k<cnt && i<np;k++){ pix[oi++]=rr; pix[oi++]=gg; pix[oi++]=bb; pix[oi++]=aa; i++; }
                    } else {
                        for(int k=0;k<cnt && i<np;k++){
                            if(off+bytesPP>b.Length) return false;
                            byte bb=b[off], gg=b[off+1], rr=b[off+2], aa=bytesPP==4?b[off+3]:(byte)255; off+=bytesPP;
                            pix[oi++]=rr; pix[oi++]=gg; pix[oi++]=bb; pix[oi++]=aa; i++;
                        }
                    }
                }
            }
            bool topDown=(desc&0x20)!=0; rgba=new byte[np*4];
            if(topDown) Buffer.BlockCopy(pix,0,rgba,0,pix.Length);
            else { int row=width*4; for(int y=0;y<height;y++) Buffer.BlockCopy(pix,(height-1-y)*row,rgba,y*row,row); }
            w=width; h=height; return true;
        }catch{ return false; }
    }
    uint UploadRgbaTopDown(byte[] rgba,int w,int h,bool forceOpaque){
        int row=w*4; var flipped=new byte[rgba.Length];
        for(int y=0;y<h;y++){
            int src=(h-1-y)*row, dst=y*row; Buffer.BlockCopy(rgba,src,flipped,dst,row);
            if(forceOpaque) for(int x=0;x<w;x++) flipped[dst+x*4+3]=255;
        }
        uint[] ids=new uint[1]; GL.glGenTextures(1,ids); uint id=ids[0]; GL.glBindTexture(GL.TEXTURE_2D,id);
        GL.glTexParameteri(GL.TEXTURE_2D,GL.GENERATE_MIPMAP,1);
        GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MIN_FILTER,(int)GL.LINEAR_MIPMAP_LINEAR);
        GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MAG_FILTER,(int)GL.LINEAR);
        GL.glTexImage2D(GL.TEXTURE_2D,0,(int)GL.RGBA,w,h,0,GL.RGBA,GL.UNSIGNED_BYTE,flipped);
        return id;
    }
    uint LoadTextureOpaque(string path){ try{
        string cacheKey = "opaque|" + Path.GetFullPath(path) + "|" + File.GetLastWriteTimeUtc(path).Ticks;
        uint cachedId; if(texCache.TryGetValue(cacheKey, out cachedId) && cachedId!=0){ texIdPath[cachedId]=path; return cachedId; }
        if(path.EndsWith(".tga",StringComparison.OrdinalIgnoreCase)){
            int tw,th; byte[] trgba; if(TryDecodeTga(path,out tw,out th,out trgba)){
                uint idt=UploadRgbaTopDown(trgba,tw,th,true); texCache[cacheKey]=idt; texIdPath[idt]=path; Log("TEX(tga) "+path+" -> "+idt); return idt;
            }
        }
        using(var bmp0=new Bitmap(path)){
            int w=bmp0.Width, h=bmp0.Height;
            using(var bmp=bmp0.Clone(new Rectangle(0,0,w,h), PixelFormat.Format32bppArgb)){
                var data=bmp.LockBits(new Rectangle(0,0,w,h), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb);
                var bytes=new byte[w*h*4]; Marshal.Copy(data.Scan0,bytes,0,bytes.Length); bmp.UnlockBits(data);
                int row=w*4;
                var flipped=new byte[bytes.Length];
                for(int y=0;y<h;y++){
                    int src=(h-1-y)*row; int dst=y*row;
                    for(int x=0;x<w;x++){ int si=src+x*4, di=dst+x*4; flipped[di]=bytes[si+2]; flipped[di+1]=bytes[si+1]; flipped[di+2]=bytes[si]; flipped[di+3]=255; }
                }
                uint[] ids=new uint[1]; GL.glGenTextures(1,ids); uint id=ids[0]; GL.glBindTexture(GL.TEXTURE_2D,id);
                GL.glTexParameteri(GL.TEXTURE_2D,GL.GENERATE_MIPMAP,1);
                GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MIN_FILTER,(int)GL.LINEAR_MIPMAP_LINEAR);
                GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MAG_FILTER,(int)GL.LINEAR);
                GL.glTexImage2D(GL.TEXTURE_2D,0,(int)GL.RGBA,w,h,0,GL.RGBA,GL.UNSIGNED_BYTE,flipped);
                texCache[cacheKey]=id; texIdPath[id]=path; Log("TEX(opaque) "+path+" -> "+id); return id;
            }
        }
    }catch(Exception ex){ Log("TEX OPAQUE ERR "+path+" "+ex.Message); return 0; } }
    uint LoadTexture(string path){ try{ string cacheKey = Path.GetFullPath(path) + "|" + File.GetLastWriteTimeUtc(path).Ticks; uint cachedId; if(texCache.TryGetValue(cacheKey, out cachedId) && cachedId!=0){ Log("TEX CACHE "+path+" -> "+cachedId); texIdPath[cachedId]=path; return cachedId; }
        if(path.EndsWith(".tga",StringComparison.OrdinalIgnoreCase)){
            int tw,th; byte[] trgba; if(TryDecodeTga(path,out tw,out th,out trgba)){
                uint idt=UploadRgbaTopDown(trgba,tw,th,false); texCache[cacheKey]=idt; texIdPath[idt]=path; Log("TEX(tga) "+path+" -> "+idt); return idt;
            }
        }
        // Do NOT use Graphics.DrawImage for conversion: GDI+ premultiplies alpha and zeroes RGB wherever alpha==0.
        // Some QC textures store masks/opacity in alpha (e.g. ch_engineer_01_head has alpha=0 on the face), so
        // DrawImage turned those faces black/speckled. Clone to 32bppArgb preserves straight RGB and alpha bytes.
        using(var bmp0=new Bitmap(path)) using(var bmp=bmp0.Clone(new Rectangle(0,0,bmp0.Width,bmp0.Height), PixelFormat.Format32bppArgb)){ var data=bmp.LockBits(new Rectangle(0,0,bmp.Width,bmp.Height), ImageLockMode.ReadOnly, PixelFormat.Format32bppArgb); var bytes=new byte[bmp.Width*bmp.Height*4]; Marshal.Copy(data.Scan0,bytes,0,bytes.Length); bmp.UnlockBits(data);
        // BGRA->RGBA and flip vertically for OpenGL
        int w=bmp.Width, h=bmp.Height, row=w*4;
        var flipped=new byte[bytes.Length];
        for(int y=0;y<h;y++){
            int src=(h-1-y)*row; int dst=y*row;
            for(int x=0;x<w;x++){ int si=src+x*4; int di=dst+x*4; flipped[di]=bytes[si+2]; flipped[di+1]=bytes[si+1]; flipped[di+2]=bytes[si]; flipped[di+3]=bytes[si+3]; }
        }
        uint[] ids=new uint[1]; GL.glGenTextures(1,ids); uint id=ids[0]; GL.glBindTexture(GL.TEXTURE_2D,id); GL.glTexParameteri(GL.TEXTURE_2D,GL.GENERATE_MIPMAP,1); GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MIN_FILTER,(int)GL.LINEAR_MIPMAP_LINEAR); GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MAG_FILTER,(int)GL.LINEAR); GL.glTexImage2D(GL.TEXTURE_2D,0,(int)GL.RGBA,w,h,0,GL.RGBA,GL.UNSIGNED_BYTE,flipped); texCache[cacheKey]=id; texIdPath[id]=path; Log("TEX "+path+" -> "+id); return id; } }catch(Exception ex){ Log("TEX ERR "+path+" "+ex.Message); return 0; } }
    const string LitVertexShader = @"#version 120
uniform float uTime;
uniform float uIsHair;
uniform float uHairAmp;
varying vec3 vPosEye;
varying vec3 vNormalEye;
varying vec3 vObjPos;
varying vec2 vUv;
void main(){
    vec3 pos = gl_Vertex.xyz;
    vObjPos = pos;
    if (uIsHair > 0.5) {
        float w = clamp(gl_Color.r, 0.0, 1.0);
        if (w > 0.001) {
            float ph = dot(pos, vec3(7.3, 3.7, 5.1));
            float s1 = sin(uTime * 2.4 + ph);
            float s2 = sin(uTime * 3.9 + ph * 1.6 + 1.3);
            float s3 = sin(uTime * 1.3 + ph * 0.7);
            float bend = w * w * uHairAmp;
            pos += vec3(0.38, 0.0, 0.92) * (bend * (0.65 * s1 + 0.35 * s2));
            pos.y += bend * 0.45 * s3;
        }
    }
    vec4 posEye = gl_ModelViewMatrix * vec4(pos, 1.0);
    vPosEye = posEye.xyz;
    vNormalEye = gl_NormalMatrix * gl_Normal;
    vUv = gl_MultiTexCoord0.xy;
    gl_Position = gl_ProjectionMatrix * posEye;
}";
    const string LitFragmentShader = @"#version 120
uniform sampler2D uAlbedo;
uniform sampler2D uNormalMap;
uniform sampler2D uSpecMap;
uniform sampler2D uEmissiveMap;
uniform sampler2D uColorMask;
uniform int uHasNormal;
uniform int uHasSpec;
uniform int uHasEmissive;
uniform int uUseColorMask;
uniform vec3 uColorA;
uniform vec3 uColorB;
uniform int uFlipY;
uniform float uNormalStrength;
uniform vec3 uLightDir;
uniform vec3 uFillDir;
uniform vec3 uTint;
uniform vec3 uEmissiveTint;
uniform float uUseAlbedoAlpha;
uniform float uAlphaTest;
uniform float uIsHair;
uniform float uOpacity;
uniform float uDarkOrb;
uniform float uTime;
uniform float uLightMul;
uniform vec3 uOrbCenter;
varying vec3 vPosEye;
varying vec3 vObjPos;
varying vec3 vNormalEye;
varying vec2 vUv;
void main(){
    vec3 V = normalize(-vPosEye);
    vec3 N = normalize(vNormalEye);
    if (dot(N, V) < 0.0) N = -N;
    vec4 alb = texture2D(uAlbedo, vUv);
    if (uAlphaTest > 0.0 && alb.a < uAlphaTest) discard;
    vec3 albedo = alb.rgb * uTint;
    if (uUseColorMask == 1) {
        vec3 mc = texture2D(uColorMask, vUv).rgb;
        float lum = dot(albedo, vec3(0.299, 0.587, 0.114));
        vec3 shade = vec3(lum) * 0.65 + albedo * 0.35;
        vec3 paintA = clamp(shade * 2.4 * uColorA, 0.0, 1.0);
        vec3 paintB = clamp(shade * 2.4 * uColorB, 0.0, 1.0);
        albedo = mix(albedo, paintA, clamp(mc.r, 0.0, 1.0));
        albedo = mix(albedo, paintB, clamp(mc.g, 0.0, 1.0));
    }
    if (uDarkOrb > 0.5) {
        vec3 p = vObjPos - uOrbCenter;
        vec3 dir = normalize(p + vec3(0.0001, 0.0002, 0.0001));
        float ang = atan(dir.z, dir.x);
        float elev = asin(clamp(dir.y, -1.0, 1.0));
        float t = uTime;
        float band1 = sin(ang * 4.0 + elev * 6.0 - t * 2.6);
        float band2 = sin(ang * 7.0 - elev * 4.0 + t * 1.7 + 1.3);
        float plasma = smoothstep(-0.35, 0.95, band1 * 0.6 + band2 * 0.4);
        float vein = pow(max(0.0, sin(ang * 3.0 + elev * 11.0 + t * 3.1)), 6.0);
        float rim = pow(1.0 - abs(dot(N, V)), 2.3);
        float pulse = 0.82 + 0.18 * sin(t * 1.9);
        vec3 core = vec3(0.012, 0.004, 0.03);
        vec3 violet = vec3(0.42, 0.10, 0.82);
        vec3 cyan = vec3(0.20, 0.65, 1.0);
        vec3 col = core;
        col += violet * plasma * (0.42 + 0.55 * rim) * pulse;
        col += cyan * vein * 0.55 * (0.5 + 0.5 * rim);
        col += vec3(0.85, 0.55, 1.0) * pow(rim, 3.0) * 0.65;
        vec3 H = normalize(normalize(uLightDir) + V);
        col += vec3(0.8, 0.65, 1.0) * pow(max(dot(N, H), 0.0), 24.0) * 0.55 * pulse;
        float oa = (uUseAlbedoAlpha > 0.5) ? alb.a : 1.0;
        gl_FragColor = vec4(col, oa * uOpacity);
        return;
    }
    if (uHasNormal == 1) {
        vec3 ntex = texture2D(uNormalMap, vUv).xyz * 2.0 - 1.0;
        if (uFlipY == 1) ntex.y = -ntex.y;
        ntex.xy *= uNormalStrength;
        vec3 dp1 = dFdx(vPosEye);
        vec3 dp2 = dFdy(vPosEye);
        vec2 duv1 = dFdx(vUv);
        vec2 duv2 = dFdy(vUv);
        vec3 dp2perp = cross(dp2, N);
        vec3 dp1perp = cross(N, dp1);
        vec3 T = dp2perp * duv1.x + dp1perp * duv2.x;
        vec3 B = dp2perp * duv1.y + dp1perp * duv2.y;
        float invmax = inversesqrt(max(dot(T, T), dot(B, B)) + 1e-12);
        mat3 TBN = mat3(T * invmax, B * invmax, N);
        N = normalize(TBN * ntex);
    }
    vec3 L = normalize(uLightDir);
    vec3 LF = normalize(uFillDir);
    float key = max(dot(N, L), 0.0);
    float fill = max(dot(N, LF), 0.0);
    float light = 0.34 + 0.74 * key + 0.18 * fill;
    vec3 col = albedo * light;
    if (uHasSpec == 1) {
        vec3 specTex = texture2D(uSpecMap, vUv).rgb;
        vec3 H = normalize(L + V);
        float shin = mix(16.0, 64.0, clamp(specTex.r,0.0,1.0));
        float spec = pow(max(dot(N,H),0.0), shin) * (0.25 + 0.75*specTex.r);
        col += specTex * spec * 0.8;
    }
    if (uHasEmissive == 1) {
        vec3 em = texture2D(uEmissiveMap, vUv).rgb;
        float emv = max(em.r, max(em.g, em.b));
        col += vec3(emv) * uEmissiveTint * 0.18;
    }
    if (uIsHair > 0.5) {
        vec3 dp1 = dFdx(vPosEye);
        vec3 dp2 = dFdy(vPosEye);
        vec2 duv1 = dFdx(vUv);
        vec2 duv2 = dFdy(vUv);
        vec3 dp2perp = cross(dp2, N);
        vec3 dp1perp = cross(N, dp1);
        vec3 Tu = dp2perp * duv1.x + dp1perp * duv2.x;
        float invt = inversesqrt(max(dot(Tu, Tu), 1e-12));
        vec3 T = normalize(Tu * invt);
        vec3 Hh = normalize(L + V);
        float TdotH = dot(T, Hh);
        float sinTH = sqrt(max(0.0, 1.0 - TdotH * TdotH));
        float hs = pow(sinTH, 80.0);
        float smask = (uHasSpec == 1) ? (0.45 + 0.55 * texture2D(uSpecMap, vUv).r) : 0.75;
        col += vec3(1.0, 0.97, 0.92) * (hs * smask) * 0.30;
        float rim = pow(1.0 - max(dot(N, V), 0.0), 2.5);
        col += albedo * rim * 0.16;
    }
    float outA = (uUseAlbedoAlpha > 0.5) ? alb.a : 1.0;
    gl_FragColor = vec4(col * uLightMul, outA * uOpacity);
}";
    const string FxVertexShader = @"#version 120
varying vec2 vUv;
void main(){
    vUv = gl_MultiTexCoord0.xy;
    gl_Position = gl_ModelViewProjectionMatrix * gl_Vertex;
}";
    const string FxFragmentShader = @"#version 120
uniform sampler2D uTex;
uniform vec3 uColor;
uniform float uAlpha;
uniform float uTime;
uniform float uMode;
uniform float uSpin;
uniform float uPhase;
uniform float uScrollU;
uniform float uScrollV;
uniform float uUvCx;
uniform float uUvCy;
uniform float uUvRx;
uniform float uUvRy;
varying vec2 vUv;
void main(){
    vec2 q = vec2((vUv.x - uUvCx) / max(uUvRx, 0.0001), (vUv.y - uUvCy) / max(uUvRy, 0.0001));
    if (uMode > 3.5) {
        float ang = uTime * uSpin + uPhase;
        float ca = cos(ang), sa = sin(ang);
        vec2 rq = vec2(q.x * ca - q.y * sa, q.x * sa + q.y * ca);
        float r = length(q);
        if (uMode < 5.5) {
            vec4 t = texture2D(uTex, rq * 0.72 + 0.5);
            float fade = smoothstep(1.05, 0.10, r);
            float veins = smoothstep(0.50, 0.97, t.r);
            float swirl = 0.5 + 0.5 * sin(r * 9.0 - uTime * 2.4 + uPhase);
            vec3 col = mix(vec3(0.32, 0.07, 0.72), vec3(0.95, 0.55, 1.0), veins * 0.75 + 0.25 * swirl) * uColor;
            float a = fade * (0.16 + 0.84 * veins) * (0.68 + 0.32 * sin(uTime * 2.2 + uPhase)) * uAlpha * t.a;
            gl_FragColor = vec4(col, clamp(a, 0.0, 1.0));
            return;
        }
        if (uMode < 6.5) {
            vec4 t = texture2D(uTex, rq * 0.5 + 0.5);
            float fade = smoothstep(1.02, 0.72, r);
            vec3 col = t.rgb * vec3(0.05, 0.02, 0.09) * uColor;
            float a = clamp(t.a * fade * (0.84 + 0.10 * sin(uTime * 1.6 + uPhase)), 0.0, 1.0) * uAlpha;
            gl_FragColor = vec4(col, a);
            return;
        }
        vec2 suv = rq * vec2(1.15, 0.55) + vec2(0.5, 0.5 + uTime * 0.45);
        vec4 t = texture2D(uTex, vec2(fract(suv.x), fract(suv.y)));
        float fade = smoothstep(1.02, 0.16, r);
        float flick = 0.5 + 0.5 * pow(abs(sin(uTime * 8.0 + uPhase * 2.3)), 2.0);
        vec3 col = mix(vec3(0.62, 0.35, 1.0), vec3(0.95, 0.9, 1.0), t.r) * uColor;
        float a = clamp(t.a * fade * (0.42 + 0.58 * flick) * uAlpha, 0.0, 1.0);
        gl_FragColor = vec4(col, a);
        return;
    }
    vec2 suv = vUv + vec2(uScrollU, uScrollV) * uTime + vec2(0.006 * sin(uTime * 1.7 + uPhase), 0.012 * sin(uTime * 2.3 + uPhase * 1.7));
    if (uMode > 2.5) { suv.x += 0.018 * sin(uTime * 6.0 + uPhase); suv.y += 0.02 * sin(uTime * 4.6 + uPhase * 1.3); }
    vec4 t = texture2D(uTex, suv);
    float pulse = 0.76 + 0.24 * sin(uTime * 3.1 + uPhase);
    if (uMode > 1.5 && uMode < 2.5) {
        vec3 col = mix(t.rgb, uColor, 0.5) * (0.75 + 0.35 * pulse);
        float a = clamp(t.a * uAlpha * (0.65 + 0.35 * pulse), 0.0, 1.0);
        gl_FragColor = vec4(col, a);
        return;
    }
    vec3 col = t.rgb * uColor * (0.8 + 0.55 * pulse);
    float a = clamp(t.a * uAlpha * pulse, 0.0, 1.0);
    gl_FragColor = vec4(col, a);
}";
    uint CompileShader(uint type, string src, string label){
        try{
            uint sh = fCreateShader(type);
            if(sh==0){ Log("SHADER create failed "+label); return 0; }
            IntPtr ptr = Marshal.StringToHGlobalAnsi(src);
            try { fShaderSource(sh, 1, new IntPtr[]{ ptr }, IntPtr.Zero); } finally { Marshal.FreeHGlobal(ptr); }
            fCompileShader(sh);
            int ok=0; fGetShaderiv(sh, 0x8B81, out ok);
            int len=0; fGetShaderiv(sh, 0x8B84, out len);
            if(len>1){ var sb=new StringBuilder(len+1); int wr=0; fGetShaderInfoLog(sh, len, out wr, sb); Log("SHADER "+label+": "+sb.ToString().Trim()); }
            if(ok==0){ Log("SHADER COMPILE FAIL "+label+" len="+src.Length); return 0; }
            return sh;
        }catch(Exception ex){ Log("SHADER COMPILE ERR "+label+" "+ex.Message); return 0; }
    }
    void EnsureWhiteTexture(){
        if(whiteTexId!=0) return;
        uint[] ids=new uint[1]; GL.glGenTextures(1,ids); whiteTexId=ids[0];
        GL.glBindTexture(GL.TEXTURE_2D,whiteTexId);
        GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MIN_FILTER,(int)GL.LINEAR);
        GL.glTexParameteri(GL.TEXTURE_2D,GL.TEXTURE_MAG_FILTER,(int)GL.LINEAR);
        GL.glTexImage2D(GL.TEXTURE_2D,0,(int)GL.RGBA,1,1,0,GL.RGBA,GL.UNSIGNED_BYTE,new byte[]{255,255,255,255});
    }
    void InitShader(){
        try{
            fCreateShader = GL.Proc<GL.CreateShaderFn>("glCreateShader");
            fShaderSource = GL.Proc<GL.ShaderSourceFn>("glShaderSource");
            fCompileShader = GL.Proc<GL.CompileShaderFn>("glCompileShader");
            fGetShaderiv = GL.Proc<GL.GetShaderivFn>("glGetShaderiv");
            fGetShaderInfoLog = GL.Proc<GL.GetShaderInfoLogFn>("glGetShaderInfoLog");
            fCreateProgram = GL.Proc<GL.CreateProgramFn>("glCreateProgram");
            fAttachShader = GL.Proc<GL.AttachShaderFn>("glAttachShader");
            fLinkProgram = GL.Proc<GL.LinkProgramFn>("glLinkProgram");
            fGetProgramiv = GL.Proc<GL.GetProgramivFn>("glGetProgramiv");
            fGetProgramInfoLog = GL.Proc<GL.GetProgramInfoLogFn>("glGetProgramInfoLog");
            fUseProgram = GL.Proc<GL.UseProgramFn>("glUseProgram");
            fGetUniformLocation = GL.Proc<GL.GetUniformLocationFn>("glGetUniformLocation");
            fUniform1i = GL.Proc<GL.Uniform1iFn>("glUniform1i");
            fUniform1f = GL.Proc<GL.Uniform1fFn>("glUniform1f");
            fUniform3f = GL.Proc<GL.Uniform3fFn>("glUniform3f");
            fActiveTexture = GL.Proc<GL.ActiveTextureFn>("glActiveTexture");
            if(fCreateShader==null||fShaderSource==null||fCompileShader==null||fGetShaderiv==null||fGetShaderInfoLog==null||fCreateProgram==null||fAttachShader==null||fLinkProgram==null||fGetProgramiv==null||fGetProgramInfoLog==null||fUseProgram==null||fGetUniformLocation==null||fUniform1i==null||fUniform1f==null||fUniform3f==null||fActiveTexture==null){
                Log("SHADER unavailable: missing GL entry points"); shaderOk=false; return;
            }
            uint vs = CompileShader(0x8B31, LitVertexShader, "vertex");
            uint fs = CompileShader(0x8B30, LitFragmentShader, "fragment");
            if(vs==0||fs==0){ shaderOk=false; return; }
            shaderProg = fCreateProgram();
            if(shaderProg==0){ Log("SHADER program create failed"); shaderOk=false; return; }
            fAttachShader(shaderProg, vs); fAttachShader(shaderProg, fs); fLinkProgram(shaderProg);
            int ok=0; fGetProgramiv(shaderProg, 0x8B82, out ok);
            int len=0; fGetProgramiv(shaderProg, 0x8B84, out len);
            if(len>1){ var sb=new StringBuilder(len+1); int wr=0; fGetProgramInfoLog(shaderProg, len, out wr, sb); Log("SHADER LINK: "+sb.ToString().Trim()); }
            if(ok==0){ Log("SHADER LINK FAIL"); shaderProg=0; shaderOk=false; return; }
            uAlbedo=fGetUniformLocation(shaderProg,"uAlbedo");
            uNormalMap=fGetUniformLocation(shaderProg,"uNormalMap");
            uSpecMap=fGetUniformLocation(shaderProg,"uSpecMap");
            uEmissiveMap=fGetUniformLocation(shaderProg,"uEmissiveMap");
            uHasNormal=fGetUniformLocation(shaderProg,"uHasNormal");
            uHasSpec=fGetUniformLocation(shaderProg,"uHasSpec");
            uHasEmissive=fGetUniformLocation(shaderProg,"uHasEmissive");
            uFlipY=fGetUniformLocation(shaderProg,"uFlipY");
            uNormalStrength=fGetUniformLocation(shaderProg,"uNormalStrength");
            uLightDir=fGetUniformLocation(shaderProg,"uLightDir");
            uFillDir=fGetUniformLocation(shaderProg,"uFillDir");
            uTint=fGetUniformLocation(shaderProg,"uTint"); uEmissiveTint=fGetUniformLocation(shaderProg,"uEmissiveTint");
            uOpacity=fGetUniformLocation(shaderProg,"uOpacity"); uUseAlbedoAlpha=fGetUniformLocation(shaderProg,"uUseAlbedoAlpha"); uAlphaTest=fGetUniformLocation(shaderProg,"uAlphaTest"); uTime=fGetUniformLocation(shaderProg,"uTime"); uIsHair=fGetUniformLocation(shaderProg,"uIsHair"); uHairAmp=fGetUniformLocation(shaderProg,"uHairAmp"); uLightMul=fGetUniformLocation(shaderProg,"uLightMul");
            uColorMask=fGetUniformLocation(shaderProg,"uColorMask"); uUseColorMask=fGetUniformLocation(shaderProg,"uUseColorMask");
            uColorA=fGetUniformLocation(shaderProg,"uColorA"); uColorB=fGetUniformLocation(shaderProg,"uColorB");
            uDarkOrb=fGetUniformLocation(shaderProg,"uDarkOrb");
            uOrbCenter=fGetUniformLocation(shaderProg,"uOrbCenter");
            fUseProgram(shaderProg);
            fUniform1i(uAlbedo, 0); fUniform1i(uNormalMap, 1); fUniform1i(uSpecMap, 2); fUniform1i(uEmissiveMap, 3); fUniform1i(uColorMask, 4);
            fUseProgram(0);
            // FX overlay shader (additive glow / liquids / dark-matter orb layers)
            uint fvs = CompileShader(0x8B31, FxVertexShader, "fx_vertex");
            uint ffs = CompileShader(0x8B30, FxFragmentShader, "fx_fragment");
            if(fvs!=0 && ffs!=0){
                uint fp=fCreateProgram();
                if(fp!=0){
                    fAttachShader(fp, fvs); fAttachShader(fp, ffs); fLinkProgram(fp);
                    int ok2=0; fGetProgramiv(fp, 0x8B82, out ok2);
                    int len2=0; fGetProgramiv(fp, 0x8B84, out len2);
                    if(len2>1){ var sb2=new StringBuilder(len2+1); int wr2=0; fGetProgramInfoLog(fp, len2, out wr2, sb2); Log("FX SHADER LINK: "+sb2.ToString().Trim()); }
                    if(ok2!=0){
                        fxProg=fp; fxOk=true;
                        fxU_Tex=fGetUniformLocation(fxProg,"uTex"); fxU_Color=fGetUniformLocation(fxProg,"uColor"); fxU_Alpha=fGetUniformLocation(fxProg,"uAlpha");
                        fxU_Time=fGetUniformLocation(fxProg,"uTime"); fxU_Mode=fGetUniformLocation(fxProg,"uMode"); fxU_Spin=fGetUniformLocation(fxProg,"uSpin"); fxU_Phase=fGetUniformLocation(fxProg,"uPhase");
                        fxU_ScrollU=fGetUniformLocation(fxProg,"uScrollU"); fxU_ScrollV=fGetUniformLocation(fxProg,"uScrollV");
                        fxU_UvCx=fGetUniformLocation(fxProg,"uUvCx"); fxU_UvCy=fGetUniformLocation(fxProg,"uUvCy"); fxU_UvRx=fGetUniformLocation(fxProg,"uUvRx"); fxU_UvRy=fGetUniformLocation(fxProg,"uUvRy");
                        Log("FX SHADER ready prog="+fxProg);
                    }
                }
            }
            EnsureWhiteTexture();
            shaderOk = true;
            Log("SHADER ready prog="+shaderProg+" locs a/n/s/e="+uAlbedo+","+uNormalMap+","+uSpecMap+","+uEmissiveMap);
        }catch(Exception ex){ Log("SHADER INIT ERR "+ex.Message); shaderOk=false; }
    }
    protected override void OnHandleCreated(EventArgs e){ base.OnHandleCreated(e);
        try{ typeof(Panel).InvokeMember("SetStyle", System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic|System.Reflection.BindingFlags.InvokeMethod, null, glHost, new object[]{ ControlStyles.AllPaintingInWmPaint|ControlStyles.Opaque|ControlStyles.UserPaint, true }); }catch{}
        hdc = Gdi.GetDC(glHost.Handle); var pfd = new Gdi.PIXELFORMATDESCRIPTOR(); pfd.nSize=(ushort)Marshal.SizeOf(typeof(Gdi.PIXELFORMATDESCRIPTOR)); pfd.nVersion=1; pfd.dwFlags=0x00000004|0x00000020|0x00000001; pfd.iPixelType=0; pfd.cColorBits=32; pfd.cDepthBits=24; int pf = Gdi.ChoosePixelFormat(hdc, ref pfd).ToInt32(); Gdi.SetPixelFormat(hdc,pf,ref pfd); hglrc = GL.wglCreateContext(hdc); GL.wglMakeCurrent(hdc,hglrc); GL.glEnable(GL.DEPTH_TEST); InitShader(); SetupProjection(); if(timer==null){ timer=new Timer{Interval=16}; timer.Tick+=(s2,e2)=>{ TickAnim(); glHost.Invalidate(); MaybeRunAudit(); }; } timer.Start(); }
    void SetupProjection(){ int w=Math.Max(1,glHost.ClientSize.Width); int h=Math.Max(1,glHost.ClientSize.Height); GL.glViewport(0,0,w,h); GL.glMatrixMode(GL.PROJECTION); GL.glLoadIdentity(); double aspect = w/(double)h; GL.glFrustum(-aspect*0.05, aspect*0.05, -0.05, 0.05, 0.05, 100000.0); GL.glMatrixMode(GL.MODELVIEW); }
    protected override void OnResize(EventArgs e){ base.OnResize(e); if(hdc!=IntPtr.Zero){ SetupProjection(); glHost.Invalidate(); } }

    void TriggerHit(){ if(champAnim){ PlayChampCategory("jump"); UpdateAnimLabel(); return; } lastHit=DateTime.UtcNow; UpdateAnimLabel(); try{ glHost.Invalidate(); }catch{} }
    double NowSeconds(){ return (DateTime.UtcNow-animStart).TotalSeconds; }
    bool HitActive(){ double age=(DateTime.UtcNow-lastHit).TotalSeconds; return age>=0 && age<HitDuration; }
    float HitAge(){ double age=(DateTime.UtcNow-lastHit).TotalSeconds; return age<0?0f:(float)age; }
    // ---- TPL-baked weapon animation: idle / shoot / reload ----
    AnimClip FindClipExact(string name){ return (animCur!=null && !string.IsNullOrEmpty(name)) ? animCur.Find(name) : null; }
    AnimClip PickFirstClip(params string[] names){ foreach(var n in names){ var c=FindClipExact(n); if(c!=null) return c; } return null; }
    string PickIdleClipName(){ var c=PickFirstClip("IDLE","idle","QD_IDLE","qd_idle","idle_q_d"); return c!=null?c.Name:""; }
    string PickShootClipName(){
        var c=PickFirstClip("SHOOT","shoot","SHOOT_SUPERSHOTGUN","shoot_right","SHOOT_Q2SUPERSHOTGUN","q_shoot","shoot_q_d","shoot_left","SHOOT_SUPERSHOTGUN_LEFT");
        if(c==null && animCur!=null){ foreach(var cc in animCur.Clips){ var l=cc.Name.ToLowerInvariant(); if(l.Contains("shoot") && !l.Contains("stop") && !l.Contains("empty")) return cc.Name; } }
        return c!=null?c.Name:"";
    }
    List<AnimClip> PickReloadClips(){
        var list=new List<AnimClip>(); if(animCur==null) return list;
        foreach(var c in animCur.Clips) if(c.Name.IndexOf("reload",StringComparison.OrdinalIgnoreCase)>=0) list.Add(c);
        if(list.Count>0){ list.Sort((a,b)=>a.Start.CompareTo(b.Start)); return list; }
        var cyl=new List<AnimClip>();
        foreach(var c in animCur.Clips){ var l=c.Name.ToLowerInvariant(); if(l.StartsWith("cyl") && l.EndsWith("_in")) cyl.Add(c); }
        if(cyl.Count>0){ cyl.Sort((a,b)=>a.Start.CompareTo(b.Start)); return cyl; }
        var one=PickFirstClip("OUT_OF_AMMO","out_of_ammo","shoot_stop","SHOOT_STOP","shoot_stop_q_d","idle_empty");
        if(one!=null) list.Add(one);
        return list;
    }
    string ReloadSeqLabel(){ if(clipReloadSeq==null || clipReloadSeq.Count==0) return "-"; var parts=new List<string>(); foreach(var c in clipReloadSeq) parts.Add(c.Name); return string.Join("+",parts.ToArray()); }
    void StartClip(AnimClip c, bool loop, string kind){
        bool logIt = kind=="reload" || kind=="custom" || (kind=="shoot" && (clipCur==null || playKind!="shoot" || (c!=null && clipCur.Name!=c.Name)));
        clipCur=c; clipLoop=loop; clipStartTime=NowSeconds(); playKind=kind;
        if(logIt) Log("ANIM CLIP "+(c!=null?c.Name:"-")+" kind="+kind+" frames="+(c!=null?c.Start.ToString("0.##")+".."+c.End.ToString("0.##"):"-")+" dur="+(c!=null?c.Time.ToString("0.###"):"-"));
    }
    void PlayIdleAnim(){ if(animCur==null) return; var c=FindClipExact(clipIdleName); if(c!=null) StartClip(c,true,"idle"); else { clipCur=null; animDeltas=null; } }
    void PlayShootAnim(){ if(animCur==null || string.IsNullOrEmpty(clipShootName)) return; var c=FindClipExact(clipShootName); if(c!=null) StartClip(c,false,"shoot"); }
    void ReloadWeapon(){
        if(champAnim){ PlayChampCategory("move"); return; }
        if(animCur==null || clipReloadSeq==null || clipReloadSeq.Count==0){ SetStatus("No reload animation for this weapon"); if(animLabel!=null) animLabel.Text="Reload: no clip"; return; }
        reloadSeqIdx=0; var c=clipReloadSeq[0]; StartClip(c,false,"reload"); SetStatus("Reload: "+c.Name); if(!string.IsNullOrEmpty(currentModelPath) && btnReload!=null) { } EnsureAnimUpdated(); glHost.Invalidate();
    }
    string FindProjectRoot(){
        var cands=new List<string>();
        cands.Add(Path.GetFullPath(Path.Combine(exeDir,"..","..","..")));
        cands.Add(@"D:\prj\qlive");
        foreach(var c in cands){ try{ if(Directory.Exists(Path.Combine(c,"qc_animations"))) return c; }catch{} }
        return @"D:\prj\qlive";
    }
    string ChampClipCategory(ChampClipEntry e){
        if(!string.IsNullOrEmpty(e.Category)) return e.Category;
        var u=(e.File??"").ToUpperInvariant();
        if(u.Contains("JUMP")) return "jump";
        if(u.Contains("SHOOT")||u.Contains("ATTACK")) return "shoot";
        if(u.Contains("MOVE")||u.Contains("RUN")||u.Contains("WALK")) return "move";
        if(u.Contains("IDLE")) return "idle";
        if(u.Contains("APPEAR")||u.Contains("APPLY")||u.Contains("SELECTION")) return "appear";
        return "other";
    }
    bool InitChampAnim(Model m){
        champAnim=false; champRestPose=false; champClip=null; champClipFile=""; champEntries=null; champIdleFile=""; champMoveFile=""; champShootFile=""; champJumpFile=""; champLastFrame=-1; champLastPos=-1; champSkin=null;
        if(m==null || m.Rig==null || string.IsNullOrEmpty(m.Rig.Token)) return false;
        champToken=m.Rig.Token.ToLowerInvariant();
        string root=FindProjectRoot();
        string manPath=Path.Combine(root,"qc_animations",champToken,"MANIFEST.json");
        if(!File.Exists(manPath)) return false;
        var entries=new List<ChampClipEntry>();
        try{
            var man=MiniJson.AsDict(MiniJson.Parse(File.ReadAllText(manPath)));
            var clips=MiniJson.AsList(man!=null && man.ContainsKey("clips")?man["clips"]:null);
            if(clips!=null) foreach(var ci in clips){
                var cd=MiniJson.AsDict(ci); if(cd==null) continue;
                string file=MiniJson.StrVal(cd,"file",""); if(string.IsNullOrEmpty(file)) continue;
                if(!File.Exists(Path.Combine(root,"qc_animations",champToken,file))) continue;
                var e=new ChampClipEntry{File=file,Category=MiniJson.StrVal(cd,"category","")}; entries.Add(e);
            }
        }catch(Exception ex){ Log("CHAMP MANIFEST ERR "+ex.Message); }
        if(entries.Count==0) return false;
        champEntries=entries;
        // pick representative clips per category
        foreach(var e in entries){
            string cat=ChampClipCategory(e); string u=e.File.ToUpperInvariant();
            if(cat=="idle"){ if(champIdleFile=="" || u.Contains("IDLE_CYCLE")) { if(!(champIdleFile!="" && champIdleFile.ToUpperInvariant().Contains("IDLE_CYCLE"))) champIdleFile=e.File; } }
            if(cat=="move"){ if(champMoveFile=="" || u.Contains("FWD_MOVE")) champMoveFile=e.File; }
            if(cat=="weapon_shoot" || cat=="shoot" || cat=="attack"){ if(champShootFile=="" || u.StartsWith("MGUN_SHOOT") || u.StartsWith("LAUNH_SHOOT")) champShootFile=e.File; }
            if(cat=="jump_fall" || cat=="jump"){ if(champJumpFile=="" || u.Contains("JUMP_FORWARD")) champJumpFile=e.File; }
        }
        string ownPref=ChampFilePrefix(champToken);
        foreach(var e in entries){ string u=e.File.ToUpperInvariant(); if(u.StartsWith(ownPref+"_") && u.Contains("JUMP_FORWARD")){ champJumpFile=e.File; break; } }
        if(champJumpFile=="") foreach(var e in entries){ string u=e.File.ToUpperInvariant(); if(u.Contains("JUMP_FORWARD")){ champJumpFile=e.File; break; } }
        foreach(var e in entries){ string u=e.File.ToUpperInvariant(); if(u.StartsWith("MGUN_SHOOT_") && !u.Contains("CROUCH")){ champShootFile=e.File; break; } }
        if(champMoveFile=="") foreach(var e in entries) if(ChampClipCategory(e)=="move" || e.File.ToUpperInvariant().Contains("MOVE")) { champMoveFile=e.File; break; }
        if(champShootFile=="") foreach(var e in entries) if(e.File.ToUpperInvariant().Contains("SHOOT")) { champShootFile=e.File; break; }
        if(champJumpFile=="") foreach(var e in entries) if(e.File.ToUpperInvariant().Contains("JUMP")) { champJumpFile=e.File; break; }
        if(champIdleFile=="") champIdleFile=(champMoveFile!=""?champMoveFile:(champEntries.Count>0?champEntries[0].File:""));
        if(champIdleFile=="") return false;
        champAnim=true;
        if(btnReload!=null) btnReload.Text="Move"; if(btnFire!=null) btnFire.Text="Shoot"; if(btnHit!=null) btnHit.Text="Jump";
        string startClip=startupAnimClip; startupReload=false; if(string.IsNullOrEmpty(auditDir)) startupAnimClip="";
        string initial=champIdleFile;
        if(!string.IsNullOrEmpty(startClip)){
            string want=startClip.ToLowerInvariant(); if(want=="jump") want="jump_fall"; if(want=="attack"||want=="shoot") want="weapon_shoot";
            string pref=(want=="idle")?"IDLE_CYCLE":(want=="move")?"FWD_MOVE":(want=="weapon_shoot")?"LAUNH_SHOOT":(want=="jump_fall")?"JUMP_FORWARD":null;
            ChampClipEntry pick=null;
            if(pref!=null) foreach(var e in entries){ if(string.Equals(ChampClipCategory(e),want,StringComparison.OrdinalIgnoreCase) && e.File.IndexOf(pref,StringComparison.OrdinalIgnoreCase)>=0){ pick=e; break; } }
            if(pick==null) foreach(var e in entries){ if(string.Equals(ChampClipCategory(e),want,StringComparison.OrdinalIgnoreCase)){ pick=e; break; } }
            if(pick==null) foreach(var e in entries){ if(e.File.IndexOf(startClip,StringComparison.OrdinalIgnoreCase)>=0){ pick=e; break; } }
            if(pick!=null) initial=pick.File;
        }
        Log("CHAMP ANIM "+champToken+" clips="+entries.Count+" idle="+champIdleFile+" move="+champMoveFile+" shoot="+champShootFile+" jump="+champJumpFile);
        if(!string.IsNullOrEmpty(startClip)) return PlayChampClipFile(initial,true);
        animPlaying=false; champRestPose=true; champClip=null; champClipFile=""; champLastFrame=-1; champLastPos=-1;
        if(btnAnimPlay!=null) btnAnimPlay.Text="Play";
        Log("CHAMP POSE rest (default)");
        return true;
    }
    ChampClipData LoadChampClip(string token,string file){
        string key=token+"/"+file;
        ChampClipData hit; if(champClipCache.TryGetValue(key,out hit)) return hit;
        try{
            string script=FindScript("champion-clip.mjs"); if(script==null){ Log("CHAMP CLIP script not found"); return null; }
            string node="node"; string nodeExe=Path.Combine(exeDir,"app","node","node.exe"); if(File.Exists(nodeExe)) node=nodeExe;
            string outDir=Path.Combine(Path.GetTempPath(),"modelviewer_native"); Directory.CreateDirectory(outDir);
            string outPath=Path.Combine(outDir,"clip_"+SanitizeFileToken(token+"_"+file)+".qca");
            var psi=new ProcessStartInfo(node,"\""+script+"\" \""+token+"\" \""+file+"\" \""+outPath+"\"");
            psi.WorkingDirectory=Path.GetDirectoryName(script); psi.UseShellExecute=false; psi.RedirectStandardOutput=true; psi.RedirectStandardError=true; psi.CreateNoWindow=true;
            var p=Process.Start(psi); var se=p.StandardError.ReadToEnd(); var so=p.StandardOutput.ReadToEnd(); p.WaitForExit();
            if(p.ExitCode!=0 || !File.Exists(outPath)){ Log("CHAMP CLIP ERR "+file+" "+se+" "+so); return null; }
            var b=File.ReadAllBytes(outPath);
            if(b.Length<32 || Encoding.ASCII.GetString(b,0,4)!="QCA1") return null;
            int fCount=BitConverter.ToInt32(b,4), sC=BitConverter.ToInt32(b,8), dC=BitConverter.ToInt32(b,12);
            int sT=BitConverter.ToInt32(b,24), dT=BitConverter.ToInt32(b,28);
            var c=new ChampClipData(); c.SampleCount=fCount; c.Fps=BitConverter.ToSingle(b,16); c.Duration=BitConverter.ToSingle(b,20);
            int p2=32;
            c.StaticIdx=new int[sC]; for(int i=0;i<sC;i++){ c.StaticIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.DynIdx=new int[dC]; for(int i=0;i<dC;i++){ c.DynIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.StaticTIdx=new int[sT]; for(int i=0;i<sT;i++){ c.StaticTIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.DynTIdx=new int[dT]; for(int i=0;i<dT;i++){ c.DynTIdx[i]=BitConverter.ToInt32(b,p2); p2+=4; }
            c.StaticRot=new float[sC][]; for(int i=0;i<sC;i++){ c.StaticRot[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8),BitConverter.ToSingle(b,p2+12)}; p2+=16; }
            c.Frames=new float[fCount][][];
            for(int f=0;f<fCount;f++){ var row=new float[dC][]; for(int i=0;i<dC;i++){ row[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8),BitConverter.ToSingle(b,p2+12)}; p2+=16; } c.Frames[f]=row; }
            if(c.StaticTIdx!=null && c.StaticTIdx.Length>0){ c.StaticT=new float[sT][]; for(int i=0;i<sT;i++){ c.StaticT[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8)}; p2+=12; } }
            if(c.DynTIdx!=null && c.DynTIdx.Length>0){ c.TransFrames=new float[fCount][][]; for(int f=0;f<fCount;f++){ var trow=new float[dT][]; for(int i=0;i<dT;i++){ trow[i]=new[]{BitConverter.ToSingle(b,p2),BitConverter.ToSingle(b,p2+4),BitConverter.ToSingle(b,p2+8)}; p2+=12; } c.TransFrames[f]=trow; } }
            champClipCache[key]=c; return c;
        }catch(Exception ex){ Log("CHAMP CLIP EX "+ex.Message); return null; }
    }
    bool PlayChampClipFile(string file,bool loop){
        if(!champAnim || model==null || model.Rig==null || string.IsNullOrEmpty(file)) return false;
        var clip=LoadChampClip(champToken,file); if(clip==null || clip.SampleCount<=0) return false;
        champClip=clip; champClipFile=file; champClipLoop=loop; champClipStart=NowSeconds(); champLastFrame=-1; champRestPose=false; animPlaying=true;
        if(btnAnimPlay!=null) btnAnimPlay.Text="Pause";
        ApplyChampFrame(0f); champLastPos=0;
        Log("CHAMP CLIP "+file+" frames="+clip.SampleCount+" dur="+clip.Duration.ToString("0.###")+" fps="+clip.Fps.ToString("0.#")+" speed="+champAnimSpeed.ToString("0.##"));
        glHost.Invalidate();
        return true;
    }
    void PlayChampCategory(string cat){
        if(!champAnim) return;
        string file=cat=="shoot"?champShootFile:(cat=="jump"?champJumpFile:champMoveFile);
        if(string.IsNullOrEmpty(file)) file=champIdleFile;
        if(!string.IsNullOrEmpty(file)) PlayChampClipFile(file,cat=="move"||cat=="idle");
    }
    static float[] QSlerp(float[] a,float[] b,float t){
        if(a==null || a.Length<4) return b;
        if(b==null || b.Length<4) return a;
        if(t<=0f) return a; if(t>=1f) return b;
        float ax=a[0],ay=a[1],az=a[2],aw=a[3], bx=b[0],by=b[1],bz=b[2],bw=b[3];
        float dot=ax*bx+ay*by+az*bz+aw*bw;
        if(dot<0f){ bx=-bx; by=-by; bz=-bz; bw=-bw; dot=-dot; }
        if(dot>0.9995f){
            float x=ax+(bx-ax)*t, y=ay+(by-ay)*t, z=az+(bz-az)*t, w=aw+(bw-aw)*t;
            float l=(float)Math.Sqrt(x*x+y*y+z*z+w*w); if(l<1e-8f) l=1f;
            return new[]{x/l,y/l,z/l,w/l};
        }
        float th=(float)Math.Acos(Math.Max(-1f,Math.Min(1f,dot)));
        float s=(float)Math.Sin(th); if(Math.Abs(s)<1e-6f) return a;
        float wa=(float)Math.Sin((1f-t)*th)/s, wb=(float)Math.Sin(t*th)/s;
        return new[]{ax*wa+bx*wb, ay*wa+by*wb, az*wa+bz*wb, aw*wa+bw*wb};
    }
    void ApplyChampFrame(float frame){
        if(model==null || model.Rig==null || champClip==null) return;
        var rig=model.Rig; var clip=champClip; int n=rig.N;
        if(n<=0 || rig.World==null) return;
        var lq=new float[n][];
        var lt=new float[n][];
        for(int i=0;i<n;i++){
            float[] bq=new float[]{rig.BindQ[i*4],rig.BindQ[i*4+1],rig.BindQ[i*4+2],rig.BindQ[i*4+3]};
            lq[i]=bq;
            lt[i]=new float[]{rig.Pos[i*3],rig.Pos[i*3+1],rig.Pos[i*3+2]};
        }
        // Static segment: absolute local rotations and translations.
        for(int k=0;k<clip.StaticIdx.Length;k++){
            int bi=clip.StaticIdx[k]; if(bi<0 || bi>=n || rig.Skip[bi]) continue;
            lq[bi]=clip.StaticRot[k];
        }
        if(clip.StaticTIdx!=null && clip.StaticT!=null){
            for(int k=0;k<clip.StaticTIdx.Length && k<clip.StaticT.Length;k++){
                int bi=clip.StaticTIdx[k]; if(bi<0 || bi>=n || rig.Skip[bi]) continue;
                lt[bi]=new float[]{clip.StaticT[k][0],clip.StaticT[k][1],clip.StaticT[k][2]};
            }
        }
        // Dynamic segment: per-frame deltas on top of bind local rotation/translation,
        // interpolated between neighbouring samples for smooth (non-stepped) playback.
        float maxF=Math.Max(0,clip.SampleCount-1);
        float ff=Math.Max(0f,Math.Min(maxF,frame));
        int f0=(int)Math.Floor(ff); if(f0<0) f0=0; if(f0>=clip.SampleCount) f0=clip.SampleCount-1;
        int f1=Math.Min(clip.SampleCount-1,f0+1); float ft=ff-f0; if(f1==f0) ft=0f;
        if(clip.SampleCount>0 && clip.Frames!=null){
            var row=clip.Frames[f0]; var row1=clip.Frames[f1];
            for(int k=0;k<clip.DynIdx.Length && k<row.Length;k++){
                int bi=clip.DynIdx[k]; if(bi<0 || bi>=n || rig.Skip[bi]) continue;
                var bq=new float[]{rig.BindQ[bi*4],rig.BindQ[bi*4+1],rig.BindQ[bi*4+2],rig.BindQ[bi*4+3]};
                float[] q0=row[k]; float[] q1=(row1!=null && k<row1.Length)?row1[k]:q0;
                float[] dq=(ft>0.0001f)?QSlerp(q0,q1,ft):q0;
                lq[bi]=QMul(bq,dq);
            }
        }
        if(clip.TransFrames!=null && clip.DynTIdx!=null){
            var trow=clip.TransFrames[f0]; var trow1=clip.TransFrames[f1];
            for(int k=0;k<clip.DynTIdx.Length && k<trow.Length;k++){
                int bi=clip.DynTIdx[k]; if(bi<0 || bi>=n || rig.Skip[bi]) continue;
                float x=trow[k][0], y=trow[k][1], z=trow[k][2];
                if(ft>0.0001f && trow1!=null && k<trow1.Length){ x+=(trow1[k][0]-x)*ft; y+=(trow1[k][1]-y)*ft; z+=(trow1[k][2]-z)*ft; }
                lt[bi][0]+=x; lt[bi][1]+=y; lt[bi][2]+=z;
            }
        }
        var world=new float[n][];
        for(int i=0;i<n;i++){
            var local=MatTR(lq[i],lt[i][0],lt[i][1],lt[i][2]);
            int p=rig.Parent[i];
            world[i]=(p>=0 && p<n && world[p]!=null)?MMul(world[p],local):local;
        }
        if(champSkin==null || champSkin.Length!=n) champSkin=new float[n][];
        for(int i=0;i<n;i++) champSkin[i]=MMul(world[i],rig.BindInv[i]);
        foreach(var srf in model.Surfaces){
            if(srf.Companion || srf.RestFlat==null || srf.VBone==null || srf.VWeight==null) continue;
            int nv=srf.VWeight.Length/4;
            for(int i=0;i<nv;i++){
                if(i>=srf.Verts.Count) break;
                float x=srf.RestFlat[i*3], y=srf.RestFlat[i*3+1], z=srf.RestFlat[i*3+2];
                float ox=0f,oy=0f,oz=0f; float wsum=0f;
                for(int k=0;k<4;k++){
                    int wb=srf.VWeight[i*4+k]; if(wb==0) continue;
                    int b=srf.VBone[i*4+k]; if(b<0 || b>=n) b=0;
                    var mtx=champSkin[b]; float w=wb/255f; wsum+=w;
                    ox+=w*(mtx[0]*x+mtx[1]*y+mtx[2]*z+mtx[3]);
                    oy+=w*(mtx[4]*x+mtx[5]*y+mtx[6]*z+mtx[7]);
                    oz+=w*(mtx[8]*x+mtx[9]*y+mtx[10]*z+mtx[11]);
                }
                if(wsum>1e-5f){ ox/=wsum; oy/=wsum; oz/=wsum; }
                var v=srf.Verts[i]; v[0]=ox; v[1]=oy; v[2]=oz;
            }
            srf.ComputeNormals();
        }
        champLastFrame=f0;
    }
    void TickChampAnim(){
        if(!champAnim || champClip==null || model==null) return;
        if(!animPlaying) return;
        double spd=Math.Max(0.05,(double)champAnimSpeed);
        double dur=Math.Max(0.03,(double)champClip.Duration/spd);
        double el=NowSeconds()-champClipStart;
        if(el<0) el=0;
        if(el>=dur){
            if(champClipLoop) el=el%dur;
            else {
                if(!string.IsNullOrEmpty(champIdleFile) && champClipFile!=champIdleFile){ PlayChampClipFile(champIdleFile,true); return; }
                el%=dur;
            }
        }
        double pos=el*Math.Max(1f,champClip.Fps)*spd;
        if(pos<0) pos=0;
        double maxPos=Math.Max(0,champClip.SampleCount-1);
        if(pos>maxPos) pos=maxPos;
        double diff=champLastPos<0 ? 1.0 : Math.Abs(pos-champLastPos);
        if(diff>0.0001){
            champLastPos=pos;
            ApplyChampFrame((float)pos);
            glHost.Invalidate();
        }
    }
    void InitAnim(){
        try{
            animCur = (model!=null)?model.Anim:null; clipCur=null; animDeltas=null; animVisible=null; clipIdleName=""; clipShootName=""; clipReloadSeq=null; reloadSeqIdx=0; playKind="idle"; animFrameNow=0f;
            if(btnReload!=null) btnReload.Text="Reload"; if(btnFire!=null) btnFire.Text="Fire"; if(btnHit!=null) btnHit.Text="Hit";
            if(InitChampAnim(model)) return;
            if(animCur==null || animCur.Clips.Count==0) return;
            clipIdleName=PickIdleClipName(); clipShootName=PickShootClipName(); clipReloadSeq=PickReloadClips();
            bool doReload=startupReload; string doClip=startupAnimClip; startupReload=false; startupAnimClip="";
            Log("ANIM READY "+(model!=null?model.Name:"")+" clips="+animCur.Clips.Count+" frames="+animCur.Frames+" idle="+(clipIdleName==""?"-":clipIdleName)+" shoot="+(clipShootName==""?"-":clipShootName)+" reload="+ReloadSeqLabel());
            if(!string.IsNullOrEmpty(doClip)){
                var sc=FindClipExact(doClip);
                if(sc==null) foreach(var cc in animCur.Clips) if(cc.Name.IndexOf(doClip,StringComparison.OrdinalIgnoreCase)>=0){ sc=cc; break; }
                if(sc!=null){ StartClip(sc,true,"custom"); EnsureAnimUpdated(); return; }
            }
            if(doReload){ ReloadWeapon(); EnsureAnimUpdated(); return; }
            PlayIdleAnim(); EnsureAnimUpdated();
        }catch(Exception ex){ Log("ANIM INIT ERR "+ex.Message); }
    }
    void EnsureAnimUpdated(){
        try{
            if(animCur==null || clipCur==null){ animDeltas=null; animVisible=null; return; }
            for(int guard=0; guard<6; guard++){
                double dur=Math.Max(0.05,(double)clipCur.Time); double el=NowSeconds()-clipStartTime; float u;
                if(clipLoop) u=(float)((el % dur)/dur);
                else if(el>=dur){
                    if(playKind=="reload" && clipReloadSeq!=null && reloadSeqIdx+1<clipReloadSeq.Count){ reloadSeqIdx++; clipCur=clipReloadSeq[reloadSeqIdx]; clipStartTime=NowSeconds(); Log("ANIM RELOAD step="+clipCur.Name); continue; }
                    if(playKind!="idle"){
                        if(!string.IsNullOrEmpty(clipIdleName)){ var ic=FindClipExact(clipIdleName); if(ic!=null){ StartClip(ic,true,"idle"); continue; } }
                        if(playKind=="shoot" || playKind=="reload" || playKind=="custom"){
                            // no idle clip: return to bind pose
                            clipCur=null; animDeltas=null; animVisible=null; playKind="idle"; return;
                        }
                    }
                    u=1f;
                } else u=(float)(el/dur);
                animFrameNow=clipCur.Start+(clipCur.End-clipCur.Start)*u;
                animDeltas=animCur.ComputeDeltas(animFrameNow); animVisible=animCur.Visible;
                return;
            }
        }catch(Exception ex){ Log("ANIM TICK ERR "+ex.Message); }
    }
    bool AnimNodeVisible(Surface s){
        if(animVisible==null || s==null || s.AnimNode<0 || s.AnimNode>=animVisible.Length) return true;
        return animVisible[s.AnimNode];
    }
    void PushSurfaceAnim(Surface s){
        if(animDeltas==null || s==null || s.AnimNode<0 || s.AnimNode>=animDeltas.Length) return;
        var m=animDeltas[s.AnimNode]; if(m==null) return;
        GL.glMultMatrixf(AnimMath.ToGl(m));
    }
    void TickAnim(){
        try{
            if(compSfxLib!=null) compSfxLib.Update();
            if(compVoLib!=null) compVoLib.Update();
            TickCompanionAnim();
            TickWeaponFx();
            if(qlPlayer!=null){ TickQlPlayerAnim(); UpdateAnimLabel(); return; }
            if(champAnim){ TickChampAnim(); UpdateAnimLabel(); return; }
            EnsureAnimUpdated();
            if(model!=null && wProfile!=null && wProfile.Kind!="melee"){
                if(autoFire && burstLeft==0 && DateTime.UtcNow>=nextFire) FireWeapon();
                UpdateAnimLabel();
            }
            if(model!=null && model.HasGauntletAnim()){
                if(autoAttack){
                    var now=DateTime.UtcNow;
                    if((now-lastAutoHit).TotalSeconds >= 0.85){ lastAutoHit=now; TriggerHit(); }
                }
                UpdateAnimLabel();
            }
            if(!animPlaying || model==null || model.FrameCount<=1) return;
            var now2=DateTime.UtcNow; double step = 1.0/Math.Max(1,animFps);
            if((now2-animLast).TotalSeconds < step) return;
            animLast = now2;
            int next = (model.CurrentFrame + 1) % model.FrameCount;
            model.SetFrame(next);
            UpdateAnimLabel();
        }catch{}
    }
    void ShowStandardPose(){
        if(!champAnim || model==null) return;
        animPlaying=false; champRestPose=true; champClip=null; champClipFile=""; champLastFrame=-1; champLastPos=-1;
        if(btnAnimPlay!=null) btnAnimPlay.Text="Play";
        foreach(var srf in model.Surfaces){
            if(srf.Companion || srf.RestFlat==null) continue;
            int n=Math.Min(srf.Verts.Count, srf.RestFlat.Length/3);
            for(int i=0;i<n;i++){ var v=srf.Verts[i]; v[0]=srf.RestFlat[i*3]; v[1]=srf.RestFlat[i*3+1]; v[2]=srf.RestFlat[i*3+2]; }
            srf.ComputeNormals();
        }
        UpdateAnimLabel(); glHost.Invalidate();
        Log("POSE rest (standard)");
    }
    void ToggleAnim(){
        if(qlPlayer!=null){
            if(qlPlayer.CurrentClip==null){ var c=PickQlIdleClip(qlPlayer); if(c==null) return; PlayQlClip(c,true); return; }
            if(!qlPlayer.Playing && qlPlayer.CurrentClip.Loop<=0 && qlPlayer.ClipFrame>=qlPlayer.CurrentClip.Num-1){ PlayQlClip(qlPlayer.CurrentClip,true); return; }
            qlPlayer.Playing=!qlPlayer.Playing; animLast=DateTime.UtcNow;
            if(btnAnimPlay!=null) btnAnimPlay.Text=qlPlayer.Playing?"Pause":"Play";
            UpdateAnimLabel(); glHost.Invalidate(); return;
        }
        if(champAnim){
            if(champRestPose || champClip==null){ string file=string.IsNullOrEmpty(champIdleFile)?champMoveFile:champIdleFile; if(!string.IsNullOrEmpty(file)) PlayChampClipFile(file,true); return; }
            animPlaying=!animPlaying;
            if(btnAnimPlay!=null) btnAnimPlay.Text = animPlaying?"Pause":"Play";
            if(animPlaying && champClip!=null && champLastPos>=0) champClipStart=NowSeconds()-champLastPos/Math.Max(0.05, (double)Math.Max(1f,champClip.Fps)*champAnimSpeed);
            else champClipStart=NowSeconds();
            glHost.Invalidate(); return;
        }
        if(model!=null && wProfile!=null && wProfile.Kind!="melee"){
            autoFire=!autoFire; if(btnAnimPlay!=null) btnAnimPlay.Text = autoFire?"Pause":"Play";
            if(autoFire){ nextFire=DateTime.MinValue; FireWeapon(); }
            glHost.Invalidate(); return;
        }
        if(model!=null && model.HasGauntletAnim() && model.FrameCount<=1){
            autoAttack=!autoAttack; if(btnAnimPlay!=null) btnAnimPlay.Text = autoAttack?"Pause":"Play";
            if(autoAttack){ lastAutoHit=DateTime.UtcNow; TriggerHit(); }
            glHost.Invalidate(); return;
        }
        animPlaying=!animPlaying; if(btnAnimPlay!=null) btnAnimPlay.Text = animPlaying?"Pause":"Play"; animLast=DateTime.UtcNow;
    }
    void StepAnim(int delta){
        if(qlPlayer!=null){
            var c=qlPlayer.CurrentClip; if(c==null) return;
            qlPlayer.Playing=false; if(btnAnimPlay!=null) btnAnimPlay.Text="Play";
            int f=qlPlayer.ClipFrame+delta; if(f<0) f=c.Num-1; if(f>=c.Num) f=0;
            qlPlayer.ClipTime=f/Math.Max(1.0,(double)c.Fps);
            ApplyQlPlayerClipFrame(f); UpdateAnimLabel(); glHost.Invalidate(); return;
        }
        if(champAnim){
            if(champClip==null || champRestPose){ string file=string.IsNullOrEmpty(champIdleFile)?champMoveFile:champIdleFile; if(!string.IsNullOrEmpty(file)) PlayChampClipFile(file,true); }
            if(champClip!=null){ animPlaying=false; if(btnAnimPlay!=null) btnAnimPlay.Text="Play"; int f=champLastFrame+delta; if(f<0) f=champClip.SampleCount-1; if(f>=champClip.SampleCount) f=0; champLastPos=f; ApplyChampFrame((float)f); UpdateAnimLabel(); glHost.Invalidate(); }
            return;
        }
        if(model==null||model.FrameCount<=1) return; animPlaying=false; if(btnAnimPlay!=null) btnAnimPlay.Text="Play"; int f2=model.CurrentFrame+delta; if(f2<0) f2=model.FrameCount-1; if(f2>=model.FrameCount) f2=0; model.SetFrame(f2); UpdateAnimLabel(); glHost.Invalidate(); }
    void UpdateAnimLabel(){ if(animLabel==null) return; if(qlPlayer!=null){ var c=qlPlayer.CurrentClip; if(c==null){ animLabel.Text="QL player: "+qlPlayer.Name+(qlPlayer.Clips.Count==0?" (static, no animation.cfg)":""); } else { animLabel.Text="QL: "+qlPlayer.Name+" | "+c.Name+" f"+(qlPlayer.ClipFrame+1)+"/"+c.Num+" @"+c.Fps+"fps"+(qlPlayer.Playing?"":" (paused)")+(string.IsNullOrEmpty(qlPlayer.CurrentSkin)?"":(" | skin="+qlPlayer.CurrentSkin)); } return; } if(model==null){ animLabel.Text="Frame 0/0"; return; } if(champAnim){ if(champRestPose || champClip==null){ animLabel.Text="Standard pose"; return; } string clipTxt=("Clip: "+champClipFile+"  f"+(champLastFrame+1)+"/"+champClip.SampleCount+" x"+champAnimSpeed.ToString("0.##")+(animPlaying?"":" (paused)")); animLabel.Text=clipTxt; return; } if(wProfile!=null && wProfile.Kind!="melee"){ string more = clipCur!=null ? (" | anim="+clipCur.Name+(playKind=="reload"?" (reload)":(playKind=="shoot"?" (fire)":""))) : ""; animLabel.Text = "Fire: "+wProfile.Kind + (autoFire?" (auto)":"") + (HitActive()?" | HIT":"") + more; if(playKind=="reload" && clipCur!=null) animLabel.Text += " f"+animFrameNow.ToString("0.#"); return; } if(model.HasGauntletAnim()){ animLabel.Text = "Gauntlet anim" + (autoAttack?" (auto hit)":"") + (HitActive()?" | HIT!":""); return; } animLabel.Text = "Frame "+(model.CurrentFrame+1)+"/"+model.FrameCount + (model.FrameCount>1?"":" (static)"); }

    void RenderGL(){
        if(hglrc==IntPtr.Zero) return;
        if(!GL.wglMakeCurrent(hdc,hglrc)) return;
        if(glHost.Width<10||glHost.Height<10) return;
        SetupProjection();
        GL.glViewport(0,0,Math.Max(1,glHost.ClientSize.Width),Math.Max(1,glHost.ClientSize.Height));
        GL.glClearColor(0.12f,0.14f,0.16f,1f); GL.glClear(GL.COLOR_BUFFER_BIT|GL.DEPTH_BUFFER_BIT);
        GL.glMatrixMode(GL.MODELVIEW); GL.glLoadIdentity();
        float d = dist; if(float.IsNaN(d)||float.IsInfinity(d)||d<1) d=60f;
        GL.glTranslatef(0,0,-d); GL.glRotatef(pitch,1,0,0); GL.glRotatef(yaw,0,1,0); GL.glTranslatef(panX,panY,0);
        DrawGrid();
        if(model!=null && model.Surfaces.Count>0){
            var c=model.Center();
            float r=model.Radius(); if(r<0.0001f) r=1f;
            float target = 7.0f; // fit model inside grid
            float sc = useOriginalScale ? 1f : (target / r);
            GL.glPushMatrix();
            GL.glScalef(sc,sc,sc);
            GL.glTranslatef(-c[0],-c[1],-c[2]);
            GL.glPushMatrix();
            ApplyGunRecoil();
            DrawModel();
            DrawSurfaceFx();
            GL.glPopMatrix();
            DrawWeaponFx();
            GL.glPopMatrix();
        } else {
            DrawPlaceholder();
        }
        Gdi.SwapBuffers(hdc);
        fpsFrames++; var now=DateTime.UtcNow; var dt=(now-fpsLast).TotalSeconds; if(dt>=0.5){ fpsValue=fpsFrames/dt; fpsFrames=0; fpsLast=now; try{ var baseText=statusLabel.Text; int bar=baseText.IndexOf(" | FPS:"); if(bar>=0) baseText=baseText.Substring(0,bar); statusLabel.Text = baseText + " | FPS: " + fpsValue.ToString("0.0"); }catch{} }
    }
    bool ProjectToScreen(float[] v, float[] c, float sc, float d, int w, int h, out float sx, out float sy, out float ez){
        float x=(v[0]-c[0])*sc+panX, y=(v[1]-c[1])*sc+panY, z=(v[2]-c[2])*sc;
        double yr=yaw*Math.PI/180.0, pr=pitch*Math.PI/180.0;
        float cy=(float)Math.Cos(yr), syw=(float)Math.Sin(yr);
        float x1=x*cy+z*syw, z1=-x*syw+z*cy, y1=y;
        float cp=(float)Math.Cos(pr), sp=(float)Math.Sin(pr);
        float y2=y1*cp-z1*sp, z2=y1*sp+z1*cp-d;
        ez=z2; sx=0; sy=0;
        if(z2>=-0.05f) return false;
        float aspect=w/(float)Math.Max(1,h);
        float nx=(x1/(-z2))/(aspect*0.05f), ny=(y2/(-z2))/0.05f;
        sx=(nx*0.5f+0.5f)*w; sy=(1f-(ny*0.5f+0.5f))*h;
        return nx>=-1.06f && nx<=1.06f && ny>=-1.06f && ny<=1.06f;
    }
    void DrawScreenshotAnnotations(Bitmap bmp, int w, int h){
        if(model==null) return;
        try{
            using(var g=Graphics.FromImage(bmp)){
                g.SmoothingMode=System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
                g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAlias;
                string nm=model.Name??"";
                string ru; string canon=CanonicalWeapon(nm, out ru);
                bool isW=nm.StartsWith("wpn_",StringComparison.OrdinalIgnoreCase);
                string title=isW ? (canon+" / "+ru) : nm;
                int totalTris=0; foreach(var s in model.Surfaces) totalTris+=s.Tris.Count;
                string view=isW ? (System.Text.RegularExpressions.Regex.IsMatch(nm,"_tp$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)?"third-person":"first-person") : (champAnim?"champion":"model");
                string sub=nm+"  ·  "+view+"  ·  "+totalTris+" tris  ·  "+model.Surfaces.Count+" surfaces";
                float ts=Math.Max(15f, w*0.021f), ss=Math.Max(10f, w*0.0115f), ms=Math.Max(10f, w*0.0105f);
                using(var fT=new Font("Segoe UI",ts,FontStyle.Bold,GraphicsUnit.Pixel))
                using(var fS=new Font("Segoe UI",ss,FontStyle.Regular,GraphicsUnit.Pixel))
                using(var fM=new Font("Segoe UI",ms,FontStyle.Bold,GraphicsUnit.Pixel))
                using(var bBg=new SolidBrush(Color.FromArgb(188,10,12,16)))
                using(var bAcc=new SolidBrush(Color.FromArgb(240,88,188,255)))
                using(var bTxt=new SolidBrush(Color.White))
                using(var bSub=new SolidBrush(Color.FromArgb(220,224,230)))
                using(var bLeg=new SolidBrush(Color.FromArgb(170,10,12,16)))
                using(var pLine=new Pen(Color.FromArgb(230,88,188,255),2f))
                using(var pDark=new Pen(Color.FromArgb(230,10,12,16),2f)){
                    var szT=g.MeasureString(title,fT); var szS=g.MeasureString(sub,fS);
                    float pw=Math.Max(szT.Width,szS.Width)+28f, ph=szT.Height+szS.Height+22f;
                    g.FillRectangle(bBg,8,8,pw,ph); g.FillRectangle(bAcc,8,8,5,ph);
                    g.DrawString(title,fT,bTxt,18,12); g.DrawString(sub,fS,bSub,19,12+szT.Height);
                    // numbered markers for the largest visible surfaces
                    var surfs=model.Surfaces.Where(s=>s!=null && s.Visible && !s.HitOnly && s.Verts.Count>0).OrderByDescending(s=>s.Tris.Count).Take(6).ToList();
                    var c=model.Center(); float r=model.Radius(); if(r<0.0001f) r=1f; float sc=useOriginalScale?1f:(7.0f/r);
                    double[] mv=new double[16], prj=new double[16], vpd=new double[4];
                    GL.glGetDoublev(0x0BA6,mv); GL.glGetDoublev(0x0BA7,prj); GL.glGetDoublev(0x0BA2,vpd);
                    float vx=(float)vpd[0], vy=(float)vpd[1], vw=(float)vpd[2], vh=(float)vpd[3]; if(vw<1f) vw=w; if(vh<1f) vh=h;
                    var good=new List<Surface>(); var gx=new List<float>(); var gy=new List<float>();
                    foreach(var s in surfs){
                        float mnx=1e9f,mny=1e9f,mnz=1e9f,mxx=-1e9f,mxy=-1e9f,mxz=-1e9f;
                        foreach(var v in s.Verts){ if(v[0]<mnx)mnx=v[0]; if(v[1]<mny)mny=v[1]; if(v[2]<mnz)mnz=v[2]; if(v[0]>mxx)mxx=v[0]; if(v[1]>mxy)mxy=v[1]; if(v[2]>mxz)mxz=v[2]; }
                        double ox=((mnx+mxx)*0.5-c[0])*sc, oy=((mny+mxy)*0.5-c[1])*sc, oz=((mnz+mxz)*0.5-c[2])*sc;
                        double ex=mv[0]*ox+mv[4]*oy+mv[8]*oz+mv[12], ey=mv[1]*ox+mv[5]*oy+mv[9]*oz+mv[13], ez=mv[2]*ox+mv[6]*oy+mv[10]*oz+mv[14], ew=mv[3]*ox+mv[7]*oy+mv[11]*oz+mv[15];
                        double cx=prj[0]*ex+prj[4]*ey+prj[8]*ez+prj[12]*ew, cy=prj[1]*ex+prj[5]*ey+prj[9]*ez+prj[13]*ew, cw=prj[3]*ex+prj[7]*ey+prj[11]*ez+prj[15]*ew;
                        if(cw<=1e-9) continue; float nx=(float)(cx/cw), ny=(float)(cy/cw);
                        if(nx<-1.05f || nx>1.05f || ny<-1.05f || ny>1.05f) continue;
                        float sx=vx+(nx*0.5f+0.5f)*vw; float sy=h-(vy+(ny*0.5f+0.5f)*vh);
                        good.Add(s); gx.Add(sx); gy.Add(sy);
                    }
                    float mr=Math.Max(9f,w*0.0085f), rowH=Math.Max(17f,w*0.015f);
                    for(int i=0;i<good.Count;i++){
                        float x=gx[i], y=gy[i];
                        g.FillEllipse(bAcc, x-mr, y-mr, mr*2, mr*2);
                        g.DrawEllipse(pDark, x-mr, y-mr, mr*2, mr*2);
                        string num=(i+1).ToString(); var nsz=g.MeasureString(num,fM);
                        g.DrawString(num,fM,bTxt,x-nsz.Width*0.5f,y-nsz.Height*0.5f);
                    }
                    if(good.Count>0){
                        var lines=new List<string>();
                        for(int i=0;i<good.Count;i++){
                            var s=good[i]; string sn=s.Name??""; if(sn.Length>44) sn=sn.Substring(0,41)+"...";
                            string tx=s.TexName??""; if(tx.Length>34) tx=tx.Substring(0,31)+"...";
                            lines.Add((i+1)+"  "+sn+(string.Equals(tx,sn,StringComparison.OrdinalIgnoreCase)||tx.Length==0?"":"  →  "+tx));
                        }
                        float lw=0; foreach(var ln in lines){ var sz=g.MeasureString(ln,fS); if(sz.Width>lw) lw=sz.Width; }
                        float bw=lw+22f, bh=lines.Count*rowH+14f; float bx=8f, by=Math.Max(8f, h-bh-8f);
                        g.FillRectangle(bLeg,bx,by,bw,bh); g.FillRectangle(bAcc,bx,by,4,bh);
                        for(int i=0;i<lines.Count;i++) g.DrawString(lines[i],fS,bTxt,bx+12f,by+6f+i*rowH);
                    }
                    // small footer brand
                    g.DrawString("QCL Studio by mijkeeee",fS,bSub,w-g.MeasureString("QCL Studio by mijkeeee",fS).Width-10f,8f);
                }
            }
        }catch(Exception ex){ Log("SHOT ANNOT ERR "+ex.Message); }
    }
    void SaveScreenshot(string explicitPath=null){
        try{
            if(hglrc==IntPtr.Zero) return;
            if(glHost.Width<10 || glHost.Height<10){ SetStatus("Nothing to capture"); return; }
            int w=glHost.ClientSize.Width, h=glHost.ClientSize.Height;
            GL.glReadBuffer(GL.FRONT);
            SetupProjection(); RenderGL(); GL.glFinish(); GL.glFlush();
            var px=new byte[w*h*4]; GL.glReadPixels(0,0,w,h,GL.RGBA,GL.UNSIGNED_BYTE,px);
            string path=explicitPath;
            if(string.IsNullOrEmpty(path)){
                string dir=Path.Combine(exeDir,"screenshots"); Directory.CreateDirectory(dir);
                string mn=(model!=null && !string.IsNullOrEmpty(model.Name))?SanitizeFileToken(model.Name):"view";
                path=Path.Combine(dir,"screenshot_"+mn+"_"+DateTime.Now.ToString("yyyyMMdd_HHmmss_fff")+".png");
            } else {
                var pdir=Path.GetDirectoryName(path); if(!string.IsNullOrEmpty(pdir)) Directory.CreateDirectory(pdir);
            }
            using(var bmp=new Bitmap(w,h,PixelFormat.Format32bppArgb)){
                var bd=bmp.LockBits(new Rectangle(0,0,w,h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
                var row=new byte[w*4];
                for(int y=0;y<h;y++){
                    int sy=(h-1-y)*w*4;
                    for(int x=0;x<w;x++){ row[x*4]=px[sy+x*4+2]; row[x*4+1]=px[sy+x*4+1]; row[x*4+2]=px[sy+x*4]; row[x*4+3]=255; }
                    Marshal.Copy(row,0,new IntPtr(bd.Scan0.ToInt64()+y*bd.Stride), w*4);
                }
                bmp.UnlockBits(bd);
                DrawScreenshotAnnotations(bmp,w,h);
                bmp.Save(path, ImageFormat.Png);
            }
            Log("SCREENSHOT "+path); SetStatus("Screenshot saved: "+path);
        }catch(Exception ex){ Log("SCREENSHOT ERR "+ex.Message); try{ SetStatus("Screenshot error: "+ex.Message); }catch{} }
    }
    void DrawGrid(){ GL.glBegin(GL.LINES); GL.glColor3f(0.25f,0.25f,0.28f); for(int i=-10;i<=10;i++){ GL.glVertex3f(i,0,-10); GL.glVertex3f(i,0,10); GL.glVertex3f(-10,0,i); GL.glVertex3f(10,0,i); } GL.glEnd(); }
    void DrawPlaceholder(){ GL.glBegin(GL.TRIANGLES); GL.glColor3f(0.8f,0.3f,0.2f); GL.glVertex3f(0,1,0); GL.glColor3f(0.2f,0.7f,0.3f); GL.glVertex3f(-1,0,1); GL.glColor3f(0.2f,0.4f,0.9f); GL.glVertex3f(1,0,1); GL.glEnd(); }
    void AttachCopyMenu(Control list, ContextMenuStrip existing=null){
        try{
            var cm = existing ?? new ContextMenuStrip();
            var miCopy = new ToolStripMenuItem("Copy");
            miCopy.Click += (ss,e)=>{
                try{
                    var lb = list as ListBox;
                    string txt = (lb!=null && lb.SelectedItem!=null) ? Convert.ToString(lb.SelectedItem) : "";
                    if(string.IsNullOrEmpty(txt)) return;
                    try{ Clipboard.SetText(txt); }catch{ System.Threading.Thread.Sleep(40); Clipboard.SetText(txt); }
                    Log("COPY "+txt); SetStatus("Copied: "+txt);
                }catch(Exception ex){ Log("COPY ERR "+ex.Message); }
            };
            cm.Items.Add(miCopy);
            if(existing==null) list.ContextMenuStrip = cm;
            list.MouseDown += (ss,e)=>{
                if(e.Button!=MouseButtons.Right) return;
                var lb = list as ListBox; if(lb==null) return;
                int idx = lb.IndexFromPoint(e.Location); if(idx>=0) lb.SelectedIndex=idx;
            };
        }catch(Exception ex){ Log("COPY MENU ERR "+ex.Message); }
    }
    void SetDoubleBuffered(Control c){ try{ typeof(Control).GetProperty("DoubleBuffered", System.Reflection.BindingFlags.Instance|System.Reflection.BindingFlags.NonPublic).SetValue(c,true,null); }catch{} foreach(Control ch in c.Controls) SetDoubleBuffered(ch); }
    void MakeDraggable(Control panel, Control handle){
        Point dragStart=Point.Empty; bool draggingPanel=false;
        MouseEventHandler down = (s,e)=>{ if(e.Button==MouseButtons.Left){ draggingPanel=true; dragStart=handle.PointToScreen(e.Location); panel.BringToFront(); if(panel.Parent!=null) panel.Parent.Invalidate(); } };
        MouseEventHandler move = (s,e)=>{ if(!draggingPanel) return; var cur=handle.PointToScreen(e.Location); var p=panel.Location; p.Offset(cur.X-dragStart.X, cur.Y-dragStart.Y); if(p.X<0) p.X=0; if(p.Y<30) p.Y=30; panel.Location=p; dragStart=cur; if(panel.Parent!=null) panel.Parent.Invalidate(); };
        MouseEventHandler up = (s,e)=>{ draggingPanel=false; if(panel.Parent!=null) panel.Parent.Invalidate(); glHost.Invalidate(); };
        Action<Control> hook = null;
        hook = (c)=>{ c.MouseDown += down; c.MouseMove += move; c.MouseUp += up; foreach(Control ch in c.Controls) hook(ch); };
        hook(handle);
        handle.Cursor = Cursors.SizeAll;
    }
    void ApplyTheme(){
        try{
            this.BackColor = themeBg;
            Action<Control> walk = null;
            walk = (c)=>{
                try{
                    if(c is Button){ c.BackColor = themePanel; c.ForeColor = themeText; }
                    else if(c is TextBox){ c.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24)); c.ForeColor = themeText; }
                    else if(c is ListBox || c is CheckedListBox){ c.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24)); c.ForeColor = themeText; }
                    else if(c is Label){ c.ForeColor = themeText; if(c.Font.Bold) c.ForeColor = (themeName=="Light"? Color.Black : Color.White); }
                    else if(c is CheckBox){ c.ForeColor = themeText; c.BackColor = themePanel; }
                    else if(c is Panel){ /* keep special panels? */ }
                    foreach(Control ch in c.Controls) walk(ch);
                }catch{}
            };
            // panels
            left.BackColor = themeBg; bottom.BackColor = themeBg; detailsPanel.BackColor = themeBg;
            if(toolsPanel!=null) toolsPanel.BackColor = themeBg;
            if(skinsPanel!=null) skinsPanel.BackColor = themeBg;
            if(accessoriesPanel!=null) accessoriesPanel.BackColor = themeBg;
            // title bars
            foreach(Control c in left.Controls) if(c is Panel && c.Height<=32) c.BackColor = themePanel;
            foreach(Control c in bottom.Controls) if(c is Panel && c.Height<=32) c.BackColor = themePanel;
            foreach(Control c in detailsPanel.Controls) if(c is Panel && c.Height<=32) c.BackColor = themePanel;
            if(toolsPanel!=null) foreach(Control c in toolsPanel.Controls) if(c is Panel) c.BackColor = (c.Height<=32 ? themePanel : themeBg);
            if(skinsPanel!=null) foreach(Control c in skinsPanel.Controls) if(c is Panel) c.BackColor = (c.Height<=32 ? themePanel : themeBg);
            if(accessoriesPanel!=null) foreach(Control c in accessoriesPanel.Controls) if(c is Panel) c.BackColor = (c.Height<=32 ? themePanel : themeBg);
            walk(this);
            if(skinsList!=null){ skinsList.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24)); skinsList.ForeColor = themeText; }
            logBox.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(12,14,18));
            logBox.ForeColor = themeText;
            details.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24));
            details.ForeColor = themeText;
            files.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24));
            files.ForeColor = themeText;
            variants.BackColor = (themeName=="Light"? Color.White : Color.FromArgb(18,20,24));
            variants.ForeColor = themeText;
            glHost.Invalidate();
        }catch{}
    }
    void ShowSurfaceMenu(Point pt){
        if(model==null) return;
        var menu = new ContextMenuStrip();
        var title = new ToolStripMenuItem(selectedSurface>=0 ? ("Surface #"+selectedSurface+" "+model.Surfaces[selectedSurface].Name) : "Model"); title.Enabled=false; menu.Items.Add(title);
        menu.Items.Add(new ToolStripSeparator());
        var hide = new ToolStripMenuItem("Hide/Show selected"); hide.Click+=(s,e)=>ToggleSelectedSurface(); menu.Items.Add(hide);
        var tex = new ToolStripMenuItem("Choose texture..."); tex.Click+=(s,e)=>ChooseTextureForSelected(); menu.Items.Add(tex);
        var skin = new ToolStripMenuItem("Apply .skin..."); skin.Click+=(s,e)=>ApplySkinDialog(); menu.Items.Add(skin);
        var vars = new ToolStripMenuItem("Find QC variants/skins"); vars.Click+=(s,e)=>FindVariants(); menu.Items.Add(vars);
        menu.Show(glHost, pt);
    }
    void ChooseTextureForSelected(){
        if(model==null) return;
        using(var d=new OpenFileDialog()){ d.Filter="Textures|*.png;*.jpg;*.jpeg;*.tga;*.dds|All|*.*"; d.InitialDirectory = Directory.Exists(qcBox.Text)?qcBox.Text:currentDir;
            if(d.ShowDialog()!=DialogResult.OK) return;
            var tex=LoadTexture(d.FileName); if(tex==0) return;
            if(selectedSurface>=0 && selectedSurface<model.Surfaces.Count){ model.Surfaces[selectedSurface].TexId=tex; model.Surfaces[selectedSurface].TexName=Path.GetFileNameWithoutExtension(d.FileName); model.Surfaces[selectedSurface].NormalId=0; }
            else { foreach(var srf in model.Surfaces){ srf.TexId=tex; srf.TexName=Path.GetFileNameWithoutExtension(d.FileName); srf.NormalId=0; } }
            ResolveNormals(); FillDetails();
            glHost.Invalidate(); SetStatus("Texture applied: "+d.FileName);
        }
    }
    void ApplySkinDialog(){
        using(var d=new OpenFileDialog()){ d.Filter="Skin|*.skin|All|*.*"; d.InitialDirectory = Directory.Exists(qcBox.Text)?qcBox.Text:currentDir;
            if(d.ShowDialog()==DialogResult.OK) ApplySkinFile(d.FileName);
        }
    }
    void PickAt(int mx,int my){
        if(model==null || hglrc==IntPtr.Zero) return;
        try{
            // render pick colors in the same transform as RenderGL (including fit scale)
            SetupProjection();
            GL.glViewport(0,0,Math.Max(1,glHost.ClientSize.Width),Math.Max(1,glHost.ClientSize.Height));
            GL.glClearColor(0,0,0,1); GL.glClear(GL.COLOR_BUFFER_BIT|GL.DEPTH_BUFFER_BIT);
            GL.glMatrixMode(GL.MODELVIEW); GL.glLoadIdentity();
            fUseProgram(0);
            GL.glTranslatef(0,0,-dist); GL.glRotatef(pitch,1,0,0); GL.glRotatef(yaw,0,1,0); GL.glTranslatef(panX,panY,0);
            var c=model.Center();
            float pr=model.Radius(); if(pr<0.0001f) pr=1f;
            float psc = useOriginalScale ? 1f : (7.0f / pr);
            GL.glScalef(psc,psc,psc);
            GL.glTranslatef(-c[0],-c[1],-c[2]);
            GL.glDisable(GL.TEXTURE_2D);
            for(int si=0; si<model.Surfaces.Count; si++){
                var srf=model.Surfaces[si]; if(!srf.Visible) continue;
                int id=si+1; float r=((id)&255)/255f; float g=((id>>8)&255)/255f; float b=((id>>16)&255)/255f;
                GL.glColor3f(r,g,b);
                GL.glBegin(GL.TRIANGLES);
                foreach(var t in srf.Tris){ for(int k=0;k<3;k++){ int vi=t[k]; if(vi<0||vi>=srf.Verts.Count) continue; var v=srf.Verts[vi]; GL.glVertex3f(v[0],v[1],v[2]); } }
                GL.glEnd();
            }
            GL.glFlush();
            byte[] px=new byte[4];
            int py = Math.Max(0, glHost.ClientSize.Height - my);
            GL.glReadPixels(mx, py, 1, 1, GL.RGBA, GL.UNSIGNED_BYTE, px);
            int picked = px[0] + (px[1]<<8) + (px[2]<<16) - 1;
            if(picked>=0 && picked<model.Surfaces.Count){ selectedSurface=picked; FillDetails(); SetStatus("Selected surface #"+picked+" "+model.Surfaces[picked].Name); }
            glHost.Invalidate();
        }catch(Exception ex){ Log("PICK ERR "+ex); }
    }
    Random fxRand=new Random(1337); DateTime lastFxTick=DateTime.MinValue;
    void InitWeaponFire(Model m){
        try{
            wProjs.Clear(); wBeams.Clear(); wFlashes.Clear(); wShells.Clear();
            autoFire=false; burstLeft=0; nextFire=DateTime.MinValue; lastShot=DateTime.MinValue; weaponKick=0; lastFxTick=DateTime.MinValue;
            shellLocal=null; shellLeft=null; shellRight=null; lightLocal=null;
            if(m==null){ wProfile=null; return; }
            modelR=Math.Max(0.0001f, m.Radius());
            if(TryInitQcLocatorFire(m)) return;
            if(m.TagFlash!=null && m.TagFlash.Length>=3){
                var tw=m.TagWeapon!=null && m.TagWeapon.Length>=3 ? m.TagWeapon : new float[]{0f,0f,0f};
                float dx=m.TagFlash[0]-tw[0], dy=m.TagFlash[1]-tw[1], dz=m.TagFlash[2]-tw[2];
                int tagAx=0; float best=Math.Abs(dx);
                if(Math.Abs(dy)>best){ tagAx=1; best=Math.Abs(dy); }
                if(Math.Abs(dz)>best){ tagAx=2; best=Math.Abs(dz); }
                if(best<0.01f){
                    float ex=m.MaxX-m.MinX, ey=m.MaxY-m.MinY, ez=m.MaxZ-m.MinZ;
                    tagAx=0; float eb=ex; if(ey>eb){ tagAx=1; eb=ey; } if(ez>eb){ tagAx=2; eb=ez; }
                    dx=1f; dy=0f; dz=0f;
                }
                weaponAxis=tagAx;
                float dd=(tagAx==0?dx:(tagAx==1?dy:dz)); weaponDir=dd<0f?-1f:1f;
                muzzleLocal=new float[]{m.TagFlash[0],m.TagFlash[1],m.TagFlash[2]};
                wProfile=DetectWeaponProfile(m.Name??"");
                Log("FIRE tag " + (m.Name??"") + " kind=" + wProfile.Kind + " axis=" + weaponAxis + " dir=" + weaponDir + " muzzle=" + muzzleLocal[0].ToString("0.###") + "," + muzzleLocal[1].ToString("0.###") + "," + muzzleLocal[2].ToString("0.###"));
                return;
            }
            if(m.FireAxis>=0 && m.FireAxis<3 && m.FireMuzzle!=null && m.FireMuzzle.Length>=3){
                weaponAxis=m.FireAxis; weaponDir=(m.FireDir>=0?1f:-1f); muzzleLocal=new float[]{m.FireMuzzle[0],m.FireMuzzle[1],m.FireMuzzle[2]};
                wProfile=DetectWeaponProfile(m.Name??"");
                Log("FIRE profile "+(m.Name??"")+" kind="+wProfile.Kind+" interval="+wProfile.Interval+" axis="+weaponAxis+" dir="+weaponDir+" muzzle="+muzzleLocal[0].ToString("0.###")+","+muzzleLocal[1].ToString("0.###")+","+muzzleLocal[2].ToString("0.###")+" model="+(wProfile.Model??"-")+" ms="+wProfile.ModelScale+" spin="+wProfile.Spin+" s="+modelR.ToString("0.###"));
                return;
            }
            float[] mn={m.MinX,m.MinY,m.MinZ}, mx={m.MaxX,m.MaxY,m.MaxZ};
            int ax=0; for(int i=1;i<3;i++) if(mx[i]-mn[i] > mx[ax]-mn[ax]) ax=i;
            weaponAxis=ax;
            float loCut=mn[ax]+(mx[ax]-mn[ax])*0.10f, hiCut=mx[ax]-(mx[ax]-mn[ax])*0.10f;
            double cenX=0,cenY=0,cenZ=0; int total=0, loN=0, hiN=0;
            float[] loMin={1e9f,1e9f,1e9f}, loMax={-1e9f,-1e9f,-1e9f}, hiMin={1e9f,1e9f,1e9f}, hiMax={-1e9f,-1e9f,-1e9f};
            double loSX=0,loSY=0,loSZ=0,hiSX=0,hiSY=0,hiSZ=0;
            foreach(var s in m.Surfaces) foreach(var v in s.Verts){
                cenX+=v[0]; cenY+=v[1]; cenZ+=v[2]; total++;
                if(v[ax]<=loCut){ loN++; loSX+=v[0];loSY+=v[1];loSZ+=v[2]; for(int k=0;k<3;k++){ if(v[k]<loMin[k])loMin[k]=v[k]; if(v[k]>loMax[k])loMax[k]=v[k]; } }
                if(v[ax]>=hiCut){ hiN++; hiSX+=v[0];hiSY+=v[1];hiSZ+=v[2]; for(int k=0;k<3;k++){ if(v[k]<hiMin[k])hiMin[k]=v[k]; if(v[k]>hiMax[k])hiMax[k]=v[k]; } }
            }
            if(total>0){ cenX/=total; cenY/=total; cenZ/=total; }
            float centerX=(mn[0]+mx[0])*0.5f, centerY=(mn[1]+mx[1])*0.5f, centerZ=(mn[2]+mx[2])*0.5f;
            double loArea=1, hiArea=1;
            for(int k=0;k<3;k++) if(k!=ax){
                loArea *= Math.Max(0.0001, loMax[k]-loMin[k]);
                hiArea *= Math.Max(0.0001, hiMax[k]-hiMin[k]);
            }
            int dir=1;
            if(loN>4 && hiN>4 && loArea < hiArea*0.72) dir=-1;
            else if(loN>4 && hiN>4 && hiArea < loArea*0.72) dir=1;
            else {
                double cAxis = ax==0?centerX:(ax==1?centerY:centerZ);
                double gAxis = ax==0?cenX:(ax==1?cenY:cenZ);
                dir = (cAxis-gAxis)>=0 ? 1 : -1;
            }
            weaponDir=dir;
            bool useLo=dir<0;
            float[] mu={centerX,centerY,centerZ};
            int nn=useLo?loN:hiN;
            if(nn>0){
                mu[0]=(float)((useLo?loSX:hiSX)/nn); mu[1]=(float)((useLo?loSY:hiSY)/nn); mu[2]=(float)((useLo?loSZ:hiSZ)/nn);
            }
            mu[ax]=useLo?mn[ax]:mx[ax];
            muzzleLocal=mu;
            wProfile=DetectWeaponProfile(m.Name??"");
            Log("FIRE profile "+(m.Name??"")+" kind="+wProfile.Kind+" interval="+wProfile.Interval+" axis="+weaponAxis+" dir="+weaponDir+" muzzle="+mu[0].ToString("0.###")+","+mu[1].ToString("0.###")+","+mu[2].ToString("0.###")+" model="+(wProfile.Model??"-")+" ms="+wProfile.ModelScale+" spin="+wProfile.Spin+" s="+modelR.ToString("0.###"));
        }catch(Exception ex){ Log("FIRE INIT ERR "+ex.Message); wProfile=null; }
    }
    // __FIRE_TABLE_START__
    static readonly string[] WeaponFireTable = new string[] {
            "armagon_laser_01_00|plasma|wpn_nail_laser_bolt|0.3|7.5|0|0.12|0.7|1,0.3,0.25|0.3|640|0.2|12|0.17|1|0.07|0.02|0|9|0",
            "bubbles_gun_01_00|water|wpn_nail_bubble|0.11|5.2|1.4|0.12|0.5|0.75,0.95,1|0.21|210|0.22|11|0.2|1|0.07|0.02|0|9|0",
            "chaingun_01_00|mg||0.055|5|0|0.15|0.6|1,0.62,0.3|0.3|100|0|8|0.2|1|0.07|0.035|1|9|0",
            "crossbow_valentine_01_00|arrow|wpn_nail_flechette|0.65|8|0|0.09|1.2|1,0.78,0.5|0.34|560|0.04|8|0.15|1|0.07|0.02|0|9|0",
            "etf_rifle_01_00|mg||0.09|5|0|0.075|0.6|1,0.7,0.35|0.3|100|0|8|0.2|1|0.07|0.02|1|9|0",
            "gauntlet_01_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "gauntlet_02_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "gauntlet_03_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "gauntlet_organic_01_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "gauntlet_qc2021_01_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "ice_gun_01_00|ice|wpn_nail_ice|0.3|5.2|0|0.13|0.5|0.55,0.9,1|0.22|280|0.16|9|0.18|1|0.07|0.02|0|9|0",
            "lightning_gun_01_00|beam|beam:classic|0.082|0|0|0.1|1|0.45,0.75,1|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_02_00|beam|beam:ring|0.075|0|0|0.1|1|0.55,0.82,1|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_03_00|beam|beam:thunder|0.092|0|0|0.1|1|1,0.75,0.35|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_04_00|beam|beam:flame|0.075|0|0|0.1|1|1,0.45,0.25|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_04_01|beam|beam:flame2|0.075|0|0|0.1|1|1,0.62,0.28|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_04_02|beam|beam:flame3|0.075|0|0|0.1|1|0.9,0.4,0.55|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_05_00|beam|beam:archaic|0.075|0|0|0.1|1|0.95,0.8,0.45|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_gun_organic_01_00|beam|beam:organic|0.08|0|0|0.1|1|0.5,0.95,0.65|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_valentine_01_00|beam|beam:valentine|0.07|0|0|0.1|1|1,0.5,0.8|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "lightning_valentine_v2_01_00|beam|beam:valentine2|0.07|0|0|0.1|1|0.9,0.45,1|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "machine_gun_01_00|mg||0.075|5|0|0.12|0.6|1,0.85,0.5|0.3|100|0|8|0.2|1|0.07|0.02|1|9|0",
            "machine_gun_02_00|mg||0.075|5|0|0.12|0.6|0.55,0.85,1|0.3|100|0|8|0.2|1|0.07|0.025|1|9|0",
            "machine_gun_03_00|mg||0.075|5|0|0.12|0.6|0.65,1,0.65|0.3|100|0|8|0.2|1|0.07|0.02|1|9|0",
            "machine_gun_04_00|mg||0.075|5|0|0.12|0.6|1,0.6,0.85|0.3|100|0|8|0.2|1|0.07|0.025|1|9|0",
            "machine_gun_05_00|mg||0.075|5|0|0.12|0.6|1,0.55,0.35|0.3|100|0|8|0.2|1|0.07|0.02|1|9|0",
            "machine_gun_06_00|mg||0.075|5|0|0.12|0.6|0.5,0.9,1|0.3|100|0|8|0.2|1|0.07|0.025|1|9|0",
            "machine_gun_etqw_n80_01|mg||0.06|5|0|0.13|0.6|1,0.7,0.32|0.3|100|0|8|0.2|1|0.07|0.03|1|9|0",
            "machine_gun_qc2026_01_00|mg||0.08|5|0|0.11|0.6|0.6,0.85,1|0.3|100|0|8|0.2|1|0.07|0.015|1|9|0",
            "nailgun_01_00|nail|wpn_nail|0.085|8.5|0|0.055|0.45|0.75,0.85,1|0.32|520|0.06|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_02_00|nail|wpn_nail|0.07|9|0|0.055|0.5|0.6,0.95,0.9|0.34|600|0.08|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_03_00|nail|wpn_nail|0.085|8.5|0|0.055|0.45|0.9,0.85,0.6|0.3|520|0.06|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_04_00|nail|wpn_nail|0.08|8.7|0|0.055|0.45|0.7,1,0.7|0.31|560|0.06|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_05_00|nail|wpn_nail|0.065|9.2|0|0.06|0.5|1,0.75,0.45|0.34|640|0.08|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_06_00|plasma|wpn_nail_plasma|0.1|7|0|0.1|0.6|0.35,0.75,1|0.32|520|0.18|14|0.17|1|0.07|0.02|0|9|0",
            "nailgun_hyperblaster_q4_00|plasma|wpn_nail_hyperbolt|0.09|7.5|0|0.09|0.5|0.45,0.65,1|0.27|640|0.22|16|0.16|1|0.07|0.02|0|9|0",
            "nailgun_qc2026_01_00|nail|wpn_nail|0.075|8.6|0|0.055|0.45|0.5,0.9,1|0.33|560|0.07|8|0.11|1|0.07|0.02|0|9|0",
            "nailgun_qc_2022|nail|wpn_nail|0.07|8.8|0|0.055|0.45|0.9,0.75,1|0.33|540|0.06|8|0.11|1|0.07|0.02|0|9|0",
            "napalm_01_00|flame|wpn_bolt_napalm|0.65|4.2|1.4|0.17|1.2|1,0.5,0.12|0.26|190|0.26|13|0.24|1|0.07|0.02|0|9|0",
            "organic_gun_01_00|nail|wpn_nail_organic|0.17|7.6|0|0.075|0.55|0.8,1,0.45|0.3|420|0.12|12|0.12|1|0.07|0.02|0|9|0",
            "phalanx_cannon_01_00|orb|wpn_nail_plasma|0.5|4.8|0|0.16|1.4|1,0.6,0.2|0.36|130|0.22|9|0.24|1|0.07|0.02|0|9|0",
            "q1_grenade_launcher_01_00|grenade|wpn_swarm_grenade|0.6|3.1|4.6|0.14|1.4|0.55,0.95,0.45|0.26|300|0.08|8|0.36|1|0.07|0.02|0|9|0",
            "q1_railgun_01_00|rail|rail:q1|0.7|0|0|0.1|1|0.55,0.8,1|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "q2_bfg_01_00|bfg|wpn_rocket_q2bfg|0.8|3|0|0.23|2|0.3,0.95,0.45|0.55|120|0.2|10|0.34|1|0.07|0.02|0|9|0",
            "q2_blaster_01_00|plasma|wpn_nail_plasma|0.22|6.5|0|0.1|0.5|0.35,0.7,1|0.24|500|0.18|14|0.17|1|0.07|0.02|0|9|0",
            "q2_disruptor_01_00|orb|wpn_rocket_disruptor|0.55|5.4|0|0.16|1.5|0.45,0.9,1|0.32|160|0.22|9|0.25|1|0.07|0.02|0|9|0",
            "q2_gauntlet_01_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "q2_hyperblaster_01_00|plasma|wpn_nail_hyperbolt_q2|0.09|7.5|0|0.09|0.5|0.3,0.78,1|0.25|640|0.22|16|0.16|1|0.07|0.02|0|9|0",
            "q2_machine_gun_01_00|mg||0.075|5|0|0.12|0.6|0.9,0.8,0.6|0.3|100|0|8|0.2|1|0.07|0.02|1|9|0",
            "q2_railgun_01_00|rail|rail:q2|0.62|0|0|0.1|1|0.35,0.75,1|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "q2_rocketlauncher|rocket|proc:rl_q2|0.58|4.6|0|0.16|2.4|0.6,0.8,1|0.5|46|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "q2_shotgun_01_00|shotgun||0.45|5|0|0.18|2.8|0.85,0.7,0.45|0.3|100|0|8|0.2|1|0.07|0.2|1|12|1",
            "q3_bfg_01_00|bfg|wpn_rocket_q3bfg|0.8|3|0|0.23|2|0.35,1,0.35|0.55|120|0.2|10|0.34|1|0.07|0.02|0|9|0",
            "q3_rl_detailed_01_00|rocket|proc:rl_q3|0.55|4.6|0|0.16|2.4|1,0.6,0.3|0.48|50|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "q3_shotgun_detailed_01_00|shotgun||0.5|5|0|0.18|2.8|0.8,0.92,1|0.3|100|0|8|0.2|1|0.07|0.2|1|11|1",
            "q3_team_rl_01_00|rocket|proc:rl_q3team|0.55|4.6|0|0.16|2.4|0.7,0.85,1|0.5|52|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "q3_team_vulkan_01_00|mg||0.05|5|0|0.15|0.6|1,0.45,0.25|0.3|100|0|8|0.2|1|0.07|0.04|1|9|0",
            "q3_tribolt_01_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|0.85,0.55,1|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "q4_supper_shotgun_01_00|shotgun||0.55|5|0|0.18|2.8|0.75,0.85,1|0.3|100|0|8|0.2|1|0.07|0.2|1|14|1",
            "q4_tribolt_01_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|0.6,0.9,1|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "qlive_heavymachine_gun_01_00|mg||0.055|5|0|0.15|0.6|1,0.62,0.3|0.3|100|0|8|0.2|1|0.07|0.03|1|9|0",
            "quake2_lightgun_01_00|beam|beam:q2|0.08|0|0|0.1|1|0.45,0.8,1|0.3|100|0|8|0.09|1|0.07|0.02|0|9|0",
            "quake4_pistol_00|plasma|wpn_nail_laser_bolt|0.28|7|0|0.09|0.5|0.55,0.85,1|0.24|560|0.18|14|0.17|1|0.07|0.02|0|9|0",
            "railgun_01_00|rail|rail:r01|0.62|0|0|0.1|1|0.35,0.8,1|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_02_00|rail|rail:r02|0.62|0|0|0.1|1|1,0.35,0.85|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_03_00_flowers|rail|rail:r03f|0.62|0|0|0.1|1|1,0.55,0.85|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_03_00|rail|rail:r03|0.62|0|0|0.1|1|0.65,0.45,1|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_04_00|rail|rail:r04|0.6|0|0|0.1|1|0.95,0.85,0.45|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_05_00|rail|rail:r05|0.62|0|0|0.1|1|1,0.4,0.35|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_06_00|rail|rail:r06|0.58|0|0|0.1|1|0.7,0.45,1|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_organic_01_00|rail|rail:organic|0.65|0|0|0.1|1|0.4,1,0.55|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "railgun_quake3_01_00|rail|rail:q3|0.65|0|0|0.1|1|0.45,1,0.7|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "ripper_01_00|ripper|wpn_nail_flechette|0.1|9|0|0.075|0.65|1,0.35,0.75|0.34|1000|0.12|8|0.16|1|0.07|0.02|0|9|0",
            "rl_iceballs_01_00|ice|wpn_rocket_ice|0.55|4.3|0|0.17|2|0.55,0.85,1|0.32|150|0.12|8|0.24|1|0.07|0.02|0|9|0",
            "rocket_launcher_01_00|rocket|proc:rl_01|0.55|4.6|0|0.16|2.4|1,0.55,0.2|0.5|42|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_02_00_hearts|rocket|wpn_rocket_heart|0.55|4.6|0|0.16|2.4|1,0.35,0.55|0.31|100|0.1|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_02_00|rocket|proc:rl_02|0.54|4.6|0|0.16|2.4|1,0.65,0.25|0.48|60|0.05|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_03_00|rocket|proc:rl_03|0.52|4.6|0|0.16|2.4|1,0.75,0.35|0.46|70|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_04_00|rocket|proc:rl_04|0.5|4.6|0|0.16|2.4|1,0.45,0.85|0.46|55|0.05|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_05_00|rocket|proc:rl_05|0.55|4.6|0|0.16|2.4|0.6,0.8,1|0.48|50|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_06_00|rocket|proc:rl_06|0.52|4.6|0|0.16|2.4|0.55,0.9,1|0.5|48|0.05|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_etqw_n72_01_00|rocket|proc:rl_n72|0.55|4.6|0|0.16|2.4|1,0.72,0.3|0.46|48|0.04|7|0.28|1|0.07|0.02|0|9|0",
            "rocket_launcher_organic_01_00|rocket|wpn_rocket_organic|0.6|4.2|0|0.16|2.4|0.6,1,0.45|0.38|55|0.08|7|0.28|1|0.07|0.02|0|9|0",
            "shambler_hand_01_00|melee||0.7|5|0|0.1|1|1,0.8,0.4|0.3|100|0|8|0.2|1|0.07|0.02|0|9|0",
            "shotgun_01_00|shotgun||0.5|5|0|0.18|2.8|1,0.78,0.38|0.3|100|0|8|0.2|1|0.07|0.2|1|9|1",
            "shotgun_02_00|shotgun||0.48|5|0|0.18|2.8|0.95,0.8,0.5|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_03_00|shotgun||0.48|5|0|0.18|2.8|0.8,0.9,1|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_04_00|shotgun||0.5|5|0|0.18|2.8|1,0.75,0.35|0.3|100|0|8|0.2|1|0.07|0.2|1|11|1",
            "shotgun_05_00|shotgun||0.52|5|0|0.18|2.8|1,0.65,0.85|0.3|100|0|8|0.2|1|0.07|0.2|1|12|1",
            "shotgun_06_00|shotgun||0.5|5|0|0.18|2.8|0.85,1,0.75|0.3|100|0|8|0.2|1|0.07|0.2|1|9|1",
            "shotgun_07_00|shotgun||0.48|5|0|0.18|2.8|1,0.9,0.65|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_08_00|shotgun||0.48|5|0|0.18|2.8|0.7,0.8,1|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_etqw_n22_01|shotgun||0.45|5|0|0.18|2.8|1,0.72,0.32|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_q3_arena_01_00|shotgun||0.5|5|0|0.18|2.8|0.8,0.92,1|0.3|100|0|8|0.2|1|0.07|0.2|1|11|1",
            "shotgun_qc2023|shotgun||0.48|5|0|0.18|2.8|0.65,0.9,1|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "shotgun_qc2026_01_00|shotgun||0.48|5|0|0.18|2.8|0.65,0.9,1|0.3|100|0|8|0.2|1|0.07|0.2|1|10|1",
            "strogg_darkmatter_01_00|orb|wpn_rocket_darkmatter|0.55|4.6|0|0.16|1.5|0.72,0.35,1|0.44|160|0.22|9|0.25|1|0.07|0.02|0|9|0",
            "strogg_pistol_01_00|plasma|wpn_nail_laser_bolt|0.32|7.2|0|0.09|0.5|0.5,0.85,1|0.24|560|0.18|14|0.17|1|0.07|0.02|0|9|0",
            "tribolt_01_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|1,0.62,0.3|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "tribolt_02_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|0.65,1,0.45|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "tribolt_03_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|1,0.45,0.75|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "tribolt_qc_01_00|tribolt|wpn_lagbolt_pjl|0.65|3.4|4|0.12|1.5|0.95,0.85,0.4|0.24|430|0.1|12|0.32|3|0.07|0.02|0|9|0",
            "water_balloons_gun_01_00|water|wpn_waterballoon_pjl|0.6|4.6|2.4|0.18|0.8|0.35,0.7,1|0.27|130|0.05|8|0.26|1|0.07|0.02|0|9|0",
            "water_gun_01_00|water|wpn_nail_bubble|0.055|7.6|0.7|0.085|0.4|0.45,0.8,1|0.095|340|0.25|16|0.13|1|0.07|0.02|0|9|0",
            "water_gun_launcher_01_00|water|wpn_waterballoon_pjl|0.6|4.4|2.5|0.18|0.8|0.35,0.7,1|0.27|130|0.05|8|0.26|1|0.07|0.02|0|9|0",
            "waterjet_gun_01_00|water|wpn_nail_bubble|0.05|8|0.4|0.075|0.4|0.4,0.85,1|0.09|380|0.25|16|0.12|1|0.07|0.02|0|9|0",
    };
    // __FIRE_TABLE_END__
    // __QC_LOCATOR_START__
    // Original QC TPL locator transforms (meters, QC local weapon space, forward +Z); scaled *64 at runtime to QCM1 units.
    static readonly string[] QcLocatorTable = new string[] {
            "doom_marauder_01_00|shells_r=-0.044,0.0918,0.2315;tip_left=0.0503,0.0619,1.1972;tip_right=-0.0518,0.0636,1.1977;tip=0.0008,0.0673,1.2047;shells_l=0.0457,0.0911,0.2287;tip_light=0.0001,0.0648,1.1151;wpn_grip=0.001,-0.0065,0.1077",
            "doom_marauder_01_00_tp|tip_left=0.0298,-0.014,0.7299;tip_right=-0.0296,-0.0129,0.7299;tip=-0.0002,-0.0151,0.7353;shells_r=-0.0272,-0.0159,0.1963;shells_l=0.0295,-0.0154,0.1958;tip_light=-0.001,-0.0143,0.6843;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "frozen_gun_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0719,0.0962",
            "frozen_gun_01_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "shotgun_legacy_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0719,0.0962",
            "shotgun_legacy_01_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "supper_shotgun_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0719,0.0962",
            "supper_shotgun_01_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "wpn_armagon_laser_01_00|tip=0.0002,0.0804,1.0356;muzzle=0.0002,0.0801,1.0359;tip_mzl=0.0002,0.0801,1.0352;muzzle_tip=0.0002,0.0801,0.9228;tip_l=-0.0324,0.0163,1.1334;tip_r=0.0338,0.0163,1.1334;wpn_grip=0,-0.0719,0.0962",
            "wpn_armagon_laser_01_00_tp|tip=-0.0053,0.0628,0.6798;muzzle=0.0002,0.0644,0.6755;tip_mzl=0.0002,0.0644,0.6755;muzzle_tip=0.0002,0.0644,0.6755;tip_l=-0.0253,0.0127,0.7566;tip_r=0.0264,0.0127,0.7566;weapon_screen_loc=0,-0.0023,0.1136;wpn_grip=0,-0.0933,-0.0582",
            "wpn_bubbles_gun_01_00|fan=-0,0.0166,0.3345;shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0162,0.5689;tip_mzl=-0.0028,0.0235,0.5703;wpn_grip=0,-0.0493,0.107",
            "wpn_bubbles_gun_01_00_tp|shells=-0.0478,0.0707,0.2025;tip=-0.0001,0.017,0.5687;weapon_screen_loc=0,-0.0052,0.3175;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0615,0.1293",
            "wpn_chaingun_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0085,0.057,0.6909;wpn_grip=0,-0.056,0.0908",
            "wpn_chaingun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0237,0.027,0.8538;weapon_screen_loc=-0.0237,-0.0375,0.4754;customization_loc=-0.0247,-0.0624,0.1554;wpn_grip=-0.0247,-0.0876,0.0908",
            "wpn_crossbow_valentine_01_00|pos_tweek=0,0,-0.013;tip=-0.0002,0.0666,0.3587;muzzle_tip=-0.0002,0.0667,0.3587;wpn_grip=0,-0.0777,0.0895",
            "wpn_crossbow_valentine_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=-0.0002,0.0681,0.3587;muzzle_tip=-0.0002,0.0681,0.3587;weapon_screen_loc=0,-0.0085,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_etf_rifile_01_00|shells=-0.0478,0.0707,0.2015;tip=0.0383,0.0389,0.7708;tip_mzl=-0.0028,0.0521,0.7774;wpn_grip=0,-0.0493,0.107;tip_left=0.0383,0.0389,0.7708;tip_right=-0.0382,0.0389,0.7708",
            "wpn_etf_rifle_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0384,0.0372,0.7691;weapon_screen_loc=0,-0.01,0.2914;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0493,0.107;tip2=0.0378,0.0372,0.7691",
            "wpn_gauntlet_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.2617;main_centre=0,-0.0939,-0;wpn_grip=0.0347,-0.0616,-0.041;d_kn_source_pt=0.0185,0.0285,-0.0626;d_kn_geom_fx=0.0185,0.0285,-0.0626",
            "wpn_gauntlet_01_00_tp|shells=-0.0478,0.0707,0.2015;main_centre=0,-0.0939,-0;tip=-0.0001,0.0152,0.2617;d_kn_lght1=0.0185,0.0795,-0.0626;d_kn_geom_fx=0.0186,0.0285,0.1121;weapon_screen_loc=0.0363,-0.0501,0.0153;wpn_grip=0,-0.0616,0.0557",
            "wpn_gauntlet_02_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.2617;main_centre=0,-0.0939,-0;d_kn_geom_fx=-0.0123,0.051,0.1559;weapon_screen_loc=0.0091,-0.0082,-0.0425",
            "wpn_gauntlet_03_00|shells=-0.0055,-0.0066,0.0117;tip=-0.0115,-0.0981,0.3374;main_centre=0,0,-0;wpn_grip=-0.0095,-0.0358,0.0567;d_kn_source_pt=-0.0681,-0.1053,0.2192;d_kn_geom_fx=-0.0904,-0.1053,0.2292",
            "wpn_gauntlet_03_00_tp|shells=-0.0478,0.0701,0.198;tip=-0.0001,0.0182,0.4129;main_centre=0,0,-0;weapon_screen_loc=0.0091,-0.0082,-0.0425;wpn_grip=-0.0095,-0.0358,0.0567;d_kn_geom_fx=-0.1462,-0.1053,0.1864",
            "wpn_gauntlet_organic_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.2617;main_centre=0,-0.0939,-0;wpn_grip=0.0347,-0.0616,-0.041;d_kn_source_pt=0.0185,0.0285,-0.0626;d_kn_geom_fx=0.0185,0.0285,0.0467",
            "wpn_gauntlet_organic_01_00_tp|shells=-0.0478,0.0707,0.2015;main_centre=0,-0.0939,-0;tip=-0.0001,0.0152,0.2617;d_kn_lght1=0.0185,0.0795,-0.0626;d_kn_geom_fx=0.0186,0.0285,0.1121;weapon_screen_loc=0.0363,-0.0501,0.0153;wpn_grip=0,-0.0616,0.0557",
            "wpn_gauntlet_qc2021_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.2617;main_centre=0,-0.0939,-0;wpn_grip=0.0347,-0.0616,-0.041;d_kn_source_pt=0.0185,0.0285,-0.0626;d_kn_geom_fx=0.0185,0.0285,-0.0626",
            "wpn_gauntlet_qc2021_01_00_tp|shells=-0.0478,0.0707,0.2015;main_centre=0,-0.0939,-0;tip=-0.0001,0.0152,0.2617;d_kn_lght1=0.0185,0.0795,-0.0626;d_kn_geom_fx=0.0186,0.0285,0.1121;weapon_screen_loc=0.0363,-0.0501,0.0153;wpn_grip=0,-0.0616,0.0557",
            "wpn_ice_gun_01_00|pos_tweek=0,0,-0.2299;tip=0.0093,-0.0313,0.6806;tip_muzzle=0.0093,-0.0313,0.6806;wpn_grip=0.0041,-0.0979,0.0701",
            "wpn_ice_gun_01_00_tp|pos_tweek_tp=0,0,0;tip=-0.001,-0.0176,0.6598;tip_muzzle=-0.001,-0.0176,0.6598;weapon_screen_loc=0,-0.0172,0.4338;tip_charge=-0.0026,-0.0179,0.8067;wpn_grip=-0.0001,-0.0979,0.0702",
            "wpn_lightning_gun_01_00|glow1=0.0118,0,0.5784;all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip=0.0093,-0.0313,0.6806;tip_muzzle=0.0093,-0.0313,0.6806;jet_source=0.0092,-0.0336,0.6721;sfx_pipka_geom=0.0127,0.0541,0.9056;sfx_pipka_l=0.0333,0.0506,0.9048;sfx_pipka_r=-0.0079,0.0506,0.9048;wpn_grip=0.0122,-0.0979,0.0701;flame=0,0,0",
            "wpn_lightning_gun_01_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.1356,0.4338;tip_charge=-0.0026,0.0015,0.7885;wpn_grip=-0.0001,-0.0979,0.0702;sfx_pipka_l=0.021,0.0746,0.9166;sfx_pipka_r=-0.0202,0.0746,0.9166;sfx_pipka_geom=0.0004,0.0746,0.9167",
            "wpn_lightning_gun_02_00|all=0,0.0156,-0.1532;pos_tweek=0,0.024,0;tip=0.0093,0.0207,0.6806;tip_muzzle=0.0093,0.0044,0.6806;jet_source=0.0092,-0.0336,0.6721;wpn_grip=0,-0.1125,0.2177;flame=0,0.0386,0.0257;glow1=0.0118,0,0.5784",
            "wpn_lightning_gun_02_00_tp|pos_tweek_tp=0,0.0361,0.0058;tip=-0.001,0.037,0.5772;tip_muzzle=-0.001,0.037,0.5772;weapon_screen_loc=0,-0.0298,0.2696;wpn_grip=0,-0.109,0.0587",
            "wpn_lightning_gun_03_00|all=0,-0.0205,-0.159;pos_tweek=0,0.024,0;tip=0.0017,0.0401,1.005;tip_muzzle=0.0022,0.0417,0.9628;jet_source=0.0092,-0.0336,0.6721;wpn_grip=0,-0.0832,0.2299;flame=0,0.0386,0.0257",
            "wpn_lightning_gun_03_00_tp|pos_tweek_tp=0,0.005,0.033;tip=-0.001,0.0429,0.88;tip_muzzle=-0.001,0.0429,0.88;weapon_screen_loc=0.0016,-0.0556,0.495;wpn_grip=0,-0.0797,0.0709",
            "wpn_lightning_gun_04_00|glow1=0.0118,0,0.5784;all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip=0.0093,-0.0313,0.6806;tip_muzzle=0.0093,-0.0313,0.6806;jet_source=0.0092,-0.0336,0.6721;sfx_pipka_geom=0.0127,0.0541,0.9056;sfx_pipka_l=0.0333,0.0506,0.9048;sfx_pipka_r=-0.0079,0.0506,0.9048;wpn_grip=0.0123,-0.1099,0.0693;flame=0,0,0",
            "wpn_lightning_gun_04_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.1356,0.4338;tip_charge=-0.0026,0.0015,0.7885;wpn_grip=0,-0.1099,0.0694;sfx_pipka_l=0.021,0.0746,0.9166;sfx_pipka_r=-0.0202,0.0746,0.9166;sfx_pipka_geom=0.0004,0.0746,0.9167",
            "wpn_lightning_gun_04_01_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.1356,0.4338;tip_charge=-0.0026,0.0015,0.7885;wpn_grip=0,-0.1104,0.0631;sfx_pipka_l=0.021,0.0746,0.9166;sfx_pipka_r=-0.0202,0.0746,0.9166;sfx_pipka_geom=0.0004,0.0746,0.9167",
            "wpn_lightning_gun_04_02_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.1356,0.4338;tip_charge=-0.0026,0.0015,0.7885;wpn_grip=0,-0.1102,0.0656;sfx_pipka_l=0.021,0.0746,0.9166;sfx_pipka_r=-0.0202,0.0746,0.9166;sfx_pipka_geom=0.0004,0.0746,0.9167",
            "wpn_lightning_gun_05_00|all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip=0.0093,-0.0313,0.6806;tip_muzzle=0.0093,-0.0313,0.6806;jet_source=0.0092,-0.0336,0.6721;wpn_grip=0.0123,-0.0961,0.0556",
            "wpn_lightning_gun_05_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.1356,0.4338;tip_charge=-0.0026,0.0015,0.7885;wpn_grip=0,-0.0961,0.0557",
            "wpn_lightning_gun_organic_01_00|all=-0.0123,0,0.0118;pos_tweek=0,0.0408,0;tip=0.0093,0.0372,0.7783;tip_muzzle=0.0093,0.0364,0.792;wpn_grip=0.0122,-0.0979,0.0701",
            "wpn_lightning_gun_organic_01_00_tp|pos_tweek_tp=0,0.0418,0.0116;tip=-0.0025,0.0328,0.7385;tip_muzzle=0.0004,0.0346,0.7368;weapon_screen_loc=0,0.0136,0.2855;wpn_grip=-0.0001,-0.0924,0.0662",
            "wpn_lightning_valentine_01_00|pos_tweek_tp=0,-0.1347,0.0504;tip=-0.0004,0.1214,0.7229;tip_muzzle=-0.0012,0.1211,0.7193;tip_charge=-0,0.1216,0.7175;wpn_grip=-0.0001,0.0369,0.0198",
            "wpn_lightning_valentine_01_00_tp|pos_tweek=0,-0.1126,0.0646;tip=0.0093,0.0998,0.6309;tip_muzzle=0.0093,0.0998,0.6309;wpn_grip=0.0122,0.0331,0.0203;weapon_screen_loc=0.0141,0.1093,0.3062;customization_loc=0.0141,0.0524,0.07",
            "wpn_lightning_valentine_v2_01_00|pos_tweek_tp=0,-0.1347,0.0504;tip=-0.0004,0.1214,0.7229;tip_muzzle=-0.0012,0.1211,0.7193;tip_charge=-0,0.1216,0.7175;wpn_grip=-0.0001,0.0369,0.0198",
            "wpn_lightning_valentine_v2_01_00_tp|pos_tweek=0,-0.1126,0.0646;tip=0.0093,0.0998,0.6309;tip_muzzle=0.0093,0.0998,0.6309;wpn_grip=0.0122,0.0331,0.0203;weapon_screen_loc=0.0141,0.1093,0.3062;customization_loc=0.0141,0.0524,0.07",
            "wpn_machine_gun_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;wpn_grip=0,-0.0731,0.09",
            "wpn_machine_gun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0548,0.2795;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0731,0.09",
            "wpn_machine_gun_02_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_02_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=0,-0.0237,0.2858;customization_loc=0,-0.0441,0.1435;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_03_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0,0.9553;wpn_grip=0,-0.0876,0.0908",
            "wpn_machine_gun_03_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,-0,0.9557;weapon_screen_loc=0,-0.0375,0.4715;customization_loc=-0,-0.0624,0.1554;wpn_grip=0,-0.0876,0.0908",
            "wpn_machine_gun_04_00|tip=-0,0.0284,0.6538;shells=-0.0321,0.0392,0.1885;wpn_grip=0,-0.0782,0.0686",
            "wpn_machine_gun_04_00_tp|customization_loc=0,-0.0394,0.1402;weapon_screen_loc=-0.0003,-0.0548,0.3026;tip=-0,0.0284,0.6538;shells=-0.0326,0.0387,0.1885;wpn_grip=0,-0.0782,0.0686",
            "wpn_machine_gun_05_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_05_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=0,-0.0237,0.2858;customization_loc=0,-0.0441,0.1435;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_06_00|shells=-0.0342,0.0571,0.2534;tip=-0.0001,0.0363,0.778;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_06_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0363,0.778;weapon_screen_loc=0,-0.0237,0.2858;customization_loc=0,-0.0441,0.1435;wpn_grip=0,-0.074,0.0931",
            "wpn_machine_gun_etqw_n80_01|shells=-0.0478,0.0707,0.2015;tip=-0,0.0001,0.7744;wpn_grip=0,-0.0731,0.09",
            "wpn_machine_gun_etqw_n80_01_tp|shells=-0.0238,0.0538,0.2015;tip=-0.0007,0.0006,0.7739;weapon_screen_loc=-0,-0.0548,0.2795;wpn_grip=0,-0.0731,0.09",
            "wpn_machine_gun_qc2026_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0548,0.2795;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0731,0.09",
            "wpn_machine_gun_qc2026__01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;wpn_grip=0,-0.0731,0.09",
            "wpn_nailgun_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;tip_mzl=-0.0028,0.0521,0.6688;wpn_grip=0,-0.0493,0.107",
            "wpn_nailgun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;weapon_screen_loc=0,-0.1168,0.2914;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0493,0.107",
            "wpn_nailgun_02_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0733,0.9006;tip_mzl=-0.0001,0.0733,0.9374;wpn_grip=0,-0.0465,0.1103",
            "wpn_nailgun_02_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0733,0.9006;customization_loc=0,-0.0404,0.154;wpn_grip=0,-0.0465,0.1103;weapon_screen_loc=-0,-0.0497,0.454",
            "wpn_nailgun_03_00|shells=-0.0478,0.0707,0.2015;tip=0.1128,0.0733,1.1224;wpn_grip=0,0.0084,0.1068",
            "wpn_nailgun_03_00_tp|shells=-0.0478,0.0707,0.2015;customization_loc=0,0.0286,0.1646;tip=0.145,0.1172,1.1224;wpn_grip=0,0.0084,0.1068;weapon_screen_loc=0,-0.0702,0.4113",
            "wpn_nailgun_04_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0404,0.9006;tip_mzl=-0.0001,0.0404,0.9374;wpn_grip=0,-0.0368,0.1127",
            "wpn_nailgun_04_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0404,0.6683;wpn_grip=0,-0.0368,0.1127;weapon_screen_loc=0,-0.0663,0.3241",
            "wpn_nailgun_05_00|shells=-0.0478,0.0707,0.2015;tip=-0.0006,-0.0681,0.0183;wpn_grip=0,-0.0763,0.0875",
            "wpn_nailgun_05_00_tp|shells=-0.0478,0.0707,0.2015;tip=0.0005,0.1124,1.1818;customization_loc=0,-0.0404,0.154;wpn_grip=0,-0.0763,0.0875;weapon_screen_loc=0,0,0.5601",
            "wpn_nailgun_06_00|shells=-0.043,0.0636,0.1684;tip=-0.0001,0.066,0.714;wpn_grip=0,-0.0643,0.0619",
            "wpn_nailgun_06_00_tp|shells=-0.043,0.0636,0.1684;tip=-0.0001,0.066,0.714;weapon_screen_loc=0,0,0.3402;wpn_grip=0,-0.0643,0.0619",
            "wpn_nailgun_hyperblaster_q4_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0805,0.6462;wpn_grip=0,-0.056,0.0908",
            "wpn_nailgun_hyperblaster_q4_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0489,0.6466;weapon_screen_loc=0,-0.0375,0.1565;customization_loc=-0,-0.0624,0.1554;wpn_grip=0,-0.0876,0.0908",
            "wpn_nailgun_qc2026_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;tip_mzl=-0.0028,0.0521,0.6688;wpn_grip=0,-0.0493,0.107",
            "wpn_nailgun_qc2026_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;weapon_screen_loc=0,-0.1168,0.2914;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0493,0.107",
            "wpn_nailgun_qc_2022|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0733,0.9006;tip_mzl=-0.0001,0.0733,0.9374;wpn_grip=0,-0.0465,0.1103",
            "wpn_nailgun_qc_2022_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0733,0.9006;customization_loc=0,-0.0404,0.154;wpn_grip=0,-0.0465,0.1103;weapon_screen_loc=-0,-0.0497,0.454",
            "wpn_napalm_01_00|shells=-0.0478,0.0707,0.2015;tip1=-0.002,0.0377,0.4918;wpn_grip=0,-0.0703,0.0801;sfx_pipka_l=0,0,0;sfx_pipka_l=0,0,0",
            "wpn_napalm_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=0.0008,0.0349,0.4931;weapon_screen_loc=-0,0.0297,0.23;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0703,0.0801;sfx_pipka_l=0,0,0;sfx_pipka_l=0,0,0",
            "wpn_organic_gun_01_00|shells=-0.0478,0.0707,0.2731;tip=0.0064,0.0277,0.8655;tip_mzl=0.0149,0.0274,0.8228;wpn_grip=0,-0.0493,0.107",
            "wpn_organic_gun_01_00_tp|shells=-0.0478,0.0707,0.2648;tip=0.0038,0.0251,0.8699;weapon_screen_loc=0,0.0235,0.3211;customization_loc=0,0.0281,0.2717;wpn_grip=0,-0.0493,0.107",
            "wpn_phalanx_cannon_01_00|shells=-0.0478,0.0707,0.2015;tip1=0.0305,0.0388,0.7795;tip2=0.0027,-0.0099,0.7795;tip3=-0.0265,0.0372,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_phalanx_cannon_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0325,0.3388;customization_loc=-0,-0.0441,0.1356;tip1=0.03,0.0371,0.7795;tip2=0.0025,-0.0095,0.7795;tip3=-0.0296,0.0381,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_q1_grenade_launcher_01_00|tip1=-0.0012,0.0221,0.8267;wpn_grip=0,-0.0703,0.0801",
            "wpn_q1_grenade_launcher_01_00_tp|tip1=-0.0008,0.0223,0.824;weapon_screen_loc=-0,0.0151,0.3388;wpn_grip=0,-0.0703,0.0801",
            "wpn_q1_railgun_01_00|tip=0.0028,-0.0139,0.1616;wpn_grip=0,-0.0719,-0.5334",
            "wpn_q1_railgun_01_00_tp|tip=0.0012,-0.0139,0.7865;tip_light=0.0012,-0.0139,0.7908;weapon_screen_loc=0,0.0045,0.3901;wpn_grip=0,-0.0719,0.0962",
            "wpn_q2_bfg_01_00|pos_tweek=0,0,-0.013;tip=0,0.0218,0.701;muzzle_tip=0,0.0269,0.7024;wpn_grip=0,-0.0624,0.0895",
            "wpn_q2_bfg_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0324,0.71;muzzle_tip=0,0.0302,0.7062;weapon_screen_loc=0,0.0381,0.366;wpn_grip=0,-0.0777,0.0895",
            "wpn_q2_blaster_01_00|shells=-0.0478,0.0707,0.2015;tip=0.0032,0.0054,0.5988;wpn_grip=0,-0.0738,0.146",
            "wpn_q2_blaster_01_00_tp|shells=-0.0478,0.0707,0.3105;tip=0.0032,0.0054,0.5988;weapon_screen_loc=-0,-0.0105,0.3701;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0732,0.1539",
            "wpn_q2_disruptor_01_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9107;wpn_grip=0,-0.0777,0.0895",
            "wpn_q2_disruptor_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9148;weapon_screen_loc=0,-0.0085,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_q2_gauntlet_01_00|shells=-0.0478,0.0084,0.2015;tip=0.0237,0.007,0.623;wpn_grip=-0.063,-0.0911,-0.041;d_kn_geom_fx=0.0277,0,-0.0949",
            "wpn_q2_gauntlet_01_00_tp|shells=-0.0739,0.0012,0.1647;tip=0.0243,0.0022,0.607;weapon_screen_loc=-0.0093,0.0017,0.104;d_kn_geom_fx=0.0277,0,-0.0949;wpn_grip=-0.0823,-0.0908,0.0804",
            "wpn_q2_hyperblaster_01_00|wpn_grip=0,-0.0262,0.0752;tip=-0.0009,0.0578,0.3064;tip1=0.0586,-0.0016,0.3064;tip2=-0.0582,0.0008,0.3064;tip3=0.0003,-0.0588,0.3064;shells=-0.0375,0.132,0.0406",
            "wpn_q2_hyperblaster_01_00_tp|shells=-0.0478,0.1005,0.186;tip=0.0008,0.0697,0.7769;weapon_screen_loc=-0.0237,-0.0077,0.3323;customization_loc=-0.0247,-0.0326,0.1398;wpn_grip=-0.0247,-0.0578,0.0752;tip1=0.0499,0.0214,0.7792;tip2=-0.0531,0.0173,0.7792;tip3=-0.0005,-0.0327,0.7792",
            "wpn_q2_machine_gun_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.5301;wpn_grip=0,-0.0731,0.1352",
            "wpn_q2_machine_gun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.5135;weapon_screen_loc=-0,-0.0028,0.1864;customization_loc=-0,-0.0241,0.1356;wpn_grip=0,-0.0731,0.1358",
            "wpn_q2_railgun_01_00|tip=0.0039,-0.009,0.6403;wpn_grip=0,-0.0794,0.0814",
            "wpn_q2_railgun_01_00_tp|tip=0.0039,-0.0041,0.6269;weapon_screen_loc=0,-0.0128,0.3168;wpn_grip=0,-0.0794,0.0814",
            "wpn_q2_rocketlauncher|tip1=-0.0017,0.0551,0.663;wpn_grip=0,-0.0703,0.0801",
            "wpn_q2_rocketlauncher_tp|tip1=-0.0017,0.0551,0.663;weapon_screen_loc=-0,-0.0028,0.3492;customization_loc=-0,0.0007,0.2153;wpn_grip=0,-0.0703,0.0801",
            "wpn_q2_shotgun_01_00|shells_r=-0.0316,0.0191,-0.3733;tip=0.0055,0.0087,0.0051;tip_light=0.0047,0.0087,0.0026;shells_l=0.0372,0.0238,-0.3733;wpn_grip=-0.0017,0,-0.534;tip_left=0.0047,0.0087,0.012;tip_right=0.0047,0.0087,0.012",
            "wpn_q2_shotgun_01_00_tp|tip=0.0012,0.0087,0.6293;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0087,0.6384;weapon_screen_loc=0,-0.0112,0.2846;wpn_grip=0,-0.0719,0.0962;tip_left=0.0012,0.0087,0.6414;tip_right=0.0012,0.0087,0.6414",
            "wpn_q3_bfg_01_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0629,0.78;wpn_grip=0,-0.0777,0.0895",
            "wpn_q3_bfg_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0627,0.7824;weapon_screen_loc=0,0.0589,0.3656;wpn_grip=0,-0.0777,0.0895",
            "wpn_q3_rl_detailed_01_00|tip=0.0002,0.0323,0.9228;muzzle_tip=0.0002,0.0323,1.0162;wpn_grip=0,-0.0719,0.0962",
            "wpn_q3_rl_detailed_01_00_tp|tip=0.0002,0.0253,0.8012;muzzle_tip=0.0002,0.0253,0.799;weapon_screen_loc=0,-0.0023,0.3147;wpn_grip=0,-0.0719,-0.0459",
            "wpn_q3_shotgun_detailed_01_00|shells_r=-0.0316,0.0191,-0.3733;tip_left=0.0344,0.0256,0.2544;tip_right=-0.0347,0.0256,0.2544;tip=0.0012,0.0256,0.2544;shells_l=0.0372,0.0238,-0.3733;tip_light=0.0012,0.0256,0.2035;wpn_grip=0,-0.0719,-0.5334",
            "wpn_q3_shotgun_detailed_01_00_tp|tip_left=0.0352,0.0256,0.884;tip_right=-0.0334,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "wpn_q3_team_rl_01_00|pos_tweek=0,0,-0.013;muzzle_tip=0,0.0569,0.737;wpn_grip=0,-0.0777,0.0895;tip1=0,0.0002,0.7438;tip2=0,0.0002,0.7165;tip3=0,0.0002,0.6848",
            "wpn_q3_team_rl_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0526,0.7455;muzzle_tip=0,0.0579,0.7465;weapon_screen_loc=0,0.022,0.3714;wpn_grip=0,-0.0777,0.0895;tip1=0,0.0526,0.7455;tip2=0,0.0526,0.7455;tip3=0,0.0526,0.7455",
            "wpn_q3_team_vulkan_01_00|shells=-0.0478,0.0707,0.2015;wpn_grip=0,-0.0731,0.09;tip=0.0002,0.0707,0.6341",
            "wpn_q3_team_vulkan_01_00_tp|shells=-0.0478,0.0707,0.2015;weapon_screen_loc=-0,0.0076,0.3179;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0731,0.09;tip=0.0007,0.0695,0.6341",
            "wpn_q3_tribolt_01_00|tip1=0.0001,0.0549,0.5453;wpn_grip=0,-0.0703,0.0801",
            "wpn_q3_tribolt_01_00_tp|weapon_screen_loc=-0,0.0111,0.2966;customization_loc=-0,-0.0441,0.1356;tip=-0.0003,0.0552,0.5444;tip1=-0.0003,0.0552,0.5444;tip3=-0.0003,0.0552,0.5444;tip2=-0.0003,0.0552,0.5444;wpn_grip=0,-0.0703,0.0801",
            "wpn_q4_supper_shotgun_01_00|tip_left=0.0011,-0.0049,0.841;tip_right=0.0002,-0.0466,0.841;tip=0.0012,-0.0185,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,-0.0185,0.841;wpn_grip=0,-0.0719,0.0962",
            "wpn_q4_supper_shotgun_01_00_tp|tip_left=-0.0007,-0.0037,0.8412;tip_right=0.0023,-0.0465,0.8412;tip=0.0012,-0.0246,0.8412;shells_r=-0.0316,-0.0021,0.327;shells_l=0.0372,0.0026,0.327;tip_light=0.0012,-0.0002,0.8331;weapon_screen_loc=0,-0.0435,0.3275;wpn_grip=0,-0.0719,0.0962",
            "wpn_q4_tribolt_01_00|tip1=0.001,0.0716,0.6834;wpn_grip=0,-0.0703,0.0801",
            "wpn_q4_tribolt_01_00_tp|weapon_screen_loc=0,-0.0092,0.2323;customization_loc=0,0,0.2417;tip=0,0.075,0.2521;tip1=0,0.075,0.2521;tip2=0,0.075,0.2521;tip3=0,0.075,0.2521;wpn_grip=0,-0.0853,0.045",
            "wpn_qlive_heavymachine_gun_01_00|shells=-0,-0,-0.1952;tip=0.0476,-0.1388,0.4774;wpn_grip=0.0478,-0.1511,-0.3108",
            "wpn_qlive_heavymachine_gun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,-0.0614,0.8065;weapon_screen_loc=-0,-0.0242,0.2795;customization_loc=-0,-0.0441,0.1356;wpn_grip=0,-0.0731,0.09",
            "wpn_quake2_lightgun_01_00|pos_tweek=0,0.0103,-0.0269;tip=-0.0001,0.0201,0.6135;tip_muzzle=-0.0003,0.0197,0.6133;wpn_grip=0,-0.0493,0.107",
            "wpn_quake2_lightgun_01_00_tp|tip=-0.0001,0.0115,0.6786;tip_charge=-0.0001,0.0296,0.2826;weapon_screen_loc=0,0.0261,0.3247;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0493,0.107",
            "wpn_quake4_pistol_00|shells=-0.0342,0.0571,0.2534;tip=-0.0001,0.046,0.7454;wpn_grip=0,-0.074,0.0931",
            "wpn_quake4_pistol_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.046,0.7454;weapon_screen_loc=0,-0.0237,0.2858;customization_loc=0,-0.0441,0.1435;wpn_grip=0,-0.074,0.0931",
            "wpn_railgun_01_00|tip=0.0039,0.0096,0.6403;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_01_00_tp|tip=0.0039,0.0096,0.8965;weapon_screen_loc=0,-0.1023,0.4379;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_02_00|tip=0,-0.0005,0.8139;wpn_grip=0,-0.0853,0.0775",
            "wpn_railgun_02_00_tp|tip=0.0039,0.0096,0.7656;weapon_screen_loc=0,-0.0293,0.2856;wpn_grip=0,-0.0853,0.0775",
            "wpn_railgun_03_00|tip=0,0.0738,0.7456;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_03_00_flowers|tip=0,0.0738,0.7456;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_03_00_flowers_tp|tip=0.0039,0.0096,0.7656;weapon_screen_loc=0,-0.0403,0.3759;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_03_00_tp|tip=0.0039,0.0096,0.7656;weapon_screen_loc=0,-0.0403,0.3759;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_04_00|tip=0.0039,0.0096,0.6403;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_04_00_tp|tip=0.0039,0.0096,0.8965;weapon_screen_loc=0,-0.1023,0.4379;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_05_00|tip=0,-0.0005,0.8139;wpn_grip=0,-0.0853,0.0775",
            "wpn_railgun_05_00_tp|tip=0.0039,0.0096,0.7656;weapon_screen_loc=0,-0.0293,0.2856;wpn_grip=0,-0.0853,0.0775",
            "wpn_railgun_06_00|tip=0,0.0738,0.7456;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_06_00_tp|tip=0.0039,0.0096,0.7656;weapon_screen_loc=0,-0.0403,0.3759;wpn_grip=0,-0.0757,0.082",
            "wpn_railgun_organic_01_00|tip=-0,0.0593,0.7088;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_organic_01_00_tp|tip=-0,0.0593,0.7089;weapon_screen_loc=0.0009,0.014,0.537;wpn_grip=0,-0.0794,0.0814",
            "wpn_railgun_quake3_01_00|tip=-0.0899,0.0506,0.6538;tip_light=-0.0907,0.0474,0.6028;wpn_grip=-0.0864,-0.0572,0.0487",
            "wpn_railgun_quake3_01_00_tp|tip=-0.0002,0.0507,0.7353;tip_light=-0.001,0.0499,0.6843;weapon_screen_loc=0,0.0501,0.3942;wpn_grip=0,-0.0295,0.1251",
            "wpn_ripper_01_00|pos_tweek=0,0,-0.013;tip=0,-0.036,0.3821;muzzle_tip=0,-0.0425,0.943;wpn_grip=0,-0.0777,0.0895",
            "wpn_ripper_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,-0.041,0.9658;muzzle_tip=0,-0.0358,0.9813;weapon_screen_loc=0,-0.0377,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_rl_iceballs_01_00|pos_tweek=0,0,-0.013;tip=0,0.0348,0.6781;muzzle_tip=0,0.0387,0.6822;wpn_grip=0,-0.0777,0.0895",
            "wpn_rl_iceballs_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0356,0.7028;muzzle_tip=0,0.0323,0.6831;weapon_screen_loc=0,-0.0085,0.3274;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_01_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,-0.0085,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_02_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;wpn_grip=0,-0.0694,0.088",
            "wpn_rocket_launcher_02_00_hearts|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;wpn_grip=0,-0.0694,0.088",
            "wpn_rocket_launcher_02_00_hearts_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,-0.0273,0.3124;wpn_grip=0,-0.0694,0.088",
            "wpn_rocket_launcher_02_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,-0.0273,0.3124;wpn_grip=0,-0.0694,0.088",
            "wpn_rocket_launcher_03_00|pos_tweek=0,-0.017,-0.006;tip=0,0.0125,0.2436;muzzle_tip=0,0.0579,1.1463;wpn_grip=0,-0.0258,0.1118",
            "wpn_rocket_launcher_03_00_tp|pos_tweek_tp=0,-0.017,-0.006;tip=0,0.0125,0.2436;muzzle_tip=0,0.0579,1.1463;weapon_screen_loc=0,0.0078,0.5952;wpn_grip=0,-0.0258,0.1118",
            "wpn_rocket_launcher_04_00|pos_tweek=0,-0.017,-0.006;tip=0,0.0125,0.2436;muzzle_tip=-0.0031,0.0605,1.1608;wpn_grip=0,-0.0305,0.1106",
            "wpn_rocket_launcher_04_00_tp|pos_tweek_tp=0,-0.017,-0.006;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,0.0078,0.5952;wpn_grip=0,-0.0305,0.1106",
            "wpn_rocket_launcher_05_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;wpn_grip=0,-0.0581,0.0858",
            "wpn_rocket_launcher_05_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,-0.0273,0.3124;wpn_grip=0,-0.0581,0.0858",
            "wpn_rocket_launcher_06_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_06_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0125,0.9813;weapon_screen_loc=0,-0.0085,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_etqw_n72_01_00|pos_tweek=0,0,-0.222;tip=0,0.0232,0.8945;muzzle_tip=0,0.0239,0.9189;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_etqw_n72_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0238,0.8963;muzzle_tip=0,0.0237,0.9201;weapon_screen_loc=0,0.0166,0.4095;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_organic_01_00|pos_tweek=0,0,-0.013;tip=0,0,0.8996;muzzle_tip=0,0,0.8996;wpn_grip=0,-0.0777,0.0895",
            "wpn_rocket_launcher_organic_01_00_tp|pos_tweek_tp=0,0,0.0114;tip=0,0,0.9006;muzzle_tip=0,0,0.9006;weapon_screen_loc=0,-0.0085,0.4354;wpn_grip=0,-0.0777,0.0895",
            "wpn_shambler_hand_01_00|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;wpn_grip=0,-0.0493,0.107",
            "wpn_shambler_hand_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0524,0.6609;weapon_screen_loc=0,-0.0006,0.3314;customization_loc=0,-0.0404,0.1523;wpn_grip=0,-0.0493,0.107",
            "wpn_shotgun_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0719,0.0962",
            "wpn_shotgun_01_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "wpn_shotgun_02_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0676,0.1025",
            "wpn_shotgun_02_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0585,0.4289;wpn_grip=0,-0.0676,0.1025",
            "wpn_shotgun_03_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_03_00_tp|tip_left=-0.7519,0.7173,-0.4127;tip_right=0.0005,0.0327,0.8962;tip=0.0292,0.0256,0.884;shells_r=0.0465,0.0543,0.3202;shells_l=-0.0368,0.0515,0.3245;tip_light=0.0012,0.0256,0.8331;weapon_screen_loc=0,-0.0493,0.4432;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_04_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0012,0.0256,0.9127;tip_right=0.0012,0.0256,0.9127;tip=0.0012,0.0256,0.9127;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0533,0.1044",
            "wpn_shotgun_04_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0544,0.328;wpn_grip=0,-0.0533,0.1044",
            "wpn_shotgun_05_00|shells_r=-0.0316,0.0373,0.0579;tip=0.0012,0.0391,0.7433;shells_l=0.0372,0.042,0.0579;tip_left=0.0012,0.0391,0.7434;tip_right=0.0012,0.0391,0.7434;wpn_grip=0,-0.0695,0.0912",
            "wpn_shotgun_05_00_tp|weapon_screen_loc=0.0052,0.0323,0.2899;shells_r=-0.0316,0.0559,0.203;tip=0.0012,0.0391,0.7433;shells_l=0.0372,0.0606,0.203;tip_left=0.0012,0.0391,0.7434;tip_right=0.0012,0.0391,0.7434;wpn_grip=0,-0.0695,0.0912",
            "wpn_shotgun_06_00|shells_r=-0.0316,0.0191,0.2433;tip_left=0.0236,0.0256,0.871;tip_right=-0.024,0.0256,0.871;tip=0.0012,0.0256,0.871;shells_l=0.0372,0.0238,0.2433;tip_light=0.0012,0.0256,0.8201;wpn_grip=0,-0.0719,0.0832",
            "wpn_shotgun_06_00_tp|tip_left=0.0236,0.0256,0.871;tip_right=-0.024,0.0256,0.871;tip=0.0012,0.0256,0.8201;shells_r=-0.0316,0.0191,0.2433;shells_l=0.0372,0.0238,0.2433;tip_light=0.0012,0.0256,0.871;weapon_screen_loc=0,-0.0435,0.2704;wpn_grip=0,-0.0719,0.0832",
            "wpn_shotgun_07_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_07_00_tp|tip_left=-0.7519,0.7173,-0.4127;tip_right=0.0005,0.0327,0.8962;tip=0.0292,0.0256,0.884;shells_r=0.0465,0.0543,0.3202;shells_l=-0.0368,0.0515,0.3245;tip_light=0.0012,0.0256,0.8331;weapon_screen_loc=0,-0.0493,0.4432;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_08_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_08_00_tp|tip_left=-0.7519,0.7173,-0.4127;tip_right=0.0005,0.0327,0.8962;tip=0.0292,0.0256,0.884;shells_r=0.0465,0.0543,0.3202;shells_l=-0.0368,0.0515,0.3245;tip_light=0.0012,0.0256,0.8331;weapon_screen_loc=0,-0.0493,0.4432;wpn_grip=0,-0.0503,0.099",
            "wpn_shotgun_etqw_n22_01|tip=-0.0002,0.0032,0.6406;shells_l=0.0193,-0.0031,0.1628;tip_light=0.0039,0.0025,0.6457;wpn_grip=0,-0.0904,0.0792;shells_r=-0.0191,-0.0031,0.1628;tip_left=-0.0002,0.0032,0.6406;tip_right=-0.0002,0.0032,0.6406",
            "wpn_shotgun_etqw_n22_01_tp|tip=0.0005,0.0029,0.6407;shells_r=-0.0191,-0.0031,0.1628;shells_l=0.0203,-0.0031,0.1628;tip_light=-0.0004,0.0024,0.6424;weapon_screen_loc=0,-0.0435,0.3075;wpn_grip=0,-0.0904,0.0792;tip_left=0.0005,0.0029,0.6407;tip_right=0.0005,0.0029,0.6407",
            "wpn_shotgun_q3_arena_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0219,0.01,0.7484;tip_right=-0.0258,0.0143,0.757;tip=-0.0006,0.0116,0.7551;shells_l=0.0372,0.0238,0.2563;tip_light=-0.0006,0.0109,0.7526;wpn_grip=0,-0.0846,0.1076",
            "wpn_shotgun_q3_arena_01_00_tp|tip_left=0.0236,0.0108,0.9236;tip_right=-0.0067,0.0079,0.9207;tip=0.0012,0.0128,0.924;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0086,0.9178;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.1001,0.0875",
            "wpn_shotgun_qc2023|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0676,0.1025",
            "wpn_shotgun_qc2023_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0585,0.4289;wpn_grip=0,-0.0676,0.1025",
            "wpn_shotgun_qc2026_01_00|shells_r=-0.0316,0.0191,0.2563;tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.884;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.8331;wpn_grip=0,-0.0719,0.0962",
            "wpn_shotgun_qc2026_01_00_tp|tip_left=0.0236,0.0256,0.884;tip_right=-0.024,0.0256,0.884;tip=0.0012,0.0256,0.8331;shells_r=-0.0316,0.0191,0.2563;shells_l=0.0372,0.0238,0.2563;tip_light=0.0012,0.0256,0.884;weapon_screen_loc=0,-0.0435,0.2834;wpn_grip=0,-0.0719,0.0962",
            "wpn_strogg_darkmatter_01_00|pos_tweek=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0805,0.867;wpn_grip=0,-0.0777,0.0895",
            "wpn_strogg_darkmatter_01_00_tp|pos_tweek_tp=0,0,-0.013;tip=0,0.0125,0.2436;muzzle_tip=0,0.0795,0.8698;weapon_screen_loc=0,0.0714,0.2411;wpn_grip=0,-0.0777,0.0895",
            "wpn_strogg_pistol_01_00|all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip=0.0093,-0.0313,0.6806;tip_muzzle=0.0093,-0.0313,0.6806;wpn_grip=0.0122,-0.0979,0.0701;jet_source=0.0122,-0.0281,0.7086",
            "wpn_strogg_pistol_01_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0026,-0.0313,0.6737;tip_muzzle=-0.0026,-0.0313,0.6737;weapon_screen_loc=0,-0.028,0.3605;tip_charge=-0.0003,0.0015,0.7885;wpn_grip=-0.0001,-0.0979,0.0702",
            "wpn_tribolt_01_00|shells=-0.0478,0.0707,0.2015;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_tribolt_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0325,0.3388;customization_loc=-0,-0.0441,0.1356;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_tribolt_02_00|shells=-0.0478,0.0707,0.2015;tip1=0.0002,-0.0113,0.1762;tip2=-0.0001,-0.0086,0.1762;tip3=-0.0006,-0.0112,0.1762;wpn_grip=0,-0.0781,0.0809",
            "wpn_tribolt_02_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0185,0.3809;customization_loc=-0,-0.0441,0.1356;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0781,0.0809",
            "wpn_tribolt_03_00|shells=-0.0478,0.0707,0.2015;tip1=0.0452,0.0524,0.8352;tip2=0,0.021,0.8352;tip3=-0.0491,0.0524,0.8352;wpn_grip=0,-0.0771,0.0791",
            "wpn_tribolt_03_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0325,0.3388;customization_loc=-0,-0.0441,0.1356;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0771,0.0791",
            "wpn_tribolt_qc_01_00|shells=-0.0478,0.0707,0.2015;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_tribolt_qc_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0001,0.0152,0.6341;weapon_screen_loc=-0,-0.0325,0.3388;customization_loc=-0,-0.0441,0.1356;tip1=0.0405,0.0462,0.7795;tip2=-0,0.0643,0.7795;tip3=-0.0401,0.0462,0.7795;wpn_grip=0,-0.0703,0.0801",
            "wpn_water_balloons_gun_01_00|shells=-0.0478,0.0707,0.2015;tip1=-0.0045,0.0192,0.7618;tip2=-0.0069,0.019,0.7618;tip3=-0.0032,0.0158,0.7618;wpn_grip=0,-0.123,0.0801",
            "wpn_water_balloons_gun_01_00_tp|shells=-0.0478,0.0707,0.2015;tip=-0.0022,0.0127,0.7275;weapon_screen_loc=-0,-0.0325,0.3388;customization_loc=-0,-0.0441,0.1356;tip1=-0.0028,0.0173,0.7618;tip2=-0.0045,0.0165,0.7618;tip3=-0.0025,0.0164,0.7618;wpn_grip=0,-0.1317,0.0801",
            "wpn_water_gun_01_00|all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip_muzzle=0.012,0.0405,0.8406;tip=0.012,0.0405,0.8406;wpn_grip=0.0122,-0.0979,0.0701",
            "wpn_water_gun_01_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0003,0.0405,0.8407;tip_muzzle=-0.0003,0.0405,0.8407;weapon_screen_loc=0,0.0343,0.3424;wpn_grip=-0.0001,-0.0979,0.0702",
            "wpn_water_gun_launcher_01_00|all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip_muzzle=0.012,0.0405,0.7899;tip=0.012,0.0405,0.7939;wpn_grip=0.0122,-0.0979,0.0701;muzzle_tip=0.012,0.0405,0.7899",
            "wpn_water_gun_launcher_01_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0003,0.0405,0.7212;tip_muzzle=-0.0003,0.0405,0.7244;weapon_screen_loc=0,-0.0097,0.3424;wpn_grip=-0.0001,-0.0979,0.0702;muzzle_tip=-0.0003,0.0405,0.7244",
            "wpn_waterjet_gun_01_00|all=-0.0123,0,0.0118;pos_tweek=0,0.024,0;tip_muzzle=0.012,0.1208,0.9073;tip=0.012,0.1198,0.9051;wpn_grip=0.0122,-0.0979,0.0701",
            "wpn_waterjet_gun_01_00_tp|pos_tweek_tp=0,0.024,0.0116;tip=-0.0003,0.087,0.8284;tip_muzzle=-0.0003,0.0859,0.8223;weapon_screen_loc=0,-0.0097,0.3424;wpn_grip=-0.0001,-0.0979,0.0702",
    };
    // __QC_LOCATOR_END__
    static Dictionary<string,Dictionary<string,float[]>> qcLocators=null;
    static float LocNum(string s,float d){ float v; return float.TryParse(s,System.Globalization.NumberStyles.Float,System.Globalization.CultureInfo.InvariantCulture,out v)?v:d; }
    static void EnsureQcLocators(){
        if(qcLocators!=null) return;
        var all=new Dictionary<string,Dictionary<string,float[]>>(StringComparer.OrdinalIgnoreCase);
        foreach(var line in QcLocatorTable){
            int bar=line.IndexOf('|'); if(bar<=0) continue;
            string name=line.Substring(0,bar); var map=new Dictionary<string,float[]>(StringComparer.OrdinalIgnoreCase);
            foreach(var kv in line.Substring(bar+1).Split(';')){
                int eq=kv.IndexOf('='); if(eq<=0) continue;
                var c=kv.Substring(eq+1).Split(','); if(c.Length<3) continue;
                map[kv.Substring(0,eq)]=new float[]{LocNum(c[0],0f),LocNum(c[1],0f),LocNum(c[2],0f)};
            }
            if(map.Count>0) all[name]=map;
        }
        qcLocators=all;
    }
    static Dictionary<string,float[]> FindQcLocators(string modelName){
        EnsureQcLocators();
        string nm=(modelName??"").Trim();
        if(nm.EndsWith(".all-1",StringComparison.OrdinalIgnoreCase)) nm=nm.Substring(0,nm.Length-6);
        Dictionary<string,float[]> hit;
        if(qcLocators.TryGetValue(nm,out hit)) return hit;
        if(nm.StartsWith("wpn_",StringComparison.OrdinalIgnoreCase) && qcLocators.TryGetValue(nm.Substring(4),out hit)) return hit;
        if(!nm.StartsWith("wpn_",StringComparison.OrdinalIgnoreCase) && qcLocators.TryGetValue("wpn_"+nm,out hit)) return hit;
        return null;
    }
    static float[] LocQc(Dictionary<string,float[]> map,params string[] names){
        if(map==null) return null;
        foreach(var n in names){ float[] v; if(map.TryGetValue(n,out v) && v!=null && v.Length>=3) return new float[]{v[0]*64f,v[1]*64f,v[2]*64f}; }
        return null;
    }
    static float[] AvgLoc(params float[][] arr){
        float x=0,y=0,z=0; int n=0;
        foreach(var a in arr){ if(a==null) continue; x+=a[0]; y+=a[1]; z+=a[2]; n++; }
        return n>0 ? new float[]{x/n,y/n,z/n} : null;
    }
    bool TryInitQcLocatorFire(Model m){
        if(m==null) return false;
        var lm=FindQcLocators(m.Name);
        if(lm==null || lm.Count==0) return false;
        float[] tip=LocQc(lm,"muzzle_tip","tip_muzzle","tip_mzl","muzzle","tip");
        if(tip==null){
            float[] t1=LocQc(lm,"tip1"), t2=LocQc(lm,"tip2"), t3=LocQc(lm,"tip3");
            tip=AvgLoc(t1,t2,t3);
            if(tip==null) tip=AvgLoc(LocQc(lm,"tip_l"),LocQc(lm,"tip_r"),LocQc(lm,"tip_left"),LocQc(lm,"tip_right"));
        }
        if(tip==null) return false;
        muzzleLocal=tip; weaponAxis=2; weaponDir=1f;
        shellLocal=LocQc(lm,"shells");
        shellLeft=LocQc(lm,"shells_l"); shellRight=LocQc(lm,"shells_r");
        lightLocal=LocQc(lm,"tip_light","tip_charge");
        wProfile=DetectWeaponProfile(m.Name??"");
        Log("FIRE locator "+(m.Name??"")+" kind="+wProfile.Kind+" axis="+weaponAxis+" muzzle="+muzzleLocal[0].ToString("0.###")+","+muzzleLocal[1].ToString("0.###")+","+muzzleLocal[2].ToString("0.###")+" shell="+(shellLocal!=null?"yes":"-")+" light="+(lightLocal!=null?"yes":"-"));
        return true;
    }
    static Dictionary<string,string[]> weaponFireTable=null;
    static float WpNum(string s,float d){ float v; return float.TryParse(s, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out v)?v:d; }
    static void EnsureWeaponFireTable(){
        if(weaponFireTable!=null) return;
        var d=new Dictionary<string,string[]>(StringComparer.OrdinalIgnoreCase);
        foreach(var line in WeaponFireTable){
            var f=line.Split('|'); if(f==null || f.Length<20) continue;
            string key=f[0];
            if(!key.StartsWith("wpn_",StringComparison.OrdinalIgnoreCase)) key="wpn_"+key;
            if(!key.EndsWith("_tp",StringComparison.OrdinalIgnoreCase)) key=key+"_tp";
            d[key]=f;
        }
        weaponFireTable=d;
    }
    static void ApplyWeaponFireRow(WProfile p,string[] f){
        p.Kind=f[1]; p.Model=f[2];
        p.Interval=WpNum(f[3],0.25f); p.Speed=WpNum(f[4],5f); p.Gravity=WpNum(f[5],0f); p.Size=WpNum(f[6],0.1f); p.Recoil=WpNum(f[7],1f);
        var c=(f[8]??"").Split(',');
        p.R=WpNum(c.Length>0?c[0]:"1",1f); p.G=WpNum(c.Length>1?c[1]:"0.8",0.8f); p.B=WpNum(c.Length>2?c[2]:"0.4",0.4f);
        p.ModelScale=WpNum(f[9],0.3f); p.Spin=WpNum(f[10],100f); p.Pulse=WpNum(f[11],0f); p.PulseRate=WpNum(f[12],8f); p.Life=WpNum(f[13],0.2f);
        p.Burst=(int)Math.Round(WpNum(f[14],1f)); p.BurstGap=WpNum(f[15],0.07f); p.Spread=WpNum(f[16],0.02f); p.Shells=WpNum(f[17],0f)>0.5f; p.Pellets=(int)Math.Round(WpNum(f[18],9f)); p.Pump=WpNum(f[19],0f)>0.5f;
    }
    WProfile DetectWeaponProfile(string name){
        string n=(name??"").ToLowerInvariant();
        EnsureWeaponFireTable();
        string[] exact; if(weaponFireTable.TryGetValue(n,out exact)){ var ep=new WProfile(); ApplyWeaponFireRow(ep,exact); return ep; }
        var p=new WProfile();
        if(n.Contains("gauntlet")||n.Contains("shambler_hand")||n.Contains("berserk")){ p.Kind="melee"; p.Interval=0.7f; return p; }
        if(n.Contains("rail")){
            p.Kind="rail"; p.Interval=0.62f; p.Recoil=2.2f; p.R=0.35f; p.G=0.8f; p.B=1f;
            if(n.Contains("organic")){ p.R=0.4f;p.G=1f;p.B=0.55f; }
            if(n.Contains("blackgreen")){ p.R=0.45f;p.G=1f;p.B=0.4f; }
            if(n.Contains("valentine")){ p.R=1f;p.G=0.45f;p.B=0.75f; }
            if(n.Contains("q1")){ p.R=0.6f;p.G=0.85f;p.B=1f; }
            if(n.Contains("quakes")){ p.R=0.85f;p.G=0.55f;p.B=1f; }
            return p;
        }
        if(n.Contains("lightning")||n.Contains("lightgun")||n.Contains("thunderbolt")){
            p.Kind="beam"; p.Interval=0.075f; p.Life=0.09f; p.Recoil=0.35f; p.R=0.55f;p.G=0.82f;p.B=1f;
            if(n.Contains("valentine")){ p.R=1f;p.G=0.5f;p.B=0.8f; }
            if(n.Contains("archaic")){ p.R=0.95f;p.G=0.8f;p.B=0.45f; }
            if(n.Contains("organic")){ p.R=0.5f;p.G=0.95f;p.B=0.65f; }
            if(n.Contains("quake2_lightgun")){ p.R=0.45f;p.G=0.8f;p.B=1f; }
            return p;
        }
        if(n.Contains("bfg")){
            p.Kind="bfg"; p.Interval=0.8f; p.Speed=3.0f; p.Size=0.23f; p.Recoil=2.0f; p.R=0.35f;p.G=1f;p.B=0.35f;
            if(n.Contains("q2")){ p.Model="wpn_rocket_q2bfg"; p.R=0.3f;p.G=0.95f;p.B=0.45f; } else { p.Model="wpn_rocket_q3bfg"; }
            p.ModelScale=0.55f; p.Spin=120f; p.Pulse=0.20f; p.PulseRate=10f; p.Life=0.34f;
            return p;
        }
        if(n.Contains("darkmatter")||n.Contains("disruptor")){
            p.Kind="orb"; p.Interval=0.55f; p.Speed=5.0f; p.Size=0.16f; p.Recoil=1.5f; p.R=0.72f;p.G=0.35f;p.B=1f;
            if(n.Contains("disruptor")){ p.Model="wpn_rocket_disruptor"; p.ModelScale=0.32f; p.R=0.45f;p.G=0.9f;p.B=1f; p.Speed=5.4f; }
            else { p.Model="wpn_rocket_darkmatter"; p.ModelScale=0.44f; p.Speed=4.6f; }
            p.Spin=160f; p.Pulse=0.22f; p.PulseRate=9f; p.Life=0.25f;
            return p;
        }
        if(n.Contains("iceball")||n.Contains("rl_ice")){
            p.Kind="ice"; p.Interval=0.55f; p.Speed=4.3f; p.Size=0.17f; p.Recoil=2.0f; p.R=0.55f;p.G=0.85f;p.B=1f;
            p.Model="wpn_rocket_ice"; p.ModelScale=0.32f; p.Spin=150f; p.Pulse=0.12f; p.PulseRate=8f; p.Life=0.24f;
            return p;
        }
        if(n.Contains("ice_gun")||n.Contains("icegun")||n.Contains("frozen_gun")){
            p.Kind="ice"; p.Interval=0.3f; p.Speed=5.2f; p.Size=0.13f; p.R=0.55f;p.G=0.9f;p.B=1f;
            p.Model="wpn_nail_ice"; p.ModelScale=0.22f; p.Spin=280f; p.Pulse=0.16f; p.PulseRate=9f; p.Life=0.18f;
            return p;
        }
        if(n.Contains("water")||n.Contains("bubble")||n.Contains("balloon")){
            p.Kind="water"; p.Interval=0.12f; p.Speed=5.0f; p.Size=0.12f; p.Gravity=2.2f; p.R=0.35f;p.G=0.7f;p.B=1f;
            p.Model="wpn_nail_bubble"; p.ModelScale=0.16f; p.Spin=180f; p.Pulse=0.16f; p.PulseRate=11f; p.Life=0.17f;
            if(n.Contains("balloon")){ p.Interval=0.6f; p.Size=0.18f; p.Speed=4.6f; p.Gravity=2.4f; p.Model="wpn_waterballoon_pjl"; p.ModelScale=0.27f; p.Spin=130f; p.Pulse=0.05f; p.Life=0.26f; }
            if(n.Contains("launcher")){ p.Interval=0.6f; p.Size=0.18f; p.Speed=4.4f; p.Gravity=2.5f; p.Model="wpn_waterballoon_pjl"; p.ModelScale=0.27f; p.Spin=130f; p.Pulse=0.05f; p.Life=0.26f; }
            if(n.Contains("bubble")){ p.Interval=0.11f; p.Speed=5.2f; p.Gravity=1.4f; p.R=0.75f;p.G=0.95f;p.B=1f; p.Model="wpn_nail_bubble"; p.ModelScale=0.21f; p.Spin=210f; p.Pulse=0.22f; p.Life=0.20f; }
            if(n.Contains("water_gun")||n.Contains("waterjet")){ p.Interval=0.055f; p.Speed=7.6f; p.Gravity=0.7f; p.Size=0.085f; p.R=0.45f;p.G=0.8f;p.B=1f; p.Model="wpn_nail_bubble"; p.ModelScale=0.095f; p.Spin=340f; p.Pulse=0.25f; p.PulseRate=16f; p.Life=0.13f; }
            return p;
        }
        if(n.Contains("crossbow")){
            p.Kind="arrow"; p.Interval=0.65f; p.Speed=8.0f; p.Size=0.09f; p.R=1f;p.G=0.78f;p.B=0.5f;
            p.Model="wpn_nail_flechette"; p.ModelScale=0.34f; p.Spin=560f; p.Pulse=0.04f; p.Life=0.15f;
            return p;
        }
        if(n.Contains("napalm")){
            p.Kind="flame"; p.Interval=0.65f; p.Speed=4.2f; p.Gravity=1.4f; p.Size=0.17f; p.Recoil=1.2f; p.R=1f;p.G=0.5f;p.B=0.12f;
            p.Model="wpn_bolt_napalm"; p.ModelScale=0.26f; p.Spin=190f; p.Pulse=0.26f; p.PulseRate=13f; p.Life=0.24f;
            return p;
        }
        if(n.Contains("organic_gun")){
            p.Kind="nail"; p.Interval=0.17f; p.Speed=7.6f; p.Size=0.075f; p.Recoil=0.55f; p.R=0.8f;p.G=1f;p.B=0.45f;
            p.Model="wpn_nail_organic"; p.ModelScale=0.30f; p.Spin=420f; p.Pulse=0.12f; p.Life=0.12f;
            return p;
        }
        if(n.Contains("rocket")||n.Contains("_rl")||n.Contains("n72")||n.Contains("rocketlauncher")){
            p.Kind="rocket"; p.Interval=0.55f; p.Speed=4.6f; p.Size=0.16f; p.Recoil=2.4f; p.R=1f;p.G=0.55f;p.B=0.2f;
            p.Model="wpn_rocket"; p.ModelScale=0.50f; p.Spin=42f; p.Pulse=0.04f; p.PulseRate=7f; p.Life=0.28f;
            if(n.Contains("darkmatter")){ p.R=0.7f;p.G=0.3f;p.B=1f;p.Speed=4.0f; p.Model="wpn_rocket_darkmatter"; p.ModelScale=0.42f; p.Spin=150f; p.Pulse=0.2f; }
            if(n.Contains("disruptor")){ p.R=0.5f;p.G=0.9f;p.B=1f; p.Model="wpn_rocket_disruptor"; p.ModelScale=0.32f; p.Spin=120f; p.Pulse=0.2f; }
            if(n.Contains("organic")){ p.Model="wpn_rocket_organic"; p.ModelScale=0.38f; p.Spin=55f; p.Pulse=0.08f; }
            if(n.Contains("ice")){ p.R=0.55f;p.G=0.85f;p.B=1f; p.Model="wpn_rocket_ice"; p.ModelScale=0.32f; p.Spin=150f; p.Pulse=0.12f; }
            if(n.Contains("water")){ p.R=0.35f;p.G=0.65f;p.B=1f; p.Model="wpn_rocket_water"; p.ModelScale=0.27f; p.Spin=80f; p.Pulse=0.15f; }
            if(n.Contains("heart")){ p.R=1f;p.G=0.35f;p.B=0.55f; p.Model="wpn_rocket_heart"; p.ModelScale=0.31f; p.Spin=100f; p.Pulse=0.10f; }
            if(n.Contains("ion")){ p.R=0.4f;p.G=1f;p.B=0.8f; p.Model="wpn_rocket_ion"; p.ModelScale=0.30f; p.Spin=60f; }
            if(n.Contains("twitch")||n.Contains("launcher_04")){ p.R=1f;p.G=0.45f;p.B=0.85f; }
            if(n.Contains("qc2019")||n.Contains("launcher_06")){ p.R=0.55f;p.G=0.9f;p.B=1f; }
            if(n.Contains("q2_rocket")||n.Contains("launcher_05")){ p.R=0.6f;p.G=0.8f;p.B=1f; }
            if(n.Contains("n72")||n.Contains("etqw")){ p.R=1f;p.G=0.72f;p.B=0.3f; }
            return p;
        }
        if(n.Contains("tribolt")){
            p.Kind="tribolt"; p.Interval=0.65f; p.Burst=3; p.BurstGap=0.07f; p.Speed=3.4f; p.Gravity=4.0f; p.Size=0.12f; p.Recoil=1.5f; p.R=1f;p.G=0.62f;p.B=0.3f;
            p.Model="wpn_lagbolt_pjl"; p.ModelScale=0.24f; p.Spin=430f; p.Pulse=0.10f; p.PulseRate=12f; p.Life=0.32f;
            if(n.Contains("q4")){ p.R=0.6f;p.G=0.9f;p.B=1f; }
            if(n.Contains("tribolt_02")){ p.R=0.65f;p.G=1f;p.B=0.45f; }
            if(n.Contains("tribolt_03")){ p.R=1f;p.G=0.45f;p.B=0.75f; }
            if(n.Contains("tribolt_qc")){ p.R=0.95f;p.G=0.85f;p.B=0.4f; }
            return p;
        }
        if(n.Contains("grenade")){
            p.Kind="grenade"; p.Interval=0.55f; p.Speed=3.0f; p.Gravity=4.4f; p.Size=0.13f; p.Recoil=1.3f; p.R=0.85f;p.G=0.85f;p.B=0.4f;
            p.Model="wpn_swarm_grenade_profile"; p.ModelScale=0.24f; p.Spin=300f; p.Pulse=0.08f; p.PulseRate=8f; p.Life=0.36f;
            if(n.Contains("q1")){ p.R=0.55f;p.G=0.95f;p.B=0.45f; }
            return p;
        }
        if(n.Contains("plasma")||n.Contains("hyperblaster")||n.Contains("phalanx")||n.Contains("armagon")||n.Contains("blaster")||n.Contains("strogg_pistol")||n.Contains("pistol")||n.Contains("nailgun_06")){
            p.Kind="plasma"; p.Interval=0.12f; p.Speed=6.5f; p.Size=0.10f; p.Recoil=0.6f; p.R=0.45f;p.G=0.8f;p.B=1f;
            p.Model="wpn_nail_plasma"; p.ModelScale=0.30f; p.Spin=520f; p.Pulse=0.18f; p.PulseRate=14f; p.Life=0.17f;
            if(n.Contains("phalanx")){ p.Kind="orb"; p.Interval=0.5f; p.Speed=4.8f; p.Size=0.16f; p.R=1f;p.G=0.6f;p.B=0.2f; p.Recoil=1.4f; p.Model="wpn_nail_plasma"; p.ModelScale=0.36f; p.Pulse=0.22f; p.Spin=130f; p.Life=0.24f; }
            if(n.Contains("armagon")){ p.Interval=0.30f;p.R=1f;p.G=0.3f;p.B=0.25f;p.Size=0.12f;p.Speed=7.5f; p.Model="wpn_nail_laser_bolt"; p.ModelScale=0.30f; p.Spin=640f; p.Pulse=0.2f; }
            if(n.Contains("q2_blaster")||n.Contains("q2_blaster")){ p.Interval=0.22f;p.Speed=6.5f;p.R=0.35f;p.G=0.7f;p.B=1f; p.Model="wpn_nail_plasma"; p.ModelScale=0.24f; }
            if(n.Contains("quake4_pistol")){ p.Interval=0.28f;p.Speed=7.0f;p.R=0.55f;p.G=0.85f;p.B=1f; p.Model="wpn_nail_laser_bolt"; p.ModelScale=0.24f; p.Spin=560f; }
            if(n.Contains("q3_plasmagun")||n.Contains("nailgun_06")){ p.R=0.35f;p.G=0.75f;p.B=1f;p.Interval=0.1f; p.ModelScale=0.32f; }
            if(n.Contains("strogg_pistol")){ p.Interval=0.32f;p.R=0.5f;p.G=0.85f;p.B=1f;p.Speed=7.2f; p.Model="wpn_nail_laser_bolt"; p.ModelScale=0.24f; p.Spin=560f; }
            if(n.Contains("hyperblaster")){ p.Interval=0.09f;p.Speed=7.5f;p.R=0.45f;p.G=0.65f;p.B=1f;
                if(n.Contains("q2")){ p.Model="wpn_nail_hyperbolt_q2"; p.R=0.3f;p.G=0.78f;p.B=1f; p.ModelScale=0.25f; } else { p.Model="wpn_nail_hyperbolt"; p.ModelScale=0.27f; }
                p.Spin=640f; p.Pulse=0.22f; p.PulseRate=16f; }
            return p;
        }
        if(n.Contains("shotgun")||n.Contains("supper_shotgun")||n.Contains("super_shotgun")||n.Contains("n22_shotgun")){
            p.Kind="shotgun"; p.Interval=0.5f; p.Size=0.18f; p.Recoil=2.8f; p.Pump=true; p.Shells=true; p.R=1f;p.G=0.78f;p.B=0.38f; p.Pellets=9;
            if(n.Contains("q2_shotgun")||n.Contains("quake2_shotgun")){ p.Interval=0.45f;p.R=0.85f;p.G=0.7f;p.B=0.45f; p.Pellets=11; }
            if(n.Contains("q4_supper")){ p.R=0.75f;p.G=0.85f;p.B=1f; p.Pellets=12; }
            if(n.Contains("q3_shotgun")||n.Contains("q3_arena")){ p.R=0.8f;p.G=0.92f;p.B=1f; p.Pellets=11; }
            if(n.Contains("n22")){ p.R=1f;p.G=0.72f;p.B=0.32f; p.Pellets=10; }
            if(n.Contains("qc2026")){ p.R=0.65f;p.G=0.9f;p.B=1f; p.Pellets=10; }
            return p;
        }
        if(n.Contains("nail")){
            p.Kind="nail"; p.Interval=0.085f; p.Speed=8.5f; p.Size=0.055f; p.Recoil=0.45f; p.R=0.75f;p.G=0.85f;p.B=1f;
            p.Model="wpn_nail"; p.ModelScale=0.32f; p.Spin=520f; p.Pulse=0.06f; p.Life=0.11f;
            if(n.Contains("plasma")){ p.R=0.45f;p.G=0.85f;p.B=1f;p.Speed=6.5f;p.Size=0.09f; p.Model="wpn_nail_plasma"; p.ModelScale=0.26f; p.Spin=560f; p.Pulse=0.18f; }
            if(n.Contains("ice")){ p.R=0.55f;p.G=0.9f;p.B=1f; p.Model="wpn_nail_ice"; p.ModelScale=0.22f; p.Spin=300f; }
            if(n.Contains("organic")){ p.R=0.85f;p.G=1f;p.B=0.5f; p.Model="wpn_nail_organic"; p.ModelScale=0.32f; }
            if(n.Contains("flechette")){ p.Speed=9.5f;p.R=1f;p.G=0.85f;p.B=0.5f; p.Model="wpn_nail_flechette"; p.ModelScale=0.34f; p.Spin=560f; }
            if(n.Contains("laser")){ p.Kind="plasma";p.R=1f;p.G=0.3f;p.B=0.25f;p.Interval=0.12f; p.Model="wpn_nail_laser_bolt"; p.ModelScale=0.30f; p.Spin=600f; p.Pulse=0.2f; }
            if(n.Contains("bubble")){ p.Kind="water";p.R=0.75f;p.G=0.95f;p.B=1f; p.Model="wpn_nail_bubble"; p.ModelScale=0.26f; p.Spin=200f; }
            if(n.Contains("qc2026")){ p.R=0.5f;p.G=0.9f;p.B=1f; }
            if(n.Contains("qc_2022")){ p.R=0.9f;p.G=0.75f;p.B=1f; }
            return p;
        }
        if(n.Contains("machine")||n.Contains("chaingun")||n.Contains("vulkan")||n.Contains("hmg")||n.Contains("heavymachine")||n.Contains("n80")){
            p.Kind="mg"; p.Interval=0.075f; p.Size=0.12f; p.Shells=true; p.Recoil=0.55f; p.R=1f;p.G=0.85f;p.B=0.5f;
            if(n.Contains("chaingun")||n.Contains("vulkan")||n.Contains("hmg")||n.Contains("heavymachine")){ p.Interval=0.055f;p.Recoil=0.7f;p.Size=0.15f; p.R=1f;p.G=0.62f;p.B=0.3f; }
            if(n.Contains("q2_machine")){ p.R=0.9f;p.G=0.8f;p.B=0.6f; }
            if(n.Contains("n80")||n.Contains("etqw")){ p.R=1f;p.G=0.7f;p.B=0.32f; }
            if(n.Contains("qc2026")){ p.R=0.6f;p.G=0.85f;p.B=1f; }
            return p;
        }
        if(n.Contains("ripper")){ p.Kind="bullet"; p.Interval=0.10f; p.Size=0.075f; p.Recoil=0.65f; p.Speed=9f; p.R=1f;p.G=0.35f;p.B=0.75f; p.Shells=true; return p; }
        if(n.Contains("etf_rifile")||n.Contains("etf_rifle")){ p.Kind="bullet"; p.Interval=0.09f; p.Size=0.075f; p.Recoil=0.6f; p.Speed=9f; p.R=1f;p.G=0.7f;p.B=0.35f; p.Shells=true; return p; }
        if(n.Contains("zap")){ p.Kind="beam"; p.Interval=0.1f; p.R=0.6f;p.G=0.8f;p.B=1f; return p; }
        p.Kind="bullet"; p.Interval=0.25f; p.Size=0.08f; p.Recoil=0.7f; p.Speed=7f; p.R=1f;p.G=0.85f;p.B=0.45f; return p;
    }
    float[] FwdVec(){ var f=new float[3]; f[weaponAxis]=weaponDir; return f; }
    float[] UpVec(){ if(weaponAxis!=1) return new float[]{0,1,0}; return new float[]{0,0,1}; }
    float RandR(float a,float b){ return a+(float)fxRand.NextDouble()*(b-a); }
    void AddFlash(float x,float y,float z,float life,float size,float r,float g,float b,string kind){
        wFlashes.Add(new WFxFlash{X=x,Y=y,Z=z,Life=life,Size=size,R=r,G=g,B=b,Kind=kind});
    }
    void AddBeam(float x1,float y1,float z1,float x2,float y2,float z2,string kind,float life,float width,float r,float g,float b){
        wBeams.Add(new WFxBeam{X1=x1,Y1=y1,Z1=z1,X2=x2,Y2=y2,Z2=z2,Kind=kind,Life=life,Width=width,R=r,G=g,B=b,Seed=RandR(0f,100f)});
    }
    void FireWeapon(){
        if(champAnim){ PlayChampCategory("shoot"); UpdateAnimLabel(); return; }
        try{
            if(model==null) return;
            if(wProfile==null) InitWeaponFire(model);
            if(wProfile==null) return;
            if(wProfile.Kind=="melee"){ TriggerHit(); lastShot=DateTime.UtcNow; return; }
            var now=DateTime.UtcNow;
            if(now < nextFire) return;
            PlayShootAnim();
            nextFire=now.AddSeconds(Math.Max(0.03f,wProfile.Interval));
            lastShot=now;
            burstLeft=Math.Max(0,wProfile.Burst-1);
            burstNext=(now-animStart).TotalSeconds + wProfile.BurstGap;
            SpawnShot(0);
        }catch(Exception ex){ Log("FIRE ERR "+ex.Message); }
    }
    void SpawnShell(float[] mu,float[] f,float[] side,float[] up){
        float mr=modelR;
        float[] sloc=shellLocal!=null?shellLocal:mu;
        int count=wProfile.Kind=="shotgun"?2:1;
        for(int s=0;s<count;s++){
            float[] sp=(s==0 && shellLeft!=null && shellRight!=null)?shellLeft:((s==1 && shellLeft!=null && shellRight!=null)?shellRight:sloc);
            bool fb=shellLocal==null && !(shellLeft!=null && shellRight!=null);
            float sx=sp[0] - (fb?f[0]*mr*0.12f:0f) + (fb?side[0]*mr*(s==0?0.045f:-0.045f):0f);
            float sy=sp[1] - (fb?f[1]*mr*0.12f:0f) + (fb?side[1]*mr*(s==0?0.045f:-0.045f):0f);
            float sz=sp[2] - (fb?f[2]*mr*0.12f:0f) + (fb?side[2]*mr*(s==0?0.045f:-0.045f):0f);
            float sxv=RandR(0.9f,1.7f)*(s==0?1f:-1f), syv=RandR(0.7f,1.3f);
            wShells.Add(new WFxShell{
                X=sx,Y=sy,Z=sz,
                VX=side[0]*sxv*mr+up[0]*syv*mr-f[0]*0.35f*mr,
                VY=side[1]*sxv*mr+up[1]*syv*mr-f[1]*0.35f*mr,
                VZ=side[2]*sxv*mr+up[2]*syv*mr-f[2]*0.35f*mr,
                AX=-up[0]*mr*4.5f, AY=-up[1]*mr*4.5f, AZ=-up[2]*mr*4.5f,
                Life=RandR(0.65f,0.9f), Rot=RandR(0f,6.28f), RotSpeed=RandR(9f,18f)
            });
        }
    }
    void SpawnShot(int burstIdx){
        var p=wProfile; float mr=modelR; float[] f=FwdVec(); float[] mu=muzzleLocal; float[] up=UpVec();
        int ax1=(weaponAxis+1)%3, ax2=(weaponAxis+2)%3;
        float[] perp1={0,0,0}, perp2={0,0,0}; perp1[ax1]=1; perp2[ax2]=1;
        float mx=mu[0]+f[0]*mr*0.02f, my=mu[1]+f[1]*mr*0.02f, mz=mu[2]+f[2]*mr*0.02f;
        float[] side = weaponAxis==2 ? new float[]{1,0,0} : (weaponAxis==0 ? new float[]{0,0,1} : new float[]{1,0,0});
        string k=p.Kind;
        float fsize=mr*Math.Max(0.045f, p.Size*0.5f+0.045f);
        AddFlash(mx,my,mz,0.065f,fsize,p.R,p.G,p.B,"muzzle");
        if(lightLocal!=null) AddFlash(lightLocal[0],lightLocal[1],lightLocal[2],0.075f,fsize*0.72f,p.R,p.G,p.B,"flash");
        if(p.Shells) SpawnShell(mu,f,side,up);
        if(k=="beam"){
            float dx=RandR(-0.05f,0.05f)*mr, dy=RandR(-0.05f,0.05f)*mr, dz=RandR(-0.05f,0.05f)*mr;
            float tx=mx+f[0]*mr*0.80f+dx, ty=my+f[1]*mr*0.80f+dy, tz=mz+f[2]*mr*0.80f+dz;
            AddBeam(mx,my,mz,tx,ty,tz,"lightning|"+(p.Model??""),0.09f,mr*0.028f,p.R,p.G,p.B);
            AddFlash(tx,ty,tz,0.08f,mr*0.07f,p.R,p.G,p.B,"explosion");
            return;
        }
        if(k=="rail"){
            float tx=mx+f[0]*mr*1.0f, ty=my+f[1]*mr*1.0f, tz=mz+f[2]*mr*1.0f;
            AddBeam(mx,my,mz,tx,ty,tz,"rail|"+(p.Model??""),0.30f,mr*0.045f,p.R,p.G,p.B);
            AddBeam(mx,my,mz,tx,ty,tz,"railcore|"+(p.Model??""),0.24f,mr*0.016f,1f,1f,1f);
            AddFlash(tx,ty,tz,0.24f,mr*0.20f,p.R,p.G,p.B,"explosion");
            AddFlash(mx,my,mz,0.10f,mr*0.13f,p.R,p.G,p.B,"muzzle");
            return;
        }
        if(k=="shotgun"){
            int pellets=p.Pellets>0?p.Pellets:9;
            for(int i=0;i<pellets;i++){
                float sp1=RandR(-0.20f,0.20f), sp2=RandR(-0.20f,0.20f);
                float dist=mr*RandR(0.65f,0.90f);
                float tx=mx+f[0]*dist+perp1[0]*sp1*mr+perp2[0]*sp2*mr;
                float ty=my+f[1]*dist+perp1[1]*sp1*mr+perp2[1]*sp2*mr;
                float tz=mz+f[2]*dist+perp1[2]*sp1*mr+perp2[2]*sp2*mr;
                AddBeam(mx,my,mz,tx,ty,tz,"pellet",0.14f,mr*0.015f,p.R,p.G,p.B);
            }
            AddFlash(mx,my,mz,0.085f,mr*0.16f,p.R,p.G,p.B,"muzzle");
            return;
        }
        if(k=="mg"||k=="bullet"){
            float sp1=RandR(-p.Spread,p.Spread), sp2=RandR(-p.Spread,p.Spread);
            float tx=mx+f[0]*mr*0.82f+perp1[0]*sp1*mr+perp2[0]*sp2*mr;
            float ty=my+f[1]*mr*0.82f+perp1[1]*sp1*mr+perp2[1]*sp2*mr;
            float tz=mz+f[2]*mr*0.82f+perp1[2]*sp1*mr+perp2[2]*sp2*mr;
            AddBeam(mx,my,mz,tx,ty,tz,"tracer",0.13f,mr*0.014f,p.R,p.G,p.B);
            return;
        }
        // projectile kinds
        float speed=p.Speed*mr;
        float vx=f[0]*speed, vy=f[1]*speed, vz=f[2]*speed;
        float psp1=RandR(-p.Spread,p.Spread), psp2=RandR(-p.Spread,p.Spread);
        vx += perp1[0]*psp1*mr*5f + perp2[0]*psp2*mr*5f;
        vy += perp1[1]*psp1*mr*5f + perp2[1]*psp2*mr*5f;
        vz += perp1[2]*psp1*mr*5f + perp2[2]*psp2*mr*5f;
        float ax=0,ay=0,az=0;
        float life=p.Life;
        if(k=="tribolt"){
            float lat=(burstIdx-1)*mr*0.055f;
            vx += perp1[0]*lat*mr*4f; vy += perp1[1]*lat*mr*4f; vz += perp1[2]*lat*mr*4f;
            vx += up[0]*mr*1.6f; vy += up[1]*mr*1.6f; vz += up[2]*mr*1.6f;
            ax=-up[0]*p.Gravity*mr; ay=-up[1]*p.Gravity*mr; az=-up[2]*p.Gravity*mr;
            life=0.32f;
        } else if(k=="grenade"||k=="flame"){
            float lob=(k=="grenade"?1.5f:0.30f)*mr;
            vx += up[0]*lob; vy += up[1]*lob; vz += up[2]*lob;
            ax=-up[0]*p.Gravity*mr; ay=-up[1]*p.Gravity*mr; az=-up[2]*p.Gravity*mr;
            life=k=="grenade"?0.36f:0.24f;
        } else if(k=="rocket"){ life=0.28f; }
        else if(k=="bfg"){ life=0.34f; }
        else if(k=="orb"){ life=0.22f; }
        else if(k=="plasma"){ life=0.17f; }
        else if(k=="ice"){ life=0.18f; }
        else if(k=="water"){ life=0.17f; }
        else if(k=="arrow"){ life=0.14f; }
        else if(k=="nail"){ life=0.12f; }
        wProjs.Add(new WFxProj{X=mx,Y=my,Z=mz,VX=vx,VY=vy,VZ=vz,AX=ax,AY=ay,AZ=az,Age=0f,Life=life,Size=mr*Math.Max(0.035f,p.Size),R=p.R,G=p.G,B=p.B,Kind=k,Seed=RandR(0f,10f),Explode=true,ModelName=p.Model,ModelScale=p.ModelScale,Spin=p.Spin,Pulse=p.Pulse,PulseRate=p.PulseRate,Glow=p.Glow});
    }
    void SpawnImpact(WFxProj p){
        string k=p.Kind; int n=2; float baseSize=modelR*0.09f; float r=p.R,g=p.G,b=p.B;
        if(k=="rocket"){ n=11; baseSize=modelR*0.24f; r=1f;g=RandR(0.45f,0.78f);b=0.16f; }
        else if(k=="bfg"){ n=14; baseSize=modelR*0.32f; r=0.35f;g=1f;b=0.4f; }
        else if(k=="tribolt"||k=="grenade"){ n=9; baseSize=modelR*0.19f; r=1f;g=0.55f;b=0.18f; }
        else if(k=="flame"){ n=5; baseSize=modelR*0.13f; r=1f;g=RandR(0.35f,0.65f);b=0.1f; }
        else if(k=="water"){ n=3; baseSize=modelR*0.09f; r=0.45f;g=0.8f;b=1f; }
        else if(k=="ice"){ n=4; baseSize=modelR*0.10f; r=0.65f;g=0.92f;b=1f; }
        float[] up=UpVec();
        for(int i=0;i<n;i++){
            var fl=new WFxFlash{X=p.X+RandR(-1f,1f)*baseSize*0.30f,Y=p.Y+RandR(-1f,1f)*baseSize*0.30f,Z=p.Z+RandR(-1f,1f)*baseSize*0.30f,
                Life=RandR(0.16f,0.30f),Size=baseSize*RandR(0.50f,1.05f),R=r*(0.85f+RandR(0f,0.15f)),G=g*(0.85f+RandR(0f,0.15f)),B=b*(0.85f+RandR(0f,0.15f)),Kind="explosion"};
            fl.VX=RandR(-1f,1f)*modelR*1.4f*up[0]; fl.VY=RandR(-1f,1f)*modelR*1.4f; fl.VZ=RandR(-1f,1f)*modelR*1.4f;
            wFlashes.Add(fl);
        }
        AddFlash(p.X,p.Y,p.Z,0.20f,baseSize*0.62f,1f,0.95f,0.82f,"flash");
        // short radial sparks (lines, no squares)
        for(int i=0;i<n+3;i++){
            float dx=RandR(-1f,1f), dy=RandR(-0.6f,1f), dz=RandR(-1f,1f);
            float l=(float)Math.Sqrt(dx*dx+dy*dy+dz*dz); if(l<1e-4f) l=1f; dx/=l; dy/=l; dz/=l;
            float r0=baseSize*RandR(0.15f,0.5f), r1=r0+baseSize*RandR(0.5f,1.25f);
            AddBeam(p.X+dx*r0,p.Y+dy*r0,p.Z+dz*r0,p.X+dx*r1,p.Y+dy*r1,p.Z+dz*r1,"spark",RandR(0.14f,0.28f),modelR*0.012f,1f,RandR(0.6f,0.9f),RandR(0.25f,0.5f));
        }
    }
    void TickWeaponFx(){
        try{
            var now=DateTime.UtcNow;
            if(lastFxTick==DateTime.MinValue){ lastFxTick=now; return; }
            float dt=(float)(now-lastFxTick).TotalSeconds; lastFxTick=now;
            if(dt<=0f) return; if(dt>0.12f) dt=0.05f;
            if(model==null) return;
            if(wProfile!=null && burstLeft>0 && wProfile.Kind!="melee"){
                double ns=(now-animStart).TotalSeconds;
                if(ns>=burstNext){
                    int bi=wProfile.Burst-burstLeft;
                    SpawnShot(bi); lastShot=now; burstLeft--; burstNext += wProfile.BurstGap;
                }
            }
            for(int i=wFlashes.Count-1;i>=0;i--){ var fl=wFlashes[i]; fl.Age+=dt; fl.X+=fl.VX*dt; fl.Y+=fl.VY*dt; fl.Z+=fl.VZ*dt; if(fl.Age>=fl.Life) wFlashes.RemoveAt(i); }
            for(int i=wBeams.Count-1;i>=0;i--){ var bm=wBeams[i]; bm.Age+=dt; if(bm.Age>=bm.Life) wBeams.RemoveAt(i); }
            for(int i=wShells.Count-1;i>=0;i--){ var sh=wShells[i]; sh.Age+=dt; sh.VX+=sh.AX*dt; sh.VY+=sh.AY*dt; sh.VZ+=sh.AZ*dt; sh.X+=sh.VX*dt; sh.Y+=sh.VY*dt; sh.Z+=sh.VZ*dt; sh.Rot+=sh.RotSpeed*dt; if(sh.Age>=sh.Life) wShells.RemoveAt(i); }
            for(int i=wProjs.Count-1;i>=0;i--){ var pr=wProjs[i]; pr.Age+=dt; pr.VX+=pr.AX*dt; pr.VY+=pr.AY*dt; pr.VZ+=pr.AZ*dt; pr.X+=pr.VX*dt; pr.Y+=pr.VY*dt; pr.Z+=pr.VZ*dt; if(pr.Age>=pr.Life){ if(pr.Explode) SpawnImpact(pr); wProjs.RemoveAt(i); } }
        }catch{}
    }
    void ApplyGunRecoil(){
        if(model==null || wProfile==null || wProfile.Kind=="melee") return;
        double age=(DateTime.UtcNow-lastShot).TotalSeconds;
        if(age<0 || age>0.45) return;
        float env=(float)Math.Exp(-age*12.0);
        float[] f=FwdVec();
        float amp=modelR*0.055f*wProfile.Recoil*env;
        if(wProfile.Pump){ float pump=(float)(Math.Exp(-age*6.0)*Math.Sin(age*24.0)); amp += modelR*0.05f*pump; }
        float ang=(float)(wProfile.Recoil*4.5*Math.Exp(-age*10.0)*Math.Cos(age*22.0));
        float rx = weaponAxis==1 ? 1f : (weaponAxis==2 ? 1f : 0f);
        float ry = weaponAxis==0 ? 1f : 0f;
        float rz = weaponAxis==2 ? 0f : (weaponAxis==1 ? 1f : 0f);
        GL.glTranslatef(muzzleLocal[0],muzzleLocal[1],muzzleLocal[2]);
        GL.glRotatef(-ang, rx, ry, rz);
        GL.glTranslatef(-muzzleLocal[0],-muzzleLocal[1],-muzzleLocal[2]);
        GL.glTranslatef(-f[0]*amp,-f[1]*amp,-f[2]*amp);
    }
    void EnsureGlowTexture(){
        if(glowTexId!=0) return;
        int n=64; var bytes=new byte[n*n*4];
        for(int y=0;y<n;y++) for(int x=0;x<n;x++){
            float dx=((x+0.5f)/n)*2f-1f, dy=((y+0.5f)/n)*2f-1f; float d=(float)Math.Sqrt(dx*dx+dy*dy);
            float a=0f;
            if(d<1f){ float t=1f-d; float soft=t*t*(3f-2f*t); float core=(float)Math.Exp(-d*d*16f); a=Math.Min(1f,soft*0.55f+core*0.9f); }
            int o=(y*n+x)*4; bytes[o]=255; bytes[o+1]=255; bytes[o+2]=255; bytes[o+3]=(byte)Math.Round(Math.Max(0f,Math.Min(1f,a))*255f);
        }
        uint[] ids=new uint[1]; GL.glGenTextures(1,ids); glowTexId=ids[0];
        GL.glBindTexture(GL.TEXTURE_2D, glowTexId);
        GL.glTexParameteri(GL.TEXTURE_2D, GL.TEXTURE_MIN_FILTER, (int)GL.LINEAR);
        GL.glTexParameteri(GL.TEXTURE_2D, GL.TEXTURE_MAG_FILTER, (int)GL.LINEAR);
        GL.glTexImage2D(GL.TEXTURE_2D,0,(int)GL.RGBA,n,n,0,GL.RGBA,GL.UNSIGNED_BYTE,bytes);
    }
    // Soft radial glow sprite drawn as three crossed textured quads (radial alpha falls to 0 at edges -> no square outline).
    void DrawFxCross(float x,float y,float z,float s,float r,float g,float b,float a){
        if(glowTexId==0) EnsureGlowTexture();
        GL.glEnable(GL.TEXTURE_2D);
        GL.glBindTexture(GL.TEXTURE_2D, glowTexId);
        GL.glColor4f(r,g,b,a);
        GL.glBegin(GL.QUADS);
        GL.glTexCoord2f(0f,0f); GL.glVertex3f(x-s,y-s,z); GL.glTexCoord2f(1f,0f); GL.glVertex3f(x+s,y-s,z); GL.glTexCoord2f(1f,1f); GL.glVertex3f(x+s,y+s,z); GL.glTexCoord2f(0f,1f); GL.glVertex3f(x-s,y+s,z);
        GL.glTexCoord2f(0f,0f); GL.glVertex3f(x-s,y,z-s); GL.glTexCoord2f(1f,0f); GL.glVertex3f(x+s,y,z-s); GL.glTexCoord2f(1f,1f); GL.glVertex3f(x+s,y,z+s); GL.glTexCoord2f(0f,1f); GL.glVertex3f(x-s,y,z+s);
        GL.glTexCoord2f(0f,0f); GL.glVertex3f(x,y-s,z-s); GL.glTexCoord2f(1f,0f); GL.glVertex3f(x,y+s,z-s); GL.glTexCoord2f(1f,1f); GL.glVertex3f(x,y+s,z+s); GL.glTexCoord2f(0f,1f); GL.glVertex3f(x,y-s,z+s);
        GL.glEnd();
        GL.glDisable(GL.TEXTURE_2D);
    }
    float Frac(float v){ return v-(float)Math.Floor(v); }
    float Jit(float seed,int i,double t){ return Frac((float)Math.Sin(seed*12.9898 + i*78.233 + Math.Floor(t*28.0)*3.17)*43758.5453f)*2f-1f; }
    static void SurfaceBounds(Surface s, out float mnx, out float mny, out float mnz, out float mxx, out float mxy, out float mxz){
        mnx=mny=mnz=1e9f; mxx=mxy=mxz=-1e9f;
        foreach(var v in s.Verts){ if(v[0]<mnx)mnx=v[0]; if(v[1]<mny)mny=v[1]; if(v[2]<mnz)mnz=v[2]; if(v[0]>mxx)mxx=v[0]; if(v[1]>mxy)mxy=v[1]; if(v[2]>mxz)mxz=v[2]; }
    }
    ProjInfo GetProjectileModel(string name){
        if(string.IsNullOrEmpty(name)) return null;
        ProjInfo cached; if(projModels.TryGetValue(name, out cached)) return cached;
        try{
            var candidates = new List<string>();
            candidates.Add(Path.Combine(exeDir, "projectiles", name + ".qcm1"));
            candidates.Add(Path.Combine(exeDir, "Projectiles", name + ".qcm1"));
            candidates.Add(Path.Combine(exeDir, "..", "qc-rebuild-qcm1-md3", "projectiles", name + ".qcm1"));
            candidates.Add(Path.Combine(exeDir, "..", "..", "qc-rebuild-qcm1-md3", "projectiles", name + ".qcm1"));
            var cr = QcRootDir(); if(!string.IsNullOrEmpty(cr)) candidates.Add(Path.Combine(cr, "projectiles", name + ".qcm1"));
            string found = null;
            foreach(var c in candidates){ var full=Path.GetFullPath(c); if(File.Exists(full)){ found=full; break; } }
            if(found==null){ projModels[name]=null; Log("PROJ MODEL MISS "+name); return null; }
            var am = LoadQcm1(found);
            am.Name = name; am.Path = found; am.CalcBounds();
            var pdir = Path.GetDirectoryName(found);
            foreach(var s in am.Surfaces) s.TexId = TryLoadTexture(pdir, s.TexName, s.Name);
            // Keep only solid projectile core: drop flat sprite/billboard planes, glow discs, trails and halo shells.
            var info = new ProjInfo(); info.M = am;
            var skipped = new List<string>();
            foreach(var s in am.Surfaces){
                float mnx,mny,mnz,mxx,mxy,mxz; SurfaceBounds(s, out mnx,out mny,out mnz,out mxx,out mxy,out mxz);
                float dx=mxx-mnx, dy=mxy-mny, dz=mxz-mnz; float maxd=Math.Max(dx,Math.Max(dy,dz)); float mind=Math.Min(dx,Math.Min(dy,dz));
                string tn=(((s.TexName??"")+"/"+(s.Name??"")).ToLowerInvariant());
                bool fxRole = s.Role=="fx_trail" || s.Role=="fx_blood" || s.Role=="fx_flash" || s.Role=="chain_blade" || s.Role=="chain_blood";
                bool flat = maxd>1e-5f && (mind/maxd) < 0.025f;
                bool spriteTex = tn.Contains("hole_disc") || tn.Contains("part_q_spray") || tn.Contains("fireball_plate") || tn.Contains("lava_lake") || tn.Contains("trl_q_") || tn.Contains("spray");
                if(fxRole || flat || spriteTex){ skipped.Add((s.TexName??s.Name)+"("+s.Role+",flat="+(maxd>1e-5f?(mind/maxd).ToString("0.###"):"0")+")"); continue; }
                info.Parts.Add(s);
            }
            if(info.Parts.Count==0){
                foreach(var s in am.Surfaces){ if(s.Role=="fx_trail") continue; if(!(s.TexName??"").ToLowerInvariant().Contains("trl_q_")) info.Parts.Add(s); }
                if(info.Parts.Count==0) info.Parts.AddRange(am.Surfaces);
            }
            // Pitch-black tendril meshes (black_hole_*) are kept as a dark core; the additive halo/orb in DrawWeaponFx supplies the purple/cyan glow.
            bool allBlackHole = info.Parts.Count>0;
            foreach(var s in info.Parts){ if(!((s.TexName??"")+"/"+(s.Name??"")).ToLowerInvariant().Contains("black_hole")){ allBlackHole=false; break; } }
            if(allBlackHole) Log("PROJ MODEL "+name+" dark-core (black_hole mesh + procedural halo)");
            info.MinX=info.MinY=info.MinZ=1e9f; info.MaxX=info.MaxY=info.MaxZ=-1e9f;
            foreach(var s in info.Parts) foreach(var v in s.Verts){ if(v[0]<info.MinX)info.MinX=v[0]; if(v[1]<info.MinY)info.MinY=v[1]; if(v[2]<info.MinZ)info.MinZ=v[2]; if(v[0]>info.MaxX)info.MaxX=v[0]; if(v[1]>info.MaxY)info.MaxY=v[1]; if(v[2]>info.MaxZ)info.MaxZ=v[2]; }
            projModels[name] = info;
            Log("PROJ MODEL "+name+" parts="+info.Parts.Count+"/"+am.Surfaces.Count+" tris="+info.Parts.Sum(x=>x.Tris.Count)+" core="+(info.MaxX-info.MinX).ToString("0.#")+"x"+(info.MaxY-info.MinY).ToString("0.#")+"x"+(info.MaxZ-info.MinZ).ToString("0.#")+(skipped.Count>0?(" skipped="+string.Join(",",skipped.ToArray())):""));
            return info;
        }catch(Exception ex){ Log("PROJ MODEL ERR "+name+" "+ex.Message); projModels[name]=null; return null; }
    }
    void DrawAuxProjectiles(){
        bool any=false; foreach(var pr in wProjs) if(!string.IsNullOrEmpty(pr.ModelName)){ any=true; break; }
        if(!any) return;
        try{
            EnsureWhiteTexture();
            fUseProgram(0);
            fActiveTexture(GL.TEXTURE0);
            GL.glDisable(GL.CULL_FACE);
            GL.glEnable(GL.TEXTURE_2D);
            GL.glEnable(GL.BLEND); GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE_MINUS_SRC_ALPHA);
            GL.glDepthMask(false);
            foreach(var pr in wProjs){
                if(string.IsNullOrEmpty(pr.ModelName)) continue;
                var info = GetProjectileModel(pr.ModelName); if(info==null) continue;
                float fx=pr.VX, fy=pr.VY, fz=pr.VZ; float fl=(float)Math.Sqrt(fx*fx+fy*fy+fz*fz);
                if(fl<1e-5f){ var ff=FwdVec(); fx=ff[0];fy=ff[1];fz=ff[2]; fl=1f; }
                fx/=fl; fy/=fl; fz/=fl;
                float[] up=UpVec();
                float rx=up[1]*fz-up[2]*fy, ry=up[2]*fx-up[0]*fz, rz=up[0]*fy-up[1]*fx;
                float rl=(float)Math.Sqrt(rx*rx+ry*ry+rz*rz);
                if(rl<1e-4f){ rx=1f; ry=0f; rz=0f; rl=1f; }
                rx/=rl; ry/=rl; rz/=rl;
                float ux=fy*rz-fz*ry, uy=fz*rx-fx*rz, uz=fx*ry-fy*rx;
                float ul=(float)Math.Sqrt(ux*ux+uy*uy+uz*uz); if(ul<1e-4f) ul=1f; ux/=ul; uy/=ul; uz/=ul;
                float dx=info.MaxX-info.MinX, dy=info.MaxY-info.MinY, dz=info.MaxZ-info.MinZ;
                int fax=2; if(dx>=dy && dx>=dz) fax=0; else if(dy>=dx && dy>=dz) fax=1;
                int o1=(fax+1)%3, o2=(fax+2)%3;
                float maxDim=Math.Max(1e-4f, Math.Max(dx, Math.Max(dy,dz)));
                float pk=1f+pr.Pulse*(float)Math.Sin(pr.Age*pr.PulseRate+pr.Seed);
                float scale=(modelR*pr.ModelScale*pk)/maxDim;
                float ccx=(info.MinX+info.MaxX)*0.5f, ccy=(info.MinY+info.MaxY)*0.5f, ccz=(info.MinZ+info.MaxZ)*0.5f;
                float ang=pr.Spin*pr.Age+pr.Seed*47f;
                float cs=(float)Math.Cos(ang), sn=(float)Math.Sin(ang);
                foreach(var srf in info.Parts){
                    uint tid = srf.TexId!=0 ? srf.TexId : whiteTexId;
                    GL.glBindTexture(GL.TEXTURE_2D, tid);
                    GL.glColor4f(1f,1f,1f,1f);
                    string tn=((srf.TexName??"")+"/"+(srf.Name??"")).ToLowerInvariant();
                    float uo=0f, vo=0f;
                    if(tn.Contains("fluid")||tn.Contains("lava")||tn.Contains("water")||tn.Contains("trl_")||tn.Contains("energy")){ uo=pr.Age*0.7f; vo=pr.Age*0.45f; }
                    GL.glBegin(GL.TRIANGLES);
                    foreach(var tri in srf.Tris){
                        for(int k=0;k<3;k++){
                            int vi=tri[k]; if(vi<0 || vi>=srf.Verts.Count) continue;
                            var v=srf.Verts[vi];
                            float p0=v[0]-ccx, p1=v[1]-ccy, p2=v[2]-ccz;
                            float a0=fax==0?p0:(fax==1?p1:p2);
                            float b0=(o1==0?p0:(o1==1?p1:p2));
                            float c0=(o2==0?p0:(o2==1?p1:p2));
                            float b1=b0*cs-c0*sn, c1=b0*sn+c0*cs;
                            float wx=pr.X + fx*a0*scale + rx*b1*scale + ux*c1*scale;
                            float wy=pr.Y + fy*a0*scale + ry*b1*scale + uy*c1*scale;
                            float wz=pr.Z + fz*a0*scale + rz*b1*scale + uz*c1*scale;
                            if(vi<srf.UVs.Count) GL.glTexCoord2f(srf.UVs[vi][0]*srf.UvTileU+uo, srf.UVs[vi][1]*srf.UvTileV+vo);
                            GL.glVertex3f(wx,wy,wz);
                        }
                    }
                    GL.glEnd();
                }
            }
            GL.glDisable(GL.BLEND);
            GL.glDisable(GL.TEXTURE_2D);
        }catch(Exception ex){ Log("PROJ DRAW ERR "+ex.Message); }
    }
    void BeamBasis(WFxBeam bm,out float dx,out float dy,out float dz,out float p1x,out float p1y,out float p1z,out float p2x,out float p2y,out float p2z){
        dx=bm.X2-bm.X1; dy=bm.Y2-bm.Y1; dz=bm.Z2-bm.Z1;
        float tx=Math.Abs(dx)<0.8f?1f:0f, ty=Math.Abs(dx)<0.8f?0f:1f, tz=0f;
        p1x=dy*tz-dz*ty; p1y=dz*tx-dx*tz; p1z=dx*ty-dy*tx;
        float l1=(float)Math.Sqrt(p1x*p1x+p1y*p1y+p1z*p1z); if(l1<1e-6f) l1=1f; p1x/=l1;p1y/=l1;p1z/=l1;
        p2x=dy*p1z-dz*p1y; p2y=dz*p1x-dx*p1z; p2z=dx*p1y-dy*p1x;
        float l2=(float)Math.Sqrt(p2x*p2x+p2y*p2y+p2z*p2z); if(l2<1e-6f) l2=1f; p2x/=l2;p2y/=l2;p2z/=l2;
    }
    void DrawBeamStrip(WFxBeam bm,double now,float lineWidth,float alpha,float r,float g,float b,float jitter,float waveAmp,float waveFreq,float phase,float offP2,bool useJit,int segs){
        float dx,dy,dz,p1x,p1y,p1z,p2x,p2y,p2z; BeamBasis(bm,out dx,out dy,out dz,out p1x,out p1y,out p1z,out p2x,out p2y,out p2z);
        GL.glColor4f(r,g,b,alpha); GL.glLineWidth(lineWidth);
        GL.glBegin(GL.LINE_STRIP);
        for(int i=0;i<=segs;i++){
            float tt=i/(float)segs; float taper=(float)Math.Sin(Math.PI*tt);
            float j1,j2;
            if(useJit){ j1=Jit(bm.Seed+phase,i,now)*bm.Width*jitter*taper; j2=Jit(bm.Seed+phase+17f,i,now)*bm.Width*jitter*0.72f*taper; }
            else { j1=(float)Math.Sin(now*17.0+tt*waveFreq+phase)*bm.Width*waveAmp*taper; j2=(float)Math.Cos(now*14.0+tt*waveFreq*0.8f+phase)*bm.Width*waveAmp*0.8f*taper; }
            j2+=offP2*bm.Width;
            GL.glVertex3f(bm.X1+dx*tt+p1x*j1+p2x*j2, bm.Y1+dy*tt+p1y*j1+p2y*j2, bm.Z1+dz*tt+p1z*j1+p2z*j2);
        }
        GL.glEnd();
    }
    void DrawLightningStyled(WFxBeam bm,string style,double now,float a){
        string st=(style??"").ToLowerInvariant();
        if(st.Contains("q2")||st.Contains("archaic")){
            float[] ws={bm.Width*22f,bm.Width*11f,bm.Width*3.2f}; float[] als={a*0.16f,a*0.42f,a};
            for(int k=0;k<3;k++){
                float cr=k==2?1f:bm.R, cg=k==2?1f:bm.G, cb=k==2?1f:bm.B;
                DrawBeamStrip(bm,now,ws[k],als[k],cr,cg,cb,0.12f,0.35f+k*0.2f,16f+k*8f,bm.Seed*0.7f+k*1.3f,0f,false,20);
            }
            return;
        }
        if(st.Contains("flame2")||st.Contains("valentine2")){
            float dx,dy,dz,p1x,p1y,p1z,p2x,p2y,p2z; BeamBasis(bm,out dx,out dy,out dz,out p1x,out p1y,out p1z,out p2x,out p2y,out p2z);
            for(int s=0;s<2;s++){
                GL.glColor4f(s==0?bm.R:1f,s==0?bm.G:1f,s==0?bm.B:1f,a*(s==0?0.85f:0.55f)); GL.glLineWidth(s==0?bm.Width*12f:bm.Width*4.5f);
                GL.glBegin(GL.LINE_STRIP);
                for(int i=0;i<=30;i++){ float tt=i/30f; float taper=(float)Math.Sin(Math.PI*tt); float ang=(float)(now*14.0+tt*22.0+s*Math.PI); float j1=(float)Math.Cos(ang)*bm.Width*3.2f*taper; float j2=(float)Math.Sin(ang)*bm.Width*3.2f*taper; GL.glVertex3f(bm.X1+dx*tt+p1x*j1+p2x*j2,bm.Y1+dy*tt+p1y*j1+p2y*j2,bm.Z1+dz*tt+p1z*j1+p2z*j2); }
                GL.glEnd();
            }
            return;
        }
        if(st.Contains("organic")||st.Contains("valentine")){
            DrawBeamStrip(bm,now,bm.Width*9f,a*0.42f,bm.R,bm.G,bm.B,0f,2.6f,22f,0.0f,0.9f,false,26);
            DrawBeamStrip(bm,now,bm.Width*6f,a*0.55f,bm.R,bm.G,bm.B,0f,2.2f,22f,2.4f,-0.9f,false,26);
            DrawBeamStrip(bm,now,bm.Width*2.4f,a,1f,1f,1f,0f,1.6f,18f,1.0f,0f,false,26);
            return;
        }
        if(st.Contains("flame3")){
            float dx,dy,dz,p1x,p1y,p1z,p2x,p2y,p2z; BeamBasis(bm,out dx,out dy,out dz,out p1x,out p1y,out p1z,out p2x,out p2y,out p2z);
            GL.glColor4f(bm.R,bm.G,bm.B,a); GL.glLineWidth(bm.Width*8f);
            for(int k=0;k<10;k++){
                float t0=k/10f+0.015f, t1=(k+0.62f)/10f;
                GL.glBegin(GL.LINES);
                GL.glVertex3f(bm.X1+dx*t0,bm.Y1+dy*t0,bm.Z1+dz*t0); GL.glVertex3f(bm.X1+dx*t1,bm.Y1+dy*t1,bm.Z1+dz*t1);
                GL.glEnd();
            }
            GL.glColor4f(1f,1f,1f,a*0.85f); GL.glLineWidth(bm.Width*2.2f);
            GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1,bm.Y1,bm.Z1); GL.glVertex3f(bm.X2,bm.Y2,bm.Z2); GL.glEnd();
            return;
        }
        if(st.Contains("ring")){
            DrawBeamStrip(bm,now,bm.Width*15f,a*0.22f,bm.R,bm.G,bm.B,2.2f,0f,0f,bm.Seed,0f,true,16);
            DrawBeamStrip(bm,now,bm.Width*4.2f,a*0.9f,bm.R,bm.G,bm.B,2.2f,0f,0f,bm.Seed,-2.8f,true,16);
            DrawBeamStrip(bm,now,bm.Width*4.2f,a*0.9f,bm.R,bm.G,bm.B,2.2f,0f,0f,bm.Seed+3.1f,2.8f,true,16);
            DrawBeamStrip(bm,now,bm.Width*1.4f,a,1f,1f,1f,1.2f,0f,0f,bm.Seed+5f,0f,true,16);
            return;
        }
        if(st.Contains("thunder")){
            DrawBeamStrip(bm,now,bm.Width*4.5f,a*0.85f,bm.R,bm.G,bm.B,3.2f,0f,0f,bm.Seed,0f,true,14);
            DrawBeamStrip(bm,now,bm.Width*1.4f,a,1f,1f,1f,2.2f,0f,0f,bm.Seed+2f,0f,true,14);
            float dx,dy,dz,p1x,p1y,p1z,p2x,p2y,p2z; BeamBasis(bm,out dx,out dy,out dz,out p1x,out p1y,out p1z,out p2x,out p2y,out p2z);
            GL.glLineWidth(bm.Width*2.2f);
            for(int br=0;br<4;br++){
                float t0=0.16f+br*0.17f; float side=(br%2==0?1f:-1f)*bm.Width*9f;
                GL.glColor4f(bm.R,bm.G,bm.B,a*0.7f);
                GL.glBegin(GL.LINE_STRIP);
                GL.glVertex3f(bm.X1+dx*t0,bm.Y1+dy*t0,bm.Z1+dz*t0);
                float t1=t0+0.07f, t2=t0+0.12f;
                GL.glVertex3f(bm.X1+dx*t1+p2x*side*0.5f+p1x*bm.Width*2f,bm.Y1+dy*t1+p2y*side*0.5f+p1y*bm.Width*2f,bm.Z1+dz*t1+p2z*side*0.5f+p1z*bm.Width*2f);
                GL.glVertex3f(bm.X1+dx*t2+p2x*side,bm.Y1+dy*t2+p2y*side,bm.Z1+dz*t2+p2z*side);
                GL.glEnd();
            }
            return;
        }
        if(st.Contains("flame")){
            DrawBeamStrip(bm,now,bm.Width*20f,a*0.22f,bm.R,bm.G,bm.B,0f,2.2f,20f,0f,0f,false,20);
            DrawBeamStrip(bm,now,bm.Width*7.5f,a*0.65f,bm.R,bm.G,bm.B,0f,1.6f,20f,1.4f,0f,false,20);
            DrawBeamStrip(bm,now,bm.Width*2.6f,a,1f,0.95f,0.8f,0f,1.0f,16f,2.0f,0f,false,20);
            return;
        }
        DrawBeamStrip(bm,now,bm.Width*7f,a*0.38f,bm.R,bm.G,bm.B,2.6f,0f,0f,bm.Seed,0f,true,14);
        DrawBeamStrip(bm,now,bm.Width*1.6f,a,1f,1f,1f,1.4f,0f,0f,bm.Seed+3f,0f,true,14);
    }
    void DrawRailStyled(WFxBeam bm,string style,bool core,double now,float a){
        string st=(style??"").ToLowerInvariant();
        float dx,dy,dz,p1x,p1y,p1z,p2x,p2y,p2z; BeamBasis(bm,out dx,out dy,out dz,out p1x,out p1y,out p1z,out p2x,out p2y,out p2z);
        if(core){
            GL.glColor4f(1f,1f,1f,a); GL.glLineWidth(st.Contains("r04")||st.Contains("q2")?4.2f:2.5f);
            GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1,bm.Y1,bm.Z1); GL.glVertex3f(bm.X2,bm.Y2,bm.Z2); GL.glEnd(); return;
        }
        if(st.Contains("q3")||st.Contains("r02")||st.Contains("r04")){
            for(int s=0;s<2;s++){
                GL.glColor4f(bm.R,bm.G,bm.B,a*(s==0?0.75f:0.45f)); GL.glLineWidth(s==0?bm.Width*15f:bm.Width*6f);
                GL.glBegin(GL.LINE_STRIP);
                for(int i=0;i<=28;i++){ float tt=i/28f; float taper=(float)Math.Sin(Math.PI*tt); float ang=(float)(tt*30.0+s*Math.PI+now*3.0); float j1=(float)Math.Cos(ang)*bm.Width*2.4f*taper; float j2=(float)Math.Sin(ang)*bm.Width*2.4f*taper; GL.glVertex3f(bm.X1+dx*tt+p1x*j1+p2x*j2,bm.Y1+dy*tt+p1y*j1+p2y*j2,bm.Z1+dz*tt+p1z*j1+p2z*j2); }
                GL.glEnd();
            }
            return;
        }
        if(st.Contains("r05")){
            GL.glColor4f(bm.R,bm.G,bm.B,a*0.75f); GL.glLineWidth(bm.Width*8f);
            for(int off=-1;off<=1;off++){ GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1+p2x*bm.Width*4f*off,bm.Y1+p2y*bm.Width*4f*off,bm.Z1+p2z*bm.Width*4f*off); GL.glVertex3f(bm.X2+p2x*bm.Width*4f*off,bm.Y2+p2y*bm.Width*4f*off,bm.Z2+p2z*bm.Width*4f*off); GL.glEnd(); }
            return;
        }
        if(st.Contains("r06")){
            GL.glColor4f(bm.R,bm.G,bm.B,a*0.85f); GL.glLineWidth(bm.Width*10f);
            for(int k=0;k<12;k++){ float t0=k/12f+0.01f, t1=(k+0.58f)/12f; GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1+dx*t0,bm.Y1+dy*t0,bm.Z1+dz*t0); GL.glVertex3f(bm.X1+dx*t1,bm.Y1+dy*t1,bm.Z1+dz*t1); GL.glEnd(); }
            return;
        }
        if(st.Contains("organic")){
            DrawBeamStrip(bm,now,bm.Width*10f,a*0.5f,bm.R,bm.G,bm.B,0f,2.4f,16f,0f,0f,false,26);
            DrawBeamStrip(bm,now,bm.Width*5f,a*0.75f,bm.R,bm.G,bm.B,0f,2.0f,16f,2.2f,0f,false,26);
            return;
        }
        GL.glColor4f(bm.R,bm.G,bm.B,a*0.78f); GL.glLineWidth(st.Contains("q2")||st.Contains("r04")?13f:7f);
        GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1,bm.Y1,bm.Z1); GL.glVertex3f(bm.X2,bm.Y2,bm.Z2); GL.glEnd();
        if(st.Contains("r03")||st.Contains("q1")||st.Contains("r01")){
            GL.glColor4f(1f,1f,1f,a*0.8f); GL.glLineWidth(1.6f);
            for(int k=1;k<=7;k++){ float tt=k/8f; float cxx=bm.X1+dx*tt, cyy=bm.Y1+dy*tt, czz=bm.Z1+dz*tt; float r=bm.Width*(st.Contains("q1")?2.8f:4.0f); GL.glBegin(GL.LINES); GL.glVertex3f(cxx+p1x*r,cyy+p1y*r,czz+p1z*r); GL.glVertex3f(cxx-p1x*r,cyy-p1y*r,czz-p1z*r); GL.glEnd(); }
        }
    }
    void DrawProcCyl(float x0,float x1,float r0,float r1,float cr,float cg,float cb,int sides){
        GL.glColor4f(cr,cg,cb,1f);
        GL.glBegin(GL.QUADS);
        for(int i=0;i<sides;i++){
            float a0=(float)(i*2*Math.PI/sides), a1=(float)((i+1)*2*Math.PI/sides);
            float c0=(float)Math.Cos(a0), s0=(float)Math.Sin(a0), c1=(float)Math.Cos(a1), s1=(float)Math.Sin(a1);
            GL.glVertex3f(x0,r0*c0,r0*s0); GL.glVertex3f(x1,r1*c0,r1*s0); GL.glVertex3f(x1,r1*c1,r1*s1); GL.glVertex3f(x0,r0*c1,r0*s1);
        }
        GL.glEnd();
    }
    void DrawProcCone(float xBase,float xTip,float r,float cr,float cg,float cb,int sides){
        GL.glColor4f(cr,cg,cb,1f);
        GL.glBegin(GL.TRIANGLES);
        for(int i=0;i<sides;i++){
            float a0=(float)(i*2*Math.PI/sides), a1=(float)((i+1)*2*Math.PI/sides);
            GL.glVertex3f(xBase,(float)Math.Cos(a0)*r,(float)Math.Sin(a0)*r);
            GL.glVertex3f(xTip,0f,0f);
            GL.glVertex3f(xBase,(float)Math.Cos(a1)*r,(float)Math.Sin(a1)*r);
        }
        GL.glEnd();
    }
    void DrawProcRocket(WFxProj pr,string style){
        float fx=pr.VX, fy=pr.VY, fz=pr.VZ; float fl=(float)Math.Sqrt(fx*fx+fy*fy+fz*fz); if(fl<1e-5f){ var ff=FwdVec(); fx=ff[0];fy=ff[1];fz=ff[2]; fl=1f; } fx/=fl; fy/=fl; fz/=fl;
        float rx=fy*0.0f-fz*0.0f, ry=0f, rz=0f; // build right/up from world up Y or Z
        float ux0=0f, uy0=1f, uz0=0f;
        rx=fy*uz0-fz*uy0; ry=fz*ux0-fx*uz0; rz=fx*uy0-fy*ux0; float rl=(float)Math.Sqrt(rx*rx+ry*ry+rz*rz);
        if(rl<1e-4f){ rx=1f; ry=0f; rz=0f; rl=1f; } rx/=rl; ry/=rl; rz/=rl;
        float ux=fy*rz-fz*ry, uy=fz*rx-fx*rz, uz=fx*ry-fy*rx; float ul=(float)Math.Sqrt(ux*ux+uy*uy+uz*uz); if(ul<1e-4f) ul=1f; ux/=ul; uy/=ul; uz/=ul;
        float sc=modelR*pr.ModelScale*1.15f;
        GL.glPushMatrix();
        GL.glTranslatef(pr.X,pr.Y,pr.Z);
        GL.glMultMatrixf(new float[]{fx,fy,fz,0f, rx,ry,rz,0f, ux,uy,uz,0f, 0f,0f,0f,1f});
        GL.glScalef(sc,sc,sc);
        GL.glRotatef(pr.Spin*pr.Age*57.2958f,1f,0f,0f);
        float br=0.17f,bg=0.17f,bb=0.18f, nr=0.6f,ng=0.62f,nb=0.66f, ar=0.8f,ag=0.25f,ab=0.15f;
        float bodyR=0.17f, noseStart=0.24f, tailX=-0.48f, tipX=0.58f; int fins=4; float finLen=0.30f, finOut=0.20f; int boosters=0; int bands=2; bool ring=false;
        switch((style??"").ToLowerInvariant()){
            case "rl_01": br=0.42f;bg=0.46f;bb=0.34f; nr=0.72f;ng=0.72f;nb=0.65f; ar=0.65f;ag=0.85f;ab=0.35f; fins=4; bodyR=0.17f; noseStart=0.26f; break;
            case "rl_02": br=0.72f;bg=0.16f;bb=0.14f; nr=0.88f;ng=0.86f;nb=0.8f; ar=0.95f;ag=0.85f;ab=0.5f; fins=4; bodyR=0.18f; noseStart=0.28f; bands=3; break;
            case "rl_03": br=0.62f;bg=0.62f;bb=0.66f; nr=0.76f;ng=0.78f;nb=0.82f; ar=0.92f;ag=0.55f;ab=0.2f; fins=3; bodyR=0.19f; noseStart=0.22f; ring=true; bands=1; break;
            case "rl_04": br=0.78f;bg=0.18f;bb=0.55f; nr=0.95f;ng=0.55f;nb=0.85f; ar=0.95f;ag=0.9f;ab=0.55f; fins=4; bodyR=0.15f; noseStart=0.30f; boosters=2; break;
            case "rl_05": br=0.3f;bg=0.48f;bb=0.78f; nr=0.82f;ng=0.9f;nb=1f; ar=0.55f;ag=0.8f;ab=1f; fins=4; bodyR=0.15f; noseStart=0.34f; tipX=0.66f; finLen=0.38f; break;
            case "rl_06": br=0.18f;bg=0.58f;bb=0.72f; nr=0.75f;ng=0.95f;nb=1f; ar=0.3f;ag=0.9f;ab=1f; fins=4; bodyR=0.2f; noseStart=0.22f; boosters=2; break;
            case "rl_n72": br=0.55f;bg=0.42f;bb=0.18f; nr=1f;ng=0.72f;nb=0.25f; ar=0.95f;ag=0.65f;ab=0.15f; fins=6; bodyR=0.22f; noseStart=0.24f; bands=4; break;
            case "rl_q2": br=0.25f;bg=0.36f;bb=0.62f; nr=0.55f;ng=0.8f;nb=1f; ar=0.35f;ag=0.75f;ab=1f; fins=4; bodyR=0.16f; noseStart=0.28f; bands=2; break;
            case "rl_q3": br=0.25f;bg=0.25f;bb=0.26f; nr=0.8f;ng=0.45f;nb=0.15f; ar=1f;ag=0.55f;ab=0.18f; fins=4; bodyR=0.18f; noseStart=0.24f; bands=3; ring=true; break;
            case "rl_q3team": br=0.62f;bg=0.15f;bb=0.12f; nr=0.9f;ng=0.85f;nb=0.8f; ar=0.9f;ag=0.75f;ab=0.4f; fins=4; bodyR=0.14f; noseStart=0.28f; boosters=2; bands=2; break;
            default: break;
        }
        // main body
        DrawProcCyl(tailX,noseStart,bodyR,bodyR,br,bg,bb,10);
        DrawProcCone(noseStart,tipX,bodyR,nr,ng,nb,10);
        for(int k=0;k<bands;k++){
            float bx=tailX+0.10f+k*((noseStart-tailX-0.14f)/Math.Max(1,bands));
            DrawProcCyl(bx,bx+0.035f,bodyR*1.13f,bodyR*1.13f,ar,ag,ab,10);
        }
        if(ring) DrawProcCyl(noseStart-0.10f,noseStart-0.075f,bodyR*1.25f,bodyR*1.25f,ar,ag,ab,12);
        if(boosters>0){
            for(int s=-1;s<=1;s+=2){
                GL.glPushMatrix(); GL.glTranslatef(0f,s*bodyR*1.45f,0f);
                DrawProcCyl(tailX+0.04f,noseStart-0.02f,bodyR*0.55f,bodyR*0.55f,br*0.9f,bg*0.9f,bb*0.9f,8);
                DrawProcCone(noseStart-0.02f,noseStart+0.18f,bodyR*0.55f,nr,ng,nb,8);
                GL.glPopMatrix();
            }
        }
        for(int f=0;f<fins;f++){
            GL.glPushMatrix(); GL.glRotatef(f*360f/fins,1f,0f,0f);
            GL.glColor4f(ar,ag,ab,1f);
            GL.glBegin(GL.TRIANGLES);
            GL.glVertex3f(tailX+0.04f,bodyR*0.8f,0f); GL.glVertex3f(tailX+finLen,bodyR*0.9f,0f); GL.glVertex3f(tailX-0.02f,bodyR+finOut,0f);
            GL.glVertex3f(tailX+0.04f,-bodyR*0.8f,0f); GL.glVertex3f(tailX-0.02f,-(bodyR+finOut),0f); GL.glVertex3f(tailX+finLen,-bodyR*0.9f,0f);
            GL.glEnd();
            GL.glPopMatrix();
        }
        GL.glPopMatrix();
        float ex=pr.X-fx*sc*0.55f, ey=pr.Y-fy*sc*0.55f, ez=pr.Z-fz*sc*0.55f;
        DrawFxCross(ex,ey,ez,pr.Size*1.75f,pr.R,pr.G,pr.B,0.45f);
        DrawFxCross(ex-fx*sc*0.12f,ey-fy*sc*0.12f,ez-fz*sc*0.12f,pr.Size*1.05f,1f,0.82f,0.42f,0.45f);
    }
    void DrawWeaponFx(){
        if(model==null || (wProjs.Count==0 && wBeams.Count==0 && wFlashes.Count==0 && wShells.Count==0)) return;
        double now=NowSeconds();
        DrawAuxProjectiles();
        fUseProgram(0);
        GL.glDisable(GL.TEXTURE_2D);
        GL.glEnable(GL.BLEND); GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE);
        GL.glDepthMask(false);
        foreach(var fl in wFlashes){
            float k=Math.Min(1f, fl.Age/Math.Max(0.001f,fl.Life));
            float a=(float)Math.Pow(1.0-k,1.5);
            float sc;
            if(fl.Kind=="muzzle") sc=fl.Size*(0.85f+0.6f*k);
            else if(fl.Kind=="flash") sc=fl.Size*(0.70f+0.5f*k);
            else sc=fl.Size*(0.40f+1.15f*k);
            DrawFxCross(fl.X,fl.Y,fl.Z,sc,fl.R,fl.G,fl.B,a*0.72f);
            if(fl.Kind=="flash" || fl.Kind=="explosion") DrawFxCross(fl.X,fl.Y,fl.Z,sc*0.4f,1f,0.96f,0.85f,a*0.7f);
        }
        foreach(var bm in wBeams){
            float k=Math.Min(1f,bm.Age/Math.Max(0.001f,bm.Life));
            float a=(float)Math.Pow(1.0-k,1.4);
            if(bm.Kind=="lightning" || bm.Kind.StartsWith("lightning|")){
                if(bm.Kind.StartsWith("lightning|")){ DrawLightningStyled(bm,bm.Kind.Substring(10),now,a); continue; }
                float dx=bm.X2-bm.X1, dy=bm.Y2-bm.Y1, dz=bm.Z2-bm.Z1;
                float tx=Math.Abs(dx)<0.8f?1f:0f, ty=Math.Abs(dx)<0.8f?0f:1f, tz=0f;
                float p1x=dy*tz-dz*ty, p1y=dz*tx-dx*tz, p1z=dx*ty-dy*tx;
                float l1=(float)Math.Sqrt(p1x*p1x+p1y*p1y+p1z*p1z); if(l1<1e-6f) l1=1f; p1x/=l1;p1y/=l1;p1z/=l1;
                float p2x=dy*p1z-dz*p1y, p2y=dz*p1x-dx*p1z, p2z=dx*p1y-dy*p1x;
                float l2=(float)Math.Sqrt(p2x*p2x+p2y*p2y+p2z*p2z); if(l2<1e-6f) l2=1f; p2x/=l2;p2y/=l2;p2z/=l2;
                int segs=12;
                for(int pass=0;pass<2;pass++){
                    GL.glColor4f(pass==0?bm.R:1f,pass==0?bm.G:1f,pass==0?bm.B:1f,pass==0?a:a*0.85f);
                    GL.glLineWidth(pass==0?4f:1.6f);
                    GL.glBegin(GL.LINE_STRIP);
                    for(int i=0;i<=segs;i++){
                        float tt=i/(float)segs;
                        float taper=(float)Math.Sin(Math.PI*tt);
                        float j1=Jit(bm.Seed,i,now)*bm.Width*3.2f*taper;
                        float j2=Jit(bm.Seed+17f,i,now)*bm.Width*2.2f*taper;
                        if(pass==1){ j1*=0.35f; j2*=0.35f; }
                        GL.glVertex3f(bm.X1+dx*tt+p1x*j1+p2x*j2, bm.Y1+dy*tt+p1y*j1+p2y*j2, bm.Z1+dz*tt+p1z*j1+p2z*j2);
                    }
                    GL.glEnd();
                }
            } else if(bm.Kind=="rail" || bm.Kind=="railcore" || bm.Kind.StartsWith("rail|") || bm.Kind.StartsWith("railcore|")){
                bool isCore=bm.Kind.StartsWith("railcore");
                int bar=bm.Kind.IndexOf('|');
                if(bar>=0){ DrawRailStyled(bm,bm.Kind.Substring(bar+1),isCore,now,a); continue; }
                GL.glColor4f(bm.R,bm.G,bm.B,bm.Kind=="rail"?a*0.75f:a);
                GL.glLineWidth(bm.Kind=="rail"?7f:2.5f);
                GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1,bm.Y1,bm.Z1); GL.glVertex3f(bm.X2,bm.Y2,bm.Z2); GL.glEnd();
            } else {
                GL.glColor4f(bm.R,bm.G,bm.B,a);
                GL.glLineWidth(bm.Kind=="pellet"?1f:2.2f);
                if(bm.Kind=="tracer"||bm.Kind=="pellet"){
                    float tdx=bm.X2-bm.X1, tdy=bm.Y2-bm.Y1, tdz=bm.Z2-bm.Z1;
                    float head=Math.Min(1.0f,k*1.35f); float tail=Math.Max(0.0f,head-0.32f);
                    GL.glBegin(GL.LINES);
                    GL.glVertex3f(bm.X1+tdx*tail,bm.Y1+tdy*tail,bm.Z1+tdz*tail);
                    GL.glVertex3f(bm.X1+tdx*head,bm.Y1+tdy*head,bm.Z1+tdz*head);
                    GL.glEnd();
                } else {
                    GL.glBegin(GL.LINES); GL.glVertex3f(bm.X1,bm.Y1,bm.Z1); GL.glVertex3f(bm.X2,bm.Y2,bm.Z2); GL.glEnd();
                }
            }
        }
        foreach(var pr in wProjs){
            float s=pr.Size; bool hasModel=false;
            if(pr.Kind=="rocket" && !string.IsNullOrEmpty(pr.ModelName) && pr.ModelName.StartsWith("proc:",StringComparison.OrdinalIgnoreCase)){
                DrawProcRocket(pr,pr.ModelName.Substring(5));
                continue;
            }
            if(!string.IsNullOrEmpty(pr.ModelName) && !pr.ModelName.StartsWith("proc:",StringComparison.OrdinalIgnoreCase)){ var pinfo=GetProjectileModel(pr.ModelName); hasModel = pinfo!=null && pinfo.Parts.Count>0; }
            if(pr.Kind=="nail"){
                float vl0=(float)Math.Sqrt(pr.VX*pr.VX+pr.VY*pr.VY+pr.VZ*pr.VZ); if(vl0<1e-6f) vl0=1f;
                float ddx0=pr.VX/vl0, ddy0=pr.VY/vl0, ddz0=pr.VZ/vl0;
                if(hasModel){
                    GL.glColor4f(pr.R,pr.G,pr.B,0.4f); GL.glLineWidth(2.0f);
                    GL.glBegin(GL.LINES); GL.glVertex3f(pr.X,pr.Y,pr.Z); GL.glVertex3f(pr.X-ddx0*modelR*0.34f,pr.Y-ddy0*modelR*0.34f,pr.Z-ddz0*modelR*0.34f); GL.glEnd();
                    float pk0=1f+pr.Pulse*(float)Math.Sin(pr.Age*pr.PulseRate+pr.Seed);
                    DrawFxCross(pr.X,pr.Y,pr.Z,s*1.7f*pk0,pr.R,pr.G,pr.B,0.34f); continue;
                }
                float vl=(float)Math.Sqrt(pr.VX*pr.VX+pr.VY*pr.VY+pr.VZ*pr.VZ); if(vl<1e-6f) vl=1f;
                float dx=pr.VX/vl, dy=pr.VY/vl, dz=pr.VZ/vl;
                GL.glColor4f(1f,1f,1f,0.9f); GL.glLineWidth(2f);
                GL.glBegin(GL.LINES); GL.glVertex3f(pr.X,pr.Y,pr.Z); GL.glVertex3f(pr.X-dx*s*4f,pr.Y-dy*s*4f,pr.Z-dz*s*4f); GL.glEnd();
                DrawFxCross(pr.X,pr.Y,pr.Z,s*0.55f,pr.R,pr.G,pr.B,0.85f);
                continue;
            }
            if(pr.Kind=="rocket"){
                float vl=(float)Math.Sqrt(pr.VX*pr.VX+pr.VY*pr.VY+pr.VZ*pr.VZ); if(vl<1e-6f) vl=1f;
                float dx=pr.VX/vl, dy=pr.VY/vl, dz=pr.VZ/vl;
                float len=modelR*0.35f;
                GL.glColor4f(pr.R,pr.G*0.7f,pr.B*0.6f,0.55f); GL.glLineWidth(5f);
                GL.glBegin(GL.LINES); GL.glVertex3f(pr.X,pr.Y,pr.Z); GL.glVertex3f(pr.X-dx*len,pr.Y-dy*len,pr.Z-dz*len); GL.glEnd();
                if(hasModel){
                    float pk=1f+pr.Pulse*(float)Math.Sin(pr.Age*pr.PulseRate+pr.Seed);
                    DrawFxCross(pr.X-dx*len*0.34f,pr.Y-dy*len*0.34f,pr.Z-dz*len*0.34f,s*1.25f*pk,1f,0.82f,0.42f,0.55f);
                    DrawFxCross(pr.X-dx*len*0.68f,pr.Y-dy*len*0.68f,pr.Z-dz*len*0.68f,s*1.85f*pk,pr.R,pr.G,pr.B,0.30f);
                    DrawFxCross(pr.X,pr.Y,pr.Z,s*2.1f,pr.R,pr.G,pr.B,0.32f);
                    continue;
                }
                DrawFxCross(pr.X,pr.Y,pr.Z,s*1.8f,pr.R,pr.G,pr.B,0.55f);
                DrawFxCross(pr.X,pr.Y,pr.Z,s*0.75f,1f,0.92f,0.65f,0.95f);
                continue;
            }
            if(pr.Kind=="tribolt"||pr.Kind=="grenade"){
                float vl=(float)Math.Sqrt(pr.VX*pr.VX+pr.VY*pr.VY+pr.VZ*pr.VZ); if(vl<1e-6f) vl=1f;
                float dx=pr.VX/vl, dy=pr.VY/vl, dz=pr.VZ/vl;
                if(hasModel){
                    if(pr.Kind=="tribolt"){
                        GL.glColor4f(pr.R,pr.G,pr.B,0.42f); GL.glLineWidth(2.4f);
                        GL.glBegin(GL.LINES); GL.glVertex3f(pr.X,pr.Y,pr.Z); GL.glVertex3f(pr.X-dx*modelR*0.36f,pr.Y-dy*modelR*0.36f,pr.Z-dz*modelR*0.36f); GL.glEnd();
                    }
                    float pk=1f+pr.Pulse*(float)Math.Sin(pr.Age*pr.PulseRate+pr.Seed);
                    DrawFxCross(pr.X,pr.Y,pr.Z,s*2.1f*pk,pr.R,pr.G,pr.B,pr.Kind=="tribolt"?0.34f:0.22f);
                    if(pr.Kind=="grenade") DrawFxCross(pr.X,pr.Y,pr.Z,s*0.85f,1f,0.5f,0.25f,0.45f);
                    continue;
                }
                DrawFxCross(pr.X,pr.Y,pr.Z,s*1.7f,pr.R,pr.G,pr.B,0.65f);
                DrawFxCross(pr.X,pr.Y,pr.Z,s*0.75f,1f,0.9f,0.55f,0.95f);
                continue;
            }
            float outerMul=pr.Kind=="bfg"?2.8f:(pr.Kind=="orb"?2.1f:1.9f);
            float vl2=(float)Math.Sqrt(pr.VX*pr.VX+pr.VY*pr.VY+pr.VZ*pr.VZ); if(vl2<1e-6f) vl2=1f;
            float ddx=pr.VX/vl2, ddy=pr.VY/vl2, ddz=pr.VZ/vl2;
            GL.glColor4f(pr.R,pr.G,pr.B,0.45f); GL.glLineWidth(pr.Kind=="bfg"?6f:3.2f);
            GL.glBegin(GL.LINES); GL.glVertex3f(pr.X,pr.Y,pr.Z); GL.glVertex3f(pr.X-ddx*modelR*(pr.Kind=="bfg"?0.5f:0.3f),pr.Y-ddy*modelR*0.3f,pr.Z-ddz*modelR*0.3f); GL.glEnd();
            float pk2=1f+pr.Pulse*(float)Math.Sin(pr.Age*pr.PulseRate+pr.Seed);
            if(hasModel){
                float halo=(pr.Kind=="bfg"?1.25f:1.15f)*pk2;
                DrawFxCross(pr.X,pr.Y,pr.Z,s*outerMul*halo,pr.R,pr.G,pr.B,pr.Kind=="bfg"?0.42f:0.34f);
                if(pr.Kind=="bfg") DrawFxCross(pr.X,pr.Y,pr.Z,s*outerMul*0.55f,0.85f,1f,0.85f,0.45f);
                else if(pr.Kind=="orb"||pr.Kind=="plasma") DrawFxCross(pr.X,pr.Y,pr.Z,s*0.95f*pk2,pr.R*0.5f+0.5f,pr.G*0.5f+0.5f,pr.B*0.5f+0.5f,0.55f);
                else if(pr.Kind=="water"||pr.Kind=="ice") DrawFxCross(pr.X,pr.Y,pr.Z,s*1.3f*pk2,pr.R*0.6f+0.4f,pr.G*0.6f+0.4f,pr.B*0.6f+0.4f,0.35f);
                continue;
            }
            DrawFxCross(pr.X,pr.Y,pr.Z,s*outerMul*pk2,pr.R,pr.G,pr.B,0.45f);
            DrawFxCross(pr.X,pr.Y,pr.Z,s*0.9f,pr.R*0.5f+0.5f,pr.G*0.5f+0.5f,pr.B*0.5f+0.5f,0.95f);
        }
        GL.glDisable(GL.BLEND);
        foreach(var sh in wShells){
            float a=Math.Min(1f,(sh.Life-sh.Age)/0.2f); if(a<=0f) continue;
            float c=(float)Math.Cos(sh.Rot), s2=(float)Math.Sin(sh.Rot);
            float sz=modelR*0.022f;
            GL.glColor4f(0.95f,0.78f,0.32f,a);
            GL.glBegin(GL.QUADS);
            float ux=c*sz, uy=s2*sz;
            GL.glVertex3f(sh.X-ux,sh.Y-uy,sh.Z-sz); GL.glVertex3f(sh.X+ux,sh.Y+uy,sh.Z-sz); GL.glVertex3f(sh.X+ux,sh.Y+uy,sh.Z+sz); GL.glVertex3f(sh.X-ux,sh.Y-uy,sh.Z+sz);
            GL.glVertex3f(sh.X-uy,sh.Y+ux,sh.Z-sz); GL.glVertex3f(sh.X+uy,sh.Y-ux,sh.Z-sz); GL.glVertex3f(sh.X+uy,sh.Y-ux,sh.Z+sz); GL.glVertex3f(sh.X-uy,sh.Y+ux,sh.Z+sz);
            GL.glEnd();
        }
        GL.glLineWidth(1f);
        GL.glColor4f(1f,1f,1f,1f);
        GL.glDepthMask(true);
    }
    void DrawWeaponAmbientFx(double t){
        // Procedural ambient arcs/dots removed: they floated outside weapon geometry.
        // Real internal FX/liquid surfaces are rendered by DrawSurfaceFxShader instead.
        return;
    }
#if false
        if(!n.StartsWith("wpn_") || n.Contains("gauntlet")) return;
        float[] c=model.Center(); float r=model.Radius(); if(r<1e-3f) return;
        int ax=weaponAxis; if(ax<0||ax>2) ax=2;
        int a1=(ax+1)%3, a2=(ax+2)%3;
        bool lightning = n.Contains("lightning")||n.Contains("lightgun")||n.Contains("thunderbolt");
        bool plasma = n.Contains("plasma")||n.Contains("hyperblaster")||n.Contains("bfg")||n.Contains("disruptor")||n.Contains("darkmatter")||n.Contains("phalanx")||n.Contains("armagon")||n.Contains("quake4_pistol")||n.Contains("strogg_pistol")||n.Contains("nailgun_06");
        bool water = n.Contains("water")||n.Contains("bubble");
        bool ice = n.Contains("ice_gun")||n.Contains("iceball")||n.Contains("frozen");
        bool fire = n.Contains("napalm")||n.Contains("flame");
        bool sparks = n.Contains("machine")||n.Contains("chaingun")||n.Contains("vulkan")||n.Contains("hmg")||n.Contains("heavy");
        if(!(lightning||plasma||water||ice||fire||sparks)) return;
        float R=0.45f,G=0.8f,B=1f;
        if(lightning){ if(n.Contains("archaic")){ R=1f;G=0.82f;B=0.45f; } else if(n.Contains("valentine")){ R=1f;G=0.5f;B=0.82f; } else if(n.Contains("organic")){ R=0.55f;G=1f;B=0.6f; } }
        else if(plasma){ if(n.Contains("bfg")){ R=0.35f;G=1f;B=0.35f; } else if(n.Contains("darkmatter")||n.Contains("disruptor")){ R=0.72f;G=0.35f;B=1f; } else if(n.Contains("phalanx")){ R=1f;G=0.6f;B=0.25f; } else if(n.Contains("armagon")){ R=1f;G=0.35f;B=0.3f; } else if(n.Contains("strogg_pistol")||n.Contains("quake4_pistol")){ R=0.5f;G=0.85f;B=1f; } }
        else if(water){ R=0.35f;G=0.7f;B=1f; }
        else if(ice){ R=0.65f;G=0.92f;B=1f; }
        else if(fire){ R=1f;G=0.5f;B=0.15f; }
        else if(sparks){ R=1f;G=0.75f;G=0.75f;R=1f;B=0.35f; }
        if(lightning||plasma){
            GL.glLineWidth(1.8f);
            int arcs=lightning?3:2;
            for(int a=0;a<arcs;a++){
                float aa=0.35f+0.45f*(float)Math.Abs(Jit(17f+a,3,t));
                GL.glColor4f(R,G,B,aa);
                GL.glBegin(GL.LINE_STRIP);
                for(int i=0;i<=9;i++){
                    float tt=i/9f; float along=-0.44f+0.88f*tt;
                    float env=(float)Math.Sin(Math.PI*tt);
                    float j1=Jit(11f+a*7f,i,t)*r*0.14f*env;
                    float j2=Jit(53f+a*5f,i,t)*r*0.14f*env;
                    float pax=c[ax]+r*along*(ax==0?1f:(ax==1?1f:1f));
                    float pa1=j1, pa2=j2;
                    // map axis basis to xyz via generic loop
                    float[] v=new float[3]; v[ax]=c[ax]+r*along; v[a1]=c[a1]+pa1; v[a2]=c[a2]+pa2;
                    GL.glVertex3f(v[0],v[1],v[2]);
                }
                GL.glEnd();
            }
        }
        if(water||ice){
            int dots=water?7:5;
            for(int i=0;i<dots;i++){
                float ph=Frac((float)t*(water?0.30f:0.16f) + i*0.173f);
                float[] v=new float[3]; v[ax]=c[ax]+r*(-0.35f+0.70f*ph);
                v[a1]=c[a1]+Jit(31f+i,0,t)*r*0.16f;
                v[a2]=c[a2]+Jit(57f+i,1,t)*r*0.16f;
                float sz=r*(water?0.042f:0.034f);
                DrawFxCross(v[0],v[1],v[2],sz,R,G,B,(float)Math.Sin(Math.PI*ph)*0.72f);
                GL.glEnable(GL.TEXTURE_2D);
            }
        }
        if(sparks||fire){
            int dots=fire?6:4;
            for(int i=0;i<dots;i++){
                float ph=Frac((float)t*(fire?0.75f:1.55f)+i*0.29f);
                float[] v=new float[3]; v[ax]=c[ax]+r*(0.15f+0.35f*ph);
                v[a1]=c[a1]+Jit(71f+i,0,t)*r*0.11f;
                v[a2]=c[a2]+Jit(97f+i,1,t)*r*0.11f+r*0.08f*ph;
                float sz=r*(0.020f+0.022f*(1f-ph));
                DrawFxCross(v[0],v[1],v[2],sz,R,G,B,(float)Math.Sin(Math.PI*ph)*0.85f);
                GL.glEnable(GL.TEXTURE_2D);
            }
        }
    }
#endif
    void DrawSurfaceFxShader(double t){
        EnsureWhiteTexture();
        fUseProgram(fxProg);
        fUniform1i(fxU_Tex, 0);
        fActiveTexture(GL.TEXTURE0);
        GL.glEnable(GL.TEXTURE_2D);
        GL.glDisable(GL.CULL_FACE);
        GL.glEnable(GL.BLEND);
        GL.glDepthMask(false);
        for(int pass=0; pass<2; pass++){
            if(pass==0) GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE_MINUS_SRC_ALPHA);
            else GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE);
            foreach(var s in model.Surfaces){
                if(!s.IsFx || !s.Visible) continue;
                if(!AnimNodeVisible(s)) continue;
                if(pass==0 && s.FxKind!=5) continue;
                if(pass==1 && s.FxKind==5) continue;
                bool orbLayer = s.FxKind>=4;
                if(orbLayer) GL.glDisable(GL.DEPTH_TEST); else GL.glEnable(GL.DEPTH_TEST);
                uint tid = (s.TexId!=0)?s.TexId:whiteTexId;
                GL.glBindTexture(GL.TEXTURE_2D, tid);
                fUniform3f(fxU_Color, s.FxR, s.FxG, s.FxB);
                fUniform1f(fxU_Alpha, s.FxA);
                fUniform1f(fxU_Time, (float)t);
                fUniform1f(fxU_Mode, (float)s.FxKind);
                fUniform1f(fxU_Spin, s.FxSpin);
                fUniform1f(fxU_Phase, s.FxPhase);
                fUniform1f(fxU_ScrollU, s.FxScrollU);
                fUniform1f(fxU_ScrollV, s.FxScrollV);
                fUniform1f(fxU_UvCx, s.FxCx); fUniform1f(fxU_UvCy, s.FxCy); fUniform1f(fxU_UvRx, s.FxRx); fUniform1f(fxU_UvRy, s.FxRy);
                GL.glPushMatrix();
                PushSurfaceAnim(s);
                GL.glBegin(GL.TRIANGLES);
                foreach(var tri in s.Tris){
                    for(int k=0;k<3;k++){
                        int vi=tri[k]; if(vi<0||vi>=s.Verts.Count) continue;
                        if(vi<s.UVs.Count){ var uvv=s.UVs[vi]; GL.glTexCoord2f(uvv[0]*s.UvTileU, uvv[1]*s.UvTileV); }
                        var vv=s.Verts[vi]; GL.glVertex3f(vv[0],vv[1],vv[2]);
                    }
                }
                GL.glEnd();
                GL.glPopMatrix();
            }
        }
        GL.glEnable(GL.DEPTH_TEST);
        GL.glDepthMask(true);
        GL.glDisable(GL.BLEND);
        GL.glDisable(GL.TEXTURE_2D);
        fUseProgram(0);
    }
    void DrawSurfaceFx(){
        if(model==null) return;
        bool any=false; foreach(var s in model.Surfaces) if(s.IsFx){ any=true; break; }
        double t=NowSeconds();
        if(fxOk && fxProg!=0){
            DrawSurfaceFxShader(t);
            DrawWeaponAmbientFx(t);
            return;
        }
        fUseProgram(0);
        GL.glDisable(GL.CULL_FACE);
        GL.glEnable(GL.BLEND); GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE);
        GL.glDepthMask(false);
        if(any){
            EnsureWhiteTexture();
            foreach(var s in model.Surfaces){
                if(!s.IsFx || !s.Visible) continue;
                if(!AnimNodeVisible(s)) continue;
                uint tid = (s.TexId!=0)?s.TexId:whiteTexId;
                GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, tid);
                float pulse=(float)(0.72+0.28*Math.Sin(t*6.0+s.AnimPhase)+0.10*Math.Sin(t*17.0+s.AnimPhase*2.3));
                float baseA = s.FxKind==2?0.78f:(s.FxKind==3?0.82f:0.70f);
                GL.glColor4f(1f,1f,1f,Math.Max(0.18f,Math.Min(1f,baseA*pulse)));
                float uo=(s.FxKind==2)?(float)(t*0.13f):(float)(t*0.042f);
                float vo=(s.FxKind==2)?(float)(t*0.21f):(float)(t*0.065f);
                float cx,cy,cz; SurfaceCenter(s,out cx,out cy,out cz);
                float k=1f+0.035f*(float)Math.Sin(t*5.2+s.AnimPhase);
                GL.glPushMatrix();
                PushSurfaceAnim(s);
                GL.glTranslatef(cx,cy,cz); GL.glScalef(k,k,k); GL.glTranslatef(-cx,-cy,-cz);
                GL.glBegin(GL.TRIANGLES);
                foreach(var tri in s.Tris){
                    for(int j=0;j<3;j++){
                        int vi=tri[j]; if(vi<0||vi>=s.Verts.Count) continue;
                        if(vi<s.UVs.Count){
                            float u=s.UVs[vi][0]+uo+(float)(0.025*Math.Sin(t*2.3+s.UVs[vi][1]*6.0));
                            float v=s.UVs[vi][1]+vo+(float)(0.02*Math.Cos(t*1.9+s.UVs[vi][0]*5.0));
                            GL.glTexCoord2f(u,v);
                        }
                        var vv=s.Verts[vi]; GL.glVertex3f(vv[0],vv[1],vv[2]);
                    }
                }
                GL.glEnd();
                GL.glPopMatrix();
            }
        }
        DrawWeaponAmbientFx(t);
        GL.glDisable(GL.TEXTURE_2D);
        GL.glDisable(GL.BLEND);
        GL.glDepthMask(true);
        GL.glColor4f(1f,1f,1f,1f);
    }
    void DrawModel(){ if(useLighting && shaderOk){ DrawModelLit(); return; } DrawModelLegacy(); }
    bool hasBloodBlade=false;
    bool SurfaceVisibleForHit(Surface s, bool hit, bool hasBlood){
        if(!s.Visible) return false;
        if(s.Role=="blade_blood") return hit;
        if(s.Role=="blade") return !(hit && hasBlood);
        if(s.HitOnly) return hit;
        return true;
    }
    bool IsTransparentRole(string role){ return role=="fx_trail" || role=="fx_blood" || role=="fx_flash" || role=="chain_blade" || role=="chain_blood" || role=="blade_blood"; }
    void SurfaceCenter(Surface s, out float cx, out float cy, out float cz){
        float mnx=1e9f,mny=1e9f,mnz=1e9f,mxx=-1e9f,mxy=-1e9f,mxz=-1e9f;
        foreach(var v in s.Verts){ if(v[0]<mnx)mnx=v[0]; if(v[1]<mny)mny=v[1]; if(v[2]<mnz)mnz=v[2]; if(v[0]>mxx)mxx=v[0]; if(v[1]>mxy)mxy=v[1]; if(v[2]>mxz)mxz=v[2]; }
        cx=(mnx+mxx)*0.5f; cy=(mny+mxy)*0.5f; cz=(mnz+mxz)*0.5f;
    }
    void PushSurfaceTransform(Surface s, bool hit, float hitAge, double t){
        if(s.AnimType=="spin"){
            bool gaunt = model!=null && (model.Name??"").IndexOf("gauntlet",StringComparison.OrdinalIgnoreCase)>=0;
            if(gaunt && hit){
                // Circular saw unfolds out of the gauntlet on hit, then retracts.
                float u=Math.Min(1f, hitAge/0.14f); float ease=1f-(1f-u)*(1f-u);
                int ax=weaponAxis; if(ax<0||ax>2) ax=2;
                float off=(float)(model.Radius()*0.14*ease*(weaponDir>=0?1f:-1f));
                float[] tv={0,0,0}; tv[ax]=off;
                GL.glTranslatef(tv[0],tv[1],tv[2]);
                float k=0.78f+0.22f*ease;
                GL.glTranslatef(s.AnimCx,s.AnimCy,s.AnimCz); GL.glScalef(k,k,k); GL.glTranslatef(-s.AnimCx,-s.AnimCy,-s.AnimCz);
            }
            float ang=(float)((t*(s.AnimSpeed>0?s.AnimSpeed:300.0))%360.0);
            GL.glTranslatef(s.AnimCx,s.AnimCy,s.AnimCz);
            GL.glRotatef(ang,s.AnimAx,s.AnimAy,s.AnimAz);
            GL.glTranslatef(-s.AnimCx,-s.AnimCy,-s.AnimCz);
        } else if(s.AnimType=="chain"){
            float off=(float)(s.AnimAmp*Math.Sin(2.0*Math.PI*(t*Math.Max(0.05,s.AnimSpeed)+s.AnimPhase)));
            if(s.AnimAxis=="x") GL.glTranslatef(off,0,0); else if(s.AnimAxis=="y") GL.glTranslatef(0,off,0); else GL.glTranslatef(0,0,off);
        } else if(hit && s.Role=="fx_flash"){
            float k=0.55f+0.85f*Math.Min(1f,hitAge/0.16f);
            float cx,cy,cz; SurfaceCenter(s,out cx,out cy,out cz);
            GL.glTranslatef(cx,cy,cz); GL.glScalef(k,k,k); GL.glTranslatef(-cx,-cy,-cz);
        } else if(hit && s.Role=="fx_blood"){
            float k=0.75f+0.25f*Math.Min(1f,hitAge/0.12f);
            float cx,cy,cz; SurfaceCenter(s,out cx,out cy,out cz);
            GL.glTranslatef(cx,cy,cz); GL.glScalef(k,k,k); GL.glTranslatef(-cx,-cy,-cz);
        } else if(hit && s.Role=="fx_trail"){
            float k=0.65f+0.45f*Math.Min(1f,hitAge/0.14f);
            GL.glScalef(k,k,k);
        }
    }
    void DrawModelLit(){
        EnsureWhiteTexture();
        fUseProgram(shaderProg);
        fUniform1i(uAlbedo, 0); fUniform1i(uNormalMap, 1); fUniform1i(uSpecMap, 2); fUniform1i(uEmissiveMap, 3); fUniform1i(uColorMask, 4);
        fUniform3f(uColorA, wColorA[0], wColorA[1], wColorA[2]);
        fUniform3f(uColorB, wColorB[0], wColorB[1], wColorB[2]);
        fUniform3f(uLightDir, 0.35f, 0.55f, 0.76f);
        fUniform3f(uFillDir, -0.55f, -0.15f, 0.70f);
        fUniform1i(uFlipY, invertNormalY ? 1 : 0);
        double t=NowSeconds();
        bool hit=HitActive(); float hitAge=HitAge();
        for(int pass=0; pass<2; pass++){
        if(pass==1){ GL.glEnable(GL.BLEND); GL.glBlendFunc(GL.SRC_ALPHA, GL.ONE_MINUS_SRC_ALPHA); GL.glDepthMask(false); }
        foreach(var s in model.Surfaces){
            bool transp=IsTransparentRole(s.Role);
            if(s.IsFx) continue; // FX overlays are drawn once by DrawSurfaceFx (additive pass)
            if(pass==0 && transp) continue; if(pass==1 && !transp) continue;
            if(!SurfaceVisibleForHit(s, hit, hasBloodBlade)) continue;
            if(!AnimNodeVisible(s)) continue;
            bool textured = showTextures && s.TexId!=0;
            bool useN = showTextures && useNormalMaps && s.NormalId!=0;
            bool useS = showTextures && s.SpecId!=0;
            bool useE = showTextures && s.EmissiveId!=0;
            uint albedoId = textured ? s.TexId : whiteTexId;
            uint normId = useN ? s.NormalId : whiteTexId;
            uint specId = useS ? s.SpecId : whiteTexId;
            uint emId = useE ? s.EmissiveId : whiteTexId;
            fUniform1i(uHasNormal, useN ? 1 : 0);
            fUniform1i(uHasSpec, useS ? 1 : 0);
            fUniform1i(uHasEmissive, useE ? 1 : 0);
            fUniform1f(uNormalStrength, (s.NormalScale>0)?s.NormalScale:1.0f);
            float tr = (s.Tint!=null && s.Tint.Length>0)?s.Tint[0]:1f;
            float tg = (s.Tint!=null && s.Tint.Length>1)?s.Tint[1]:1f;
            float tb = (s.Tint!=null && s.Tint.Length>2)?s.Tint[2]:1f;
            if(!textured){ tr*=0.75f; tg*=0.78f; tb*=0.82f; }
            if(hit && s.Role=="blade_blood"){ tr*=0.95f; tg*=0.72f; tb*=0.72f; }
            fUniform3f(uTint, tr,tg,tb);
            float er=(s.EmissiveTint!=null && s.EmissiveTint.Length>0)?s.EmissiveTint[0]:1f;
            float eg=(s.EmissiveTint!=null && s.EmissiveTint.Length>1)?s.EmissiveTint[1]:1f;
            float eb=(s.EmissiveTint!=null && s.EmissiveTint.Length>2)?s.EmissiveTint[2]:1f;
            if(s.Role=="chain_blade" || s.Role=="chain_blood"){ er*=1.35f; eg*=1.35f; eb*=1.35f; }
            fUniform3f(uEmissiveTint, er,eg,eb);
            float op=1f;
            if(transp){
                fUniform1f(uUseAlbedoAlpha, 1.0f);
                if(hit && s.Role!="chain_blade"){
                    double age=(DateTime.UtcNow-lastHit).TotalSeconds;
                    double fadeStart=0.22;
                    op = age<=fadeStart ? 1.0f : (float)Math.Max(0.0, Math.Min(1.0, 1.0 - (age-fadeStart)/(HitDuration-fadeStart)));
                }
            } else {
                fUniform1f(uUseAlbedoAlpha, 0.0f);
            }
            fUniform1f(uOpacity, op);
            fUniform1f(uLightMul, (qlPlayer!=null || (model!=null && model.Rig!=null)) ? 1.50f : 1.0f);
            fUniform1f(uAlphaTest, s.IsHair ? 0.30f : 0.0f);
            fUniform1f(uIsHair, s.IsHair ? 1.0f : 0.0f);
            fUniform1f(uHairAmp, s.IsHair ? 0.022f : 0.0f);
            fUniform1f(uTime, (float)t);
            fUniform1f(uDarkOrb, s.DarkOrb ? 1.0f : 0.0f);
            float ocx,ocy,ocz; SurfaceCenter(s,out ocx,out ocy,out ocz);
            fUniform3f(uOrbCenter, ocx, ocy, ocz);
            bool useColor = s.UseColor && s.ColorMaskId!=0;
            fUniform1i(uUseColorMask, useColor ? 1 : 0);
            fActiveTexture(GL.TEXTURE4); GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, useColor ? s.ColorMaskId : whiteTexId);
            fActiveTexture(GL.TEXTURE3); GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, emId);
            fActiveTexture(GL.TEXTURE2); GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, specId);
            fActiveTexture(GL.TEXTURE1); GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, normId);
            fActiveTexture(GL.TEXTURE0); GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, albedoId);
            float uoff=0, voff=0;
            if(s.AnimType=="uvscroll"){ float spd=s.AnimSpeed>0?s.AnimSpeed:0.8f; uoff=(float)(t*spd*s.AnimDu); voff=(float)(t*spd*s.AnimDv); }
            else if(s.IsLiquid){ uoff=(float)(t*0.10f); voff=(float)(t*0.18f+Math.Sin(t*1.7+s.AnimPhase)*0.015f); }
            GL.glPushMatrix();
            PushSurfaceTransform(s, hit, hitAge, t);
            PushSurfaceAnim(s);
            GL.glBegin(GL.TRIANGLES);
            foreach(var tri in s.Tris){
                for(int k=0;k<3;k++){
                    int vi=tri[k]; if(vi<0||vi>=s.Verts.Count) continue;
                    if(vi<s.UVs.Count) GL.glTexCoord2f(s.UVs[vi][0]*s.UvTileU+uoff, s.UVs[vi][1]*s.UvTileV+voff);
                    if(vi<s.Normals.Count) GL.glNormal3f(s.Normals[vi][0], s.Normals[vi][1], s.Normals[vi][2]); else GL.glNormal3f(0f,1f,0f);
                    if(s.IsHair){ float sw=(s.HairSway!=null && vi<s.HairSway.Length)?s.HairSway[vi]:0f; GL.glColor4f(sw,0f,0f,1f); }
                    var v=s.Verts[vi]; GL.glVertex3f(v[0],v[1],v[2]);
                }
            }
            GL.glEnd();
            if(s.IsHair) GL.glColor4f(1f,1f,1f,1f);
            GL.glPopMatrix();
        }
        if(pass==1){ GL.glDepthMask(true); GL.glDisable(GL.BLEND); }
        }
        fActiveTexture(GL.TEXTURE4); GL.glDisable(GL.TEXTURE_2D);
        fActiveTexture(GL.TEXTURE3); GL.glDisable(GL.TEXTURE_2D);
        fActiveTexture(GL.TEXTURE2); GL.glDisable(GL.TEXTURE_2D);
        fActiveTexture(GL.TEXTURE1); GL.glDisable(GL.TEXTURE_2D);
        fActiveTexture(GL.TEXTURE0); GL.glDisable(GL.TEXTURE_2D);
        fUseProgram(0);
    }
    void DrawModelLegacy(){ double t=NowSeconds(); bool hit=HitActive(); float hitAge=HitAge(); foreach(var s in model.Surfaces){ if(s.IsFx) continue; if(!SurfaceVisibleForHit(s, hit, hasBloodBlade)) continue; if(!AnimNodeVisible(s)) continue; if(s.TexId!=0 && showTextures){ GL.glEnable(GL.TEXTURE_2D); GL.glBindTexture(GL.TEXTURE_2D, s.TexId); GL.glColor3f(1,1,1); } else { GL.glDisable(GL.TEXTURE_2D); GL.glColor3f(0.75f,0.78f,0.82f); } float uoff=0,voff=0; if(s.AnimType=="uvscroll"){ float spd=s.AnimSpeed>0?s.AnimSpeed:0.8f; uoff=(float)(t*spd*s.AnimDu); voff=(float)(t*spd*s.AnimDv); } else if(s.IsLiquid){ uoff=(float)(t*0.10f); voff=(float)(t*0.18f+Math.Sin(t*1.7+s.AnimPhase)*0.015f); } GL.glPushMatrix(); PushSurfaceTransform(s, hit, hitAge, t); PushSurfaceAnim(s); GL.glBegin(GL.TRIANGLES); foreach(var tr in s.Tris){ for(int k=0;k<3;k++){ int vi=tr[k]; if(vi<0||vi>=s.Verts.Count) continue; if(vi<s.UVs.Count) GL.glTexCoord2f(s.UVs[vi][0]*s.UvTileU+uoff, s.UVs[vi][1]*s.UvTileV+voff); var v=s.Verts[vi]; GL.glVertex3f(v[0],v[1],v[2]); } } GL.glEnd(); GL.glPopMatrix(); } GL.glDisable(GL.TEXTURE_2D); }
    void MaybeRunAudit(){
        if(string.IsNullOrEmpty(auditDir) || auditStarted) return;
        auditStarted=true;
        try{ RunAudit(); }catch(Exception ex){ Log("AUDIT ERR "+ex.Message+" "+ex.StackTrace); }
        try{ Close(); }catch{}
    }
    static string CleanTexName(string s){ return Path.GetFileNameWithoutExtension((s??"").Replace('\\','/')); }
    void RunAudit(){
        string outFile = string.IsNullOrEmpty(auditOut) ? Path.Combine(Path.GetTempPath(), "qlive_audit.tsv") : auditOut;
        try { Application.DoEvents(); SetupProjection(); RenderGL(); } catch {}
        var sb = new StringBuilder();
        sb.AppendLine("name\tsurfaces\ttris\tdimsX\tdimsY\tdimsZ\talbMiss\tnmMiss\tspecMiss\temMiss\tfuzzy\tfxRemoved\tanim\tclips\tidle\tshoot\treload\tfireKind\tinterval\terror");
        var files = Directory.GetFiles(auditDir, "*.qcm1").Concat(Directory.GetFiles(auditDir, "*.md3")).OrderBy(x=>x).ToList();
        if(!string.IsNullOrEmpty(shotsDir)) Directory.CreateDirectory(shotsDir);
        int count=0, issues=0;
        var sw=Stopwatch.StartNew();
        foreach(var f in files){
            string name=Path.GetFileNameWithoutExtension(f); string err="";
            try{
                if(!string.IsNullOrEmpty(startupCompSkin)) companionVariant=startupCompSkin;
                var m = LoadModel(f); model=m; bool isQlP=qlPlayer!=null; currentModelPath=isQlP?qlPlayer.Dir:f; lastHit=DateTime.MinValue; lastShot=DateTime.MinValue; lastAutoHit=DateTime.MinValue; autoAttack=false; autoFire=false;
                if(!isQlP){ try{ AutoApplySkinsAndMaterials(f); }catch{} RefreshAccessories(); }
                if(m.Surfaces.Count==0) throw new Exception("no surfaces");
                int albMiss=0, nmMiss=0, specMiss=0, emMiss=0; var fuzzy=new List<string>(); int bodyCount=0;
                foreach(var s in m.Surfaces){
                    string expAlb=CleanTexName(s.TexName);
                    uint aId=s.TexId, nId=ResolveOrZero(s.NormalId), sId=ResolveOrZero(s.SpecId), eId=ResolveOrZero(s.EmissiveId);
                    if(aId==0){ albMiss++; } else { string got; if(texIdPath.TryGetValue(aId, out got)){ string gb=Path.GetFileNameWithoutExtension(got); if(!string.Equals(gb,expAlb,StringComparison.OrdinalIgnoreCase)) fuzzy.Add(expAlb+"->"+gb); } }
                    if(!string.IsNullOrEmpty(s.NormalName)){ string expN=CleanTexName(s.NormalName); uint idn=ResolveOrZero(s.NormalId); string got; if(idn!=0 && texIdPath.TryGetValue(idn, out got)){ string gb=Path.GetFileNameWithoutExtension(got); if(!string.Equals(gb,expN,StringComparison.OrdinalIgnoreCase)) fuzzy.Add(expN+"->"+gb); } }
                    if(!string.IsNullOrEmpty(s.SpecName)){ string expS=CleanTexName(s.SpecName); uint ids=ResolveOrZero(s.SpecId); string got; if(ids!=0 && texIdPath.TryGetValue(ids, out got)){ string gb=Path.GetFileNameWithoutExtension(got); if(!string.Equals(gb,expS,StringComparison.OrdinalIgnoreCase)) fuzzy.Add(expS+"->"+gb); } }
                    bool isFx = s.Role=="fx_trail"||s.Role=="fx_blood"||s.Role=="fx_flash"||s.Role=="chain"||s.Role=="chain_blade"||s.Role=="chain_blood"||s.Role=="blade"||s.Role=="blade_blood";
                    if(isFx) continue; bodyCount++;
                    if(nId==0) nmMiss++;
                    if(sId==0) specMiss++;
                    if(eId==0) emMiss++;
                }
                if(!isQlP){ wProfile=null; InitWeaponFire(m); } else { wProfile=null; }
                string fireKind = wProfile!=null ? wProfile.Kind : "none"; float fireInterval = wProfile!=null ? wProfile.Interval : 0f;
                float dx=m.MaxX-m.MinX, dy=m.MaxY-m.MinY, dz=m.MaxZ-m.MinZ;
                string dims = dx.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+"x"+dy.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture)+"x"+dz.ToString("0.#",System.Globalization.CultureInfo.InvariantCulture);
                // animation picks
                if(isQlP){
                    if(!string.IsNullOrEmpty(startupQlSkin)) ApplyQlPlayerSkin(startupQlSkin);
                    if(!string.IsNullOrEmpty(startupQlAnim) && qlPlayer.Clips.Count>0){
                        QlAnimClip qc=null;
                        foreach(var cc in qlPlayer.Clips){ if(string.Equals(cc.Name,startupQlAnim,StringComparison.OrdinalIgnoreCase) || cc.Name.IndexOf(startupQlAnim,StringComparison.OrdinalIgnoreCase)>=0){ qc=cc; break; } }
                        if(qc!=null) PlayQlClip(qc,false);
                    }
                    if(startupQlFrame>=0f && qlPlayer.CurrentClip!=null){ qlPlayer.Playing=false; ApplyQlPlayerClipFrame((int)Math.Round(startupQlFrame)); }
                    qlPlayer.Playing=false;
                } else {
                InitAnim();
                if(startupAnimFrame>=0f && champAnim && champClip!=null){
                    float af=Math.Max(0f,Math.Min((float)(champClip.SampleCount-1),startupAnimFrame));
                    animPlaying=false; ApplyChampFrame(af); champLastPos=af;
                }
                if(companion!=null){
                    if(cliCompBreak) TriggerCompanionBreak();
                    else if(cliCompAction){
                        TriggerCompanionAction();
                        double now=NowSeconds();
                        compActionStart=now-(companionType=="drone"?0.72:2.05);
                        compNextShot=now;
                        TickCompanionAnim();
                    }
                }
                }
                if(!string.IsNullOrEmpty(startupAccessory)){
                    AccessoryDef ad;
                    if(LookupAccessoryDef(startupAccessory, out ad)){
                        if(ad.Kind=="boardskin") ApplyHoverboardSkin(ad.Item);
                        else { AttachAccessory(ad); try{ model.CalcBounds(); }catch{} }
                    }
                    else Log("ACC startup not found "+startupAccessory);
                }
                string anim = (m.Anim!=null && m.Anim.Clips.Count>0) ? "1" : "0"; int clips = m.Anim!=null?m.Anim.Clips.Count:0;
                string rel = clipReloadSeq!=null && clipReloadSeq.Count>0 ? ReloadSeqLabel() : "-";
                if(m.Anim==null && System.Text.RegularExpressions.Regex.IsMatch(name,"^wpn_",System.Text.RegularExpressions.RegexOptions.IgnoreCase) && !System.Text.RegularExpressions.Regex.IsMatch(name,"gauntlet",System.Text.RegularExpressions.RegexOptions.IgnoreCase) && !System.Text.RegularExpressions.Regex.IsMatch(name,"_tp$",System.Text.RegularExpressions.RegexOptions.IgnoreCase)){ err+="noanim;"; }
                if(albMiss>0) err+="albMiss;";
                if(fuzzy.Count>0) err+="fuzzy;";
                if(!(dx>0.1f && dy>0.1f && dz>0.1f) || Math.Max(dx,Math.Max(dy,dz))>10000f) err+="bbox;";
                if(err.Length>0) issues++;
                sb.AppendLine(string.Join("\t", new string[]{ name, m.Surfaces.Count.ToString(), m.Surfaces.Sum(s=>s.Tris.Count).ToString(), dims.Split('x')[0], dims.Split('x')[1], dims.Split('x')[2], albMiss.ToString(), nmMiss.ToString(), specMiss.ToString(), emMiss.ToString(), fuzzy.Count>0?string.Join(",",fuzzy.Distinct().Take(8).ToArray()):"-", lastFxRemoved.ToString(), anim, clips.ToString(), string.IsNullOrEmpty(clipIdleName)?"-":clipIdleName, string.IsNullOrEmpty(clipShootName)?"-":clipShootName, rel, fireKind, fireInterval.ToString("0.###",System.Globalization.CultureInfo.InvariantCulture), err.Length>0?err:"ok" }));
                if(!string.IsNullOrEmpty(shotsDir)){
                    yaw=float.IsNaN(startupYaw)?35f:startupYaw; pitch=float.IsNaN(startupPitch)?20f:startupPitch; dist=startupDist>0f?startupDist:28f; useLighting=true; showTextures=true;
                    SaveScreenshot(Path.Combine(shotsDir, name+".png"));
                }
                count++;
                if(count%20==0) Log("AUDIT progress "+count+"/"+files.Count+" elapsed="+sw.Elapsed.TotalSeconds.ToString("0")+"s");
            }catch(Exception ex){
                issues++; sb.AppendLine(name+"\t0\t0\t0\t0\t0\t0\t0\t0\t0\t-\t0\t0\t0\t-\t-\t-\t-\t0\tEXC:"+ex.Message);
                Log("AUDIT EXC "+name+" "+ex.Message);
            }
        }
        File.WriteAllText(outFile, sb.ToString(), Encoding.UTF8);
        Log("AUDIT DONE models="+count+" issues="+issues+" file="+outFile+" sec="+sw.Elapsed.TotalSeconds.ToString("0"));
    }
    uint ResolveOrZero(uint id){ return id; }
    protected override void OnFormClosed(FormClosedEventArgs e){ try{ if(compSfxLib!=null) compSfxLib.ReleaseBank(); if(compVoLib!=null) compVoLib.ReleaseBank(); if(qcSounds!=null) qcSounds.ReleaseBank(); }catch{} if(hglrc!=IntPtr.Zero) GL.wglDeleteContext(hglrc); base.OnFormClosed(e); }
}
class App { [STAThread] static void Main(string[] args){ Application.EnableVisualStyles(); Application.Run(new ViewerForm(args)); } }
