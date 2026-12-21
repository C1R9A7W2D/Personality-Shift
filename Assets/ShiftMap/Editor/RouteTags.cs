using UnityEditor;
[InitializeOnLoad]
static class RouteTags {
 static RouteTags(){ EditorApplication.delayCall += Install; }
 [MenuItem("Tools/Shift Map/Install Tags")]
 static void Install(){
  var settings=new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
  var tags=settings.FindProperty("tags");
  foreach(string name in new[]{"PS_Table","PS_Rubble","PS_Air","PS_Wall","PS_Door","PS_Low","PS_Person","PS_Crowd","PS_Fire","PS_Pit","PS_Chasm","PS_Finish"}){
   bool found=false;
   for(int i=0;i<tags.arraySize;i++) found |= tags.GetArrayElementAtIndex(i).stringValue==name;
   if(!found){int i=tags.arraySize; tags.InsertArrayElementAtIndex(i); tags.GetArrayElementAtIndex(i).stringValue=name;}
  }
  settings.ApplyModifiedProperties();
 }
}
