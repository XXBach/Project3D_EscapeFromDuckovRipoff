# Finger bones and grip poses

The standard humanoid (32 bones) has, per hand, a thumb (`HandThumb1-3`) and one mitten finger (`HandMiddle1-2`). The finger layer of this pack uses the standard skeleton plus Mixamo-style finger bones, 52 bones in all. Every standard bone keeps its name, head position and rest orientation, so body clips play unchanged on both skeletons. The bones added per hand (`Left`/`Right` prefix):

`HandIndex1`, `HandIndex2`, `HandIndex3`, `HandMiddle3`, `HandRing1`, `HandRing2`, `HandRing3`, `HandPinky1`, `HandPinky2`, `HandPinky3`

Chains: `Hand > HandIndex1 > HandIndex2 > HandIndex3`, the same for Middle (whose 1 and 2 are the standard bones), Ring and Pinky; `Hand > HandThumb1 > HandThumb2 > HandThumb3`. The only change to a standard bone is `HandMiddle2`'s tail, which now ends where `HandMiddle3` starts (a bone's length does not change how a clip plays).

## Rest pose

T-pose, 1.8 m figure, the same as the standard skeleton: the hands point straight out along the arms, palms down, thumbs forward. Positions are in metres in the armature's space, in two axis conventions: Blender (Z up, the figure faces -Y, its left is +X) and glTF (Y up, the figure faces +Z, its left is +X).

Bone axes (every finger and thumb bone, both hands, as written in the GLB and FBX): local **+Y runs along the bone** from head to tail; at rest the fingers' local **+Z points up** (out of the back of the hand) and local X completes a right-handed frame (on the left hand +X points forward, toward the thumb; on the right hand +X points backward, toward the little finger). This is the same roll as the standard `HandMiddle1`/`HandMiddle2` bones. The thumb bones keep the standard skeleton's own rest turn (given below).

Curling a finger (closing it toward the palm) is a turn about the bone's local X axis. For example a 30 degree curl of the first index joint, as a local rotation (quaternion w, x, y, z): left `(0.9659, -0.2586, -0.0103, -0.0000)`, right `(0.9659, -0.2586, 0.0103, 0.0000)`.

| Bone | Parent | Head (Blender) | Tail (Blender) | Head (glTF) | Rest turn in the GLB (x, y, z, w; relative to the parent) | Standard |
|---|---|---|---|---|---|---|
| LeftHand | LeftForeArm | (0.715, 0.000, 1.440) | (0.746, 0.000, 1.440) | (0.715, 1.440, -0.000) | (-0.0000, 0.0000, -0.0000, 1.0000) | yes |
| LeftHandIndex1 | LeftHand | (0.795, -0.024, 1.438) | (0.843, -0.026, 1.438) | (0.795, 1.438, 0.024) | (0.0000, -0.0000, -0.0200, 0.9998) | added |
| LeftHandIndex2 | LeftHandIndex1 | (0.843, -0.026, 1.438) | (0.873, -0.027, 1.438) | (0.843, 1.438, 0.026) | (-0.0000, -0.0000, 0.0000, 1.0000) | added |
| LeftHandIndex3 | LeftHandIndex2 | (0.873, -0.027, 1.438) | (0.897, -0.028, 1.438) | (0.873, 1.438, 0.027) | (0.0000, 0.0000, -0.0000, 1.0000) | added |
| LeftHandMiddle1 | LeftHand | (0.800, 0.000, 1.440) | (0.855, 0.000, 1.440) | (0.800, 1.440, -0.000) | (-0.0000, -0.0000, 0.0000, 1.0000) | yes |
| LeftHandMiddle2 | LeftHandMiddle1 | (0.855, 0.000, 1.440) | (0.888, 0.000, 1.440) | (0.855, 1.440, -0.000) | (0.0000, 0.0000, -0.0000, 1.0000) | yes |
| LeftHandMiddle3 | LeftHandMiddle2 | (0.888, 0.000, 1.440) | (0.914, 0.000, 1.440) | (0.888, 1.440, -0.000) | (-0.0000, -0.0000, 0.0000, 1.0000) | added |
| LeftHandRing1 | LeftHand | (0.797, 0.021, 1.438) | (0.847, 0.022, 1.438) | (0.797, 1.438, -0.021) | (-0.0000, -0.0000, 0.0150, 0.9999) | added |
| LeftHandRing2 | LeftHandRing1 | (0.847, 0.022, 1.438) | (0.878, 0.023, 1.438) | (0.847, 1.438, -0.022) | (0.0000, 0.0000, -0.0000, 1.0000) | added |
| LeftHandRing3 | LeftHandRing2 | (0.878, 0.023, 1.438) | (0.902, 0.024, 1.438) | (0.878, 1.438, -0.023) | (-0.0000, 0.0000, 0.0000, 1.0000) | added |
| LeftHandPinky1 | LeftHand | (0.790, 0.040, 1.435) | (0.830, 0.043, 1.435) | (0.790, 1.435, -0.040) | (-0.0000, -0.0000, 0.0399, 0.9992) | added |
| LeftHandPinky2 | LeftHandPinky1 | (0.830, 0.043, 1.435) | (0.854, 0.045, 1.435) | (0.830, 1.435, -0.043) | (0.0000, -0.0000, -0.0000, 1.0000) | added |
| LeftHandPinky3 | LeftHandPinky2 | (0.854, 0.045, 1.435) | (0.874, 0.047, 1.435) | (0.854, 1.435, -0.045) | (0.0000, 0.0000, -0.0000, 1.0000) | added |
| LeftHandThumb1 | LeftHand | (0.735, -0.022, 1.432) | (0.768, -0.058, 1.428) | (0.735, 1.432, 0.022) | (-0.0792, -0.0792, -0.3962, 0.9113) | yes |
| LeftHandThumb2 | LeftHandThumb1 | (0.768, -0.058, 1.428) | (0.792, -0.082, 1.426) | (0.768, 1.428, 0.058) | (0.0150, 0.0322, 0.0193, 0.9992) | yes |
| LeftHandThumb3 | LeftHandThumb2 | (0.792, -0.082, 1.426) | (0.818, -0.104, 1.424) | (0.792, 1.426, 0.082) | (0.0004, -0.0063, 0.0368, 0.9993) | yes |
| RightHand | RightForeArm | (-0.715, 0.000, 1.440) | (-0.746, 0.000, 1.440) | (-0.715, 1.440, -0.000) | (-0.0000, -0.0000, 0.0000, 1.0000) | yes |
| RightHandIndex1 | RightHand | (-0.795, -0.024, 1.438) | (-0.843, -0.026, 1.438) | (-0.795, 1.438, 0.024) | (0.0000, 0.0000, 0.0200, 0.9998) | added |
| RightHandIndex2 | RightHandIndex1 | (-0.843, -0.026, 1.438) | (-0.873, -0.027, 1.438) | (-0.843, 1.438, 0.026) | (-0.0000, 0.0000, -0.0000, 1.0000) | added |
| RightHandIndex3 | RightHandIndex2 | (-0.873, -0.027, 1.438) | (-0.897, -0.028, 1.438) | (-0.873, 1.438, 0.027) | (0.0000, 0.0000, 0.0000, 1.0000) | added |
| RightHandMiddle1 | RightHand | (-0.800, 0.000, 1.440) | (-0.855, 0.000, 1.440) | (-0.800, 1.440, -0.000) | (-0.0000, 0.0000, -0.0000, 1.0000) | yes |
| RightHandMiddle2 | RightHandMiddle1 | (-0.855, 0.000, 1.440) | (-0.888, 0.000, 1.440) | (-0.855, 1.440, -0.000) | (0.0000, -0.0000, 0.0000, 1.0000) | yes |
| RightHandMiddle3 | RightHandMiddle2 | (-0.888, 0.000, 1.440) | (-0.914, 0.000, 1.440) | (-0.888, 1.440, -0.000) | (-0.0000, 0.0000, -0.0000, 1.0000) | added |
| RightHandRing1 | RightHand | (-0.797, 0.021, 1.438) | (-0.847, 0.022, 1.438) | (-0.797, 1.438, -0.021) | (0.0000, 0.0000, -0.0150, 0.9999) | added |
| RightHandRing2 | RightHandRing1 | (-0.847, 0.022, 1.438) | (-0.878, 0.023, 1.438) | (-0.847, 1.438, -0.022) | (-0.0000, -0.0000, 0.0000, 1.0000) | added |
| RightHandRing3 | RightHandRing2 | (-0.878, 0.023, 1.438) | (-0.902, 0.024, 1.438) | (-0.878, 1.438, -0.023) | (-0.0000, -0.0000, -0.0000, 1.0000) | added |
| RightHandPinky1 | RightHand | (-0.790, 0.040, 1.435) | (-0.830, 0.043, 1.435) | (-0.790, 1.435, -0.040) | (-0.0000, 0.0000, -0.0399, 0.9992) | added |
| RightHandPinky2 | RightHandPinky1 | (-0.830, 0.043, 1.435) | (-0.854, 0.045, 1.435) | (-0.830, 1.435, -0.043) | (0.0000, 0.0000, 0.0000, 1.0000) | added |
| RightHandPinky3 | RightHandPinky2 | (-0.854, 0.045, 1.435) | (-0.874, 0.047, 1.435) | (-0.854, 1.435, -0.045) | (0.0000, -0.0000, 0.0000, 1.0000) | added |
| RightHandThumb1 | RightHand | (-0.735, -0.022, 1.432) | (-0.768, -0.058, 1.428) | (-0.735, 1.432, 0.022) | (-0.0792, 0.0792, 0.3962, 0.9113) | yes |
| RightHandThumb2 | RightHandThumb1 | (-0.768, -0.058, 1.428) | (-0.792, -0.082, 1.426) | (-0.768, 1.428, 0.058) | (0.0150, -0.0322, -0.0193, 0.9992) | yes |
| RightHandThumb3 | RightHandThumb2 | (-0.792, -0.082, 1.426) | (-0.818, -0.104, 1.424) | (-0.792, 1.426, 0.082) | (0.0004, 0.0063, -0.0368, 0.9993) | yes |

For a character that isn't 1.8 m, scale the positions with the hand: what has to match is the names, the parent chains and the bone axes (local +Y along the finger, +Z out of the back of the hand at rest). Then the finger tracks retarget like the rest of the skeleton.

## Grip poses

Angles in degrees for each finger: spread (toward the thumb), then the curl of joints 1, 2 and 3. Thumb: opposition (down under the palm), adduction (toward the index finger), then the curl of joints 2 and 3. Each grip is in `fingers/grips/` as a clip with finger tracks only (one frame), so it can be laid over any clip; the "Grip" clips set both hands.

| Pose | Index | Middle | Ring | Pinky | Thumb |
|---|---|---|---|---|---|
| Relaxed | 2, 14, 18, 10 | 0, 18, 22, 12 | -2, 22, 24, 14 | -5, 26, 26, 16 | 18, 8, 10, 10 |
| Fist | 0, 88, 100, 70 | 0, 92, 100, 70 | 0, 95, 100, 70 | -2, 98, 95, 70 | 45, 30, 35, 40 |
| Pistol | 6, 30, 55, 35 | 0, 78, 88, 60 | -2, 82, 88, 62 | -5, 86, 86, 60 | 52, 20, 4, 6 |
| Rifle | 6, 26, 52, 32 | 0, 74, 86, 58 | -2, 80, 86, 60 | -5, 84, 84, 60 | 50, 26, 8, 8 |
| Pistol Support | 4, 58, 62, 40 | 0, 62, 66, 44 | -2, 66, 68, 46 | -5, 70, 70, 48 | 30, 10, 4, 4 |
| Rifle Support | 4, 44, 56, 36 | 0, 48, 60, 40 | -2, 52, 62, 42 | -5, 56, 64, 44 | 40, 14, 10, 10 |
| Magazine | 2, 55, 60, 40 | 0, 60, 64, 44 | -2, 64, 66, 46 | -4, 68, 68, 48 | 46, 22, 16, 14 |

| Clip | Sets |
|---|---|
| Fingers R Relaxed / Fingers L Relaxed | one hand, open and relaxed |
| Fingers R Fist / Fingers L Fist | one hand, a closed fist |
| Fingers R Pistol | right hand on a pistol: one-handed, or the firing hand of a two-handed grip; index on the trigger |
| Fingers R Rifle | right hand on the rifle's grip, index on the trigger |
| Fingers L Pistol Support | left hand wrapped over the right on a pistol, thumb forward |
| Fingers L Rifle Support | left hand under the rifle's handguard |
| Fingers L Magazine | left hand holding a magazine |
| Grip Relaxed, Grip Fist | both hands |
| Grip Pistol One Hand | right: Pistol; left: Relaxed |
| Grip Pistol Two Hands | right: Pistol; left: Pistol Support |
| Grip Rifle | right: Rifle; left: Rifle Support |

## Using the finger layer

- `fingers/Mannequin_Fingers.glb` has every body clip again with finger tracks (the grips follow the weapon: the firing grip while a weapon is in the right hand, the support grip while the left hand holds it, a magazine grip in the reloads, a fist for the grenade), plus the grip clips. Use these on a rig with finger bones.

- Or keep the 32-bone clips and lay a grip clip over them on a second layer that only touches the finger bones (Godot: an AnimationTree Blend2 with a filter on the finger bones; Unity: an Avatar Mask; Unreal: Layered blend per bone from `LeftHand`/`RightHand`). clips.json lists, for each clip, which grip each hand uses from which frame.

- On a rig without finger bones, finger tracks are ignored (the standard `HandThumb` and `HandMiddle` tracks still curl the mitten hand).
