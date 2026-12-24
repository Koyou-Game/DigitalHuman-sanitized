using UnityEngine;
using UnityEditor;
using Scenes.Games.Components;

[CustomEditor(typeof(EmotionView))]
public class EmotionViewEditor : Editor
{
    [MenuItem("CONTEXT/EmotionView/Copy BlendShapes From Main")]
    private static void CopyBlendShapesFromMain(MenuCommand command)
    {
        EmotionView emotionView = (EmotionView)command.context;
        if (emotionView == null) return;

        // Find the Main object in scene
        var mainObject = GameObject.Find("Main");
        if (mainObject == null)
        {
            Debug.LogError("Cannot find 'Main' object in scene!");
            return;
        }

        var skinnedMeshRenderer = mainObject.GetComponent<SkinnedMeshRenderer>();
        if (skinnedMeshRenderer == null)
        {
            Debug.LogError("No SkinnedMeshRenderer found on Main object!");
            return;
        }

        // Create undo operation
        Undo.RecordObject(emotionView, "Copy BlendShapes From Main");

        // Copy all blend shape values
        emotionView.SmileRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SmileRight"));
        emotionView.SmileLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SmileLeft"));
        emotionView.SmileTeeth = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SmileTeeth"));
        emotionView.OpenMouth = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("OpenMouth"));
        emotionView.SadLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SadLeft"));
        emotionView.SadRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SadRight"));
        emotionView.WinkLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("WinkLeft"));
        emotionView.WinkRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("WinkRight"));
        emotionView.LidLowLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("LidLowLeft"));
        emotionView.LidLowRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("LidLowRight"));
        emotionView.RaiseBrowLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("RaiseBrowLeft"));
        emotionView.RaiseBrowRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("RaiseBrowRight"));
        emotionView.SadBrowLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SadBrowLeft"));
        emotionView.SadBrowRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("SadBrowRight"));
        emotionView.AngryBrowRight = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("AngryBrowRight"));
        emotionView.AngryBrowLeft = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("AngryBrowLeft"));
        emotionView.MouthPuff = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("MouthPuff"));
        emotionView.Aaa = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Aaa"));
        emotionView.Eee = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Eee"));
        emotionView.Iii = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Iii"));
        emotionView.Ooo = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Ooo"));
        emotionView.Uuu = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Uuu"));
        emotionView.Nnn = skinnedMeshRenderer.GetBlendShapeWeight(skinnedMeshRenderer.sharedMesh.GetBlendShapeIndex("Nnn"));

        // Mark the object as dirty to ensure Unity saves the changes
        EditorUtility.SetDirty(emotionView);
    }
} 