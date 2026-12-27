using MGSC;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.EventSystems;
using static MGSC.CorpseInspectWindow;

namespace QM_RecycleHotKey.Patches
{
    /// <summary>
    /// Update() hook for hotkeys, and processes the amputate and recycle hotkeys.
    /// </summary>
    public class CorpseInspectWindow_Hook : MonoBehaviour
    {
        public CorpseInspectWindow CorpseInspectWindow { get; set; }


        public void Update()
        {
            CorpseUpdate(CorpseInspectWindow);
        }

        public static void CorpseUpdate(CorpseInspectWindow __instance)
        {
            try
            {
                if (!Input.anyKeyDown || Input.GetKey(KeyCode.Mouse0)) return;

                //Store the starting page so we can return to it if needed.
                ActiveCorpseScreenPage startingPage = __instance._currentPage;
                bool runRecycle = false;   //Will invoke the recycle functionality
                bool runAmputate = false;  //Will invoke the amputate functionality

                if (InputHelper.GetKeyDown(Plugin.Config.TakeAndRecyclePage))
                {
                    runRecycle = true;

                    //Take the items
                    __instance.SetActivePage(ActiveCorpseScreenPage.Backpack);

                    if (__instance._takeAllButton.isActiveAndEnabled)
                    {
                        //The take all button checks the left button click, unlike the other click methods.
                        __instance._takeAllButton.OnPointerClick(
                            new PointerEventData(EventSystem.current)
                            {
                                button = PointerEventData.InputButton.Left
                            });
                    }
                }
                else if (InputHelper.GetKeyDown(Plugin.Config.RecycleCurrentPageKey))
                {
                    runRecycle = true;
                }
                else if (InputHelper.GetKeyDown(Plugin.Config.AmputateKey))
                {
                    runAmputate = true;
                }

                if (runRecycle && Plugin.Config.RecycleAlsoAmputates)
                {
                    runAmputate = true;
                }
                if (runRecycle == false && runAmputate == false)
                {
                    return;
                }

                if (runRecycle)
                {
                    __instance.SetActivePage(ActiveCorpseScreenPage.Backpack);
                    __instance.DisassemblyButtonClick(null, default);
                }

                if (runAmputate)
                {
                    __instance.SetActivePage(ActiveCorpseScreenPage.BodyParts);
                    __instance.DisassemblyButtonClick(null, default);
                }

                ForceChangePage(__instance, startingPage);
            }
            catch (Exception ex)
            {
                Plugin.Logger.LogError(ex);
            }
        }

        /// <summary>
        /// Forces a page change to the specified page.
        /// </summary>
        /// <param name="__instance">The instance of the CorpseInspectWindow.</param>
        /// <param name="targetPage">The page to switch to.</param>
        private static void ForceChangePage(CorpseInspectWindow __instance, ActiveCorpseScreenPage targetPage)
        {
            if (__instance._currentPage == targetPage) return;

            if(__instance._currentPage == ActiveCorpseScreenPage.Backpack)
            {
                __instance._bodyPartsButton.Select(true);
            }
            else
            {
                __instance._itemsButton.Select(true);
            }
        }
    }
}
