using System;
using SnibbleSupport;
class KeyboardTest {
 static void Assert(bool condition,string message){if(!condition)throw new Exception(message);}
 static void Main(){
 var s=new KeyActions();
 s.Begin();s.Key(27,true,100);s.Key(27,false,101);Assert(s.Cancelled,"Escape tap lost");
 s.End();Assert(!s.Cancelled,"Stale cancellation");
 s.Begin();s.Scroll();s.Key(164,true,200);s.Key(164,false,201);Assert(s.Cancelled,"Alt tap lost");
 s.End();s.Begin();s.Scroll();s.Key(65,true,300);s.Key(65,false,301);Assert(s.Cancelled,"Other key lost");
 s.End();s.Begin();s.Linked(false);s.Key(65,true,400);Assert(!s.Cancelled,"Typing interrupted discovery");
 s.Linked(true);s.Key(32,true,500);Assert(s.Cancelled,"Linked cancellation lost");
 s.LinkedIdle();Assert(!s.Cancelled&&s.Active,"Linked idle state broken");
 s.End();s.Key(164,true,1000);Assert(!s.Key(164,false,1040),"Single Alt opens");
 s.Key(164,true,1300);Assert(s.Key(164,false,1350),"Double Alt fails");
 s.Key(164,true,2000);s.Key(9,true,2001);s.Key(164,false,2010);s.Key(164,true,2150);Assert(!s.Key(164,false,2190),"Alt+Tab triggers shortcut");
 s.Begin();s.Cancel();Assert(s.Cancelled,"Tray stop fails");s.End();Assert(!s.Cancelled&&!s.Active,"Exit state");
 Console.WriteLine("Quick Esc, Alt and ordinary key taps, linked cancellation, discovery typing, double Alt, Alt+Tab rejection, tray stop and reset passed.");
 }
}
