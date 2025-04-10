This zip file contains the raw code, final report, and link to the video regarding my game.
The code is found within the CodeBase folder.
The Youtube link is found within the VideoLink.txt file.

#################
Running the game
	Within the submitted folder, you will find the 'Game' folder.
	Enter the 'Game' folder.
	Now run the Cat-tack application file.

#################
Important Notes
	No Need for Unity: The build contains all the libraries and files needed to run the game, so Unity is not required on the user's system.
    
	Dependencies:
        	For Windows users, they may need to install DirectX or Visual C++ Redistributables if not 				
		already present on their system. These are common dependencies and can usually be resolved automatically.

        	For macOS/Linux users, ensure the correct permissions are set for the executable (e.g., on Linux, run chmod +x <filename> if needed).
    
	File Structure: Ensure you share the entire build folder, as separating files like Cat-tack_Data or .dll files will break the game.

When playing the game there may be some issues:
	* for some computer hardware configurations, the character may not appear properly when on the character customisation screen.
	* traversing stairs may cause the player to clip through them:
		* when going up and down stairs, please keep going forward until you've climbed the stairs.
		* attempting to stop mid step may cause the player to clip through them.
		* this is a result of me implementing my own physics system from scratch, so some bugs may occurr.
	* clicking the play button after either winning or losing the game causes the program to crash.
	