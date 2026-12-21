ROOM 3D SHOOTER ANIMATIONS: PISTOL & RIFLE
==========================================

38 hand-keyed animation clips for third-person shooters, plus 13 "(moving)" versions with root
motion: pistol and rifle idles, aiming, aimed walks forward, back and to both sides, jogging and a
rifle sprint, single shots, rapid pistol fire and full-auto rifle fire with clear recoil, reloads,
drawing and holstering, crouching idles, aims and walks, hits and deaths, switching between the two
weapons, a grenade throw and peeking out from cover to both sides. 30 frames a second, on the
standard humanoid skeleton of the Room 3D premade characters and the Low-Poly Characters pack.

With them: a low-poly pistol and rifle (GLB and FBX) with named points for the hands, the muzzle
and the shell ejection; Room 3D particle effects for muzzle flashes, barrel smoke and ejected
shells; and a finger layer: grip poses for rigs with full finger bones, and every clip again with
finger tracks.

The hands are keyed onto the weapon: with the weapon attached to the right hand as described below,
the left hand stays on the weapon's Support point (within 2 cm; most clips exactly) wherever it
holds it. Clips of one weapon share their first pose: Pistol Aim Idle's for the pistol clips that
aim, Rifle Aim Idle's for the rifle's.

FILES

  glb/ShooterAnimations_Mannequin.glb    the Mannequin with every clip (Godot, Blender, web engines)
  fbx/<Clip>.fbx                         one clip a file, on the Mannequin (Unity, Unreal, others)
  clips.json                             every clip: length, loop, in place or moving, speed, event frame

THE SKELETON

32 bones with the Mixamo bone names without the "mixamorig:" prefix: Hips, Spine, Spine1, Spine2,
Neck, Head, LeftShoulder, LeftArm, LeftForeArm, LeftHand, LeftHandThumb1-3, LeftHandMiddle1-2,
LeftUpLeg, LeftLeg, LeftFoot, LeftToeBase and the same on the right. Rest pose: a T-pose, 1.8 m tall.
Hips is the root. Every Room 3D premade character and every Low-Poly Characters figure uses this
skeleton, so the clips play on all of them as they are. For other characters use your engine's
retargeting (Unity Humanoid, Godot BoneMap with the humanoid profile, Unreal IK Retargeter); the
names map one to one.

IN PLACE AND MOVING

Clips that travel come twice: "Push" stays in place, "Push (moving)" carries the travel in the
Hips bone (root motion). With the in-place clip, move the character at the speed listed below and
the planted feet (and holding hands) stay still on the ground (or on the ledge or rung). With the
moving clip, use your engine's root motion (Unity: Root Transform from the Hips; Godot: AnimationTree
root motion track on Hips). Clips in the air are in place: your controller does the jumping and
falling.

LOOPS

Looping clips end on the pose they start with. File formats don't carry a loop flag reliably, so
switch looping on in your engine for the clips marked "loop" (Godot: Loop Mode; Unity: Loop Time).

THE WEAPONS

  weapons/pistol.glb, .fbx    a compact pistol, 460 triangles
  weapons/rifle.glb, .fbx     a compact carbine, 852 triangles
Each is one mesh plus its magazine (a child mesh, so it can be hidden, dropped and swapped), with
named points (empty nodes): Grip (the right hand), Support (the left hand), Muzzle, ShellEject,
Magazine and Rack (the slide or bolt release), and on the rifle Stock. The origin is the Grip
point; the barrel points along +Z (the way the characters face), up is +Y.

ATTACHING THE WEAPONS

Attach the weapon's GLB (its root node) to a bone with this offset, in the bone's own space as the
GLB holds it (Y up, metres; rotation as a quaternion x, y, z, w). The Mannequin_<place>.glb files
in weapons/ have each one already attached.
  pistol in the hand       bone RightHand  position (-0.0200, 0.0450, -0.0270)
                                           rotation (-0.57206, 0.41563, 0.57206, 0.41563)
  rifle in the hand        bone RightHand  position (-0.0200, 0.0450, -0.0270)
                                           rotation (-0.57923, 0.40558, 0.57923, 0.40558)
  pistol in its holster    bone Hips       position (-0.2250, -0.0450, -0.0350)
                                           rotation (0.74805, -0.00000, 0.00000, 0.66365)
  rifle slung on the back  bone Spine2     position (-0.1700, -0.2700, -0.2150)
                                           rotation (-0.57148, 0.41643, 0.05279, 0.70513)
Where the effects go, in the RightHand bone's space while the weapon is in the hand (an effect
attached there with this offset fires along the barrel):
  Pistol  Muzzle      position (-0.1286, 0.1722, -0.0270)  rotation (-0.5721, 0.4156, 0.5721, 0.4156)
  Pistol  ShellEject  position (-0.0978, 0.0513, -0.0130)  rotation (-0.5721, 0.4156, 0.5721, 0.4156)
  Rifle   Muzzle      position (-0.2522, 0.4958, -0.0270)  rotation (-0.5792, 0.4056, 0.5792, 0.4056)
  Rifle   ShellEject  position (-0.0909, 0.0352, -0.0090)  rotation (-0.5792, 0.4056, 0.5792, 0.4056)

EVENTS

clips.json lists each clip's event frames: "fire" (start the muzzle flash, the shell and the shot),
"mag_out", "mag_in", "weapon_to_hand" and "weapon_to_holster" / "rifle_to_back" (move the weapon to
the other bone on that frame), "release" (the grenade leaves the hand), "hit" and "ground". In the
reloads, hide the magazine at mag_out (or drop a copy) and show it in the left hand from mag_grab
to mag_in.

PARTICLE EFFECTS (ROOM 3D)

  effects/shooter_muzzle_pistol.json   flash, core streak, glow and a puff of smoke
  effects/shooter_muzzle_rifle.json    a bigger flash with side flares
  effects/shooter_barrel_smoke.json    a lingering wisp from the barrel after a burst
  effects/shooter_shell_pistol.json    a tumbling brass casing thrown out to the right
  effects/shooter_shell_rifle.json     the same, bigger and faster
Room 3D's effect format ("room3d-fx", version 1). Each plays once; start it on a "fire" event at
the Muzzle or ShellEject offset above. In GameMaker (Room 3D's kit):
r3d_fx_attach(r3d_fx_burst("shooter_muzzle_rifle", x, y, z), character, "RightHand").

FINGERS

The standard skeleton has a thumb and one mitten finger per hand. fingers/ is for rigs with full
fingers: the Mixamo-style names LeftHandIndex1-3, LeftHandMiddle1-3, LeftHandRing1-3,
LeftHandPinky1-3, LeftHandThumb1-3 and the same on the right (52 bones in all; the 32 standard
bones are unchanged).
  fingers/Mannequin_Fingers.glb        the Mannequin with finger bones: every clip with finger tracks,
                                       plus the grip poses
  fingers/grips/<Grip>.glb, .fbx       each grip pose alone (finger tracks only), to layer over any clip
On a rig without finger bones the finger tracks are simply ignored. docs/FINGERS.md lists the
bones, their rest positions and the poses.

THE CLIPS

  NAME                       FRAMES SECONDS  LOOP  MOVES       NOTES
  PISTOL
  Pistol Idle                   120    4.00  yes   in place    relaxed, the pistol hanging in the
                                                               right hand, muzzle down; breathing,
                                                               a slow look about
  Pistol Aim Idle                90    3.00  yes   in place    two-handed aim, steady; breathing, a
                                                               little sight sway
  Pistol Aim Walk Forward        30    1.00  yes   in place    1.0 m/s; knees soft, the pistol
                                                               steady on the aim
  Pistol Aim Walk Forward (moving)     30    1.00  yes   1 m/s       root motion
  Pistol Aim Walk Back           30    1.00  yes   in place    0.85 m/s backward, aiming forward
  Pistol Aim Walk Back (moving)     30    1.00  yes   0.85 m/s    root motion
  Pistol Aim Strafe Left         20    0.67  yes   in place    0.80 m/s to the left, aiming
                                                               forward; side steps
  Pistol Aim Strafe Left (moving)     20    0.67  yes   0.8 m/s     root motion
  Pistol Aim Strafe Right        20    0.67  yes   in place    0.80 m/s to the right, aiming
                                                               forward; side steps
  Pistol Aim Strafe Right (moving)     20    0.67  yes   0.8 m/s     root motion
  Pistol Jog                     22    0.73  yes   in place    2.6 m/s; the pistol tucked in at the
                                                               chest, muzzle down ahead, the left
                                                               arm pumping
  Pistol Jog (moving)            22    0.73  yes   2.6 m/s     root motion
  Pistol Fire                    24    0.80  no    in place    one shot from Pistol Aim Idle (frame
                                                               4): the muzzle flips up and settles
                                                               back on the aim
  Pistol Fire Rapid              32    1.07  yes   in place    loop: four shots a loop (frames 2,
                                                               10, 18, 26: 3.75 a second), recoil
                                                               each
  Pistol Reload                  64    2.13  no    in place    from Pistol Aim Idle: magazine out
                                                               (frame 10), a new one from the left
                                                               hip (22), in (34), racks the slide
                                                               (43), back on the aim
  Pistol Draw                    40    1.33  no    in place    from standing (pistol holstered on
                                                               the right hip): grabs it (frame 9:
                                                               attach it to the right hand), ends
                                                               on Pistol Aim Idle's first pose
  Pistol Holster                 40    1.33  no    in place    the draw played backward: from
                                                               Pistol Aim Idle, the pistol goes
                                                               into the holster (frame 31: attach
                                                               it to the hips), hands down
  Pistol Crouch Idle             90    3.00  yes   in place    crouched, low ready: both hands on
                                                               the pistol, muzzle down ahead;
                                                               looking about
  Pistol Crouch Aim              90    3.00  yes   in place    crouched, two-handed aim; breathing
  Pistol Crouch Walk             36    1.20  yes   in place    0.8 m/s crouched, aiming forward
  Pistol Crouch Walk (moving)     36    1.20  yes   0.8 m/s     root motion
  Pistol Hit                     28    0.93  no    in place    from Pistol Aim Idle: hit in the
                                                               chest (frame 2), jolts back, the
                                                               pistol dips, back on the aim
  Pistol Death                   70    2.33  no    in place    from Pistol Aim Idle: shot, the
                                                               knees give, falls on the back (down
                                                               by frame 26), the pistol still in
                                                               the right hand
  RIFLE
  Rifle Idle                    120    4.00  yes   in place    low ready: stock in the shoulder,
                                                               muzzle down ahead; breathing,
                                                               looking about
  Rifle Aim Idle                 90    3.00  yes   in place    shouldered and aiming, cheek on the
                                                               stock; breathing, a little sight
                                                               sway
  Rifle Aim Walk Forward         30    1.00  yes   in place    1.0 m/s; rifle shouldered and steady
                                                               on the aim
  Rifle Aim Walk Forward (moving)     30    1.00  yes   1 m/s       root motion
  Rifle Aim Walk Back            30    1.00  yes   in place    0.85 m/s backward, aiming forward
  Rifle Aim Walk Back (moving)     30    1.00  yes   0.85 m/s    root motion
  Rifle Aim Strafe Left          20    0.67  yes   in place    0.80 m/s to the left, aiming
                                                               forward; side steps
  Rifle Aim Strafe Left (moving)     20    0.67  yes   0.8 m/s     root motion
  Rifle Aim Strafe Right         20    0.67  yes   in place    0.80 m/s to the right, aiming
                                                               forward; side steps
  Rifle Aim Strafe Right (moving)     20    0.67  yes   0.8 m/s     root motion
  Rifle Jog                      22    0.73  yes   in place    2.6 m/s at low ready, stock in the
                                                               shoulder
  Rifle Jog (moving)             22    0.73  yes   2.6 m/s     root motion
  Rifle Sprint                   14    0.47  yes   in place    5.2 m/s; the rifle held across the
                                                               chest, muzzle up to the left
  Rifle Sprint (moving)          14    0.47  yes   5.2 m/s     root motion
  Rifle Fire                     24    0.80  no    in place    one shot from Rifle Aim Idle (frame
                                                               4): the stock drives into the
                                                               shoulder, the muzzle climbs and
                                                               settles
  Rifle Fire Auto                24    0.80  yes   in place    loop: full auto, 8 shots a loop
                                                               (every 3 frames: 10 a second), the
                                                               shoulder taking the recoil
  Rifle Reload                   80    2.67  no    in place    from Rifle Aim Idle: canted down,
                                                               magazine pulled (frame 15) and
                                                               dropped (20), a new one from the
                                                               chest (31), in (42), bolt release
                                                               (49), back on the aim
  Rifle Crouch Idle              90    3.00  yes   in place    crouched at low ready; looking about
  Rifle Crouch Aim               90    3.00  yes   in place    crouched, shouldered and aiming;
                                                               breathing
  Rifle Crouch Walk              36    1.20  yes   in place    0.8 m/s crouched, aiming forward
  Rifle Crouch Walk (moving)     36    1.20  yes   0.8 m/s     root motion
  Rifle Hit                      28    0.93  no    in place    from Rifle Aim Idle: hit in the
                                                               chest (frame 2), jolts back, the
                                                               muzzle drops, back on the aim
  Rifle Death                    70    2.33  no    in place    from Rifle Aim Idle: shot, the left
                                                               hand lets go, falls on the back
                                                               (down by frame 26), the rifle still
                                                               in the right hand
  SHARED
  Switch Pistol To Rifle         56    1.87  no    in place    from Pistol Aim Idle: pistol
                                                               holstered (frame 14: attach it to
                                                               the hips), the slung rifle taken
                                                               (24: attach it to the right hand),
                                                               ends on Rifle Idle's first pose
  Switch Rifle To Pistol         56    1.87  no    in place    from Rifle Idle: the rifle swung
                                                               onto the back (frame 22: attach it
                                                               to Spine2), the pistol drawn (32:
                                                               attach it to the right hand), ends
                                                               on Pistol Aim Idle's first pose
  Grenade Throw                  60    2.00  no    in place    from Rifle Idle: grenade from the
                                                               left hip (frame 10), pin pulled
                                                               (16), thrown overhand with the left
                                                               hand (release 31), back to Rifle
                                                               Idle; the rifle stays in the right
                                                               hand
  Cover Peek Left                70    2.33  no    in place    behind cover (its edge just left of
                                                               the figure): leans out left and aims
                                                               (frames 18 to 46), back in by 62
  Cover Peek Right               70    2.33  no    in place    behind cover (its edge just right of
                                                               the figure): leans out right and
                                                               aims (frames 18 to 46), back in by
                                                               62
  UTILITY
  T-Pose                          1    0.03  no    in place    the rest pose, for retargeting

  FRAMES counts from 0: a 30-frame clip has keys on frames 0 to 30, and for a loop frame 30 is the
  same pose as frame 0. Event frames (a take-off, a landing, a catch) are in clips.json (event_frame).

ENGINE NOTES

  Godot 4: import the GLB; every clip is an animation in the AnimationPlayer. Set Loop Mode on the
  looping ones in the import settings (Animation tab) or in code.
  Unity: import the FBX files, Rig: Humanoid (or Generic), and set Loop Time on the looping clips.
  Unreal: import the FBX with the Mannequin skeleton once, then the other clips onto that skeleton.
  Blender: import the GLB; each clip is an action.
  Axes: the GLB is Y up, facing +Z. The FBX files are Y up, -Z forward (the character faces +Z in
  Unity). Units are metres.

Made by Guidry Games. https://guidrygames.com
