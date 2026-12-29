using System;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Interop;
using System.Windows;
using System.Reflection;
[assembly:AssemblyTitle("摸鱼小票机")]
[assembly:AssemblyProduct("FishSlip")]
[assembly:AssemblyVersion("1.1.0.0")]

#if TEST
static class Checks {
    static void Verify(bool condition) {
        if(!condition)throw new Exception("Check failed");
    }
    static Slip Example(int n, int clicks=0) {
        return new Slip(1,n,clicks,TimeSpan.FromSeconds(675),new DateTime(2026,8,19,16,30,0));
    }
    // Optional interactive smoke test. Only send F24 while our own window is active.
    [System.Runtime.InteropServices.DllImport("user32.dll")]
    static extern void keybd_event(byte key,byte scan,uint flags,UIntPtr extra);
    static void Pulse(Window target) {
        Verify(target.IsActive);
        keybd_event(0x87,0,0,UIntPtr.Zero);
        keybd_event(0x87,0,2,UIntPtr.Zero);
    }
    public static int WindowsTest() {
        var app=new Application();
        var desk=new Desk();
        var timer=new System.Windows.Threading.DispatcherTimer {Interval=TimeSpan.FromMilliseconds(450)};
        var info=new System.Text.StringBuilder();
        int stage=0;
        Window coffee=null;
        timer.Tick+=delegate {
            try {
                info.AppendLine(stage+" : "+desk.TestSession.Keys+" / "+desk.TestSession.Clicks);
                switch(stage++) {
                    case 0: desk.Activate();break;
                    case 1: Pulse(desk);break;
                    case 2:
                        Verify(desk.TestSession.Keys>=1);
                        desk.TestPause();Pulse(desk);break;
                    case 3:
                        Verify(desk.TestSession.Paused);
                        desk.TestPause();desk.TestFold();Verify(desk.Height==122);desk.TestFold();
                        coffee=Panels.Coffee(desk);coffee.Show();coffee.Activate();break;
                    case 4:
                        var content=(FrameworkElement)coffee.Content;
                        var image=new RenderTargetBitmap((int)content.ActualWidth,(int)content.ActualHeight,96,96,System.Windows.Media.PixelFormats.Pbgra32);
                        image.Render(content); Art.Save(image,"coffee.png");
                        Pulse(coffee);break;
                    case 5:
                        Verify(desk.TestSession.Keys>=2);
                        coffee.Close();desk.TestTear();break;
                    case 6: break;
                    case 7:
                        Verify(desk.TestSession.Number==2 && desk.OwnedWindows.Count==1);
                        desk.OwnedWindows[0].Close();desk.TestMenu();break;
                    case 8:
                        timer.Stop();desk.Close();break;
                }
            } catch(Exception ex) {
                info.AppendLine(ex.ToString());timer.Stop();app.Shutdown(1);
            }
            File.WriteAllText("ui-test.txt",info.ToString());
        };
        app.Exit+=delegate { File.AppendAllText("ui-test.txt","Exit event\n"); };
        timer.Start(); int result=app.Run(desk);
        File.AppendAllText("ui-test.txt","Finished "+result+"\n");return result;
    }
    public static int Run() {
        try {
            Session s=new Session();
            Verify(s.Tear()==null && s.Snapshot().Level==0);
            s.Tap();s.Toggle();s.Tap();
            Verify(s.Paused && s.Keys==1);
            s.Toggle();s.Tap(); Slip ticket=s.Tear();
            Verify(ticket.Keys==2 && s.Keys==0 && s.Number==2 && s.Snapshot().Elapsed=="00:00");
            Verify(TapInput.PressCount(0)==0 && TapInput.PressCount(0xEAA)==0);
            foreach(int button in new[]{1,4,16,64,256}) Verify(TapInput.PressCount(button)==1);
            Verify(TapInput.PressCount(0x155)==5 && TapInput.PressCount(0x405)==2);
            s.Tap(1);s.Tap(1);
            Verify(!s.Empty && s.Clicks==2 && s.Keys==0 && Art.Height(s.Snapshot())==242);
            s.Toggle();s.Tap(1);s.Tap();
            Slip mouseOnly=s.Tear();
            Verify(mouseOnly.Keys==0 && mouseOnly.Clicks==2 && mouseOnly.Level>0 && mouseOnly.Rate==0);
            Verify(s.Empty && s.Paused && s.Tear()==null);
            s.Toggle();s.Tap(2);s.Tap();
            Slip mixed=s.Tear();
            Verify(mixed.Total==3 && mixed.Clicks==2 && mixed.Keys==1 && mixed.Rate==1);
            Verify(s.Empty && s.Snapshot().Total==0 && s.Number==4);
            Verify(Example(800).Level==5 && Example(225).Rate==20);
            Verify(Art.Height(Example(2000))==359 && Art.Height(Example(0))==232);
            var bmp=Art.Receipt(ticket); Verify(bmp.PixelWidth==960 && bmp.PixelHeight==1386);
            using(var h=new HwndSource(new HwndSourceParameters("FishSlip input test") {WindowStyle=0})) {
                Verify(TapInput.Listen(h.Handle));Verify(TapInput.Listen(IntPtr.Zero));
            }
            return 0;
        } catch(Exception ex) {
            File.WriteAllText("check-error.txt",ex.ToString());return 1;
        }
    }
    public static void Samples() {
        var sample=Example(1286,327);
        Art.Save(Art.Render(320,468,2,delegate(Art a){a.Live(sample,false,0,false,0,0,0);}),"live.png");
        Art.Save(Art.Receipt(sample),"ticket.png");
        Art.Save(Art.Render(320,122,2,delegate(Art a){a.Live(sample,false,0,true,0,0,0);}),"compact.png");
        Art.Save(Art.Render(320,340,2,delegate(Art a){a.Live(Example(0,1),false,0,false,0,0,0);}),"click.png");
        Art.Save(Art.Render(320,340,1,delegate(Art a){a.Live(Example(0),false,0,false,0,0,0);}),"start.png");
        Art.Save(Art.Render(960,500,1.5,delegate(Art a){
            a.Box(0,0,960,500,"#153440");
            for(int y=0;y<25;y++)for(int x=0;x<48;x++)a.Box(x*20+10,y*20+10,2,2,"#214653");
            a.Box(58,69,204,34,"#60DEBF",17);
            a.Text("FISH SLIP   /   WIN",160,86,16,"#153440",1,true);
            a.Text("摸鱼小票机",54,162,62,"#FFF9E9");
            a.Text("把每次敲击和点击，",58,252,32,"#FFFFFF");
            a.Text("撕成一张小票。",58,299,32,"#FFFFFF");
            a.Text("离线计数    /    像素小鱼    /    一键出图",60,392,18,"#8CE4CF");
            a.Translate(564,22);
            a.Live(sample,false,0,false,0,0,0);
        }),"banner.png");
        var icon=Art.Render(64,64,4,delegate(Art a){a.Box(1,1,62,62,"#51D6BB",14,2);a.Fish(7,17,2,0,0);});
        var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(icon));
        using(MemoryStream data=new MemoryStream()) {
            png.Save(data);
            using(BinaryWriter f=new BinaryWriter(File.Create("fish.ico"))) {
                f.Write(new byte[]{0,0,1,0,1,0,0,0,0,0,1,0,32,0});
                f.Write((int)data.Length); f.Write(22);f.Write(data.ToArray());
            }
        }
    }
}
#endif
