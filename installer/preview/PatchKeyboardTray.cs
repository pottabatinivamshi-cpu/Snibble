using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Mono.Cecil.Rocks;
class PatchKeyboardTray{
 static void After(ILProcessor il,Instruction at,params Instruction[] list){foreach(var i in list){il.InsertAfter(at,i);at=i;}}
 static void Main(string[] args){
 using(var a=AssemblyDefinition.ReadAssembly(args[0]))
 using(var support=AssemblyDefinition.ReadAssembly(args[1])){
 var m=a.MainModule;
 var sn=m.GetType("Snibble");
 var helper=support.MainModule.GetType("SnibbleSupport.KeyboardTray");
 Func<string,MethodReference> api=n=>m.ImportReference(helper.Methods.Single(x=>x.Name==n));
 var tray=sn.Methods.Single(x=>x.Name=="InstallTray");
 var t=tray.Body.GetILProcessor();
 var ret=tray.Body.Instructions.Last();
 t.InsertBefore(ret,t.Create(OpCodes.Ldarg_0));t.InsertBefore(ret,t.Create(OpCodes.Ldarg_0));
 t.InsertBefore(ret,t.Create(OpCodes.Ldfld,sn.Fields.Single(f=>f.Name=="tray")));
 t.InsertBefore(ret,t.Create(OpCodes.Call,api("Attach")));
 var xcap=sn.NestedTypes.Single(x=>x.Name=="<CaptureArea>c__async1");
 var cap=xcap.Methods.Single(x=>x.Name=="MoveNext");
 foreach(var i in cap.Body.Instructions.Where(i=>i.OpCode==OpCodes.Stfld&&((FieldReference)i.Operand).Name=="capturing").ToArray()){
 string name=i.Previous.OpCode==OpCodes.Ldc_I4_1?"Begin":"End";
 After(cap.Body.GetILProcessor(),i,Instruction.Create(OpCodes.Call,api(name)));
 }
 var scroll=sn.Methods.Single(x=>x.Name=="ScrollPage");
 scroll.Body.GetILProcessor().InsertBefore(scroll.Body.Instructions.First(),Instruction.Create(OpCodes.Call,api("Scroll")));
 var work=sn.NestedTypes.Single(x=>x.Name=="LinkWindow").NestedTypes.Single(x=>x.Name=="<Work>c__async6");
 var move=work.Methods.Single(x=>x.Name=="MoveNext");
 foreach(var i in move.Body.Instructions.Where(i=>i.OpCode==OpCodes.Stfld&&((FieldReference)i.Operand).Name=="busy").ToArray()){
 if(i.Previous.OpCode==OpCodes.Ldc_I4_1)
 After(move.Body.GetILProcessor(),i,Instruction.Create(OpCodes.Ldarg_0),Instruction.Create(OpCodes.Ldfld,work.Fields.Single(f=>f.Name=="capture")),Instruction.Create(OpCodes.Call,api("Linked")));
 else After(move.Body.GetILProcessor(),i,Instruction.Create(OpCodes.Call,api("LinkedIdle")));
 }
 int count=0;
 Action<TypeDefinition> visit=null;
 visit=type=>{
 foreach(var method in type.Methods.Where(x=>x.HasBody)){
 foreach(var i in method.Body.Instructions){
 if(i.OpCode==OpCodes.Call&&i.Operand is MethodReference&&((MethodReference)i.Operand).Name=="GetAsyncKeyState"){i.Operand=api("KeyState");count++;}
 if(i.OpCode==OpCodes.Ldstr&&(string)i.Operand=="Snibble   /   1.6.2 private preview")i.Operand="Snibble   /   1.6.3 private preview";
 }
 }
 foreach(var nested in type.NestedTypes)visit(nested);
 };
 foreach(var type in m.Types)visit(type);
 if(count<5)throw new Exception("Unexpected call sites");
 foreach(var method in new[]{tray,cap,scroll,move})method.Body.SimplifyMacros();
 a.Name.Version=new Version(1,6,3,0);
 a.Write(args[2]);
 Console.WriteLine("Patched "+count+" key probes and capture/tray lifecycle.");
 }
 }
}
