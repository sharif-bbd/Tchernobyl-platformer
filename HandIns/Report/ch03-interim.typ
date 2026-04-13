#import "config.typ": *

= Interim Release

//#note[Max 5 pages]

== Progress

We have finished the base implementation of our game (layer 2).

Currently, we're working on several tasks of layer 3 this includes nailing the implementation of the gameplay mechanics. We've completed a first version of the sound effects and for ghost replays we have done a lot of preparations (layer 4).

The main addition is the pixelated rendering of a 3D model instead of displaying a placeholder rectangle for the players.

//#note[Describe how many layers you have finished. Include screen shots to help explain your game so far, and text to describe how a user would interact with it. Our hope is that you have completely finished layer 2 and are well into layer 3.]

== Challenges

We decided to implement the abilities with a state system, which was overall the right decision. Although we underestimated that the state transitions need to be implemented very cleanly to mitigate bugs. At the moment we have still some state transitions that introduce bugs, that we need to revise.

Overall we underestimated the time we need to finalize player movement, which we think is a necessity to finish, before we can really start to design all the levels.

//#note[Explain what has proved to be harder (or easier) than expected. What design revisions have you made to your game as a result of what you've learned with the implementation? Discuss the implementation challenges you faced. Were there aspects that you wanted to build but were unable to do so?]

== Future Work

We realized that we have to replace the wall climbing ability of Boris with the ability that Boris can be hooked and reeled up with the help of Alexei with the Grappling Hook.
This revision will require the players to cooperate more and keeps the 2 characters more balanced.
Although we are not really certain at the moment on how we want to implement that exactly.

Another challenge we try to resolve at the moment is the implementation of moving platforms, because we are unsure how we want to resolve collisions of the moving platforms with the player for example when the player gets pushed into a wall.

//#note[What are the planned tasks that will be implemented next? Shortly explain.]
