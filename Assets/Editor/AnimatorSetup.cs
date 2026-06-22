#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class AnimatorSetup
{
    [MenuItem("Tools/Fix Animator Controller")]
    static void FixController()
    {
        const string path = "Assets/Prefabs/NuevoPlayerControler.controller";
        var controller = AssetDatabase.LoadAssetAtPath<AnimatorController>(path);
        if (controller == null)
        {
            Debug.LogError("[AnimatorSetup] No se encontró el controller en: " + path);
            return;
        }

        // Limpiar parámetros anteriores y agregar Speed
        controller.parameters = System.Array.Empty<AnimatorControllerParameter>();
        controller.AddParameter("Speed", AnimatorControllerParameterType.Float);

        var sm = controller.layers[0].stateMachine;

        // Encontrar estados
        AnimatorState stateIdle = null, stateWalk = null;
        foreach (var cs in sm.states)
        {
            if (cs.state.name == "Iddle")   stateIdle = cs.state;
            if (cs.state.name == "Walking") stateWalk = cs.state;
        }

        if (stateIdle == null || stateWalk == null)
        {
            Debug.LogError("[AnimatorSetup] No se encontraron los estados Iddle/Walking.");
            return;
        }

        // Limpiar transiciones existentes
        stateIdle.transitions = System.Array.Empty<AnimatorStateTransition>();
        stateWalk.transitions = System.Array.Empty<AnimatorStateTransition>();

        // Idle → Walking: Speed > 0.15
        var t1 = stateIdle.AddTransition(stateWalk);
        t1.hasExitTime = false;
        t1.duration    = 0.1f;
        t1.AddCondition(AnimatorConditionMode.Greater, 0.15f, "Speed");

        // Walking → Idle: Speed < 0.15
        var t2 = stateWalk.AddTransition(stateIdle);
        t2.hasExitTime = false;
        t2.duration    = 0.1f;
        t2.AddCondition(AnimatorConditionMode.Less, 0.15f, "Speed");

        EditorUtility.SetDirty(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("[AnimatorSetup] Controller arreglado: parámetro Speed + transiciones Iddle<->Walking.");
    }
}
#endif
