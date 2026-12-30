using System;
using System.Drawing;
using System.Drawing.Drawing2D;
class StationArt {
 static void Main(){
 using(var b=new Bitmap(1920,1080))
 using(var g=Graphics.FromImage(b)){
 g.ScaleTransform(1.5f,1.5f);
 g.SmoothingMode=SmoothingMode.AntiAlias;
 var r=new Random(73);
 Action<string,int,int,int,int> box=(s,x,y,w,h)=>{using(var brush=new SolidBrush(ColorTranslator.FromHtml("#"+s)))g.FillRectangle(brush,x,y,w,h);};
 using(var grad=new LinearGradientBrush(new Rectangle(0,0,1280,720),Color.FromArgb(16,27,57),Color.FromArgb(101,154,164),90)) g.FillRectangle(grad,0,0,1280,720);
 for(int j=0;j<3;j++){
 for(int x=-20;x<1280;){
 int y=r.Next(120,300)+j*60,w=r.Next(32,114);
 string c=new[]{"324565","213351","142640"}[j];
 box(c,x,y,w,510-y); box(c,x+12,y-12,17,14);box(c,x+20,y-35,2,30);
 for(int i=x+6;i<x+w-8;i+=11) for(int k=y+8;k<490;k+=14)
 if(r.Next(6)==0) box(r.Next(5)==0?"ffbc91":"6798a8",i,k,6,3);
 x+=w+2;
 }}
 box("0d192e",0,480,1280,240);
 for(int i=0;i<700;i++)box(i%8==0?"395574":"1b304b",r.Next(1280),r.Next(483,720),r.Next(5,110),1);
 for(int i=0;i<3;i++){
 int x=80+i*552;
 box("0b1729",x,0,31,563);box("44617a",x+29,0,3,562);box("091325",x-6,535,45,32);
 }
 for(int i=0;i<11;i++)box("0b162a",i*129,413,5,80);
 box("0b162a",0,410,1280,6);box("81a7b1",0,409,1280,1);
 box("091529",0,0,1280,81);box("182740",0,78,1280,12);
 for(int i=0;i<4;i++){box("91bfc5",40+340*i,82,163,5);box("ddffff",45+340*i,83,152,2);}
 box("101b30",939,89,5,63);box("101b30",1092,89,5,63);box("0c192b",904,140,227,77);
 box("f2b77b",904,208,227,4);
 using(var font=new Font("Microsoft JhengHei",27,FontStyle.Bold,GraphicsUnit.Pixel))g.DrawString("03    龍 門 站",font,Brushes.AntiqueWhite,922,155);
 using(var pen=new Pen(Color.FromArgb(64,183,215,244),1))
 for(int i=0;i<1550;i++){int x=r.Next(1280),y=r.Next(90,720);g.DrawLine(pen,x,y,x-3,y+r.Next(6,27));}
 using(var shade=new LinearGradientBrush(new Rectangle(0,0,1280,720),Color.FromArgb(205,5,12,27),Color.FromArgb(20,5,12,27),0f))g.FillRectangle(shade,0,0,1280,720);
 b.Save("Assets/AVG/Resources/Rain/Station.png",System.Drawing.Imaging.ImageFormat.Png);
 }}
}
