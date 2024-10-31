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