using System;
using System.Collections.Generic;
using System.IO;
#if UNITY_5_3_OR_NEWER
using UnityEngine;
public class RainStation : MonoBehaviour {
    AudioSource music, voice;
    Font font;
    readonly Dictionary<string,Texture2D> textures = new Dictionary<string,Texture2D>();
    void Start(){
        font=Font.CreateDynamicFontFromOSFont(new[]{"Microsoft JhengHei","Noto Sans CJK TC","Arial"},36);
        music=gameObject.AddComponent<AudioSource>();
        voice=gameObject.AddComponent<AudioSource>();
        music.clip=Resources.Load<AudioClip>("Rain/Night");
        music.loop=true;
        music.volume=.38f;
        music.Play();
        Init(Resources.Load<TextAsset>("Rain/Story").text);
        intro.Restart();
    }
    void Speak(){
        voice.Stop();
        if(!muted && HasVoice) voice.PlayOneShot(Resources.Load<AudioClip>("Rain/V"+pos));
    }
    void Sound(){ music.mute=muted; voice.mute=muted; }
    void Box(int x,int y,int w,int h,string hex){
        Color c; ColorUtility.TryParseHtmlString("#"+hex,out c);
        GUI.color=c; GUI.DrawTexture(new Rect(x,y,w,h),Texture2D.whiteTexture); GUI.color=Color.white;
    }
    void Pic(string id,int x,int y,int w,int h){
        int cell=SpriteCell(ref id);
        if(!textures.ContainsKey(id))textures[id]=Resources.Load<Texture2D>("Rain/"+id);
        if(cell<0) GUI.DrawTexture(new Rect(x,y,w,h),textures[id]);
        else {
            float height=PortraitHeight(id)/1536f;
            GUI.DrawTextureWithTexCoords(new Rect(x,y,w,h),textures[id],
                new Rect(cell%2*.5f,1f-(cell/2)/3f-height,.5f,height));
        }
    }
    void PaintText(string value,int x,int y,int w,int h,int size,string hex){
        Color c; ColorUtility.TryParseHtmlString("#"+hex,out c);
        var style=new GUIStyle{font=font,fontSize=size,wordWrap=true,alignment=TextAnchor.MiddleLeft};
        style.normal.textColor=c;
        GUI.Label(new Rect(x,y,w,h),value,style);
    }
    void OnGUI(){
        if(rows==null)return;
        float scale=Mathf.Min(Screen.width/1280f,Screen.height/720f);
        var e=Event.current;
        float x=(Screen.width-1280*scale)/2,y=(Screen.height-720*scale)/2;
        if(!Opening && e.type==EventType.MouseDown && e.button==0) ClickAt((e.mousePosition.x-x)/scale,(e.mousePosition.y-y)/scale);
        if(!Opening && e.type==EventType.KeyDown) Key(e.keyCode.ToString());
        GUI.matrix=Matrix4x4.TRS(new Vector3(x,y,0),Quaternion.identity,Vector3.one*scale);
        Draw();
    }
#else
using System.Drawing;
using System.Windows.Forms;
using System.Runtime.InteropServices;
public class RainStation : Form {
    [DllImport("winmm.dll",CharSet=CharSet.Unicode)]
    static extern int mciSendString(string cmd,IntPtr result,int length,IntPtr callback);
    static void Audio(string cmd){mciSendString(cmd,IntPtr.Zero,0,IntPtr.Zero);}
    static readonly string root=Path.Combine(AppDomain.CurrentDomain.BaseDirectory,"Rain");
    readonly Dictionary<string,Image> images=new Dictionary<string,Image>();
    Graphics g;
    void Speak(){
        Audio("close voice");
        if(!muted && HasVoice){
            Audio("open \""+Path.Combine(root,"V"+pos+".wav")+"\" type waveaudio alias voice");
            Audio("play voice");
        }
    }
    void Sound(){
        if(muted){Audio("stop bg");Audio("close voice");}
        else {Audio("seek bg to start");Audio("play bg repeat");}
    }
    void Box(int x,int y,int w,int h,string hex){
        using(var brush=new SolidBrush(ColorTranslator.FromHtml("#"+hex)))g.FillRectangle(brush,x,y,w,h);
    }
    void Pic(string id,int x,int y,int w,int h){
        int cell=SpriteCell(ref id);
        if(!images.ContainsKey(id))images[id]=Image.FromFile(Path.Combine(root,id+".png"));
        if(cell<0)g.DrawImage(images[id],x,y,w,h);
        else g.DrawImage(images[id],new Rectangle(x,y,w,h),new Rectangle(cell%2*512,cell/2*512,512,PortraitHeight(id)),GraphicsUnit.Pixel);
    }
    void PaintText(string value,int x,int y,int w,int h,int size,string hex){
        using(var f=new Font("Microsoft JhengHei",size,FontStyle.Bold,GraphicsUnit.Pixel))
        using(var brush=new SolidBrush(ColorTranslator.FromHtml("#"+hex)))
        using(var fmt=new StringFormat{LineAlignment=StringAlignment.Center})
            g.DrawString(value,f,brush,new RectangleF(x,y,w,h),fmt);
    }
    float scale=1,ox,oy;
    protected override void OnPaint(PaintEventArgs e){
        g=e.Graphics;
        scale=Math.Min(ClientSize.Width/1280f,ClientSize.Height/720f);
        if(scale<=0)return;
        ox=(ClientSize.Width-1280*scale)/2; oy=(ClientSize.Height-720*scale)/2;
        g.TranslateTransform(ox,oy); g.ScaleTransform(scale,scale);
        g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
        g.InterpolationMode=System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
        Draw();
    }
    RainStation(bool test){
        base.Text="雨停之前 ｜ 龍門末班車";
        ClientSize=new Size(1152,648); MinimumSize=new Size(640,390);
        StartPosition=FormStartPosition.CenterScreen; DoubleBuffered=true; BackColor=Color.Black;
        Init(File.ReadAllText(Path.Combine(root,"Story.txt")));
        if(test)return;
        Audio("open \""+Path.Combine(root,"Night.wav")+"\" type mpegvideo alias bg");
        Audio("setaudio bg volume to 300");Sound();
        var timer=new Timer{Interval=16};
        Shown+=(s,e)=>{intro.Restart();timer.Start();};
        timer.Tick+=(s,e)=>{Invalidate();if(!Opening)timer.Stop();};
        FormClosed+=(s,e)=>timer.Dispose();
        MouseDown+=(s,e)=>{if(!Opening && e.Button==MouseButtons.Left){ClickAt((e.X-ox)/scale,(e.Y-oy)/scale);Invalidate();}};
        KeyDown+=(s,e)=>{if(!Opening)Key(e.KeyCode.ToString());Invalidate();};
        Resize+=(s,e)=>Invalidate();
    }
    [STAThread] static void Main(string[] args){
        bool test=args.Length>0 && args[0]=="--test";
        using(var app=new RainStation(test)){
            if(!test){Application.Run(app);return;}
            app.muted=true;
            using(var b=new Bitmap(1280,720))
            using(var canvas=Graphics.FromImage(b)){
                app.g=canvas;
                app.Splash(1);b.Save("../opening.png");
                for(int route=0;route<3;route++){
                    int count=0;
                    app.pos=-1;
                    app.Draw(); b.Save("../title.png");
                    app.ClickAt(150,530);
                    while(!app.End && count<150){
                        if(app.Choice){app.Draw();b.Save("../choice.png");app.ClickAt(400,260+85*route);continue;}
                        if(count==4){app.Draw();b.Save("../talk.png");}
                        count++;app.ClickAt(600,600);
                    }
                    if(!app.End || count<100)throw new Exception("Route failed");
                    File.AppendAllText("../routes.log",route+" "+count+Environment.NewLine);
                }
            }
        }
    }
#endif
    static int PortraitHeight(string id){return id=="TexasHD"?490:499;}
    static int SpriteCell(ref string id){
        if(id=="Station" || id=="Logo")return -1;
        bool texas=id[0]=='T';
        int index=int.Parse(id.Substring(1))-1;
        id=texas?"TexasHD":"LapplandHD";
        return (texas?"1235156544":"1234523561")[index]-'1';
    }
    bool HasVoice {get{return pos>=0 && !Choice && !End;}}
    string[] rows;
    int pos=-1;
    string left="T01",right="L01";
    bool muted;
    int routeIndex;
    readonly string[] endings={"明天，再多拿一雙筷子。","這次，換我等妳。","順路走到麵店吧。"};
    readonly Dictionary<string,int> labels=new Dictionary<string,int>();
    bool Choice {get{return pos>=0 && rows[pos][0]=='?';}}
    bool End {get{return pos>=0 && rows[pos].StartsWith("EndScenario");}}
    string Body(int n){return rows[n].Substring(rows[n].IndexOf(' ')+1);}
    void Init(string script){
        rows=script.Split(new[]{'\r','\n'},StringSplitOptions.RemoveEmptyEntries);
        for(int i=0;i<rows.Length;i++)if(rows[i][0]=='*')labels.Add(rows[i].Substring(1).Trim(),i+1);
    }
    void Step(int n){
        pos=n;
        while(true){
            string line=rows[pos];
            if(line[0]=='*'){pos++;continue;}
            if(line[0]=='>'){
                pos=labels[line.Split(' ')[0].Substring(1)];continue;
            }
            if(line[0]=='T')left=line.Substring(0,3);
            if(line[0]=='L')right=line.Substring(0,3);
            break;
        }
        Speak();
    }
    void Pick(int index){
        routeIndex=index;
        Step(labels[rows[pos+index].Split(' ')[0].Substring(1)]);
    }
    void Advance(){
        if(Choice)return;
        if(End){pos=-1;Speak();return;}
        if(pos<0){left="T01";right="L01";}
        Step(pos+1);
    }
    void Key(string k){
        if(k=="Space" || k=="Return" || k=="Enter")Advance();
        if(k=="Escape"){pos=-1;Speak();}
        if(k=="R" && HasVoice)Replay();
        if(Choice)for(int i=1;i<=3;i++)if(k=="Alpha"+i || k=="D"+i)Pick(i-1);
    }
    void Replay(){if(muted){muted=false;Sound();}Speak();}
    void ClickAt(float x,float y){
        if(x<0 || y<0 || x>=1280 || y>=720)return;
        if(y<76 && x>=1120){muted=!muted;Sound();if(!muted)Speak();return;}
        if(HasVoice && y<76 && x>=940 && x<1110){Replay();return;}
        if(pos>=0 && y<76 && x<180){pos=-1;Speak();return;}
        if(pos<0){if(x>=100 && x<=404 && y>=506 && y<=574)Advance();return;}
        if(Choice){
            for(int i=0;i<3;i++)if(x>=315 && x<=965 && y>=235+i*85 && y<301+i*85){Pick(i);return;}
            return;
        }
        Advance();
    }
    const string gold="FFCC92",white="EFF8FF",blue="90DFE0",dark="101C30";
    readonly System.Diagnostics.Stopwatch intro=new System.Diagnostics.Stopwatch();
    bool Opening {get{return intro.IsRunning && intro.Elapsed.TotalSeconds<2;}}
    void Splash(double seconds){
        Box(0,0,1280,720,"080F1D");
        Pic("Logo",0,0,1280,720);
        int shade=(int)(255*(1-Math.Min(1,Math.Min(seconds,2-seconds)*2)));
        if(shade<=0)return;
#if UNITY_5_3_OR_NEWER
        Box(0,0,1280,720,"080F1D"+shade.ToString("X2"));
#else
        using(var cover=new SolidBrush(Color.FromArgb(shade,8,15,29)))g.FillRectangle(cover,0,0,1280,720);
#endif
    }
    void Draw(){
        double elapsed=intro.Elapsed.TotalSeconds;
        if(intro.IsRunning && elapsed<2){Splash(elapsed);return;}
        Pic("Station",0,0,1280,720);
        Box(1120,18,133,43,dark);
        PaintText(muted?"聲音　關":"聲音　開",1142,18,110,43,19,white);
        if(pos<0 || End){
            Box(108,199,58,5,gold);
            PaintText("L U N G M E N    /    2 3 : 4 0",106,212,550,45,19,blue);
            PaintText("雨停之前",94,256,710,142,109,white);
            PaintText(End?"終　幕     /     "+endings[routeIndex]:"第 三 月 台     /     龍 門 末 班 車",107,400,610,51,26,gold);
            Box(100,506,304,68,gold);
            PaintText(End?"回到首頁        ›":"開始遊戲        ›",145,506,253,68,27,dark);
            Pic("T01",635,265,350,337);Pic("L01",911,260,350,342);
            Box(715,602,525,3,blue);
            PaintText("TEXAS     ×     LAPPLAND",726,611,495,42,19,white);
            return;
        }
        Box(26,18,143,43,dark);PaintText("‹   回首頁",47,18,120,43,19,white);
        char speaker=rows[pos][0];
        if(HasVoice){
            Box(940,18,168,43,dark);
            PaintText("重播語音   R",957,18,150,43,19,blue);
        }
        if(Choice){Pic(left,13,210,300,287);Pic(right,968,205,300,292);}
        else {Pic(left,89,108,400,384);Pic(right,790,102,400,390);}
        if(Choice){
            for(int i=0;i<3;i++){
                int y=235+i*85;
                Box(315,y,650,66,dark);Box(315,y,5,66,gold);
                PaintText("0"+(i+1),346,y,61,66,22,gold);
                PaintText(Body(pos+i),414,y,539,66,25,white);
            }
            PaintText("選擇德克薩斯的回答",510,516,420,50,25,white);return;
        }
        Box(68,492,1144,192,dark);
        Box(68,492,1144,2,"3A536B");
        if(speaker!='N')Box(speaker=='L'?790:89,490,400,4,speaker=='L'?gold:blue);
        PaintText(speaker=='T'?"德克薩斯":speaker=='L'?"拉普蘭德":"龍門　／　三號月台",114,506,660,45,23,speaker=='L'?gold:blue);
        PaintText(Body(pos),113,552,1045,90,28,white);
        PaintText("點擊繼續   ›",1042,640,164,34,17,gold);
    }
}
