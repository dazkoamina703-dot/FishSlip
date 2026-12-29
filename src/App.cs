using System;
using System.Windows;
using System.Windows.Media;
using System.Windows.Interop;
using System.Windows.Input;
using System.Windows.Threading;
using System.Windows.Controls;
using System.Threading;
using System.Diagnostics;
using Forms=System.Windows.Forms;

sealed class Desk : Window {
    readonly Session session=new Session();
    readonly Surface paper;
    readonly Forms.NotifyIcon tray = new Forms.NotifyIcon();
    readonly Stopwatch roller=new Stopwatch(), tearing=new Stopwatch();
    readonly DispatcherTimer timer=new DispatcherTimer();
    Slip last;
#if TEST
    internal Session TestSession { get { return session; } }
    internal void TestPause() { Pause(); }
    internal void TestTear() { Tear(); }
    internal void TestFold() { Fold(); }
    internal void TestMenu() { Menu(); }
#endif
    Window coffee;
    bool compact, listening;
    int hover, flip;
    IntPtr handle;
    sealed class Surface : FrameworkElement {
        public Desk Host;
        protected override void OnRender(DrawingContext dc) { Host.Paint(new Art(dc)); }
    }
    public Desk() {
        Title="摸鱼小票机"; Width=320; Height=468;
        WindowStyle=WindowStyle.None; AllowsTransparency=true; Background=null;
        ResizeMode=ResizeMode.NoResize; ShowInTaskbar=false; Topmost=true;
        paper=new Surface {Host=this}; Content=paper;
        Rect area=SystemParameters.WorkArea;
        Left=Math.Max(area.Left,area.Right-Width-24); Top=Math.Max(area.Top,area.Bottom-Height-50);
        SourceInitialized+=delegate {
            handle=new WindowInteropHelper(this).Handle;
            HwndSource.FromHwnd(handle).AddHook(Input);
            listening=TapInput.Listen(handle);
            if(!listening) {
                session.Toggle();
                MessageBox.Show("未能接收键鼠事件，请点击继续重试。",Title);
            }
        };
        MouseMove+=delegate(object o, MouseEventArgs e) {
            int h=Hit(e.GetPosition(paper));
            if(h!=hover) {
                hover=h; Cursor=h==0?Cursors.SizeAll:Cursors.Hand;
                paper.ToolTip=h==1?(session.Paused?"继续计数":"暂停计数"):h==2?"菜单":h==3?"生成可分享的图片":null;
                paper.InvalidateVisual();
            }
        };
        MouseLeave+=delegate {hover=0;Cursor=Cursors.Arrow;paper.ToolTip=null;paper.InvalidateVisual();};
        MouseLeftButtonDown+=delegate(object o,MouseButtonEventArgs e) {
            int h=Hit(e.GetPosition(paper));
            if(h==1) Pause();
            else if(h==2) Menu();
            else if(h==3) Tear();
            else if(e.ClickCount==2) Fold();
            else if(e.LeftButton==MouseButtonState.Pressed) DragMove();
        };
        MouseRightButtonUp+=delegate { Menu(); };
        tray.Icon=System.Drawing.Icon.ExtractAssociatedIcon(System.Reflection.Assembly.GetExecutingAssembly().Location);
        Icon=Imaging.CreateBitmapSourceFromHIcon(tray.Icon.Handle,Int32Rect.Empty,System.Windows.Media.Imaging.BitmapSizeOptions.FromEmptyOptions());
        tray.Text="摸鱼小票机  ·  左键显示，右键菜单";
        tray.MouseClick+=delegate(object o,Forms.MouseEventArgs e) {
            if(e.Button==Forms.MouseButtons.Left) Reveal();
            if(e.Button==Forms.MouseButtons.Right) Menu();
        };
        tray.Visible=true;
        Closed+=delegate {
            timer.Stop(); if(listening) TapInput.Listen(IntPtr.Zero);
            tray.Visible=false;tray.Icon.Dispose();tray.Dispose();
        };
        timer.Interval=TimeSpan.FromSeconds(1);
        timer.Tick+=delegate {
            if(tearing.IsRunning && tearing.ElapsedMilliseconds>=310) {
                tearing.Reset(); timer.Interval=TimeSpan.FromSeconds(1);
                paper.InvalidateVisual(); Panels.Preview(this,last);
            }
            if(roller.IsRunning && roller.ElapsedMilliseconds>180) roller.Reset();
            bool anim=tearing.IsRunning || roller.IsRunning;
            timer.Interval=TimeSpan.FromMilliseconds(anim?24:1000);
            if(IsVisible) paper.InvalidateVisual();
            if(!anim && (session.Empty || session.Paused || !IsVisible || compact)) timer.Stop();
        };
    }
    void Reveal() {
        if(!IsVisible) Show();
        if(WindowState==WindowState.Minimized)WindowState=WindowState.Normal;
        Activate(); Refresh();
    }
    void Refresh() {
        timer.Start();paper.InvalidateVisual();
    }
    void Pause() {
        if(!TapInput.Listen(session.Paused?handle:IntPtr.Zero)) {
            MessageBox.Show(this,"切换失败，请稍后重试。",Title);return;
        }
        session.Toggle();listening=!session.Paused; Refresh();
    }
    IntPtr Input(IntPtr h,int msg,IntPtr w,IntPtr l,ref bool handled) {
        if(msg==TapInput.Message && listening && TapInput.Record(l,session)) {
            if(IsVisible) {
                flip=flip==1?-1:1; roller.Restart();
                if(timer.Interval.TotalMilliseconds>25) timer.Interval=TimeSpan.FromMilliseconds(24);
                Refresh();
            }
        }
        return IntPtr.Zero;
    }
    void Fold() {
        compact=!compact;
        Height=compact?122:468;
        if(!compact) {
            var a=Forms.Screen.FromHandle(handle).WorkingArea;
            var origin=PresentationSource.FromVisual(this).CompositionTarget.TransformFromDevice.Transform(new Point(a.X,a.Bottom));
            Top=Math.Min(Top,origin.Y-Height);
        }
        Refresh();
    }
    int Hit(Point p) {
        if(p.Y>=20 && p.Y<68 && p.X>=210 && p.X<=299) return p.X<255?1:2;
        double y=88+Art.Height(session.Snapshot())-40;
        if(!compact && !session.Empty && p.X>48 && p.X<272 && p.Y>=y && p.Y<=y+44) return 3;
        return 0;
    }
    void Paint(Art art) {
        double elapsed=roller.Elapsed.TotalMilliseconds;
        double feed=roller.IsRunning ? 5*Math.Sin(Math.PI*Math.Min(1,elapsed/180)):0;
        double offset=0;
        if(tearing.IsRunning) {
            double t=Math.Min(1,tearing.Elapsed.TotalMilliseconds/310);
            offset=t<0.46 ? 370*Math.Pow(t/0.46,2) : -232*Math.Pow((1-t)/0.54,2);
        }
        art.Live(tearing.IsRunning && tearing.ElapsedMilliseconds<143?last:session.Snapshot(),
            session.Paused,hover,compact,roller.IsRunning?flip:0,offset,feed);
    }
    void Tear() {
        if(tearing.IsRunning || session.Empty) return;
        last=session.Tear();
        if(compact || !IsVisible) { Reveal(); Panels.Preview(this,last); return; }
        tearing.Restart();timer.Interval=TimeSpan.FromMilliseconds(20);Refresh();
    }
    static void Item(ContextMenu m, string title, Action action,bool enabled=true) {
        MenuItem i=new MenuItem {Header=title,IsEnabled=enabled,Padding=new Thickness(6,5,12,5)};
        i.Click+=delegate {action();};m.Items.Add(i);
    }
    void Menu() {
        var menu=new ContextMenu { FontSize=14, Placement=System.Windows.Controls.Primitives.PlacementMode.MousePoint,
            Background=Art.B("#FFF9E9"),Foreground=Art.B("#172F3B") };
        if(!IsVisible) Item(menu,"显示小票机",Reveal);
        Item(menu,session.Paused?"继续计数":"暂停计数",Pause);
        Item(menu,"撕下小票",Tear,!session.Empty && !tearing.IsRunning);
        Item(menu,"查看上一张",delegate {Reveal();Panels.Preview(this,last);},last!=null);
        menu.Items.Add(new Separator());
        Item(menu,compact?"展开小票":"迷你模式",delegate {Reveal();Fold();});
        Item(menu,Topmost?"取消置顶":"窗口置顶",delegate {Topmost=!Topmost;});
        if(IsVisible)Item(menu,"隐藏到托盘",Hide);
        menu.Items.Add(new Separator());
        Item(menu,"☕  请作者喝咖啡",delegate {
            Reveal();
            if(coffee==null) {
                coffee=Panels.Coffee(this);
                coffee.Closed+=delegate {coffee=null;};coffee.Show();
            } else coffee.Activate();
        });
        Item(menu,"使用与隐私",delegate {
            Reveal();
            MessageBox.Show(this,"摸鱼小票机  ·  FishSlip  1.1.0\n\n键盘松开计一次，鼠标按下计一次，首次操作开始计时。\n鼠标支持左、右、中键和两个侧键，不计滚动和本程序窗口内的点击。\n每分钟敲击仅统计键盘，不足一分钟显示实际次数。\n双击机身切换迷你模式，拖动机身移动。\n\n只统计次数，不解析键名，不保存点击位置，不联网。\n隐藏后仍计数，暂停会停止接收键鼠事件。\n撕票后重新计数，退出时清空，图片需手动保存。",Title);
        });
        Item(menu,"退出",Close);
        menu.IsOpen=true;
    }
}

static class Program {
    [STAThread]
    public static int Main(string[] args) {
#if TEST
        if(args.Length==1 && args[0]=="--check")return Checks.Run();
        if(args.Length==1 && args[0]=="--art") {Checks.Samples();return 0;}
        if(args.Length==1 && args[0]=="--ui-test")return Checks.WindowsTest();
#endif
        bool first;
        using(Mutex mutex=new Mutex(true,@"Local\FishSlip.App.v1",out first)) {
            if(!first) { MessageBox.Show("小票机已启动。请点击通知区域的小鱼图标。","摸鱼小票机");return 0; }
            Application app=new Application();
            return app.Run(new Desk());
        }
    }
}
