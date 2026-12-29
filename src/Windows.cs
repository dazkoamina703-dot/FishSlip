using System;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Input;
using System.Reflection;
using Microsoft.Win32;

static class Panels {
    static Window Card(Window owner,string title,StackPanel content) {
        Window w=new Window { Owner=owner, WindowStartupLocation=WindowStartupLocation.CenterScreen,
            Title=title, ResizeMode=ResizeMode.NoResize, SizeToContent=SizeToContent.WidthAndHeight,
            FontFamily=new FontFamily("Microsoft YaHei UI"), Background=Art.B("#FFF9E9"),
            Foreground=Art.B("#172F3B"), Icon=owner.Icon };
        var scroller=new ScrollViewer { Content=content, Background=w.Background, MaxHeight=Math.Max(240,SystemParameters.WorkArea.Height-76),
            VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled };
        w.Content=scroller;
        w.PreviewKeyDown+=delegate(object o,KeyEventArgs e) {if(e.Key==Key.Escape)w.Close();};
        return w;
    }
    static TextBlock Label(string s,double size, bool bold) {
        return new TextBlock {Text=s, FontSize=size,FontWeight=bold?FontWeights.Bold:FontWeights.Normal,
            TextAlignment=TextAlignment.Center,Margin=new Thickness(0,6,0,6),TextWrapping=TextWrapping.Wrap};
    }
    static Button ActionButton(string text, string color, double width) {
        return new Button {Content=text, Width=width, Height=38, FontWeight=FontWeights.Bold,
            Background=Art.B(color),Foreground=Art.B("#172F3B"),Cursor=Cursors.Hand,FontSize=14,
            Margin=new Thickness(5,7,5,7), BorderBrush=Art.B("#172F3B"),BorderThickness=new Thickness(1.5)};
    }
    public static void Preview(Window owner,Slip slip) {
        var panel=new StackPanel {Width=320};
        var window=Card(owner,"摸鱼小票  ·  NO."+slip.Serial,panel);
        BitmapSource png=Art.Receipt(slip);
        panel.Children.Add(new Image {Source=png,Width=320,Height=462});
        var row=new StackPanel {Orientation=Orientation.Horizontal,HorizontalAlignment=HorizontalAlignment.Center};
        Button copy=ActionButton("复制图片","#79E0C8",136), save=ActionButton("保存 PNG","#FF996E",136);
        row.Children.Add(copy);row.Children.Add(save);panel.Children.Add(row);
        var hint=Label("仅保留最近一张，退出后清空",12,false); panel.Children.Add(hint);
        copy.Click+=delegate {
            try {Clipboard.SetImage(png);hint.Text="已复制到剪贴板"; }
            catch(Exception) {hint.Text="剪贴板忙，请稍后重试"; }
        };
        save.Click+=delegate {
            var dialog=new SaveFileDialog {Filter="PNG 图片|*.png",DefaultExt=".png",
                FileName="FishSlip-"+slip.Printed.ToString("yyyyMMdd-HHmmss")+"-"+slip.Serial+".png"};
            if(dialog.ShowDialog(window)==true) {
                try { Art.Save(png,dialog.FileName); hint.Text="已保存小票"; }
                catch(Exception ex) { MessageBox.Show(window,ex.Message,"保存失败"); }
            }
        };
        window.ShowDialog();
    }
    static BitmapSource SponsorImage() {
        using (Stream stream=Assembly.GetExecutingAssembly().GetManifestResourceStream("FishSlip.support")) {
            if(stream==null) return null;
            return BitmapFrame.Create(stream,BitmapCreateOptions.PreservePixelFormat,BitmapCacheOption.OnLoad);
        }
    }
    public static Window Coffee(Window owner) {
        StackPanel panel=new StackPanel {Width=356, Margin=new Thickness(20,16,20,16)};
        var w=Card(owner,"摸鱼小票机  ·  请作者喝咖啡",panel);
        panel.Children.Add(Label("请作者喝咖啡",24,true));
        panel.Children.Add(Label("小票免费，快乐也免费。\n喜欢这条小鱼的话，欢迎请作者喝杯咖啡！",14,false));
        BitmapSource code=SponsorImage();
        if(code!=null) {
            var frame=new Border {Background=Brushes.White, CornerRadius=new CornerRadius(12),Padding=new Thickness(8),
                HorizontalAlignment=HorizontalAlignment.Center,Margin=new Thickness(0,10,0,2)};
            frame.Child=new Image {Source=code,Stretch=Stretch.Uniform,Width=260,MaxHeight=340};
            panel.Children.Add(frame);
            panel.Children.Add(Label("微信扫一扫  ·  作者赞赏码",14,true));
        } else {
            panel.Children.Add(new Image {Width=150, Height=90,Source=Art.Render(150,90,3,delegate(Art a){a.Fish(0,0,6,0,0);})});
            panel.Children.Add(Label("赞赏码暂未开放，先和小鱼碰个杯吧。",14,false));
        }
        Button toast=ActionButton("☕   和小鱼碰杯","#79E0C8",210);
        var cheer=Label(" ",14,true);
        toast.Click+=delegate {
            var move=new TranslateTransform();
            toast.RenderTransform=move;
            move.BeginAnimation(TranslateTransform.YProperty,new DoubleAnimation(0,-7,TimeSpan.FromMilliseconds(130)){
                AutoReverse=true,RepeatBehavior=new RepeatBehavior(2)});
            cheer.Text="干杯！今天也要记得喝水呀 ♥";
            cheer.Foreground=Art.B("#09776C");
            cheer.BeginAnimation(UIElement.OpacityProperty,new DoubleAnimation(0,1,TimeSpan.FromMilliseconds(350)));
        };
        panel.Children.Add(toast); panel.Children.Add(cheer);
        panel.Children.Add(Label("未成年人请勿打赏。赞赏纯属自愿，不影响任何功能。",12,false));
        return w;
    }
}
