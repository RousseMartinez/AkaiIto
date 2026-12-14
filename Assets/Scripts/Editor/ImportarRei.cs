using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

[InitializeOnLoad]
static class ControladorRei
{
    static ControladorRei() => EditorApplication.delayCall += Preparar;

    [MenuItem("Akai Ito/Preparar animaciones de Yuki y Rei")]
    public static void Preparar()
    {
        Crear("ReiPersecucion", "SlowRun", "Corriendo");
        Crear("YukiLocomocion", "Walking", "Caminando");
        AssetDatabase.SaveAssets();
    }

    static void Crear(string nombre, string movimiento, string parametro)
    {
        string ruta = "Assets/Resources/" + nombre + ".controller";
        if (AssetDatabase.LoadAssetAtPath<AnimatorController>(ruta)) return;
        var reposo = Cargar("Idle");
        var carrera = Cargar(movimiento);
        if (!reposo || !carrera) return;

        var controlador = AnimatorController.CreateAnimatorControllerAtPath(ruta);
        controlador.AddParameter(parametro, AnimatorControllerParameterType.Bool);
        var estados = controlador.layers[0].stateMachine;
        var quieta = estados.AddState("Reposo");
        var corre = estados.AddState("Carrera");
        quieta.motion = reposo;
        corre.motion = carrera;
        estados.defaultState = quieta;
        Transicion(quieta, corre, AnimatorConditionMode.If, parametro);
        Transicion(corre, quieta, AnimatorConditionMode.IfNot, parametro);
    }

    static AnimationClip Cargar(string nombre) =>
        AssetDatabase.LoadAllAssetsAtPath("Assets/Resources/Animations/" + nombre + ".fbx")
            .OfType<AnimationClip>().FirstOrDefault(clip => !clip.name.StartsWith("__"));

    static void Transicion(AnimatorState origen, AnimatorState destino, AnimatorConditionMode modo, string parametro)
    {
        var transicion = origen.AddTransition(destino);
        transicion.hasExitTime = false;
        transicion.duration = .12f;
        transicion.AddCondition(modo, 0, parametro);
    }
}

sealed class ImportarRei : UnityEditor.AssetPostprocessor
{
    public override uint GetVersion() => 2;

    void OnPreprocessModel()
    {
        var importer = (UnityEditor.ModelImporter)assetImporter;
        bool clip = assetPath.StartsWith("Assets/Resources/Animations/");
        bool personaje = assetPath == "Assets/Models/Rei.fbx" || assetPath == "Assets/Models/Yuki.fbx";
        if (!clip && !personaje) return;
        importer.animationType = clip || personaje ? UnityEditor.ModelImporterAnimationType.Human :
            UnityEditor.ModelImporterAnimationType.None;
        importer.importAnimation = clip;
        importer.preserveHierarchy = true;
        if (!clip && !personaje) return;
        importer.avatarSetup = UnityEditor.ModelImporterAvatarSetup.CreateFromThisModel;
        var datos = importer.humanDescription;
        datos.human = Huesos(clip);
        importer.humanDescription = datos;
        if (clip)
        {
            var clips = importer.defaultClipAnimations;
            foreach (var toma in clips)
            {
                toma.loopTime = true;
                toma.loopPose = true;
                toma.lockRootPositionXZ = true;
                toma.lockRootHeightY = true;
                toma.lockRootRotation = true;
            }
            if (clips.Length > 0) importer.clipAnimations = clips;
        }
    }

    static HumanBone[] Huesos(bool mixamo)
    {
        var nombres = new (string humano, string vroid, string fbx)[] {
            ("Hips","J_Bip_C_Hips","Hips"), ("Spine","J_Bip_C_Spine","Spine"),
            ("Chest","J_Bip_C_Chest","Spine1"), ("UpperChest","J_Bip_C_UpperChest","Spine2"),
            ("Neck","J_Bip_C_Neck","Neck"), ("Head","J_Bip_C_Head","Head"),
            ("LeftShoulder","J_Bip_L_Shoulder","LeftShoulder"), ("RightShoulder","J_Bip_R_Shoulder","RightShoulder"),
            ("LeftUpperArm","J_Bip_L_UpperArm","LeftArm"), ("RightUpperArm","J_Bip_R_UpperArm","RightArm"),
            ("LeftLowerArm","J_Bip_L_LowerArm","LeftForeArm"), ("RightLowerArm","J_Bip_R_LowerArm","RightForeArm"),
            ("LeftHand","J_Bip_L_Hand","LeftHand"), ("RightHand","J_Bip_R_Hand","RightHand"),
            ("LeftUpperLeg","J_Bip_L_UpperLeg","LeftUpLeg"), ("RightUpperLeg","J_Bip_R_UpperLeg","RightUpLeg"),
            ("LeftLowerLeg","J_Bip_L_LowerLeg","LeftLeg"), ("RightLowerLeg","J_Bip_R_LowerLeg","RightLeg"),
            ("LeftFoot","J_Bip_L_Foot","LeftFoot"), ("RightFoot","J_Bip_R_Foot","RightFoot"),
            ("LeftToes","J_Bip_L_ToeBase","LeftToeBase"), ("RightToes","J_Bip_R_ToeBase","RightToeBase")
        };
        return Array.ConvertAll(nombres, fila => new HumanBone {
            humanName = fila.humano, boneName = mixamo ? fila.fbx : fila.vroid,
            limit = new HumanLimit { useDefaultValues = true }
        });
    }
}
