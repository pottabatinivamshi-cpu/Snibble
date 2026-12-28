using System;
using System.Linq;
using Mono.Cecil;
using Mono.Cecil.Cil;
using Microsoft.Win32;
class ConfigurePayload{
 static void Main(string[] args){
  using(var assembly=AssemblyDefinition.ReadAssembly(args[0])){
   var module=assembly.MainModule;
   var sn=module.GetType("Snibble");
   var field=sn.Fields.Single(f=>f.Name=="folder"&&f.FieldType.FullName=="System.String");
   var ctor=sn.Methods.Single(m=>m.IsConstructor&&!m.IsStatic&&m.Parameters.Count==0);
   var store=ctor.Body.Instructions.Single(i=>i.OpCode==OpCodes.Stfld&&((FieldReference)i.Operand).Name==field.Name);
   var method=new MethodDefinition("InstalledCaptureFolder",MethodAttributes.Private|MethodAttributes.Static,module.TypeSystem.String);
   method.Parameters.Add(new ParameterDefinition("fallback",ParameterAttributes.None,module.TypeSystem.String));
   sn.Methods.Add(method);
   var il=method.Body.GetILProcessor();
   var chosen=new VariableDefinition(module.TypeSystem.String);
   method.Body.Variables.Add(chosen);method.Body.InitLocals=true;
   var useFallback=il.Create(OpCodes.Ldarg_0);
   il.Emit(OpCodes.Ldstr,@"HKEY_CURRENT_USER\Software\Snibble\PrivateSetup");
   il.Emit(OpCodes.Ldstr,"CaptureFolder");
   il.Emit(OpCodes.Ldarg_0);
   il.Emit(OpCodes.Call,module.ImportReference(typeof(Registry).GetMethod("GetValue",new[]{typeof(string),typeof(string),typeof(object)})));
   il.Emit(OpCodes.Isinst,module.TypeSystem.String);
   il.Emit(OpCodes.Stloc,chosen);
   il.Emit(OpCodes.Ldloc,chosen);
   il.Emit(OpCodes.Call,module.ImportReference(typeof(string).GetMethod("IsNullOrWhiteSpace",new[]{typeof(string)})));
   il.Emit(OpCodes.Brtrue_S,useFallback);
   il.Emit(OpCodes.Ldloc,chosen);
   il.Emit(OpCodes.Ret);
   il.Append(useFallback);il.Emit(OpCodes.Ret);
   var body=ctor.Body.GetILProcessor();
   body.InsertBefore(store,body.Create(OpCodes.Call,method));
   assembly.Write(args[1]);
  }
 }
}
