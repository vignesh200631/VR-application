Setup and Build Instructions
Requirements
- Unity Hub
- Unity Editor 6000.5.0f1
- Android Build Support installed for this Unity version, including Android SDK & NDK Tools and OpenJDK
- Meta XR SDK and Meta XR Interaction SDK packages used by the project
- Meta Quest headset for device testing
  
Project Setup
1. Clone the repository or download and extract the Unity project.
2. Open Unity Hub.
3. Select Add or Open and choose the project folder containing Assets, Packages, and ProjectSettings.
4. Open the project using Unity Editor 6000.5.0f1.
5. Wait for Unity to import the assets and resolve packages.
6. If prompted, allow Package Manager to finish resolving the project's dependencies.
7. Open the main scene from the Assets/Scenes folder.
   
Build APK for Meta Quest
1. Open the project in Unity.
2. Go to File → Build Profiles.
3. Select Android and switch the active build platform if necessary.
4. Open Player Settings and configure the application identifier and Android settings for your target Quest device.
5. Verify the project's XR Plug-in Management / OpenXR settings and Meta Quest features are configured for the installed Meta XR SDK version.
6. In the build profile, make sure the main scene is included in the Scenes list.
7. Select Build.
8. Choose an output location and save the APK, for example MetaXR-Puzzle.apk.
9. Install and test the APK on a Meta Quest headset using Build And Run or your usual ADB installation workflow.
    
Notes
- Use the Unity Editor version specified above to avoid project-version differences.
- Do not remove or change Meta XR packages unless required by the project's installed package versions.
- Confirm the APK launches and the interactions work on the target headset before submitting it.
