# Changelog
All notable changes to this project will be documented here. This project adheres to [Keep a Changelog](https://keepachangelog.com/en/1.1.0/),

## [1.0.0] - 2026-05-05

### Added
- `FollowHand`: tracks a target transform using direct transformation or physics-based velocity, with configurable obstruction detection (distance, raycast, or sphere check)
- `RiggedHand`: drives Animator float parameters per finger, with support for static, dynamic, and per-finger posing
- `RiggedDigit`: collision-aware finger limit detection using binary search against a configurable layer mask
- `ReactiveHandPose`: gradually curls fingers as the hand approaches a surface, suppressed while holding an object
- `HandPoseInteractionHandler`: lightweight bridge between any grab system and `RiggedHand` pose calls
- `RiggedHandControllerInput`: maps VR controller trigger and grip analog inputs to individual finger poses
- `AdaptiveHand_Left` and `AdaptiveHand_Right` prefabs for quick scene setup