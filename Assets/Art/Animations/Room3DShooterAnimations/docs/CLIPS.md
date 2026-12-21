# Clips

Room 3D Shooter Animations: Pistol & Rifle: 38 clips (51 with the "(moving)" twins), 30 frames a second.

"Moves" is the speed to move the character at with the in-place clip (the planted feet then stay put), or the root motion of the "(moving)" twin. Event frames are in clips.json. "Hands" is the largest gap between the left hand and its point on the weapon while it holds it (the weapon attached to the right hand).

## Pistol

| Clip | Frames | Loop | Moves | Events | Hands | Notes |
|---|---|---|---|---|---|---|
| Pistol Idle | 120 | yes | in place |  |  | relaxed, the pistol hanging in the right hand, muzzle down; breathing, a slow look about |
| Pistol Aim Idle | 90 | yes | in place |  | 0.000 m | two-handed aim, steady; breathing, a little sight sway |
| Pistol Aim Walk Forward | 30 | yes | 1.00 m/s (moving twin) |  | 0.000 m | 1.0 m/s; knees soft, the pistol steady on the aim |
| Pistol Aim Walk Back | 30 | yes | 0.85 m/s (moving twin) |  | 0.000 m | 0.85 m/s backward, aiming forward |
| Pistol Aim Strafe Left | 20 | yes | 0.80 m/s (moving twin) |  | 0.000 m | 0.80 m/s to the left, aiming forward; side steps |
| Pistol Aim Strafe Right | 20 | yes | 0.80 m/s (moving twin) |  | 0.000 m | 0.80 m/s to the right, aiming forward; side steps |
| Pistol Jog | 22 | yes | 2.60 m/s (moving twin) |  |  | 2.6 m/s; the pistol tucked in at the chest, muzzle down ahead, the left arm pumping |
| Pistol Fire | 24 | no | in place | fire 4 | 0.000 m | one shot from Pistol Aim Idle (frame 4): the muzzle flips up and settles back on the aim |
| Pistol Fire Rapid | 32 | yes | in place | fire 2/10/18/26 | 0.000 m | loop: four shots a loop (frames 2, 10, 18, 26: 3.75 a second), recoil each |
| Pistol Reload | 64 | no | in place | mag_out 10, mag_grab 22, mag_in 34, rack 43 | 0.000 m | from Pistol Aim Idle: magazine out (frame 10), a new one from the left hip (22), in (34), racks the slide (43), back on the aim |
| Pistol Draw | 40 | no | in place | weapon_to_hand 9 | 0.000 m | from standing (pistol holstered on the right hip): grabs it (frame 9: attach it to the right hand), ends on Pistol Aim Idle's first pose |
| Pistol Holster | 40 | no | in place | weapon_to_holster 31 | 0.000 m | the draw played backward: from Pistol Aim Idle, the pistol goes into the holster (frame 31: attach it to the hips), hands down |
| Pistol Crouch Idle | 90 | yes | in place |  | 0.000 m | crouched, low ready: both hands on the pistol, muzzle down ahead; looking about |
| Pistol Crouch Aim | 90 | yes | in place |  | 0.000 m | crouched, two-handed aim; breathing |
| Pistol Crouch Walk | 36 | yes | 0.80 m/s (moving twin) |  | 0.000 m | 0.8 m/s crouched, aiming forward |
| Pistol Hit | 28 | no | in place | hit 2 | 0.000 m | from Pistol Aim Idle: hit in the chest (frame 2), jolts back, the pistol dips, back on the aim |
| Pistol Death | 70 | no | in place | hit 1, ground 26 | 0.000 m | from Pistol Aim Idle: shot, the knees give, falls on the back (down by frame 26), the pistol still in the right hand |

## Rifle

| Clip | Frames | Loop | Moves | Events | Hands | Notes |
|---|---|---|---|---|---|---|
| Rifle Idle | 120 | yes | in place |  | 0.000 m | low ready: stock in the shoulder, muzzle down ahead; breathing, looking about |
| Rifle Aim Idle | 90 | yes | in place |  | 0.000 m | shouldered and aiming, cheek on the stock; breathing, a little sight sway |
| Rifle Aim Walk Forward | 30 | yes | 1.00 m/s (moving twin) |  | 0.001 m | 1.0 m/s; rifle shouldered and steady on the aim |
| Rifle Aim Walk Back | 30 | yes | 0.85 m/s (moving twin) |  | 0.000 m | 0.85 m/s backward, aiming forward |
| Rifle Aim Strafe Left | 20 | yes | 0.80 m/s (moving twin) |  | 0.000 m | 0.80 m/s to the left, aiming forward; side steps |
| Rifle Aim Strafe Right | 20 | yes | 0.80 m/s (moving twin) |  | 0.000 m | 0.80 m/s to the right, aiming forward; side steps |
| Rifle Jog | 22 | yes | 2.60 m/s (moving twin) |  | 0.001 m | 2.6 m/s at low ready, stock in the shoulder |
| Rifle Sprint | 14 | yes | 5.20 m/s (moving twin) |  | 0.000 m | 5.2 m/s; the rifle held across the chest, muzzle up to the left |
| Rifle Fire | 24 | no | in place | fire 4 | 0.000 m | one shot from Rifle Aim Idle (frame 4): the stock drives into the shoulder, the muzzle climbs and settles |
| Rifle Fire Auto | 24 | yes | in place | fire 2/5/8/11/14/17/20/23 | 0.000 m | loop: full auto, 8 shots a loop (every 3 frames: 10 a second), the shoulder taking the recoil |
| Rifle Reload | 80 | no | in place | mag_out 15, mag_drop 20, mag_grab 31, mag_in 42, bolt 49 | 0.000 m | from Rifle Aim Idle: canted down, magazine pulled (frame 15) and dropped (20), a new one from the chest (31), in (42), bolt release (49), back on the aim |
| Rifle Crouch Idle | 90 | yes | in place |  | 0.009 m | crouched at low ready; looking about |
| Rifle Crouch Aim | 90 | yes | in place |  | 0.000 m | crouched, shouldered and aiming; breathing |
| Rifle Crouch Walk | 36 | yes | 0.80 m/s (moving twin) |  | 0.013 m | 0.8 m/s crouched, aiming forward |
| Rifle Hit | 28 | no | in place | hit 2 | 0.000 m | from Rifle Aim Idle: hit in the chest (frame 2), jolts back, the muzzle drops, back on the aim |
| Rifle Death | 70 | no | in place | hit 1, ground 26 | 0.000 m | from Rifle Aim Idle: shot, the left hand lets go, falls on the back (down by frame 26), the rifle still in the right hand |

## Shared

| Clip | Frames | Loop | Moves | Events | Hands | Notes |
|---|---|---|---|---|---|---|
| Switch Pistol To Rifle | 56 | no | in place | pistol_to_holster 14, rifle_to_hand 24 | 0.000 m | from Pistol Aim Idle: pistol holstered (frame 14: attach it to the hips), the slung rifle taken (24: attach it to the right hand), ends on Rifle Idle's first pose |
| Switch Rifle To Pistol | 56 | no | in place | rifle_to_back 22, pistol_to_hand 32 | 0.000 m | from Rifle Idle: the rifle swung onto the back (frame 22: attach it to Spine2), the pistol drawn (32: attach it to the right hand), ends on Pistol Aim Idle's first pose |
| Grenade Throw | 60 | no | in place | grenade_grab 10, pin 16, release 31 | 0.000 m | from Rifle Idle: grenade from the left hip (frame 10), pin pulled (16), thrown overhand with the left hand (release 31), back to Rifle Idle; the rifle stays in the right hand |
| Cover Peek Left | 70 | no | in place |  | 0.000 m | behind cover (its edge just left of the figure): leans out left and aims (frames 18 to 46), back in by 62 |
| Cover Peek Right | 70 | no | in place |  | 0.000 m | behind cover (its edge just right of the figure): leans out right and aims (frames 18 to 46), back in by 62 |

## Utility

| Clip | Frames | Loop | Moves | Events | Hands | Notes |
|---|---|---|---|---|---|---|
| T-Pose | 1 | no | in place |  |  | the rest pose, for retargeting |

## Finger tracks

Each clip's finger tracks (fingers/Mannequin_Fingers.glb) per hand, from frame: grip pose. See FINGERS.md.

| Clip | Right hand | Left hand |
|---|---|---|
| Pistol Idle | 0: Pistol | 0: Relaxed |
| Pistol Aim Idle | 0: Pistol | 0: Pistol Support |
| Pistol Aim Walk Forward | 0: Pistol | 0: Pistol Support |
| Pistol Aim Walk Back | 0: Pistol | 0: Pistol Support |
| Pistol Aim Strafe Left | 0: Pistol | 0: Pistol Support |
| Pistol Aim Strafe Right | 0: Pistol | 0: Pistol Support |
| Pistol Jog | 0: Pistol | 0: Fist |
| Pistol Fire | 0: Pistol | 0: Pistol Support |
| Pistol Fire Rapid | 0: Pistol | 0: Pistol Support |
| Pistol Reload | 0: Pistol | 0: Pistol Support, 7: Relaxed, 19: Magazine, 36: Relaxed, 39: Fist, 47: Relaxed, 52: Pistol Support |
| Pistol Draw | 0: Relaxed, 9: Pistol | 0: Relaxed, 22: Pistol Support |
| Pistol Holster | 0: Pistol, 31: Relaxed | 0: Pistol Support, 16: Relaxed |
| Pistol Crouch Idle | 0: Pistol | 0: Pistol Support |
| Pistol Crouch Aim | 0: Pistol | 0: Pistol Support |
| Pistol Crouch Walk | 0: Pistol | 0: Pistol Support |
| Pistol Hit | 0: Pistol | 0: Pistol Support |
| Pistol Death | 0: Pistol | 0: Pistol Support, 5: Relaxed |
| Rifle Idle | 0: Rifle | 0: Rifle Support |
| Rifle Aim Idle | 0: Rifle | 0: Rifle Support |
| Rifle Aim Walk Forward | 0: Rifle | 0: Rifle Support |
| Rifle Aim Walk Back | 0: Rifle | 0: Rifle Support |
| Rifle Aim Strafe Left | 0: Rifle | 0: Rifle Support |
| Rifle Aim Strafe Right | 0: Rifle | 0: Rifle Support |
| Rifle Jog | 0: Rifle | 0: Rifle Support |
| Rifle Sprint | 0: Rifle | 0: Rifle Support |
| Rifle Fire | 0: Rifle | 0: Rifle Support |
| Rifle Fire Auto | 0: Rifle | 0: Rifle Support |
| Rifle Reload | 0: Rifle | 0: Rifle Support, 8: Relaxed, 12: Magazine, 21: Relaxed, 29: Magazine, 44: Relaxed, 55: Rifle Support |
| Rifle Crouch Idle | 0: Rifle | 0: Rifle Support |
| Rifle Crouch Aim | 0: Rifle | 0: Rifle Support |
| Rifle Crouch Walk | 0: Rifle | 0: Rifle Support |
| Rifle Hit | 0: Rifle | 0: Rifle Support |
| Rifle Death | 0: Rifle | 0: Rifle Support, 4: Relaxed |
| Switch Pistol To Rifle | 0: Pistol, 14: Relaxed, 24: Rifle | 0: Pistol Support, 8: Relaxed, 36: Rifle Support |
| Switch Rifle To Pistol | 0: Rifle, 22: Relaxed, 32: Pistol | 0: Rifle Support, 11: Relaxed, 42: Pistol Support |
| Grenade Throw | 0: Rifle | 0: Rifle Support, 5: Relaxed, 9: Fist, 31: Relaxed, 49: Rifle Support |
| Cover Peek Left | 0: Rifle | 0: Rifle Support |
| Cover Peek Right | 0: Rifle | 0: Rifle Support |
