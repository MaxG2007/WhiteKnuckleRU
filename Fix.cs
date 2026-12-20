using UnityEngine;
using TMPro;
using BepInEx;
using HarmonyLib;
using System.Collections.Generic;
using System.IO;
using UnityEngine.TextCore;
[BepInPlugin("local.wk.cyrillic","WK Cyrillic","1.1.0")]
public class Cyrillic:BaseUnityPlugin {
 static Dictionary<string,TMP_FontAsset> fonts=new Dictionary<string,TMP_FontAsset>();
 static Dictionary<string,string> choices=new Dictionary<string,string>();
 void Awake(){new Harmony("local.wk.world").Patch(AccessTools.Method(typeof(TextMeshPro),"OnPreRenderObject"),prefix:new HarmonyMethod(typeof(Cyrillic),"Prepare"));
 foreach(string pair in new[]{"m3x6=Pixel","Chicago=Pixel","Ticketing=Consolas","monoclefixed=Courier New","Oswald=Oswald","Dank=Impact","Smart=Pixel","Other=Arial"}){
 var p=pair.Split('=');
 choices[p[0]]=Config.Bind("Fonts",p[0],p[1],"Windows font family or Pixel").Value;
 }
 new Harmony("local.wk.cyrillic").Patch(AccessTools.Method(typeof(TextMeshProUGUI),"OnPreRenderCanvas"),prefix:new HarmonyMethod(typeof(Cyrillic),"Prepare"));
 }
 static TMP_FontAsset Pixel(){
 var dir=Path.Combine(Paths.PluginPath,"Laimusp-WhiteKnuckleRU");
 var tex=new Texture2D(2,2);
 tex.LoadImage(File.ReadAllBytes(Path.Combine(dir,"pixcyr_atlas.png")));
 tex.filterMode=FilterMode.Point;
 var a=ScriptableObject.CreateInstance<TMP_FontAsset>();
 a.atlasTextures=new[]{tex};
 a.material=new Material(Shader.Find("TextMeshPro/Bitmap"));
 a.material.mainTexture=tex;
 a.faceInfo=new FaceInfo{familyName="Pixel",styleName="Regular",pointSize=32,scale=1,lineHeight=32,ascentLine=24,capLine=22,meanLine=16,descentLine=-8};
 Traverse.Create(a).Field("m_Version").SetValue("1.1.0");
 Traverse.Create(a).Field("m_AtlasWidth").SetValue(tex.width);
 Traverse.Create(a).Field("m_AtlasHeight").SetValue(tex.height);
 foreach(var row in File.ReadAllLines(Path.Combine(dir,"pixcyr.meta"))){
 if(row.StartsWith("META")||row.Length==0)continue;
 var v=System.Array.ConvertAll(row.Split(' '),int.Parse);
 var glyph=new Glyph((uint)v[0],new GlyphMetrics(v[4],32,0,24,v[1]),new GlyphRect(v[2],tex.height-v[3]-32,v[4],32),1,0);
 a.glyphTable.Add(glyph);a.characterTable.Add(new TMP_Character((uint)v[0],a,glyph));
 }
 a.ReadFontAssetDefinition();return a;
 }
 static void Prepare(TMP_Text __instance){
 var f=__instance.font;
  if(!f)return;
 var t=__instance;
 bool load=t.name.StartsWith("Load Title");
 bool menu=(f.name.StartsWith("Oswald")||f.name.StartsWith("WKRU")) && System.Text.RegularExpressions.Regex.IsMatch(t.text??"","^(ИГРАТЬ|ЖУРНАЛ|КОСМЕТИКА|ОПЦИИ|ВЫХОД)$");
 if(menu || load){
 if(t.enableAutoSizing)t.enableAutoSizing=false;
 float size=t.rectTransform.rect.height*(menu?0.70f:0.73f);
 size=menu?t.rectTransform.rect.height*0.52f:Mathf.Min(size,t.rectTransform.rect.width/8.6f);
 if(size>0 && Mathf.Abs(t.fontSize-size)>0.01f)t.fontSize=size;
 }
 if(f.name.StartsWith("WKRU"))return;
 var key="Other";
 foreach(var k in choices.Keys)if(f.name.StartsWith(k)){key=k;break;}
 string family=load?"Pixel":choices[key];
 TMP_FontAsset ru;
 if(!fonts.TryGetValue(family,out ru)||!ru){
 try{
 ru=family=="Pixel"?Pixel():family=="Oswald"?TMP_FontAsset.CreateFontAsset(Path.Combine(Paths.PluginPath,"Laimusp-WhiteKnuckleRU/Oswald.ttf"),0,64,7,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,1024,1024):TMP_FontAsset.CreateFontAsset(family,"Regular",48);
 if(ru && family!="Pixel" && !ru.TryAddCharacters("АБВГДЕЁЖЗИЙКЛМНОПРСТУФХЦЧШЩЪЫЬЭЮЯабвгдеёжзийклмнопрстуфхцчшщъыьэюя"))ru=null;
 }catch(System.Exception e){Debug.LogWarning(e);ru=null;}
 if(!ru)ru=TMP_FontAsset.CreateFontAsset("Arial","Regular",48);
 if(!ru)return;
 ru.name="WKRU "+family; fonts[family]=ru;
 Object.DontDestroyOnLoad(ru);
 Debug.Log("WKRU "+family+" "+ru.faceInfo.familyName);
 }
  if(load||menu){
 Debug.Log("WK size "+t.text+" "+t.fontSize+" "+t.rectTransform.rect+" "+family);
 t.font=ru;t.fontSharedMaterial=ru.material;return;
 }
 if(f.fallbackFontAssetTable==null)f.fallbackFontAssetTable=new List<TMP_FontAsset>();
 if(!f.fallbackFontAssetTable.Contains(ru))f.fallbackFontAssetTable.Insert(0,ru);
 }
}

