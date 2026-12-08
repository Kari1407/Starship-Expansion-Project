# Changelog

All thanks to Sofie, Isaquest, Janus92, Kochi, Sam, Sputnik, goob and every single member of my discord server that helped me develop this mod into existence.
Special gratitude to Damon for mantaining and improving TundraExploration, the mod that started this all.

## 3.4.0 - 2026-12-08

- Updated Materials and Textures on BL-1 and BL-2
- Updated BL-1 and BL-2 Heatshield
- Ported doublers and access hatches from BL-3 to BL-1 and BL-2
- Added color to B9PS subtypes
- Added zh-cn and fr-fr localization
- Removed RP1 patches (support will allegedly be on RP1 itself)
- Remove unused aft flap
- Allegedly fixed weird BL1 grid fin behavior?


## 3.3.2 - 2026-10-06

- Updated Extended Ablative
- Fixed Tiles NRM map (BL3)
- Fixed Right AFT Flap Constraints
- Fixed ModuleSurfaceFX with incorrect settings on BL3 Cluster


## 3.3.1 - 2026-09-13

- Fixed Shader not working on OpenGL
- Updated RO patches for BL-1 and BL-2
- Add option to revert flap angles to default and activate pitch yaw and roll (useful after using the landing angles)


## 3.3.0 - 2026-08-27

- Reduced some texture sizes to decrease used space
- Fixed BL-3 AFT aerocover being in the wrong position
- Updated Drag Cubes for BL-3 booster
- Updated Mass and Volumes for all Vehicles
- Fixed BL-3 Cluster Select Engines not working


## 3.2.4 - 2026-08-23

- Updated Real Scale patches once again
- Fixed plume rescaling again
- Tweaked FAR patch
- Activated a node for Pez dispenser (dispenser not included)
- Tweaked engine thrust calc for BL-3 Cluster


## 3.2.3 - 2026-08-21

- Updated RO/Real Scale patches
- Fixed Grid Fin behavior
- Adjusted MaxFOV on BL-3 Ship AFT cams
- Fix BL-3 Booster Raptor CAM
- Added FNB's Raptor 3, Clusters and HSR plumes


## 3.2.2 - 2026-08-19

- Updated Materials
- Fixed Waterfall RCS/Vents orientation
- Added Block 3


## 3.2.1 - 2026-07-07

- Fix SEP_24_MK3_BOOSTER_CORE_4_BASE and SEP_24_MK3_BOOSTER_CORE_4_NRM textures with the wrong base material
- Revert flap rotation was not even supposed to go out


## 3.2.0 - 2026-07-07

- Fix SEP_24_MK3_BOOSTER_CORE_4_BASE and SEP_24_MK3_BOOSTER_CORE_4_NRM textures with the wrong base material


## 3.1.1 - 2026-06-22

- Fix cluster thrust on real scale
- Remove VaporCone
- Delete VABO config
- Make CRP and Shabby dependencies
- Remove Janus Solar Panel
- Update Raptor assets and folder structures
- Added Custom Shader to implement AOMap on parts (Raptors currently)
- Slightly updated  metallic materials
- Fixed GridFins Aero


## 3.1.0.3

- Fix BL-1 booster chines
- Fix typo on PBR configs for Raptor
- Reorganized Parts Folder
- Compatibility patch for SMURFF added
- Changed RO raptor prop ratios from 3.55 to 3.6
- Added support for FNB SuperHeavy Plume


## 3.1.0.2

- Fix a normal issue with BL-2 AFT Dome
- Tweaked R3 textures and Model
- Adjusted R3 GimbalOut range
- Added Experimental BL-3 Cluster


## 3.1.0.1

- Fix Pez Door animation on BL-2
- Add Raptor 3
- Tweaked values for R2 and R1


## 3.1.0

- Fix CKAN index by versioning things like a decent human being
- Fix BL-2 core mesh issue


## 3.0.0

- Added KSPCommunityPartModules, KSPCommunityFixes and Harmony 2 as dependencies
- Removed TundraExploration as a soft dependency
- Revamped cluster engine selection module
- Revamped how Flap forces are calculated (Drag in favor of Lift - Better and easier to control)
- Migrated from TU to Resurfaced
- Deprecate MK-1 Ship and Booster parts
- Added Block 1 Ship (a mix of later Block 1 ships)
- Added Block 2 Booster (Mostly based on B12)
- Added Block 2 Ship (Based on Later Block 2 ships)
- Added support for localization (only en-us so far)
- Added Raptor 1
- Added New Raptor 2 Shielding and Individual engine numbers
- Added new Raptor Sounds
- Added our own RO Compatible engine switch
- Added Built-in RO configs
- Added Auto-Rescaler for parts compatible with RSS and SOL
- Added dynamic CoM, CoL and CoP updates from KSPCommunityPartModules
- Added support for Firefly
- Added joke patch to decouple raptor engines as an extra
- Removed "Flap Authority Limiter" and RO-RP1 patches from extras
- Updated Real Names patch from extras
- Updated part categories to reflect new parts


## 2.2.0

- Added SN5 Variant to MK-2
- Added Starhopper
- Added Structural Part
- Added MK-1 Ring section by Isaquest
- Added MK-1 Expendable Crew Nosecone
- Added Vents to MK-2 Parts (SN15/SN5)
- Unstacked HSR (Separate Part)
- Updated IVA by Janus92
- Updated Vapor Cone by Fossil
- Updated HSR FX by Fossil
- Updated stock material for all parts
- Updated Real Names patch
- Adjusted CoP and CoL of all flaps
- Fixed CoM offset no applying to the Shielded Skirt variants on Ship
- Fixed (hopefully) QD docking
- Updated RCS FX by Fossil


## 2.1.0

- Updated MK-1 Parts (old crafts do not work anymore)
- Joined interstage and booster core parts into 1
- Added HotStage Ring variant for booster
- Added HotStageFX
- Added Vapor Cone for ship
- Updated but not up to date plumes
- Added Expendable MK-1
- Added Depot (Streched expendable ship)
- Updated IVA
- Added Donnager MK-2 (SN Ship)
- Added non-essential parts by janus


## 2.0.3

- Fixed Untextured cluster engines
- Updated RO patches
- Increased RCS thrust on ship and booster
- Updated Plumes (Pre IFT-2)


## 2.0.2

- Fixed Cluster staging icon not disappearing when all engines are disabled
- Fixed incompatibility with MechJeb Primer Vector Guidance


## 2.0.1

- Increased MaxTemp on all ship parts
- Fixed Ship RCS misaligned
- Improved QoL on patches
- Changed crew windows lights to white from yellow
- Fixed Specular textures not loading on default ksp shader
- Added extra patch for fixing booster cluster thrust while using LRTR with Rescaling on
- Fixed Engine plumes (RO)
- Fixed Vent on booster core (RO)


## 2.0.0

- Completely overhaul of all parts, more details below
- Added IVA by Janus92
- Added Ship Legs with Nertea's HabUtils plugin
- Added Hullcam & NeptuneCamera support
- Added custom TU textures for better support
- Added Paint options for Ship
- Added B4 and B7 AeroCovers switch
- Added B4 and B7 Grid fin switch
- Added "Jaw" variant for the cargo door
- Added Custom Waterfall plumes for everything that needs them
- Added Variants for the raptor plume
- Added a custom module allowing to change B9PS subtypes with action groups
- Added a Raptor booster variant
- Updated Raptor Engines to be closer to Raptor 2
- Unified Booster Engine Cluster with a custom plugin to a single part


## 1.0.1

- Fixed TU being applied to cluster raptors
- Fixed a few descriptions
- Fixed compatibility with pathfinder mod
- Fixed RO vents Exploding
- Fixed plugin name


## 1.0.0

- Official Release

v0.*

- First commit, Revamps, a lot of mistakes and bug fixes
- Just a lot of stuff that I can't write here
