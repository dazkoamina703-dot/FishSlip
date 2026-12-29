using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;

sealed class Art {
    readonly DrawingContext g;
    const string Ink = "#172F3B", Paper = "#FFF9E9", Mint = "#51D6BB", Coral = "#FF724D", Dim = "#506164";
    static readonly Dictionary<string, SolidColorBrush> colors = new Dictionary<string, SolidColorBrush>();
    static readonly CultureInfo zh = CultureInfo.GetCultureInfo("zh-CN");
    public Art(DrawingContext dc) { g = dc; }
    public void Translate(double x,double y) { g.PushTransform(new TranslateTransform(x,y)); }
    public static SolidColorBrush B(string color) {
        SolidColorBrush b;
        if (!colors.TryGetValue(color, out b)) {
            b = new SolidColorBrush((Color)ColorConverter.ConvertFromString(color)); b.Freeze();
            colors.Add(color, b);
        }
        return b;
    }
    static Pen P(string c, double w) { return new Pen(B(c), w); }
    public void Box(double x, double y, double w, double h, string color, double r=0, double line=0) {
        g.DrawRoundedRectangle(B(color), line == 0 ? null : P(Ink, line), new Rect(x,y,w,h), r,r);
    }
    void Dot(double x, double y, double r, string color, double border=0) {
        g.DrawEllipse(B(color), border == 0 ? null : P(Ink,border), new Point(x,y), r,r);
    }
    void Line(double x, double y, double x2, double y2, string color=Ink, double width=2) {
        g.DrawLine(P(color,width),new Point(x,y),new Point(x2,y2));
    }
    public void Text(string s, double x, double y, double size, string c=Ink, int align=0, bool mono=false, bool bold=true) {
        Typeface face = new Typeface(new FontFamily(mono ? "Consolas, Microsoft YaHei UI" : "Microsoft YaHei UI"),FontStyles.Normal,
            bold ? FontWeights.Bold : FontWeights.Normal, FontStretches.Normal);
        FormattedText text = new FormattedText(s,zh,FlowDirection.LeftToRight,face,size,B(c),1.0);
        g.DrawText(text,new Point(x-align*text.Width/2,y-text.Height/2));
    }
    void Dash(double y) {
        for (int i=18; i<238; i+=8) Box(i,y,5,1.5,"#949889");
    }
    void Star(double x, double y, string color, double u=3) {
        Box(x-u/2,y-u*1.5,u,u*3,color); Box(x-u*1.5,y-u/2,u*3,u,color);
    }
    // Original indexed pixel drawing. The tail and bubbles have separate poses.
    static readonly string[] fish = {
        "..........####...........",
        ".........#yaaa#..........",
        ".......##yaaaa###........",
        ".....##oooooooooo##......",
        "....#oyyyyyoooooooa#...##",
        "...#oyyooooooooooooa###o#",
        "..#oyoooooo#oooooaooa#oy#",
        ".#oooo##oooo#oooaoaoooy#.",
        ".#ooow##oooo#oooooaooo#..",
        "##ooooooorro#ooaaaooooy#.",
        ".##woowwwwwwwwaaawoa##oy#",
        "..#wwwwwwwwwww##wwa#..#o#",
        "...##wwwwwwwwwwww##....##",
        ".....###wwwwww###........",
        "........######..........."
    };
    public void Fish(double x, double y, double scale, int phase, int variant) {
        string body = new[]{"#FF9049","#35BFAC","#F57F82","#9F89E6"}[variant%4];
        string shade = new[]{"#F35D32","#238C91","#DE526C","#7562B4"}[variant%4];
        for(int j=0; j<fish.Length; j++) for(int i=0; i<fish[j].Length; i++) {
            char t=fish[j][i];
            if (t=='.') continue;
            string color = t=='#' ? Ink : t=='o' ? body : t=='a' ? shade : t=='w' ? "#FFF7D6" : t=='y' ? "#FFDA75" : "#F45547";
            int tail = i>21 ? phase : 0;
            Box(x+i*scale,y+(j+tail)*scale,scale+0.32,scale+0.32,color);
        }
    }
    void Scene(Slip s, int phase) {
        int bob = phase * 2;
        for (int i=0;i<3;i++) {
            double x=69-i*8, y=77-i*11-bob;
            Dot(x,y,2+i%2,"#278C89"); Dot(x,y,1+i%2,Paper);
        }
        Star(40,79,"#16978E"); Star(209,67,"#EE803B",4); Star(194,82,"#16978E",2);
        Fish(78,39+bob,4,phase,(s.Number-1)%4);
        for(int i=0;i<12;i++) {
            double x=31+i*16;
            Box(x,106+(i%2)*2,10,2,"#3DACA0");
        }
        Box(93,113,32,2,"#89CDC1"); Box(135,113,16,2,"#89CDC1");
    }
    public void Printer(bool paused, int hover, bool compact, Slip s, bool glowing) {
        Box(10,14,302,103,"#260B2932",19);
        Box(7,6,306,104,"#259B93",18,3);
        Box(7,5,306,93,Mint,18,3);
        Box(20,10,280,4,"#9BF1DA",2);
        Box(21,23,43,43,Ink,11);
        Fish(24,33,1.5,0,0);
        if (compact) {
            Text("键盘",74,32,12); Text("鼠标",74,55,12);
            Text(s.Keys.ToString("N0"),198,32,s.Keys>=10000000?12:16,Ink,2,true);
            Text(s.Clicks.ToString("N0"),198,55,s.Clicks>=10000000?12:16,Ink,2,true);
            Dot(62,23,5,paused ? "#FF805E" : glowing ? "#FFFFFF" : "#EEFF95",1.5);
        } else {
            Text("摸鱼小票机",75,33,21);
            Dot(80,56,4,paused ? "#FF805E" : glowing ? "#FFFFFF" : "#EEFF95",1.5);
            Text(paused ? "PAUSED" : "FISH SLIP",91,57,13,Ink,0,true);
        }
        for(int i=0;i<2;i++) {
            double x=213+i*46;
            Box(x,27,36,38,Ink,9);
            Box(x,hover==i+1?27:24,36,36,hover==i+1?"#FFFFFF":i==0?"#FFE387":Paper,9,2.5);
            double y=hover==i+1?45:42;
            if (i==0 && !paused) { Box(x+11,y-7,5,14,Ink,1); Box(x+20,y-7,5,14,Ink,1); }
            else if(i==0) for(int t=0;t<6;t++) Box(x+13+t*2,y-8+t,2,16-2*t,Ink);
            else for(int t=-1;t<=1;t++) Box(x+10,y+t*6-1.5,16,3,Ink,1);
        }
        Box(23,76,274,22,"#1C736F",8,2);
        Box(27,81,266,13,Ink,5);
    }
    public void PaperShape(double height) {
        Box(0,0,256,height,Paper);
        for (int i=0;i<32;i++) {
            double x=i*8;
            StreamGeometry tri=new StreamGeometry();
            using(StreamGeometryContext t=tri.Open()) {
                t.BeginFigure(new Point(x,height-0.5),true,true);
                t.LineTo(new Point(x+4,height+4),true,false);
                t.LineTo(new Point(x+8,height-0.5),true,false);
            }
            g.DrawGeometry(B(Paper),null,tri);
        }
    }
    public void Content(Slip s, int phase) {
        Text("NO."+s.Serial,18,18,13,Dim,0,true);
        Text(s.Printed.ToString("yyyy.MM.dd  HH:mm"),238,18,13,Dim,2,true);
        Dash(29);
        Scene(s,phase);
        string keys=s.Keys.ToString("N0"), clicks=s.Clicks.ToString("N0");
        double size=Math.Min(36,174.0/Math.Max(keys.Length,clicks.Length));
        Text(keys,68,143,size,Ink,1,true);
        Text(clicks,188,143,size,"#087D73",1,true);
        Box(127,130,1,48,"#CFCEBA");
        Text("键盘敲击 / 次",68,174,12,Dim,1);
        Text("鼠标点击 / 次",188,174,12,Dim,1);
        Dash(191);
        Text("本单时长",68,210,12,Dim,1);
        Text("键盘 / 分钟",188,210,12,Dim,1);
        Box(127,207,1,30,"#CFCEBA");
        Text(s.Elapsed,68,232,18,Ink,1,true);
        Text(s.Rate.ToString(),188,232,18,Ink,1,true);
        Dash(251);
        Text("★  "+s.Title+"  ★",128,273,17,"#087D73",1);
        Text(s.Quote,128,297,13,Ink,1,false,false);
        int x=54;
        for(int i=0;x<201;i++) {
            int width = 1+(int)((i*7L+i*i+s.Keys+s.Number)%4);
            Box(x,317,width,16,Ink); x+=width+2+(i%2);
        }
        Text("F I S H   S L I P",128,345,10,Dim,1,true);
    }
    public void Live(Slip s, bool paused, int hover, bool compact, int phase, double offset, double feed) {
        Printer(paused,hover,compact,s,phase!=0);
        if (!compact) {
            double h=Height(s)+feed;
            g.PushClip(new RectangleGeometry(new Rect(20,88,280,420)));
            g.PushTransform(new TranslateTransform(32,88+offset));
            Box(2,1,256,h+1,"#25122729");
            PaperShape(h);
            double shown = h<289 ? 185 : h<332 ? 245 : h<354 ? 286 : 312;
            g.PushClip(new RectangleGeometry(new Rect(0,0,256,Math.Min(shown,h-45))));
            Content(s,phase);
            g.Pop();
            double y=h-40;
            Dash(y);
            if (s.Total>0) {
                Box(18,y+5,220,31,hover==3 ? "#FFC08B" : "#FF9269",7,1.8);
                Dot(83,y+17,3.2,Paper,1.7); Dot(83,y+25,3.2,Paper,1.7);
                Line(86,y+18,98,y+26); Line(86,y+24,98,y+16);
                Text("撕下小票",108,y+20,14);
            } else Text(paused ? "已暂停  ·  点击 ▶ 继续" : "敲键盘或点鼠标，开始出纸",128,y+20,14,"#137F74",1);
            g.Pop(); g.Pop();
        }
        if (!compact && offset<=0) Box(32,88,256,5,"#22172F3B");
    }
    public static int Height(Slip s) {
        // Each release feeds a few pixels. Once full, the roller still bounces.
        return 232 + (int)Math.Min(127,s.Total*5);
    }
    public void Ticket(Slip s) {
        Box(0,0,320,462,"#6BD6C1");
        for(int i=0;i<16;i++) for(int j=0;j<23;j++) Box(9+i*20,9+j*20,2,2,"#4ABBAA");
        Box(36,31,256,402,"#299E91",3);
        g.PushTransform(new TranslateTransform(32,25));
        PaperShape(401);
        Text("摸鱼小票机    /    FISH SLIP",128,21,14,Ink,1);
        g.PushTransform(new TranslateTransform(0,36)); Content(s,0); g.Pop();
        g.Pop();
    }
    public static BitmapSource Render(int w,int h,double scale, Action<Art> paint) {
        DrawingVisual visual=new DrawingVisual();
        using (DrawingContext dc=visual.RenderOpen()) paint(new Art(dc));
        RenderTargetBitmap bmp = new RenderTargetBitmap((int)(w*scale),(int)(h*scale),96*scale,96*scale,PixelFormats.Pbgra32);
        bmp.Render(visual); bmp.Freeze(); return bmp;
    }
    public static BitmapSource Receipt(Slip s) {
        return Render(320,462,3,delegate(Art a) { a.Ticket(s); });
    }
    public static void Save(BitmapSource bmp, string file) {
        PngBitmapEncoder encoder=new PngBitmapEncoder();
        encoder.Frames.Add(BitmapFrame.Create(bmp));
        using (Stream stream=File.Create(file)) encoder.Save(stream);
    }
}
