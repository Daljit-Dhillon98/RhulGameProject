# Final Year Project

### Week 1
Got the git repository successfully integrated with my laptop, and created the 'diary.md' file. The project plan and day book files have also been added to the repository.

The project plan document has seen sufficient progress, having the abstract, timeline, and bibliography sections completed (as seen fitting pre-supervisor meeting).

Further progress has been made in the project plan document, going into full details about the proof of concept programs and the design patterns for the project as a whole. A wide range of sources has been added to the bibliography.

### Week 2
Finalised the project plan word document then converted it into a LaTex file. Fully implemented the abstract, timeline, bibliography and risks.

Implemented the base character movement and key interactions/door mechanics. Currently opens the door when a regular key is obtained and does nothing when the booby trapped door is obtained.

The keys now play a sound upon collection depending on which type of key it was. Collecting a trapped key no changes the players state to become exposed. The player begins by starting in the roaming state.

### Week 3
Took time to look at more tutorials regarding building level in Unity.

### Week 4
After following Unity ProBuilder tutorials, I created a basic floor layout for the game’s environment, exploring tools like scaling, extrusion, and snap-to-grid for accurate, modular design. This provided a foundational understanding of 3D structure manipulation in Unity.

Expanding on this, I designed the basement and portions of the first floor, using grid-based building to ensure well-aligned rooms and hallways. This process reinforced my understanding of ProBuilder's grid system, which supports both straightforward geometry and intricate detailing for level design.

With the basement and first floor layouts completed, I added essential walls, floors, and placeholder objects to support future AI pathfinding and player navigation. This setup will enable controlled testing of AI movement and detection within a structured game environment.

### Week 5
The AI system now uses an observer pattern to respond dynamically when the player enters the exposed state, with line-of-sight detection implemented through OnTriggerStay and raycasting. Additionally, the AI switches between roaming and chasing behaviours based on player proximity, creating more engaging interactions.

Updates to the camera movement enhance gameplay by incorporating camera influence on player direction, creating a more immersive experience. Mouse sensitivity was adjusted to ensure smoother control and improve the responsiveness of player actions.

For screen transitions, fade-in effects were added for UI text, with seamless transitions between intro, level, and game over screens. The main camera now initializes correctly on scene load, triggering the game over screen when the player is detected by the AI.

### Week 6
Constructed the model for the cat, with idle and walking animations in Blender.

### Week 7
The finalized cat model, complete with idle and walking animations, was successfully integrated into Unity. Smooth transitions between animations were achieved using an animation controller, providing a polished and cohesive feel. Enhancements to the AI rotation logic ensure the cat consistently faces its movement direction, while updates to the animator enable seamless dynamic animation changes based on the cat's actions.

Additional improvements include applying textures to map objects and implementing multiple light sources to enhance the game's visual appeal. Player audio for the exposed state was also integrated, adding an immersive auditory element. Adjustments were made to the cat's export files, streamlining the process for future iterations.

### Week 8
Efforts focused on refining key generation and functionality, ensuring consistent creation of three regular keys and implementing door-opening logic tied to their collection. Unique symbol-color pairs were assigned to each key using updated collectible methods, and debug logs were added for clarity during development. The key factory was refactored to align with the current implementation, with UI text adjustments enhancing the user experience.

Integration work included merging the DoorCollectible branch, inheriting updates to the Unity level scene, and updating the .gitignore file to exclude external assets. These steps streamlined the project structure and reduced unnecessary file clutter, improving workflow efficiency.

Additional enhancements involved implementing a getter in the KeyFactory class to retrieve regular key symbol-color pairs and introducing a Note class to manage these assignments dynamically. Unused sections created for testing purposes were removed, further optimizing the codebase for production.

### Week 9
Work focused on improving the visual and functional aspects of the Note system. Symbol PNGs were edited to include transparency and enhance color clarity within Unity, ensuring visually distinct and accurate representation. The project was refactored to leverage Unity's event-driven system, allowing Notes to awake and initialize dynamically when symbol and color information became available. A note collection system was implemented to remove collected objects from the scene seamlessly upon player interaction.

The UI experience was significantly enhanced through the UIManager class, which managed NoteUI visibility and accurately displayed collected notes. Note methods were repurposed to interact with UI components, showcasing collected regular keys on-screen with dynamically updated symbols and colors. The system provided smooth toggling of NoteUI, hiding elements by repositioning them off-screen, offering a clean and responsive interface for the player.

To support these changes, the scene setup was adjusted to include new tags and UI elements, ensuring compatibility with the updated systems. This integration streamlined the collection and display process, creating a cohesive experience for interacting with notes and regular keys in the game.

### Week 10
Focused on the documental side of the project. Finalised the presentation to create an engaging and cohesive breakdown of my project.

Began the initial phases of my report, outlining the different sections and sticking to the timeframe I provided myself in the plan.

### Week 11
Wrapped up the report, covering all requirements needed. Spent considerable time creating a UML diagram and video that covered my project to a satisfactory level.

########## Development through Winter break to ease workload during term time ##########

### Week 15
Enhanced collectible key visuals by pairing each with a symbolic paper note. Updated .gitignore to streamline asset handling and merged key Unity branches to unify scene logic. Spawned notes and keys procedurally using central spawn manager logic.

### Week 16
Modeled, rigged, and animated the player character in Blender, then imported and configured the model in Unity. Implemented a full customization system with UI-driven shoulder/shoe options saved across scenes. Ensured all prefabs and animation controllers functioned seamlessly with new assets.

### Week 17
Developed and integrated a scoring system complete with typewriter animations and scene transitions. Tracked player performance metrics and incorporated penalties for gameplay mistakes. Added cosmetic rewards for high scores and implemented character customization using saved preferences.

####################

### Week 18
Implemented collection animations for notes and keys triggered by player interaction. Integrated a key detection system and adjusted enemy hitboxes for smoother traversal. Updated terrain prefab and ensured synchronized deployment across systems.

### Week 19
Introduced rock and bottle projectile types with full inventory tracking and pickup system. Created visual and auditory feedback for projectile impact. Extended projectile logic with AI observer pattern and trajectory visualizer based on custom gravity.

### Week 21
Refined projectile UI elements, repositioned the canvas display, and added relevant text. Integrated UI-prefab for projectile display and ensured proper synchronization with player inventory. Updated projectile prefab visuals and implemented bottle interactions.

### Week 26
Added UI buttons for scene transitions including loading and returning from debug levels. Implemented debug utilities to streamline testing workflows.

### Week 27
Overhauled the custom physics class, refining stair traversal and enforcing proper step handling. Integrated scoring visuals with collectible interactions and implemented dynamic typewriter effects. Adjusted scene layers, added test buttons for score scene access, and cleaned up class structures.

### Week 29
Finalized and refactored key classes with clear documentation. Added new prefab variants for collectible score items (common, rare, ultra) and implemented differentiated spawn logic. Introduced win condition triggers and created a system to launch the win screen both through gameplay and debug buttons.
Finalized the report, video and other minor changes such as README