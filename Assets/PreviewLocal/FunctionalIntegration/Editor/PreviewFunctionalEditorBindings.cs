using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;
using ConRoi.PreviewLocal.FunctionalIntegration;

namespace ConRoi.PreviewLocal
{
    [InitializeOnLoad] public static class PreviewFunctionalEditorBindings
    {
        static PreviewFunctionalEditorBindings()
        {
            EditorApplication.playModeStateChanged+=State;
        }
        static void State(PlayModeStateChange state)
        {
            if(state!=PlayModeStateChange.ExitingEditMode ||
                SceneManager.GetActiveScene().path!=PreviewLocalEditor.ScenePath ||
                !UnityEngine.Object.FindAnyObjectByType<ConRoi.Investigation.InvestigationSessionBinding>())return;
            string key="functional_v1_"+Guid.NewGuid().ToString("N");
            SessionState.SetString("PreviewLocal.RouteProfile",key);
            SessionState.SetString("PreviewFunctional.FreshProfile",key);
        }
    }
}
