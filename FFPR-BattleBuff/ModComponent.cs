using BepInEx.Logging;
using Last.Battle;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;

namespace TemplateProject
{
    public sealed class ModComponent : MonoBehaviour
    {
        public static ModComponent Instance { get; private set; }
        public static ManualLogSource Log { get; private set; }
        public static Configuration Config { get; set; }
        static BattlePlugManager plugManager = null;
        private Boolean _isDisabled;
        public ModComponent(IntPtr ptr) : base(ptr)
        {
        }
        public void Awake()
        {
            Log = BepInEx.Logging.Logger.CreateLogSource("TemplateProject");
            try
            {
                Instance = this;
                Config = new Configuration(EntryPoint.Instance.Config); //important to use the Plugin class's config here
                //if you make your own, ConfigManager can't access it
                Log.LogMessage((object)$"[{nameof(ModComponent)}].{nameof(Awake)}: Processed successfully.");
            }
            catch (Exception ex)
            {
                _isDisabled = true;
                Log.LogError((object)$"[{nameof(ModComponent)}].{nameof(Awake)}(): {ex}");
                throw;
            }

        }
        public void Update()
        {
            try
            {
                if (_isDisabled)
                {
                    return;
                }
                if (plugManager == null)
                {
                    plugManager = BattlePlugManager.Instance();
                    return;
                }
                if (plugManager.IsBattle())
                {
                    if (InputManager.GetKeyUp(KeyCode.F11))
                    {
                        for (int i = 0; i < 6; i++)
                        {
                            if (plugManager.EventCommand.GetPlayerData(i) != null)
                            {
                                // returns null on 3 or 5 depending on Galuf vs Krile
                                plugManager.EventCommand.AddConditionByPlayer(i, 23); // Haste
                                plugManager.EventCommand.AddConditionByPlayer(i, 24); // Protect
                                plugManager.EventCommand.AddConditionByPlayer(i, 25); // Shell
                                plugManager.EventCommand.AddConditionByPlayer(i, 26); // Reflect

                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                _isDisabled = true;
                Log.LogError((object)$"[{nameof(ModComponent)}].{nameof(Update)}(): {ex}");
                throw;
            }

        }
    }
}
