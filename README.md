WHAT: My goal for the project was to develop a music player with options to select tracks, play and pause recordings, and go backwards and forwards 15 seconds.
WHY: I really wanted to build a project that would allow me to play with the beepbox software. I thought this would be a fun project that would expand my C# knowledge and introduce me to new libraries, like Naudio.
HOW: I first went about setting up the GUI for the project. I only used two screens, the song selection screen and the player screen. I built a class for containing song information and the methods for the player.
I originally was going to use the default audio library for the project, but realized later that there wouldn't be an easy way to implement the fifteen second forward and backward functionality.
I found the Naudio library and used it in the project instead. I made demo songs using beepbox. I used events to detect when the song had ended either naturally or by being skipped to the end. 
TOOLS USED: PC, Visual Studio Code, beepbox, NAudio library.
