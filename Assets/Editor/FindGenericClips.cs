using System.Linq;
using UnityEditor;
using UnityEngine;

public static class FindGenericClips
{
    [MenuItem("Tools/Find Generic Clips")]
    private static void Find()
    {
        bool found = false;
        var animators = Object.FindObjectsByType<Animator>(FindObjectsInactive.Include);

        foreach (Animator animator in animators)
        {
            if (!animator.isHuman || animator.runtimeAnimatorController == null) continue;

            foreach (AnimationClip clip in animator.runtimeAnimatorController.animationClips.Distinct())
            {
                int boneCurves = AnimationUtility.GetCurveBindings(clip)
                    .Count(b => b.type == typeof(Transform) && b.path.Contains("mixamorig"));

                if (clip.isHumanMotion && boneCurves == 0) continue;

                found = true;
                Debug.Log($"[{animator.name}] {clip.name} | humanoid={clip.isHumanMotion} | curve xương={boneCurves} | {AssetDatabase.GetAssetPath(clip)}", clip);
            }
        }

        if (!found) Debug.Log("Không tìm thấy clip lỗi");
    }
}
