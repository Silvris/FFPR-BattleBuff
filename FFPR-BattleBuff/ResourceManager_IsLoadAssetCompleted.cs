using HarmonyLib;
using Last.Management;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TemplateProject
{
    //format for patching functions used by the game
    //https://harmony.pardeike.net/articles/intro.html
    //HarmonyPatch takes the type of the class (typeof(ResourceManager)) and then the name of the function "IsLoadAssetCompleted" or nameof(ResourceManager.IsLoadAssetCompleted)
    [HarmonyPatch(typeof(ResourceManager),nameof(ResourceManager.IsLoadAssetCompleted))]
    public sealed class ResourceManager_IsLoadAssetCompleted
    {
        //Postfix runs after the function, can be used to change results
        public static void Postfix(string addressName, ResourceManager __instance, bool __result)
        {
            //__result is the result of the function, __instance is the ResourceManager that is calling the non-static function
            //preceding these are the function arguments
            ModComponent.Log.LogInfo("IsLoadAssetCompleted");
        }
    }
}
